namespace HOxxConsole.CommandDSL.Core.AST.Nodes
{
    public class DefaultValueNode : CommandNode
    {
        public DefaultValueNode(int position, string span = null) : base(position, span)
        {
        }
        
        public override T Accept<T>(ICommandNodeVisitor<T> visitor) => visitor.Visit(this);

        public static GenericDefaultValue DefaultValue = new(); 
        
        public class GenericDefaultValue { }
    }
}