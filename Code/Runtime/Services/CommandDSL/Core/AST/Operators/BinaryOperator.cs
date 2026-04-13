namespace HOxxConsole.CommandDSL.Core.AST
{
    public enum BinaryOperator
    {
        Add,
        Subtract,
        Multiply,
        Divide,
        Modulo,
        Power,
        
        // Equality
        Equal,
        NotEqual,
        GreaterThen,
        GreaterOrEqual,
        LessThen,
        LessOrEqual,
        
        // Logical
        And,
        Or,
        
        // Bitwise
        BitAnd,
        BitOr,
        BitXor,
        LeftShift,
        RightShift,
    }
}