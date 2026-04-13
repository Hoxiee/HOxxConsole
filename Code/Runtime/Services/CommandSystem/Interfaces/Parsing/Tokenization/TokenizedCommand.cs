using System.Collections.Generic;

namespace HOxxConsole.Commands.Parsing.Tokenization
{
    public sealed class TokenizedCommand
    {
        public string Name;
        public int ArgumentCount;
        public IReadOnlyList<CommandToken> ArgumentTokens;
        
        public TokenizedCommand(string name, IReadOnlyList<CommandToken> arguments)
        {
            Name = name;
            ArgumentTokens = arguments;

            for (var i = 0; i < arguments.Count; i++)
            {
                var arg = arguments[i];
            }
        }
        
        public static TokenizedCommand Empty => new TokenizedCommand(null, new List<CommandToken>());
    }
}