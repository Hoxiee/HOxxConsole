using HOxxConsole.CommandDSL.Core.Exceptions;

namespace HOxxConsole.CommandDSL.Runtime.Exceptions
{
    public class CommandNotFoundException : CommandRuntimeException
    {
        public CommandNotFoundException(string message) : base(message)
        {
        }
    }
}