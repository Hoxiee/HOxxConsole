namespace HOxxConsole.CommandDSL.Core.Exceptions
{
    public class CommandTokenizationException : CommandException
    {
        public int Position { get; set; }
        
        public CommandTokenizationException(string message) : base(message)
        {
        }
        
        public CommandTokenizationException(string message, int position) : base(message)
        {
            Position = position;
        }
    }
}