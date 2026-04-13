namespace HOxxConsole.CommandDSL.Core.Exceptions
{
    public class CommandParseException : CommandException
    {
        public int Position { get; }
        
        public CommandParseException(string message, int position) : base(message)
        {
            Position = position;
        }
    }
}