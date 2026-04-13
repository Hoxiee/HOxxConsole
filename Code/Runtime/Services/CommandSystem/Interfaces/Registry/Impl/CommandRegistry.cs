using System;
using System.Collections.Generic;
using System.Reflection;
using HOxxConsole.Commands.Exceptions;
using HOxxConsole.Commands.Parsing.Tokenization;

namespace HOxxConsole.Commands.Registry
{
    public sealed class CommandRegistry : ICommandRegistry
    {
        private readonly Dictionary<string, List<(string OverloadKey, CommandData Data)>> _commands = new();
        private readonly Dictionary<CommandCallLevel, List<CommandData>> _commandsForLevelCache = new();
        
        public void RegisterCommand(CommandData command)
        {
            if (!_commands.ContainsKey(command.Name))
            {
                _commands[command.Name] = new List<(string OverloadKey, CommandData Data)>();
            }
            
            var overloads = _commands[command.Name];
            for (var i = 0; i < overloads.Count; i++)
            {
                if (command.Signature.OverloadKey == overloads[i].OverloadKey)
                {
                    var key = $"{command.Name}:{command.Signature.OverloadKey}";
                    
                    throw new CommandRegistrationException($"Command {key} is already registered.");
                }
            }
            
            _commands[command.Name].Add((command.Signature.OverloadKey, command));
            
            if (_commandsForLevelCache.Count > 0)
            {
                InvalidateCache();
            }
        }
        
        public void RegisterCommandsFromType(Type type, object instance)
        {
            var methods = type.GetMethods(
                BindingFlags.Public | BindingFlags.NonPublic | 
                BindingFlags.Instance | BindingFlags.Static);
            
            foreach (var method in methods)
            {
                var attributes = method.GetCustomAttributes<ConsoleCommandAttribute>();
                
                foreach (var attr in attributes)
                {
                    var command = new CommandData(attr.Name, attr.Description, attr.Level, method, 
                        instance, attr.Hidden);
                    
                    RegisterCommand(command);
                    
                    if (attr.Aliases == null) continue;
                    
                    foreach (var alias in attr.Aliases)
                    {
                        var aliasCommand = new CommandData(alias, attr.Description, attr.Level, method, 
                            instance, attr.Hidden);
                        
                        RegisterCommand(aliasCommand);
                    }
                }
            }
        }

        public bool ContainsCommand(string commandKey)
        {
            if (string.IsNullOrWhiteSpace(commandKey)) return false;
            
            var parts = commandKey.Split(':');
            
            if (parts is not { Length: > 1 })
            {
                return _commands.ContainsKey(commandKey);
            }
            
            if (parts.Length == 2)
            {
                var commandName = parts[0];
                var commandOverloadKey = parts[1];
                
                if (!_commands.TryGetValue(commandName, out var overloads)) 
                    return false;
                
                for (var i = 0; i < overloads.Count; i++)
                {
                    if (overloads[i].OverloadKey == commandOverloadKey)
                        return true;
                }
                
                return false;
            }
            else
            {
                return _commands.TryGetValue(commandKey, out var overloads) &&
                       overloads.Exists(x => x.OverloadKey == CommandSignature.ARGS_EMPTY);
            }
        }
        
        public bool TryGetCommand(string commandName, out CommandData command)
        {
            command = CommandData.Invalid;
            
            if (!_commands.TryGetValue(commandName, out var overloads))
                return false;
            
            foreach (var (overloadKey, data) in overloads)
            {
                if (overloadKey != CommandSignature.ARGS_EMPTY) continue;
                
                command = data;
                return true;
            }
            
            if (overloads.Count == 1)
            {
                command = overloads[0].Data;
                return true;
            }
            
            return false;
        }

        public bool TryGetCommandsWithOverload(string commandName, out IReadOnlyList<CommandData> overloads)
        {
            if (!_commands.TryGetValue(commandName, out var commands))
            {
                overloads = null;
                return false;
            }
            
            var overloadArr = new CommandData[commands.Count];
            for (var i = 0; i < commands.Count; i++)
            {
                overloadArr[i] = commands[i].Data;
            }
            
            overloads = overloadArr;
            return true;
        }

        public bool TryGetBestCommand(TokenizedCommand command, out CommandData result)
        {
            result = CommandData.Invalid;
            
            if (!_commands.TryGetValue(command.Name, out var overloads)) 
                return false;
            
            if (command.ArgumentTokens.Count == 0)
            {
                foreach (var (overloadKey, data) in overloads)
                {
                    if (overloadKey != CommandSignature.ARGS_EMPTY) continue;
                    result = data;
                    return true;
                }
            }
            
            var candidates = new List<CommandData>();
            foreach (var (_, data) in overloads)
            {
                if (data.Signature.CanAcceptArgumentCount(command.ArgumentTokens.Count))
                {
                    candidates.Add(data);
                }
            }
            
            result = CommandMatchHelper.FindBestCommand(candidates, command.ArgumentTokens);
            return result.IsValid();
        }
        
        public IReadOnlyList<CommandData> GetCommandsForLevel(CommandCallLevel level)
        {
            if (_commandsForLevelCache.TryGetValue(level, out var commands)) 
                return commands;
            
            commands = new List<CommandData>();
            foreach (var overloads in _commands.Values)
            {
                foreach (var overload in overloads)
                {
                    commands.Add(overload.Data);
                }
            }
            
            _commandsForLevelCache[level] = commands;
            return commands;
        }
        
        private void InvalidateCache()
        {
            _commandsForLevelCache.Clear();
        }
    }
}