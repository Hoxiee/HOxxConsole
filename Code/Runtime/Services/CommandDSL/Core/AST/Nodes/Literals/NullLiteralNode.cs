namespace HOxxConsole.CommandDSL.Core.AST.Nodes
{
    public class NullLiteralNode : LiteralNode<object>
    {
        public NullLiteralNode(int position, string span = null) : base(position, span)
        {
        }
        
        public override T Accept<T>(ICommandNodeVisitor<T> visitor) => visitor.Visit(this);
    }
}