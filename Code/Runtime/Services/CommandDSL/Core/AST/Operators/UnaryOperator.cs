namespace HOxxConsole.CommandDSL.Core.AST
{
    public enum UnaryOperator
    {
        UnaryPlus,
        UnaryMinus,
        
        // Logical
        LogicalNot,
        
        // Bitwise
        BitwiseNot,
        
        // Special
        Increment,
        Decrement,
    }
}