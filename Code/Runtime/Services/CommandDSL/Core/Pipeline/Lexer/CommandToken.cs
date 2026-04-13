namespace HOxxConsole.CommandDSL.Core.Pipeline.Lexer
{
    public readonly struct CommandToken
    {
        public readonly CommandTokenType Type;
        public readonly string Value;
        public readonly string Text;
        public readonly int Position;
        
        public CommandToken(CommandTokenType type, string value, string text, int position)
        {
            Type = type;
            Value = value;
            Text = text;
            Position = position;
        }
        
        public override string ToString() => $"{Type.ToString()} [at {Position.ToString()}]: {Value}";
        
        public static CommandToken Error(string message, int position, int length)
        {
            return new CommandToken(CommandTokenType.Error, message, ".".PadRight(length), position);
        }
    }
}