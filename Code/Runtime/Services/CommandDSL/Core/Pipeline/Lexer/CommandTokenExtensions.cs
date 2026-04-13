using System;
using HOxxConsole.CommandDSL.Core.AST;

namespace HOxxConsole.CommandDSL.Core.Pipeline.Lexer
{
    public static class CommandTokenExtensions
    {
        public static BinaryOperator ParseBinaryOp(this CommandToken token) => token.Type switch
        {
            CommandTokenType.Plus            => BinaryOperator.Add,
            CommandTokenType.Minus           => BinaryOperator.Subtract,
            CommandTokenType.Multiply        => BinaryOperator.Multiply,
            CommandTokenType.Divide          => BinaryOperator.Divide,
            CommandTokenType.Modulo          => BinaryOperator.Modulo,
            CommandTokenType.Power           => BinaryOperator.Power,
            
            CommandTokenType.Equal           => BinaryOperator.Equal,
            CommandTokenType.NotEqual        => BinaryOperator.NotEqual,
            CommandTokenType.GreaterThan     => BinaryOperator.GreaterThen,
            CommandTokenType.GreaterOrEqual  => BinaryOperator.GreaterOrEqual,
            CommandTokenType.LessThan        => BinaryOperator.LessThen,
            CommandTokenType.LessOrEqual     => BinaryOperator.LessOrEqual,
            
            CommandTokenType.And             => BinaryOperator.And,
            CommandTokenType.Or              => BinaryOperator.Or,
            
            CommandTokenType.BitAnd          => BinaryOperator.BitAnd,
            CommandTokenType.BitOr           => BinaryOperator.BitOr,
            CommandTokenType.BitXor          => BinaryOperator.BitXor,
            CommandTokenType.LeftShift       => BinaryOperator.LeftShift,
            CommandTokenType.RightShift      => BinaryOperator.RightShift,
            
            _ => throw new InvalidOperationException($"Unsupported binary operator token: {token.Type}")
        };
        
        public static UnaryOperator ParseUnaryOp(this CommandToken token) => token.Type switch
        {
            CommandTokenType.Plus        => UnaryOperator.UnaryPlus,
            CommandTokenType.Minus       => UnaryOperator.UnaryMinus,
            
            CommandTokenType.Not         => UnaryOperator.LogicalNot,
            
            CommandTokenType.BitNot      => UnaryOperator.BitwiseNot,
            
            CommandTokenType.Increment   => UnaryOperator.Increment,
            CommandTokenType.Decrement   => UnaryOperator.Decrement,
            
            _ => throw new InvalidOperationException($"Unsupported unary operator token: {token.Type}")
        };
    }
}