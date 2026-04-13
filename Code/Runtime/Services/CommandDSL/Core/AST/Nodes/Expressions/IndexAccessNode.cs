namespace HOxxConsole.CommandDSL.Core.AST.Nodes
{
    public class IndexAccessNode : CommandNode
    {
        public CommandNode Primary { get; }
        public CommandNode IndexExpression { get; }

        public IndexAccessNode(CommandNode primary, CommandNode indexExpression, int position, string span = null) 
            : base(position, span)
        {
            Primary = primary;
            IndexExpression = indexExpression;
        }

        public override T Accept<T>(ICommandNodeVisitor<T> visitor) => visitor.Visit(this);
    }
}