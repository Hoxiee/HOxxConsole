using System;
using System.Collections.Generic;
using System.Globalization;
using HOxxConsole.CommandDSL.Core.AST;
using HOxxConsole.CommandDSL.Core.AST.Nodes;
using HOxxConsole.CommandDSL.Core.Exceptions;
using HOxxConsole.CommandDSL.Core.Pipeline.Lexer;

namespace HOxxConsole.CommandDSL.Core.Pipeline.Parser
{
    public static class CommandParser
    {
        public static RootNode TokenizeAndParse(string source)
        {
            var tokens = CommandLexer.Tokenize(source);
            
            return Parse(tokens, source);
        }
        
        public static RootNode Parse(IReadOnlyList<CommandToken> tokens, string source)
        {
            if (tokens == null || tokens.Count == 0)
                return new RootNode(new List<CommandNode>(), 0, null);
            
            var context = new CommandParserContext(tokens, source);
            var nodes = new List<CommandNode>();
            
            while (!context.IsAtEnd())
            {
                try
                {
                    var node = ParseStatement(context);
                    if (node != null)
                    {
                        nodes.Add(node);
                    }
                    
                    context.Match(CommandTokenType.Semicolon);
                }
                catch (CommandParseException)
                {
                    throw;
                }
            }
            
            if (nodes.Count == 0)
                return new RootNode(nodes, 0, null);
            
            return new RootNode(nodes, nodes[0].Position, context.GetSpan(nodes));
        }
        
        #region Parsing
        
        private static CommandNode ParseStatement(CommandParserContext context)
        {
            return ParseAssignment(context);
        }
        
        private static CommandNode ParsePipe(CommandParserContext context)
        {
            if (context.IsAtEnd()) 
                return null;
            
            var left = ParseTopLevelExpression(context);
            
            while (context.Match(CommandTokenType.Pipe))
            {
                var right = ParseTopLevelExpression(context);
                
                if (right == null)
                    throw new CommandParseException("Expected expression after pipe", context.Peek().Position);

                var span = context.GetSpan(left, right);
                left = new PipeNode(left, right, left.Position, span);
            }
            
            return left;
        }
        
        private static CommandNode ParseTopLevelExpression(CommandParserContext context)
        {
            if (context.Check(CommandTokenType.Identifier) &&
                !IsLikelyExpressionContinuation(context.LookAhead(1).Type))
            {
                return ParseCommandCall(context);
            }

            return ParseExpression(context);
        }

        private static CommandNode ParseExpression(CommandParserContext context, int precedence = 0)
        {
            var left = ParseUnary(context);
            
            while (!context.IsAtEnd())
            {
                var token = context.Peek();
                var tokenPrecedence = GetOpPrecedence(token.Type);
                
                if (tokenPrecedence < precedence)
                    break;
                
                if (tokenPrecedence == -1)
                    break;
                
                context.Next();
                
                var right = ParseExpression(context, tokenPrecedence + 1);
                var span = context.GetSpan(left, right);
                left = new BinaryOperationNode(token.ParseBinaryOp(), left, right, left.Position, span);
            }
            
            return left;
        }
        
        private static CommandNode ParseAssignment(CommandParserContext context)
        {
            var left = ParsePipe(context);
    
            if (context.Match(CommandTokenType.Assign))
            {
                if (left is not VariableNode variable)
                    throw new CommandParseException("Left of '=' must be variable", context.Peek().Position);
                
                var right = ParseAssignment(context);
                var span = context.GetSpan(left, right);
                
                return new AssignmentNode(variable, right, left.Position, span);
            }
            
            return left;
        }
        
        private static CommandNode ParseCommandCall(CommandParserContext context, bool insideParens = false)
        {
            var commandToken = context.Consume(CommandTokenType.Identifier);
            var arguments = new List<CommandNode>();

            while (!context.IsAtEnd())
            {
                if (context.Check(CommandTokenType.Pipe) || context.Check(CommandTokenType.Semicolon))
                    break;
                
                if (insideParens && context.Check(CommandTokenType.CloseParen))
                    break;
                
                var argument = ParseArgument(context);
                arguments.Add(argument);
            }
            
            var end = arguments.Count > 0 
                ? arguments[^1].Position + arguments[^1].Span.Length
                : commandToken.Position + commandToken.Text.Length;
            var span = context.GetSpan(commandToken.Position, end);
            
            return new CommandCallNode(commandToken.Value, arguments, commandToken.Position, span);
        }
        
        private static CommandNode ParseUnary(CommandParserContext context)
        {
            var token = context.Peek();
            
            if (IsLikelyUnaryOperator(token.Type))
            {
                context.Next();
                var operand = ParseUnary(context);
                var span = context.GetSpan(token.Position, operand.Position + operand.Span.Length);
                
                return new UnaryOperationNode(token.ParseUnaryOp(), operand, token.Position, span);
            }
            
            return ParsePrimary(context);
        }

        private static CommandNode ParsePrimary(CommandParserContext context)
        {
            if (context.IsAtEnd())
                throw new CommandParseException("Unexpected end of input", context.Peek().Position);
            
            var token = context.Next();
            
            var result = token.Type switch
            {
                CommandTokenType.Null => new NullLiteralNode(token.Position, token.Text),
                CommandTokenType.Number => CreateNumericLiteralNode(token),
                CommandTokenType.String => new StringLiteralNode(token.Value, token.Position, token.Text),
                CommandTokenType.True or CommandTokenType.False => 
                    new BooleanLiteralNode(bool.Parse(token.Value), token.Position, token.Text),
                CommandTokenType.Char => new CharLiteralNode(char.Parse(token.Value), token.Position, token.Text),
                CommandTokenType.Identifier => new IdentifierNode(token.Value, token.Position, token.Text),
                CommandTokenType.BitNot => new DefaultValueNode(token.Position, token.Text),
                CommandTokenType.Placeholder => new PlaceholderNode(token.Position, token.Text),

                CommandTokenType.Dollar => ParseVariable(context, token),
                CommandTokenType.OpenParen => ParseGroup(context, token),
                CommandTokenType.OpenBracket => ParseList(context, token),
                CommandTokenType.OpenBrace => ParseDictionary(context, token),
                
                _ => throw new CommandParseException($"Unexpected token '{token.Type}' at position {token.Position}", 
                    token.Position)
            };
            
            return ParsePostfix(context, result);
        }

        private static VariableNode ParseVariable(CommandParserContext context, CommandToken token)
        {
            var isGlobal = context.Match(CommandTokenType.Dollar);
            var nameToken = context.Consume(CommandTokenType.Identifier);
            
            return new VariableNode(nameToken.Value, isGlobal, token.Position, context.GetSpan(token, nameToken));
        }
        
        private static CommandNode ParseGroup(CommandParserContext context, CommandToken token)
        {
            // Calling a nested command: command (command arg1 arg2) -> command arg1 arg2 | command
            if (context.Check(CommandTokenType.Identifier))
            {
                var inner = ParseCommandCall(context, true);
                context.Expect(CommandTokenType.CloseParen);
                
                return inner;
            }

            if (context.Match(CommandTokenType.CloseParen))
            {
                return new GroupNode(
                    new List<CommandNode>(),
                    token.Position, context.GetSpan(token, context.Peek()));
            }

            var expressions = new List<CommandNode>
            {
                ParseExpression(context)
            };

            while (context.Match(CommandTokenType.Comma))
            {
                var expression = ParseExpression(context);
                
                expressions.Add(expression);
            }
            
            context.Expect(CommandTokenType.CloseParen);
            
            return expressions.Count == 1 
                ? expressions[0] 
                : new GroupNode(expressions, expressions[0].Position, context.GetSpan(expressions));
        }
        
        private static CommandNode ParseList(CommandParserContext context, CommandToken token)
        {
            var elements = new List<CommandNode>();

            if (!context.Check(CommandTokenType.CloseBracket))
            {
                do
                {
                    var expression = ParseExpression(context);
                    elements.Add(expression);
                } while (context.Match(CommandTokenType.Comma));
            }
            
            context.Expect(CommandTokenType.CloseBracket);
            
            var span = context.GetSpan(token.Position, context.Peek().Position);
            
            return new ListNode(elements, token.Position, span);
        }

        private static CommandNode ParseDictionary(CommandParserContext context, CommandToken token)
        {
            var elements = new List<ObjectInitNode>();
            
            if (!context.Check(CommandTokenType.CloseBrace))
            {
                do
                {
                    var obj = ParseObjectInit(context);
                    elements.Add(obj);
                } while (context.Match(CommandTokenType.Comma));
            }
            
            context.Expect(CommandTokenType.CloseBrace);
            
            var span = context.GetSpan(token.Position, context.Peek().Position);
            
            return new DictionaryNode(elements, token.Position, span);
        }
        
        private static CommandNode ParseArgument(CommandParserContext context)
        {
            if (context.Check(CommandTokenType.Identifier) && 
                context.LookAhead(1).Type == CommandTokenType.Colon)
            {
                var nameToken = context.Next();
                context.Expect(CommandTokenType.Colon);
                var value = ParseExpression(context);
                var span = context.GetSpan(nameToken.Position, value.Position + value.Span.Length);
                
                return new NamedArgumentNode(nameToken.Value, value, nameToken.Position, span);
            }
            
            return ParseExpression(context);
        }

        private static ObjectInitNode ParseObjectInit(CommandParserContext context)
        {
            var keyToken = context.Next();

            if (keyToken.Type != CommandTokenType.Identifier && keyToken.Type != CommandTokenType.String)
            {
                throw new CommandParseException(
                    $"Expected string or identifier as dictionary key, " +
                    $"got '{keyToken.Type}' at position {keyToken.Position}", 
                    keyToken.Position);
            }
            
            context.Expect(CommandTokenType.Colon);
            
            var value = ParseExpression(context);
            var span = context.GetSpan(keyToken.Position, value.Position + value.Span.Length);

            return new ObjectInitNode(keyToken.Value, value, keyToken.Position, span);
        }
        
        private static CommandNode ParsePostfix(CommandParserContext context, CommandNode primary)
        {
            while (context.Match(CommandTokenType.OpenBracket))
            {
                var indexExpression = ParseExpression(context);
                context.Expect(CommandTokenType.CloseBracket);
                var span = context.GetSpan(primary.Position, indexExpression.Position + indexExpression.Span.Length);
                
                primary = new IndexAccessNode(primary, indexExpression, primary.Position, span);
            }
            
            return primary;
        }
        
        #endregion
        
        #region Helpers

        private static CommandNode CreateNumericLiteralNode(CommandToken token)
        {
            var rawText = token.Text;
            var suffix = ExtractSuffix(rawText).ToLowerInvariant();
            var numberPart = rawText.Substring(0, rawText.Length - suffix.Length).Replace("_", string.Empty);
            
            try
            {
                var culture = CultureInfo.InvariantCulture;
                var pos = token.Position;
                var txt = token.Text;
                
                switch (suffix)
                {
                    case "f":   return new NumericLiteralNode<float>(float.Parse(numberPart, culture), pos, txt);
                    case "d":   return new NumericLiteralNode<double>(double.Parse(numberPart, culture), pos, txt);
                    case "m":   return new NumericLiteralNode<decimal>(decimal.Parse(numberPart, culture), pos, txt);
                    case "u":   return new NumericLiteralNode<uint>(uint.Parse(numberPart, culture), pos, txt);
                    case "l":   return new NumericLiteralNode<long>(long.Parse(numberPart, culture), pos, txt);
                    case "ul":  
                    case "lu":  return new NumericLiteralNode<ulong>(ulong.Parse(numberPart, culture), pos, txt);
                    
                    case "":
                        if (numberPart.Contains(".") || numberPart.Contains("e") || numberPart.Contains("E"))
                        {
                            if (float.TryParse(numberPart, NumberStyles.Float, culture, out var f))
                                return new NumericLiteralNode<float>(f, pos, txt);
                            
                            if (double.TryParse(numberPart, NumberStyles.Float, culture, out var d))
                                return new NumericLiteralNode<double>(d, pos, txt);
                        }
                        
                        if (int.TryParse(numberPart, NumberStyles.Integer, culture, out var i))
                            return new NumericLiteralNode<int>(i, pos, txt);
                        
                        if (long.TryParse(numberPart, NumberStyles.Integer, culture, out var l))
                            return new NumericLiteralNode<long>(l, pos, txt);
                        
                        return new NumericLiteralNode<decimal>(decimal.Parse(numberPart, culture), pos, txt);
                    
                    default:
                        throw new CommandParseException($"Unsupported numeric suffix '{suffix}' at position {pos}", pos);
                }
            }
            catch (FormatException)
            {
                throw new CommandParseException($"Invalid numeric literal '{token.Text}'", token.Position);
            }
        }
        
        private static string ExtractSuffix(string rawText)
        {
            var suffixStart = rawText.Length;
            
            for (var i = rawText.Length - 1; i >= 0; i--)
            {
                if (!char.IsLetter(rawText[i]))
                    break;
                
                suffixStart = i;
            }
            
            return rawText.Substring(suffixStart);
        }
        
        private static bool IsLikelyUnaryOperator(CommandTokenType type) => type switch
        {
            CommandTokenType.Not or CommandTokenType.BitNot or
                CommandTokenType.Minus or CommandTokenType.Plus or 
                CommandTokenType.Increment or CommandTokenType.Decrement => true,
            _ => false
        };
        
        private static bool IsLikelyExpressionContinuation(CommandTokenType type) => type switch
        {
            CommandTokenType.Assign or CommandTokenType.Plus or CommandTokenType.Minus or
                CommandTokenType.Multiply or CommandTokenType.Divide or 
                CommandTokenType.Modulo or CommandTokenType.Power or
                CommandTokenType.Equal or CommandTokenType.NotEqual or
                CommandTokenType.GreaterThan or CommandTokenType.LessThan or
                CommandTokenType.GreaterOrEqual or CommandTokenType.LessOrEqual or
                CommandTokenType.LeftShift or CommandTokenType.RightShift or
                CommandTokenType.BitAnd or
                CommandTokenType.BitOr or CommandTokenType.BitXor or
                CommandTokenType.Colon => true,
            _ => false
        };

        private static int GetOpPrecedence(CommandTokenType type) => type switch
        {
            CommandTokenType.Or => 1,
            CommandTokenType.And => 2,
            CommandTokenType.Equal or CommandTokenType.NotEqual => 3,
            CommandTokenType.GreaterThan or CommandTokenType.GreaterOrEqual or CommandTokenType.LessThan or CommandTokenType.LessOrEqual => 4,
            CommandTokenType.Plus or CommandTokenType.Minus => 5,
            CommandTokenType.Multiply or CommandTokenType.Divide or CommandTokenType.Modulo or CommandTokenType.Power => 6,
            _ => -1
        };

        #endregion
    }
}