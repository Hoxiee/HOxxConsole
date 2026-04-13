using System;
using System.Collections.Generic;
using System.Linq;
using HOxxConsole.Commands.Exceptions;
using HOxxConsole.Commands.Parsing.Tokenization;
using HOxxConsole.Commands.Registry;

namespace HOxxConsole.Commands.Suggestions
{
    public class SuggestionProvider : ISuggestionProvider
    {
        private readonly ICommandRegistry _registry;
        
        public SuggestionProvider(ICommandRegistry registry)
        {
            _registry = registry;
        }
        
        public IEnumerable<CommandSuggestion> GetSuggestions(string input, CommandCallLevel level)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;
            
            var suggestions = new List<CommandSuggestion>();
            var inputSpan = input.AsSpan();
            var position = 0;
            
            try
            {
                var isFirstToken = true;
                var isExpression = false;
                var commandName = string.Empty;
                var commands = new List<CommandData>();
                
                while (CommandTokenizer.GetNextToken(inputSpan, ref position, out var token))
                {
                    if (isFirstToken)
                    {
                        switch (token.Type)
                        {
                            case CommandTokenType.Identifier:
                                commandName = token.Value;
                                break;
                            case CommandTokenType.Number or CommandTokenType.OpenParen:
                            case CommandTokenType.Operator when token.Value is "-" or "+":
                                return null;
                        }
                    }
                    
                    
                }
            }
            catch (CommandTokenizationException tokenizeEx)
            {
                return null;
            }
            
            return suggestions;
        }

        public IEnumerable<string> GetSuggestionsO(string input, CommandCallLevel level)
        {
            if (string.IsNullOrWhiteSpace(input))
                return GetAllCommandsForLevel(level);

            if (!CommandTokenizer.TryTokenize(input.AsSpan(), out var tokens) || tokens.Count == 0)
                return GetAllCommandsForLevel(level);

            var commandName = tokens[0].Value;
            var argTokens = tokens.Skip(1).ToList();

            var commandSuggestions = GetCommandNameSuggestions(commandName, level);
            if (argTokens.Count == 0)
                return commandSuggestions;
            
            var bestMatch = GetBestMatchingCommand(commandName, argTokens);
            if (bestMatch.IsValid())
            {
                var suggestion = BuildCommandSuggestion(bestMatch, argTokens);
                return new[] { suggestion }.Concat(commandSuggestions.Where(s => s != suggestion));
            }

            return commandSuggestions;
        }
        
        private IEnumerable<string> GetAllCommandsForLevel(CommandCallLevel level)
        {
            return _registry.GetCommandsForLevel(level)
                .Where(cmd => !cmd.Hidden)
                .Select(cmd => cmd.Name)
                .Distinct()
                .OrderBy(name => name);
        }

        private IEnumerable<string> GetCommandNameSuggestions(string prefix, CommandCallLevel level)
        {
            return GetAllCommandsForLevel(level)
                .Where(name => name.StartsWith(prefix, System.StringComparison.OrdinalIgnoreCase))
                .OrderBy(name => name.Length)
                .ThenBy(name => name);
        }

        private CommandData GetBestMatchingCommand(string commandName, IReadOnlyList<CommandToken> argTokens)
        {
            var tokenizedCommand = new TokenizedCommand(commandName, argTokens);
            _registry.TryGetBestCommand(tokenizedCommand, out var result);
            return result;
        }

        private string BuildCommandSuggestion(CommandData command, IReadOnlyList<CommandToken> providedArgs)
        {
            var suggestion = command.Name;
            var signature = command.Signature;

            for (var i = 0; i < signature.ArgumentCount; i++)
            {
                var arg = signature.Arguments[i];
                
                if (i < providedArgs.Count)
                {
                    suggestion += $" {providedArgs[i].Value}";
                }
                else
                {
                    var placeholder = GetArgumentPlaceholder(arg);
                    suggestion += arg.IsOptional ? $" [{placeholder}]" : $" <{placeholder}>";
                }
            }

            return suggestion;
        }

        private string GetArgumentPlaceholder(CommandArgumentSignature arg)
        {
            var typeName = arg.Type.Name.ToLower();
            
            if (arg.Type.IsArray)
                return $"{GetElementTypeName(arg.Type.GetElementType())}[]";
                
            if (arg.Type.IsEnum)
                return string.Join("|", System.Enum.GetNames(arg.Type)).ToLower();
                
            return typeName switch
            {
                "int32" or "int64" or "single" or "double" => "number",
                "string" => "text",
                "boolean" => "true|false",
                "char" => "'c'",
                _ => arg.Name ?? typeName
            };
        }

        private string GetElementTypeName(System.Type elementType)
        {
            return elementType?.Name.ToLower() switch
            {
                "int32" or "int64" or "single" or "double" => "number",
                "string" => "text",
                "boolean" => "bool",
                _ => elementType?.Name.ToLower() ?? "item"
            };
        }
    }
}