using System.Collections.Generic;

namespace HOxxConsole.CommandDSL.Core.AST.Nodes
{
    public class GroupNode : CommandNode
    {
        public IReadOnlyList<CommandNode> Elements { get; }
        
        public GroupNode(IReadOnlyList<CommandNode> elements, int position, string span = null) 
            : base(position, span)
        {
            Elements = elements;
        }
        
        public override T Accept<T>(ICommandNodeVisitor<T> visitor) => visitor.Visit(this);
    }
}