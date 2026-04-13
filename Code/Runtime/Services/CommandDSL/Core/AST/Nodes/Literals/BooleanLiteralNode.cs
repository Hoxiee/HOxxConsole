namespace HOxxConsole.CommandDSL.Core.AST.Nodes
{
    public class BooleanLiteralNode : LiteralNode<bool>
    {
        public BooleanLiteralNode(bool value, int position, string span = null) : base(position, span)
        {
            Value = value;
        }
        
        public override T Accept<T>(ICommandNodeVisitor<T> visitor) => visitor.Visit(this);
    }
}