using System.Collections.Generic;
using HOxxConsole.Commands.Parsing;
using HOxxConsole.Commands.Parsing.Tokenization;
using HOxxConsole.Commands.Registry;

namespace HOxxConsole.Commands.Suggestions
{
    public class PrefixSuggestionProvider /*: ISuggestionProvider*/
    {
        private readonly ICommandRegistry _registry;
        
        public PrefixSuggestionProvider(ICommandRegistry registry)
        {
            _registry = registry;
        }
        
        // public IEnumerable<string> GetSuggestions(string input, CommandCallLevel level)
        // {
        //     var commands = _registry.GetCommandsForLevel(level);
        //     var result = new List<string>();
        //
        //     try
        //     {
        //         var tokenIndex = 0;
        //         var argIndex = 0;
        //         
        //         while (CommandTokenizer.GetNextToken(input, ref tokenIndex, out var token))
        //         {
        //             if (token.Type == CommandTokenType.CommandSeparator)
        //             {
        //                 argIndex = 0;
        //             }
        //             
        //             foreach (var cmd in commands)
        //             {
        //                 if (cmd.Hidden) continue;
        //                 
        //                 
        //             }
        //             
        //             argIndex++;
        //         }
        //     }
        //     catch (CommandException e)
        //     {
        //         result.Clear();
        //     }
        //     
        //     return result;
        // }
        
        // public IEnumerable<string> GetSuggestions(string input, CommandCallLevel level)
        // {
        //     return _registry.GetCommandsForLevel(level)
        //         .Where(command => !command.Hidden)
        //         .Where(command => command.Name.StartsWith(input, StringComparison.OrdinalIgnoreCase))
        //         .Select(command => command.Name);
        // }
        //
        // public IEnumerable<string> GetArgumentSuggestions(string commandName, int argIndex, string argPrefix)
        // {
        //     if (!_registry.TryGetCommand(commandName, out var command))
        //     {
        //         return Array.Empty<string>();
        //     }
        //     
        //     // var argAttr = command.
        //     
        //     // if (argIndex < command.Arguments.Length)
        //     // {
        //     //     var arg = command.Arguments[argIndex];
        //     //     
        //     //     return GetTypeSpecificSuggestions(arg.Type, argPrefix);
        //     // }
        //     
        //     return Array.Empty<string>();
        // }
        //
        // private static IEnumerable<string> GetTypeSpecificSuggestions(Type type, string prefix)
        // {
        //     if (type.IsEnum)
        //     {
        //         foreach (var value in Enum.GetNames(type))
        //         {
        //             if (value.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        //             {
        //                 yield return value;
        //             }
        //         }
        //     }
        // }
    }
}