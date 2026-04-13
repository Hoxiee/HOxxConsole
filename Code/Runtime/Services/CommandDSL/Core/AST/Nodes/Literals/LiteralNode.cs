using System;

namespace HOxxConsole.CommandDSL.Core.AST.Nodes
{
    public abstract class LiteralNode : CommandNode
    {
        protected LiteralNode(int position, string span = null) : base(position, span)
        {
        }
    }
    
    public abstract class LiteralNode<TValue> : LiteralNode
    {
        public TValue Value { get; protected set; }
        public Type ValueType => typeof(TValue);
        
        protected LiteralNode(int position, string span = null) : base(position, span)
        {
        }
        
        public override string ToString() => Value?.ToString();
    }
}