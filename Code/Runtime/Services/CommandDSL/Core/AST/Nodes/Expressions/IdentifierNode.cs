namespace HOxxConsole.CommandDSL.Core.AST.Nodes
{
    public class IdentifierNode : CommandNode
    {
        public string Value { get; }

        public IdentifierNode(string value, int position, string span = null) 
            : base(position, span)
        {
            Value = value;
        }
        
        public override T Accept<T>(ICommandNodeVisitor<T> visitor) => visitor.Visit(this);
    }
}