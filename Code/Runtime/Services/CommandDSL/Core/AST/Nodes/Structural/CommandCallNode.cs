using System.Collections.Generic;

namespace HOxxConsole.CommandDSL.Core.AST.Nodes
{
    public class CommandCallNode : CommandNode
    {
        public string Command { get; }
        public IReadOnlyList<CommandNode> Arguments { get; }
        
        public CommandCallNode(string command, IReadOnlyList<CommandNode> arguments, int position, string span = null) 
            : base(position, span)
        {
            Command = command;
            Arguments = arguments;
        }
        
        public override T Accept<T>(ICommandNodeVisitor<T> visitor) => visitor.Visit(this);
    }
}