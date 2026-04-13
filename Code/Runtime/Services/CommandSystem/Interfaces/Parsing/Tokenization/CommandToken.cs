namespace HOxxConsole.Commands.Parsing.Tokenization
{
    public enum CommandTokenType
    {
        Null,
        True,
        False,
        String,
        Char,
        Number,
        Operator,
        Identifier,
        OpenParen,
        CloseParen,
        OpenBrace,
        CloseBrace,
        OpenBracket,
        CloseBracket,
        CommandSeparator,
        Colon,
        Comma,
        CommandEnd,
    }
    
    public readonly struct CommandToken
    {
        public readonly CommandTokenType Type;
        public readonly string Value;
        public readonly int Position;
        
        public CommandToken(CommandTokenType type, string value, int position)
        {
            Type = type;
            Value = value;
            Position = position;
        }
        
        public override string ToString() => $"{Type.ToString()} [at {Position.ToString()}]: {Value}";
    }
}