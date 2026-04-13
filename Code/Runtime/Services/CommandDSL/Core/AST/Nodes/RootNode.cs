using System.Collections.Generic;

namespace HOxxConsole.CommandDSL.Core.AST.Nodes
{
    public class RootNode : CommandNode
    {
        public IReadOnlyList<CommandNode> Statements { get; }
        
        public RootNode(IReadOnlyList<CommandNode> statements, int position, string span = null) 
            : base(position, span)
        {
            Statements = statements;
        }
        
        public override T Accept<T>(ICommandNodeVisitor<T> visitor) => visitor.Visit(this);
    }
}