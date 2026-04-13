using HOxxConsole.Commands.Parsing;

namespace HOxxConsole.Commands.Exceptions
{
    public class CommandTokenMismatchException : CommandException
    {
        public CommandTokenMismatchException(string message) : base(message)
        {
        }
    }
}