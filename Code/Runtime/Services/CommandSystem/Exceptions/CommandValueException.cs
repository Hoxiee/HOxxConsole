using HOxxConsole.Commands.Parsing;

namespace HOxxConsole.Commands.Exceptions
{
    public class CommandValueException : CommandException
    {
        public CommandValueException(string message) : base(message)
        {
        }
        
        public static CommandValueException UnterminatedString()
        {
            return new CommandValueException("Unterminated String");
        }
        
        public static CommandValueException ExceptedButGot(string excepted, string got)
        {
            var msg = $"Expected {excepted} but got {got}";
            
            return new CommandValueException(msg);
        }
    }
}