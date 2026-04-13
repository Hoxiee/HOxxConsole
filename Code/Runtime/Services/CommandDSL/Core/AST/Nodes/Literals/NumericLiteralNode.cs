using System;

namespace HOxxConsole.CommandDSL.Core.AST.Nodes
{
    public interface INumericLiteralNode
    {
        double GetDoubleValue();
    }
    
    public class NumericLiteralNode<TNumber> : LiteralNode<TNumber>, INumericLiteralNode
        where TNumber : struct, IComparable, IComparable<TNumber>, IConvertible, IEquatable<TNumber>, IFormattable
    {
        public NumericLiteralNode(TNumber value, int position, string span = null) : base(position, span)
        {
            Value = value;
        }
        
        public override T Accept<T>(ICommandNodeVisitor<T> visitor) => visitor.Visit(this);
        
        public double GetDoubleValue() => Convert.ToDouble(Value);

        public bool IsNegative => double.IsNegative(Convert.ToDouble(Value));
    }
}