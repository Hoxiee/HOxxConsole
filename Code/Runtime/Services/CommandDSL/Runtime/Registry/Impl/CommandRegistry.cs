using System;
using System.Collections.Generic;
using System.Reflection;
using HOxxConsole.CommandDSL.Access;
using HOxxConsole.CommandDSL.Command;
using HOxxConsole.CommandDSL.Core.AST.Nodes;
using HOxxConsole.CommandDSL.Scoring.Matcher;

namespace HOxxConsole.CommandDSL.Registry
{
    public sealed class CommandRegistry : ICommandRegistry
    {
        private readonly Dictionary<string, CommandEntry> _commandsByKey;
        private readonly Dictionary<string, List<CommandEntry>> _commandsByName;
        private readonly Dictionary<object, List<CommandEntry>> _commandsBySource = new();
        
        private List<CommandEntry> _availableCommandsCache;
        private List<string> _availableCommandNamesCache;
        
        private readonly ICommandAccessService _accessService;
        private readonly ICommandOverloadMatcher _overloadMatcher;
        
        public CommandRegistry(ICommandAccessService accessService, ICommandOverloadMatcher overloadMatcher)
        {
            _accessService = accessService;
            _overloadMatcher = overloadMatcher;
            
            _commandsByKey = new Dictionary<string, CommandEntry>(StringComparer.Ordinal);
            _commandsByName = new Dictionary<string, List<CommandEntry>>(StringComparer.Ordinal);
            
            _accessService.AccessLevelChanged += RegenerateAvailableCommandCache;
        }
        
        public void Dispose()
        {
            _commandsByKey?.Clear();
            _commandsByName?.Clear();
            _commandsBySource?.Clear();
            
            _availableCommandsCache?.Clear();
            _availableCommandNamesCache?.Clear();
            
            _accessService.AccessLevelChanged -= RegenerateAvailableCommandCache;
        }
        
        #region ICommandRegistry Implementation
        
        public void RegisterCommand(ICommand command)
        { 
            var meta = command.GetType().GetCustomAttribute<CommandMetaAttribute>();

            // new CommandEntry(meta.Name, meta.Description, meta.Access, handler: null, )
            throw new NotImplementedException();
        }
        
        public void RegisterCommand(CommandEntry command)
        {
            if (command == null)
                throw new ArgumentNullException(nameof(command));
            
            if (string.IsNullOrWhiteSpace(command.Signature.OverloadKey))
                throw new ArgumentException("Command must have an overload key", nameof(command.Signature.OverloadKey));
            
            if (!_commandsByKey.TryAdd(command.Key, command))
                throw new InvalidOperationException("Command with the same key has already been registered");
            
            if (!_commandsByName.TryGetValue(command.Name, out var list))
            {
                list = new List<CommandEntry>();
                _commandsByName[command.Name] = list;
            }
            list.Add(command);
            
            if (command.Source != null)
            {
                if (!_commandsBySource.TryGetValue(command.Source, out var sourceList))
                {
                    sourceList = new List<CommandEntry>();
                    _commandsBySource[command.Source] = sourceList;
                }
                sourceList.Add(command);
            }
            
            RegenerateAvailableCommandCache(_accessService.AccessLevel);
        }
        
        public bool UnregisterCommand(string key)
        {
            if (!_commandsByKey.Remove(key, out var command))
                return false;
            
            if (_commandsByName.Remove(command.Name, out var nameList) && nameList.Count == 0)
            {
                _commandsByName.Remove(command.Name);
            }
            
            if (command.Source != null && _commandsBySource.Remove(command.Source, out var sourceList) && 
                sourceList.Count == 0)
            {
                _commandsBySource.Remove(command.Source);
            }
            
            RegenerateAvailableCommandCache(_accessService.AccessLevel);
            
            return true;
        }
        
        public bool UnregisterCommandFromSource(object source)
        {
            if (source == null)
                return false;
            
            if (!_commandsBySource.TryGetValue(source, out var sourceList))
                return false;
            
            foreach (var command in sourceList)
            {
                _commandsByKey.Remove(command.Key);
                
                if (_commandsByName.Remove(command.Name, out var nameList) && nameList.Count == 0)
                {
                    nameList.Remove(command);
                }
            }
            
            RegenerateAvailableCommandCache(_accessService.AccessLevel);
            
            return _commandsBySource.Remove(source);
        }

        public bool ContainsCommandByKey(string key)
        {
            return _commandsByKey.ContainsKey(key);
        }
        
        public bool ContainsCommandByName(string name)
        {
            return _commandsByName.ContainsKey(name);
        }
        
        public bool TryGetCommand(string key, out CommandEntry command)
        {
            return _commandsByKey.TryGetValue(key, out command);
        }
        
        public bool TryGetCommandOverloadsByName(string name, out IReadOnlyList<CommandEntry> commands)
        {
            if (_commandsByName.TryGetValue(name, out var list))
            {
                commands = list;
                return true;
            }

            commands = Array.Empty<CommandEntry>();
            return false;
        }

        public bool TryResolveOverload(CommandCallNode call, out CommandEntry command)
        {
            command = null;
            
            if (call == null) 
                return false;
            
            if (!TryGetCommandOverloadsByName(call.Command, out var candidates) || candidates.Count == 0) 
                return false;
            
            var match = _overloadMatcher.Evaluate(candidates, call);
            
            if (!match.IsValid())
                return false;
            
            command = match.BestCandidate;
            return true;
        }

        // public bool TryResolveOverload(CommandCallNode callNode, out CommandEntry command, in CommandMatchDiagnostics diagnostics = null)
        // {
        //     command = null;
        //
        //     if (callNode == null)
        //         return false;
        //     
        //     if (!TryGetCommandOverloadsByName(callNode.Command, out var candidates) || candidates.Count == 0) 
        //         return false;
        //     
        //     var match = CommandOverloadMatcher.MatchCandidate(callNode, candidates, out var scoreResult, diagnostics != null);
        //     
        //     if (match == null)
        //     {
        //         if (scoreResult?.Log != null)
        //         {
        //             diagnostics?.AddRange(scoreResult.Log);
        //         }
        //         else
        //         {
        //             diagnostics?.Add("No matching command found");
        //         }
        //         
        //         return false;
        //     }
        //     
        //     diagnostics?.AddRange(scoreResult.Log);
        //     command = match;
        //     return true;
        // }
        
        // public bool TryResolveOverload(CommandCallNode callNode, out CommandEntry command, in CommandMatchDiagnostics diagnostics = null)
        // {
        //     command = null;
        //     
        //     if (callNode == null)
        //         return false;
        //     
        //     if (!TryGetCommandOverloadsByName(callNode.Command, out var candidates) || candidates.Count == 0)
        //         return false;
        //     
        //     var bestMatch = default(CommandEntry);
        //     var bestScore = int.MaxValue;
        //     
        //     var (positionalNodes, namedNodes) = 
        //         CommandMatcher.SplitPositionalAndNamed(callNode.Arguments);
        //     
        //     foreach (var candidate in candidates)
        //     {
        //         if (!CommandMatcher.MatchCandidate(candidate.Signature, positionalNodes, namedNodes, out var penalty, diagnostics))
        //             continue;
        //         
        //         if (penalty < bestScore)
        //         {
        //             bestScore = penalty;
        //             bestMatch = candidate;
        //         }
        //         else if (penalty == bestScore)
        //         {
        //             if (CommandMatcher.PreferNarrowerSignature(candidate, bestMatch))
        //             {
        //                 bestMatch = candidate;
        //             }
        //         }
        //     }
        //     
        //     if (bestMatch == null) 
        //         return false;
        //     
        //     command = bestMatch;
        //     return true;
        // }
        
        public IReadOnlyList<string> GetAllAvailableCommandNames()
        {
            return GetOrCreateAvailableCommandsCache().Names;
        }
        
        public IReadOnlyList<CommandEntry> GetAllAvailableCommands()
        {
            return GetOrCreateAvailableCommandsCache().Commands;
        }
        
        #endregion
        
        #region Helpers
        
        private (IReadOnlyList<string> Names, IReadOnlyList<CommandEntry> Commands) GetOrCreateAvailableCommandsCache()
        {
            if (_availableCommandNamesCache.Count != 0 && _availableCommandsCache.Count != 0)
                return (_availableCommandNamesCache, _availableCommandsCache);
            
            var names = new List<string>();
            var commands = new List<CommandEntry>();
            
            foreach (var (name, command) in _commandsByKey)
            {
                if (!_accessService.HasAccess(command.Access))
                    continue;
                
                names.Add(name);
                commands.Add(command);
            }
            
            _availableCommandNamesCache = names;
            _availableCommandsCache = commands;
            
            return (_availableCommandNamesCache, _availableCommandsCache);
        }
        
        private void RegenerateAvailableCommandCache(CommandAccessLevel access)
        {
            if (_accessService.AccessLevel != access)
                return;
            
            _availableCommandNamesCache.Clear();
            _availableCommandsCache.Clear();
            
            GetOrCreateAvailableCommandsCache();
        }

        #endregion
    }
}