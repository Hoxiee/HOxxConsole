namespace HOxxConsole.CommandDSL.Core.AST.Nodes
{
    public class ObjectInitNode : CommandNode
    {
        public string Key { get; set; }
        public CommandNode Value { get; set; }
        
        public ObjectInitNode(string key, CommandNode value, int position, string span = null) 
            : base(position, span)
        {
            Key = key;
            Value = value;
        }
        
        public override T Accept<T>(ICommandNodeVisitor<T> visitor) => visitor.Visit(this);
    }
}