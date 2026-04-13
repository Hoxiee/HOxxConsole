using HOxxConsole.Commands.Parsing.Tokenization;

namespace HOxxConsole.Commands.Parsing
{
    public readonly struct CommandParsingResult
    {
        public readonly TokenizedCommand[] Commands;
        public readonly string ErrorMessage;
        public readonly bool IsSuccess;
        
        private CommandParsingResult(bool isSuccess, TokenizedCommand[] commands, 
            string errorMessage = null, bool isExpression = false)
        {
            IsSuccess = isSuccess;
            Commands = commands;
            ErrorMessage = errorMessage;
        }
        
        public TokenizedCommand this[int index] => Commands[index];
        public int CommandLength => Commands.Length;
        
        public static CommandParsingResult Success(TokenizedCommand[] commands)
        {
            return new CommandParsingResult(true, commands);
        }
        
        public static CommandParsingResult Error(string message)
        {
            return new CommandParsingResult(false, null, message);
        }
        
        public override string ToString() => IsSuccess ? "Valid" : ErrorMessage;
        
        public static implicit operator bool(CommandParsingResult result) => result.IsSuccess;
    }
}