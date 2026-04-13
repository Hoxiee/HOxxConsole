using System.Runtime.CompilerServices;
using HOxxConsole.Commands.Parsing;

namespace HOxxConsole.Commands.Exceptions
{
    public class CommandTokenizationException : CommandException
    {
        public int Position { get; set; }
        
        public CommandTokenizationException(string message) : base(message)
        {
        }
        
        [MethodImpl(256)]
        public static CommandTokenizationException UnexpectedCharacterAt(char chr, int position)
        {
            return new CommandTokenizationException(
                $"Unexpected character '{chr.ToString()}' at position {position.ToString()}");
        }
    }
}