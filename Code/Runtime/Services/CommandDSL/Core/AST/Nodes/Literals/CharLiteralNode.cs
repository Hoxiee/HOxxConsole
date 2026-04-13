namespace HOxxConsole.CommandDSL.Core.AST.Nodes
{
    public class CharLiteralNode : LiteralNode<char>
    {
        public CharLiteralNode(char value, int position, string span = null) : base(position, span)
        {
            Value = value;
        }
        
        public override T Accept<T>(ICommandNodeVisitor<T> visitor) => visitor.Visit(this);
    }
}