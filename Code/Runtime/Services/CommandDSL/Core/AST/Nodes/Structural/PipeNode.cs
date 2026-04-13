namespace HOxxConsole.CommandDSL.Core.AST.Nodes
{
    public class PipeNode : CommandNode
    {
        public CommandNode Left { get; }
        public CommandNode Right { get; }

        public PipeNode(CommandNode left, CommandNode right, int position, string span = null) 
            : base(position, span)
        {
            Left = left;
            Right = right;
        }
        
        public override T Accept<T>(ICommandNodeVisitor<T> visitor) => visitor.Visit(this);
    }
}