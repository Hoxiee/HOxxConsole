namespace HOxxConsole.CommandDSL.Core.AST.Nodes
{
    public class UnaryOperationNode : CommandNode
    {
        public UnaryOperator Operator { get; }
        public CommandNode Operand { get; }

        public UnaryOperationNode(UnaryOperator op, CommandNode operand, int position, string span = null) 
            : base(position, span)
        {
            Operator = op;
            Operand = operand;
        }

        public override T Accept<T>(ICommandNodeVisitor<T> visitor) => visitor.Visit(this);
    }
}