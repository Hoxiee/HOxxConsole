namespace HOxxConsole.CommandDSL.Core.AST
{
    public abstract class CommandNode
    {
        public int Position { get; private set; }
        public string Span { get; private set; }
        
        protected CommandNode(int position, string span = null)
        {
            Position = position;
            Span = span;
        }
        
        public abstract T Accept<T>(ICommandNodeVisitor<T> visitor);
    }
}