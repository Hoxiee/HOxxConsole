namespace HOxxConsole.CommandDSL.Core.AST.Nodes
{
    public class BinaryOperationNode :  CommandNode
    {
        public BinaryOperator Operator { get; }
        public CommandNode Left { get; }
        public CommandNode Right { get; }
        
        public BinaryOperationNode(BinaryOperator op, CommandNode left, CommandNode right, int position, string span = null) 
            : base(position, span)
        {
            Operator = op;
            Left = left;
            Right = right;
        }
        
        public override T Accept<T>(ICommandNodeVisitor<T> visitor) => visitor.Visit(this);
    }
}