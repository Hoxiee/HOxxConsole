using System.Collections.Generic;
using HOxxConsole.Commands.Parsing.Tokenization;

namespace HOxxConsole.Commands.Parsing
{
    public interface ICommandParser
    {
        CommandParsingResult TryParse(string command, bool validate = true);
        object[] ParseArguments(IReadOnlyList<CommandToken> tokens, CommandSignature signature);
    }
}