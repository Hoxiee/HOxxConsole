using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using HOxxConsole.CommandDSL.Core.AST;
using HOxxConsole.CommandDSL.Core.AST.Nodes;

namespace HOxxConsole.CommandDSL.Core.Utility
{
    public class CommandAstPrinter : ICommandNodeVisitor<string>
    {
        #region Config

        public readonly struct Settings
        {
            public readonly bool UseRichText;
            public readonly bool ShowTokenPosition;

            public readonly string ColorCommand;
            public readonly string ColorLiteral;
            public readonly string ColorVariable;
            public readonly string ColorIdentifier;
            public readonly string ColorBinary;
            public readonly string ColorUnary;
            public readonly string ColorStructure;
            public readonly string ColorAssignment;
            public readonly string ColorValue;

            public Settings(bool useRichText = false, bool showTokenPosition = false,
                string command = "yellow", string literal = "green", string variable = "cyan",
                string identifier = "white", string binary = "blue", string unary = "blue",
                string structure = "grey", string assignment = "magenta", string value = "orange")
            {
                UseRichText = useRichText;
                ShowTokenPosition = showTokenPosition;
                ColorCommand = command;
                ColorLiteral = literal;
                ColorVariable = variable;
                ColorIdentifier = identifier;
                ColorBinary = binary;
                ColorUnary = unary;
                ColorStructure = structure;
                ColorAssignment = assignment;
                ColorValue = value;
            }
            
            public static readonly Settings Default = new();
            public static readonly Settings All = new(true, true);
            public static readonly Settings Colored = new(useRichText: true);
            public static readonly Settings Positioned = new(showTokenPosition: true);
        }

        #endregion
        
        private readonly StringBuilder _sb = new(256);
        private readonly List<bool> _indentFlags = new(16);
        private Settings _settings;
        
        public string Print(CommandNode root, Settings? settings = null)
        {
            _sb.Clear();
            _indentFlags.Clear();
            _settings = settings ?? Settings.Default;
            
            AppendLine("└── Root");
            VisitList(new[] { root });
            
            _indentFlags.Clear();
            return _sb.ToString();
        }

        #region Helpers
        
        private void AppendLine(string label, int? position = null, string color = null, 
            string value = null, bool useBrackets = false)
        {
            var depth = _indentFlags.Count;
            for (var i = 0; i < depth - 1; i++)
            {
                _sb.Append(_indentFlags[i] ? "│   " : "    ");
            }

            if (depth > 0)
            {
                _sb.Append(_indentFlags[depth - 1] ? "├── " : "└── ");
            }

            if (_settings.UseRichText && color != null)
            {
                _sb.Append("<color=").Append(color).Append('>').Append(label).Append("</color>");
            }
            else
            {
                _sb.Append(label);
            }
            
            if (!string.IsNullOrEmpty(value))
            {
                _sb.Append(useBrackets ? '[' : '(');
                
                if (_settings.UseRichText)
                {
                    _sb.Append("<color=").Append(_settings.ColorValue).Append('>').Append(value).Append("</color>");
                }
                else
                {
                    _sb.Append(value);
                }
                
                _sb.Append(useBrackets ? ']' : ')');
            }

            if (_settings.ShowTokenPosition && position.HasValue)
            {
                _sb.Append(" [").Append(position.Value).Append(']');
            }

            _sb.AppendLine();
        }
        
        [MethodImpl(256)]
        private void VisitNode<T>(T node, bool indent = false)
            where T : CommandNode
        {
            _indentFlags.Add(indent);
            node.Accept(this);
            _indentFlags.RemoveAt(_indentFlags.Count - 1);
        }

        [MethodImpl(256)]
        private void VisitNode<T1, T2>(T1 node1, T2 node2)
            where T1 : CommandNode
            where T2 : CommandNode
        {
            _indentFlags.Add(true);
            node1.Accept(this);
            _indentFlags.RemoveAt(_indentFlags.Count - 1);
            
            _indentFlags.Add(false);
            node2.Accept(this);
            _indentFlags.RemoveAt(_indentFlags.Count - 1);
        }

        private void VisitList<T>(IReadOnlyList<T> list)
            where T : CommandNode
        {
            var count = list.Count;
            for (var i = 0; i < count; i++)
            {
                _indentFlags.Add(i < count - 1);
                list[i].Accept(this);
                _indentFlags.RemoveAt(_indentFlags.Count - 1);
            }
        }

        #endregion

        #region ICommandNodeVisitor Implementation

        public string Visit(RootNode node)
        {
            VisitList(node.Statements);
            return null;
        }

        public string Visit(PipeNode node)
        {
            AppendLine("Pipe", null, _settings.ColorStructure);
            VisitNode(node.Left, node.Right);
            return null;
        }
        
        public string Visit(CommandCallNode node)
        {
            AppendLine("CommandCall", node.Position, _settings.ColorCommand, node.Command);
            VisitList(node.Arguments);
            return null;
        }
        
        public string Visit(VariableNode node)
        {
            AppendLine("Variable", node.Position, _settings.ColorVariable, $"{(node.IsGlobal ? "global " : "")}{node.Name}");
            return null;
        }
        
        public string Visit(BooleanLiteralNode node)
        {
            AppendLine("Literal<Boolean>", node.Position, _settings.ColorLiteral, node.Span);
            return null;
        }
        
        public string Visit(CharLiteralNode node)
        {
            AppendLine("Literal<Char>", node.Position, _settings.ColorLiteral, node.Span);
            return null;
        }

        public string Visit(NullLiteralNode node)
        {
            AppendLine("Literal<Null>", node.Position, _settings.ColorLiteral, node.Span);
            return null;
        }

        public string Visit(StringLiteralNode node)
        {
            AppendLine("Literal<String>", node.Position, _settings.ColorLiteral, node.Span);
            return null;
        }

        public string Visit<TNumber>(NumericLiteralNode<TNumber> node) where TNumber : struct, IComparable, IComparable<TNumber>, IConvertible, IEquatable<TNumber>, IFormattable
        {
            AppendLine($"Literal<Numeric: {node.Value.GetTypeCode().ToString()}>", node.Position, _settings.ColorLiteral, node.Span);
            return null;
        }

        public string Visit(PlaceholderNode node)
        {
            AppendLine("Placeholder", node.Position, _settings.ColorStructure);
            return null;
        }

        public string Visit(DefaultValueNode node)
        {
            AppendLine("DefaultValue", node.Position, _settings.ColorStructure);
            return null;
        }

        public string Visit(IdentifierNode node)
        {
            AppendLine("Identifier", node.Position, _settings.ColorIdentifier, node.Value);
            return null;
        }

        public string Visit(AssignmentNode node)
        {
            AppendLine("Assignment", null, _settings.ColorAssignment);
            VisitNode(node.Variable, node.Value);
            return null;
        }
        
        public string Visit(BinaryOperationNode node)
        {
            AppendLine("Binary", node.Position, _settings.ColorBinary, node.Operator.ToString());
            VisitNode(node.Left, node.Right);
            return null;
        }

        public string Visit(UnaryOperationNode node)
        {
            AppendLine("Unary", node.Position, _settings.ColorUnary, node.Operator.ToString());
            VisitNode(node.Operand);
            return null;
        }

        public string Visit(GroupNode node)
        {
            AppendLine("Group", null, _settings.ColorStructure, node.Elements.Count.ToString(), true);
            VisitList(node.Elements);
            return null;
        }

        public string Visit(ListNode node)
        {
            AppendLine("List", null, _settings.ColorStructure, node.Elements.Count.ToString(), true);
            VisitList(node.Elements);
            return null;
        }
    
        public string Visit(DictionaryNode node)
        {
            AppendLine("Dictionary", null, _settings.ColorStructure, node.Elements.Count.ToString(), true);
            VisitList(node.Elements);
            return null;
        }

        public string Visit(ObjectInitNode node)
        {
            AppendLine("ObjectInit", node.Position, _settings.ColorIdentifier, node.Key);
            VisitNode(node.Value);
            return null;
        }

        public string Visit(NamedArgumentNode node)
        {
            AppendLine("NamedArg", node.Position, _settings.ColorIdentifier, node.Name);
            VisitNode(node.Value);
            return null;
        }
        
        public string Visit(IndexAccessNode node)
        {
            AppendLine("IndexAccess", null, _settings.ColorStructure);
            VisitNode(node.Primary, node.IndexExpression);
            return null;
        }

        #endregion
    }
}