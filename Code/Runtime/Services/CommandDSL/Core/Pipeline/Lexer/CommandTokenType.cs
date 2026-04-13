namespace HOxxConsole.CommandDSL.Core.Pipeline.Lexer
{
    public enum CommandTokenType
    {
        Unknown,
        
        // Literal
        Null,
        True,
        False,
        String,
        Char,
        Number,
        Identifier,
        
        // Symbols
        OpenParen,
        CloseParen,
        OpenBrace,
        CloseBrace,
        OpenBracket,
        CloseBracket,
        Semicolon,
        Colon,
        Comma,
        
        // Operators (Arithmetic)
        Plus,
        Minus,
        Multiply,
        Divide,
        Modulo,
        Power,
        
        // Operators (Equality)
        Equal,
        NotEqual,
        GreaterThan,
        GreaterOrEqual,
        LessThan,
        LessOrEqual,
        
        // Operators (Logical)
        Not,
        And,
        Or,
        
        // Operators (Bitwise)
        BitAnd,
        BitOr,
        BitXor,
        BitNot,
        LeftShift,
        RightShift,
        
        // Operators (Other)
        Assign,
        Increment,
        Decrement,
        
        // Other
        Pipe,
        Dollar,
        
        // Other (Custom)
        Error,
        Placeholder,
        EndOfCommand,
    }
}