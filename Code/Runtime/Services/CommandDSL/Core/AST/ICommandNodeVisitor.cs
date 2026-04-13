using System;
using HOxxConsole.CommandDSL.Core.AST.Nodes;

namespace HOxxConsole.CommandDSL.Core.AST
{
    public interface ICommandNodeVisitor<out T>
    {
        T Visit(RootNode node);
        
        // Expressions
        T Visit(BinaryOperationNode node);
        T Visit(GroupNode node);
        T Visit(IdentifierNode node);
        T Visit(IndexAccessNode node);
        T Visit(UnaryOperationNode node);
        T Visit(VariableNode node);
        
        // Literals
        T Visit(BooleanLiteralNode node);
        T Visit(CharLiteralNode node);
        T Visit(NullLiteralNode node);
        T Visit(StringLiteralNode node);
        T Visit<TNumber>(NumericLiteralNode<TNumber> node) 
            where TNumber : struct, IComparable, IComparable<TNumber>, IConvertible, IEquatable<TNumber>, IFormattable;
        
        // Structural
        T Visit(AssignmentNode node);
        T Visit(CommandCallNode node);
        T Visit(DefaultValueNode node);
        T Visit(DictionaryNode node);
        T Visit(ListNode node);
        T Visit(NamedArgumentNode node);
        T Visit(ObjectInitNode node);
        T Visit(PipeNode node);
        T Visit(PlaceholderNode node);
    }               
}