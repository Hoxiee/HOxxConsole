using System.Collections.Generic;

namespace HOxxConsole.CommandDSL.Core.AST.Nodes
{
    public class DictionaryNode : CommandNode
    {
        public IReadOnlyList<ObjectInitNode> Elements { get; }
        
        public DictionaryNode(IReadOnlyList<ObjectInitNode> elements, int position, string span = null) 
            : base(position, span)
        {
            Elements = elements;
        }
        
        public override T Accept<T>(ICommandNodeVisitor<T> visitor) => visitor.Visit(this);
    }
}