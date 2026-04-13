namespace HOxxConsole.CommandDSL.Core.AST.Nodes
{
    public class AssignmentNode : CommandNode
    {
        public VariableNode Variable { get; }
        public CommandNode Value { get; }
        
        public AssignmentNode(VariableNode variable, CommandNode value, int position, string span = null) 
            : base(position, span)
        {
            Variable = variable;
            Value = value;
        }

        public override T Accept<T>(ICommandNodeVisitor<T> visitor) => visitor.Visit(this);
    }
}