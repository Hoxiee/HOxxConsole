using HOxxConsole.Commands.Parsing;

namespace HOxxConsole.Commands.Exceptions
{
    public class CommandRegistrationException : CommandException
    {
        public CommandRegistrationException(string message) : base(message)
        {
        }
    }
}