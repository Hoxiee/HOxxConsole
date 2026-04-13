namespace HOxxConsole.CommandDSL.Core.Exceptions
{
    public class CommandRuntimeException : CommandException
    {
        public CommandRuntimeException(string message) : base(message)
        {
        }
    }
}