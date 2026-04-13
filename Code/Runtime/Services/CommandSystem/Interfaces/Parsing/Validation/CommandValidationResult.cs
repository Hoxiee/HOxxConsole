namespace HOxxConsole.Commands.Parsing.Validation
{
    public readonly struct CommandValidationResult
    {
        public readonly bool IsValid;
        public readonly bool IsPartialValid;
        public readonly int ErrorPosition;
        public readonly string ErrorMessage;
        
        public static readonly CommandValidationResult Success = new(true, false, -1, null);
        
        public static CommandValidationResult Error(int position, string message)
        {
            return new CommandValidationResult(false, false, position, message);
        }
        
        public static CommandValidationResult PartialError(int position, string message)
        {
            return new CommandValidationResult(false, true, position, message);
        }
        
        private CommandValidationResult(bool isValid, bool isPartial, int position, string message)
        {
            IsValid = isValid;
            IsPartialValid = isPartial;
            ErrorPosition = position;
            ErrorMessage = message;
        }
        
        public override string ToString() => IsValid 
            ? "Valid" 
            : $"Error at {ErrorPosition.ToString()}: {ErrorMessage}{(IsPartialValid ? " (partial)" : string.Empty)}";
        
        public static implicit operator bool(CommandValidationResult validationResult) => validationResult.IsValid;
    }
}