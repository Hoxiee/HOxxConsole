using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HOxxConsole.CommandDSL.Core.Pipeline.Lexer
{
    public static class CommandLexer
    {
        #region Token Tables
        
        public static readonly Dictionary<string, CommandTokenType> OperatorMap = new()
        {
            ["=="] = CommandTokenType.Equal,
            ["!="] = CommandTokenType.NotEqual,
            [">="] = CommandTokenType.GreaterOrEqual,
            ["<="] = CommandTokenType.LessOrEqual,
            ["&&"] = CommandTokenType.And,
            ["||"] = CommandTokenType.Or,
            ["**"] = CommandTokenType.Power,
            ["<<"] = CommandTokenType.LeftShift,
            [">>"] = CommandTokenType.RightShift,
            ["++"] = CommandTokenType.Increment,
            ["--"] = CommandTokenType.Decrement,
            
            [">"]  = CommandTokenType.GreaterThan,
            ["<"]  = CommandTokenType.LessThan,
            ["="]  = CommandTokenType.Assign,
            ["!"]  = CommandTokenType.Not,
            ["|"]  = CommandTokenType.Pipe,
            ["+"]  = CommandTokenType.Plus,
            ["-"]  = CommandTokenType.Minus,
            ["*"]  = CommandTokenType.Multiply,
            ["/"]  = CommandTokenType.Divide,
            ["%"]  = CommandTokenType.Modulo,
            
            ["~"]  = CommandTokenType.BitNot,
            ["&"]  = CommandTokenType.BitAnd,
            // ["|"]  = CommandTokenType.BitOr,
            ["^"]  = CommandTokenType.BitXor,
            
            [";"]  = CommandTokenType.Semicolon,
            [":"]  = CommandTokenType.Colon,
            [","]  = CommandTokenType.Comma,
            ["("]  = CommandTokenType.OpenParen,
            [")"]  = CommandTokenType.CloseParen,
            ["{"]  = CommandTokenType.OpenBrace,
            ["}"]  = CommandTokenType.CloseBrace,
            ["["]  = CommandTokenType.OpenBracket,
            ["]"]  = CommandTokenType.CloseBracket,
            
            ["$"]  = CommandTokenType.Dollar,
            ["_"]  = CommandTokenType.Placeholder,
        };
        
        #endregion
        
        public static IReadOnlyList<CommandToken> Tokenize(ReadOnlySpan<char> input)
        {
            var tokens = new List<CommandToken>();
            var position = 0;
            
            while (position < input.Length)
            {
                SkipWhitespace(input, ref position);
                
                if (position >= input.Length) 
                    break;
                
                if (TryParseOperator(input, ref position, out var opToken))
                {
                    tokens.Add(opToken);
                    continue;
                }
                
                var c = input[position];
                
                if (char.IsDigit(input[position]) || (c == '-' && IsStartOfNumber(input, position)))
                {
                    tokens.Add(ParseNumber(input, ref position));
                }
                else if (c == '"')
                {
                    tokens.Add(ParseString(input, ref position));
                }
                else if (c == '\'' && CanParseChar(input, position))
                {
                    tokens.Add(ParseChar(input, ref position));
                }
                else if (char.IsLetter(c) || c == '_')
                {
                    tokens.Add(ParseIdentifierOrKeyword(input, ref position));
                }
                else
                {
                    var charStr = c.ToString();
                    tokens.Add(new CommandToken(CommandTokenType.Unknown, charStr, charStr, position));
                    position++;
                }
            }
            
            tokens.Add(new CommandToken(CommandTokenType.EndOfCommand, string.Empty, string.Empty, input.Length));
            
            return tokens;
        }
        
        #region Helpers
        
        [MethodImpl(256)]
        private static void SkipWhitespace(ReadOnlySpan<char> input, ref int position)
        {
            while (position < input.Length && char.IsWhiteSpace(input[position]))
            {
                position++;
            }
        }
        
        [MethodImpl(256)]
        private static bool IsStartOfNumber(ReadOnlySpan<char> input, int position)
        {
            return position + 1 < input.Length && input[position] == '-' && char.IsDigit(input[position + 1]);
        }
        
        [MethodImpl(256)]
        private static bool CanParseChar(ReadOnlySpan<char> input, in int position)
        {
            return position + 2 < input.Length && 
                   input[position] == '\'' && 
                   input[position + 2] == '\'';
        }

        [MethodImpl(256)]
        private static bool TryParseOperator(ReadOnlySpan<char> input, ref int position, out CommandToken token)
        {
            var slice = input[position..];
            
            foreach (var (op, value) in OperatorMap)
            {
                if (slice.StartsWith(op, StringComparison.Ordinal))
                {
                    token = new CommandToken(value, op, op, position);
                    position += op.Length;
                    
                    return true;
                }
            }
            
            token = default;
            return false;
        }

        [MethodImpl(256)]
        private static CommandToken ParseNumber(ReadOnlySpan<char> input, ref int position)
        {
            var start = position;
            var hasDecimal = false;
            var hasExponent = false;
            var hasDelimiter = false; // Visual separation of a number by the ‘_’ character: 123_456.3
            
            if (input[position] is '-') position++;
            
            while (position < input.Length)
            {
                var c = input[position];
                if (char.IsDigit(c))
                {
                    hasDelimiter = false;
                    position++;
                }
                else if (c == '_' && !hasDelimiter)
                {
                    hasDelimiter = true;
                    position++;
                }
                else if (c == '.' && !hasDecimal && !hasExponent)
                {
                    if (hasDelimiter)
                        return CommandToken.Error("Invalid number delimiter", position, 1);
                    
                    hasDecimal = true;
                    position++;
                }
                else if (c is 'e' or 'E' && !hasExponent)
                {
                    if (hasDelimiter)
                        return CommandToken.Error("Invalid number delimiter", position, 1);
                    
                    hasExponent = true;
                    position++;
                    
                    if (position < input.Length && input[position] is '+' or '-')
                    {
                        position++;
                    }
                }
                else break;
            }
            
            var suffixStart = position;
            
            while (position < input.Length && char.IsLetter(input[position]))
            {
                position++;
            }
            
            var text = input.Slice(start, suffixStart - start).ToString();
            var suffix = input.Slice(suffixStart, position - suffixStart).ToString();
            
            if (!IsValidNumericSuffix(suffix, hasDecimal))
                return CommandToken.Error($"Invalid numeric suffix '{suffix}'", suffixStart, suffix.Length);
            
            var value = input.Slice(start, suffixStart - start).ToString().Replace("_", string.Empty);
            
            return new CommandToken(CommandTokenType.Number, value, text, start);
        }
        
        [MethodImpl(256)]
        private static CommandToken ParseString(ReadOnlySpan<char> input, ref int position)
        {
            var start = position;
            var valueStart = ++position;
            
            while (position < input.Length)
            {
                var c = input[position];

                if (c == '"')
                {
                    var value = input.Slice(valueStart, position - valueStart).ToString();
                    position++;
                    var text = input.Slice(start, position - start).ToString();
                    
                    return new CommandToken(CommandTokenType.String, value, text, start);
                }
                
                if (c == '\\')
                {
                    position++;

                    if (position >= input.Length)
                        return CommandToken.Error("Unterminated escape sequence", position - 1, 1);
                }
                
                position++;
            }
            
            return CommandToken.Error("Unterminated string literal", start, position - start);
        }
        
        [MethodImpl(256)]
        private static CommandToken ParseChar(ReadOnlySpan<char> input, ref int position)
        {
            var start = position;

            if (position + 2 >= input.Length ||
                input[position + 0] != '\'' ||
                input[position + 2] != '\'')
            {
                return CommandToken.Error("Invalid char literal", start, 1);
            }
            
            var charValue = input[position + 1];
            var value = charValue.ToString();
            
            position += 3;
            
            var text = input.Slice(start, position - start).ToString();
            
            return new CommandToken(CommandTokenType.Char, value, text, start);
        }
        
        [MethodImpl(256)]
        private static CommandToken ParseIdentifierOrKeyword(ReadOnlySpan<char> input, ref int position)
        {
            var start = position;
            
            var c = input[position];
            
            if (!char.IsLetter(c) && c != '_')
                return CommandToken.Error("Invalid identifier start", position, 1);
            
            position++;
            
            while (position < input.Length)
            {
                c = input[position];
                
                if (char.IsWhiteSpace(c) || IsOperatorStart(c)) 
                    break;

                if (!char.IsLetterOrDigit(c) && c != '_' && c != '.' && c != '-')
                {
                    return CommandToken.Error("Invalid character in identifier", position, 1);
                }

                position++;
            }
            
            var value = input.Slice(start, position - start).ToString();
            
            var tokenType = value switch
            {
                "true" => CommandTokenType.True,
                "false" => CommandTokenType.False,
                "null" => CommandTokenType.Null,
                _ => CommandTokenType.Identifier
            };
            
            return new CommandToken(tokenType, value, value, start);
        }
        
        [MethodImpl(256)]
        private static bool IsOperatorStart(char c) => c switch
        {
            '=' or '!' or '>' or '<' or '&' or '|' or '+' or '-' or '*' or '/' or '%'
                or ';' or ':' or ',' or '(' or ')' or '{' or '}' or '[' or ']' or '$' => true,
            _ => false
        };
        
        [MethodImpl(256)]
        private static bool IsValidNumericSuffix(string suffix, bool hasDecimal)
        {
            if (string.IsNullOrEmpty(suffix))
                return true;
            
            suffix = suffix.ToLowerInvariant();
            
            return suffix switch
            {
                "f" => true,
                "d" => true,
                "m" => true,
                "u" => !hasDecimal,
                "l" => !hasDecimal,
                "ul" or "lu" => !hasDecimal,
                _ => false
            };
        }
        
        #endregion
    }
}