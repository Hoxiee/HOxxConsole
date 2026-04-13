namespace HOxxConsole.CommandDSL.Core.AST.Nodes
{
    public class VariableNode : CommandNode
    {
        public string Name { get; }
        public bool IsGlobal { get; }
        
        public VariableNode(string name, bool isGlobal, int position, string span = null) 
            : base(position, span)
        {
            Name = name;
            IsGlobal = isGlobal;
        }
        
        public override T Accept<T>(ICommandNodeVisitor<T> visitor) => visitor.Visit(this);
    }
}