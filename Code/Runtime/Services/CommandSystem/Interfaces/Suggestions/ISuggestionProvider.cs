using System.Collections.Generic;

namespace HOxxConsole.Commands.Suggestions
{
    public interface ISuggestionProvider
    {
        IEnumerable<CommandSuggestion> GetSuggestions(string input, CommandCallLevel level);
        // IEnumerable<string> GetArgumentSuggestions(string commandName, int argIndex, string argPrefix);
    }
}