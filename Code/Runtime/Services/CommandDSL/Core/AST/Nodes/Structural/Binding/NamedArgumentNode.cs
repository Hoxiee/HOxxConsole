namespace HOxxConsole.CommandDSL.Core.AST.Nodes
{
    public class NamedArgumentNode : CommandNode
    {
        public string Name { get; set; }
        public CommandNode Value { get; set; }
        
        public NamedArgumentNode(string name, CommandNode value, int position, string span = null) 
            : base(position, span)
        {
            Name = name;
            Value = value;
        }
        
        public override T Accept<T>(ICommandNodeVisitor<T> visitor) => visitor.Visit(this);
    }
}