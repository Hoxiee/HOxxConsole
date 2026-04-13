using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using HOxxConsole.Commands.Exceptions;

namespace HOxxConsole.Commands.Parsing.Tokenization
{
    public static class CommandTokenizer
    {
        public static bool TryTokenize(ReadOnlySpan<char> input, out IReadOnlyList<CommandToken> tokens)
        {
            tokens = null;
            
            if (input.IsEmpty) return false;
            
            try
            {
                tokens = Tokenize(input);
                
                return tokens is { Count: > 0 };
            }
            catch
            {
                return false;
            }
        }
        
        public static IReadOnlyList<CommandToken> Tokenize(ReadOnlySpan<char> input)
        {
            var tokens = new List<CommandToken>();
            var position = 0;

            while (position < input.Length)
            {
                GetNextToken(input, ref position, out var token);
                tokens.Add(token);
            }
            
            return tokens;
        }

        public static bool GetNextToken(ReadOnlySpan<char> input, ref int position, out CommandToken token)
        {
            while (position < input.Length && char.IsWhiteSpace(input[position]))
            {
                position++;
            }
            
            if (position >= input.Length)
            {
                token = new CommandToken(CommandTokenType.CommandEnd, null, position);
                return false;
            }
            
            // if (position + 1 < input.Length)
            // {
            //     switch (input[position], input[position + 1])
            //     {
            //         case ('&', '&'):
            //             token = new CommandToken(CommandTokenType.Operator, "&&", position);
            //             position += 2;
            //             return true;
            //         case ('|', '|'):
            //             token = new CommandToken(CommandTokenType.Operator, "||", position);
            //             position += 2;
            //             return true;
            //     }
            // }
            
            switch (input[position])
            {
                case '+':
                    if (position + 1 < input.Length && char.IsDigit(input[position + 1])) break;
                    SingleCharToken(CommandTokenType.Operator, '+', ref position, out token);
                    return true;
                case '-':
                    if (position + 1 < input.Length && char.IsDigit(input[position + 1])) break;
                    SingleCharToken(CommandTokenType.Operator, '-', ref position, out token);
                    return true;
                case '*': SingleCharToken(CommandTokenType.Operator, '*', ref position, out token); return true;
                case '/': SingleCharToken(CommandTokenType.Operator, '/', ref position, out token); return true;
                case '%': SingleCharToken(CommandTokenType.Operator, '%', ref position, out token); return true;
            }
            
            switch (input[position])
            {
                case '|': SingleCharToken(CommandTokenType.CommandSeparator, '|', ref position, out token); return true;
                case '(': SingleCharToken(CommandTokenType.OpenParen, '(', ref position, out token); return true;
                case ')': SingleCharToken(CommandTokenType.CloseParen, ')', ref position, out token); return true;
                case '{': SingleCharToken(CommandTokenType.OpenBrace, '{', ref position, out token); return true;
                case '}': SingleCharToken(CommandTokenType.CloseBrace, '}', ref position, out token); return true;
                case '[': SingleCharToken(CommandTokenType.OpenBracket, '[', ref position, out token); return true;
                case ']': SingleCharToken(CommandTokenType.CloseBracket, ']', ref position, out token); return true;
                case ':': SingleCharToken(CommandTokenType.Colon, ':', ref position, out token); return true;
                case ',': SingleCharToken(CommandTokenType.Comma, ',', ref position, out token); return true;
                case '"':
                    ParseString(input, ref position, out token);
                    return true;
                case '\'':
                    ParseChar(input, ref position, out token);
                    return true;
                case 't' when IsTrueLexeme(input, ref position):
                    token = new CommandToken(CommandTokenType.True, "true", position);
                    position += 4;
                    return true;
                case 'f' when IsFalseLexeme(input, ref position):
                    token = new CommandToken(CommandTokenType.False, "false", position);
                    position += 5;
                    return true;
                case 'n' when IsNullLexeme(input, ref position):
                    token = new CommandToken(CommandTokenType.Null, "null", position);
                    position += 4;
                    return true;
                default:
                    if (char.IsLetter(input[position]) || input[position] == '_')
                    {
                        ParseIdentifier(input, ref position, out token);
                        return true;
                    }
                    
                    if (char.IsDigit(input[position]) || input[position] == '-' ||
                        (position + 1 < input.Length && char.IsDigit(input[position + 1])))
                    {
                        ParseNumber(input, ref position, out token);
                        return true;
                    }
                    
                    throw CommandTokenizationException.UnexpectedCharacterAt(input[position], position);
            }
        }

        public static string RestoreStringFromTokens(IReadOnlyList<CommandToken> tokens)
        {
            var sb = new StringBuilder();

            for (var i = 0; i < tokens.Count; i++)
            {
                switch (tokens[i].Type)
                {
                    case CommandTokenType.Null:
                    case CommandTokenType.True:
                    case CommandTokenType.False:
                    case CommandTokenType.Number:
                    case CommandTokenType.Operator:
                    case CommandTokenType.Identifier:
                    case CommandTokenType.Colon:
                    case CommandTokenType.Comma:
                    case CommandTokenType.CommandSeparator:
                        sb.Append(tokens[i].Value);
                        sb.Append(' ');
                        break;
                    case CommandTokenType.String:
                        sb.Append('"').Append(tokens[i].Value).Append('"');
                        sb.Append(' ');
                        break;
                    case CommandTokenType.Char:
                        sb.Append('\'').Append(tokens[i].Value).Append('\'');
                        sb.Append(' ');
                        break;
                    case CommandTokenType.OpenParen:
                    case CommandTokenType.OpenBrace:
                    case CommandTokenType.OpenBracket:
                        sb.Append(tokens[i].Value);
                        break;
                    case CommandTokenType.CloseParen:
                    case CommandTokenType.CloseBrace:
                    case CommandTokenType.CloseBracket:
                        while (sb.Length > 0 && char.IsWhiteSpace(sb[^1]))
                        {
                            sb.Remove(sb.Length - 1, 1);
                        }
                        sb.Append(tokens[i].Value);
                        sb.Append(' ');
                        break;
                    default: throw new ArgumentOutOfRangeException();
                }
            }
            
            return sb.ToString().Trim();
        }

        #region Private

        [MethodImpl(256)]
        private static void SingleCharToken(CommandTokenType tokenType, char ch, ref int position, out CommandToken token)
        {
            token = new CommandToken(tokenType, ch.ToString(), position);
            position++;
        }

        [MethodImpl(256)]
        private static bool IsNullLexeme(ReadOnlySpan<char> input, ref int position)
        {
            return input.Length > position + 3 &&
                   input[position + 0] == 'n' &&
                   input[position + 1] == 'u' &&
                   input[position + 2] == 'l' &&
                   input[position + 3] == 'l' &&
                   (input.Length <= position + 4 || !char.IsLetter(input[position + 4]));
        }

        [MethodImpl(256)]
        private static bool IsTrueLexeme(ReadOnlySpan<char> input, ref int position)
        {
            return input.Length > position + 3 &&
                   input[position + 0] == 't' &&
                   input[position + 1] == 'r' &&
                   input[position + 2] == 'u' &&
                   input[position + 3] == 'e' &&
                   (input.Length <= position + 4 || !char.IsLetter(input[position + 4]));
        }

        [MethodImpl(256)]
        private static bool IsFalseLexeme(ReadOnlySpan<char> input, ref int position)
        {
            return input.Length > position + 4 &&
                   input[position + 0] == 'f' &&
                   input[position + 1] == 'a' &&
                   input[position + 2] == 'l' &&
                   input[position + 3] == 's' &&
                   input[position + 4] == 'e' &&
                   (input.Length <= position + 5 || !char.IsLetter(input[position + 5]));
        }
        
        [MethodImpl(256)]
        private static void ParseString(ReadOnlySpan<char> input, ref int position, out CommandToken token)
        {
            var start = ++position;
            var end = position;
            
            while (end < input.Length && input[end] != '"')
            {
                if (input[end] == '\\')
                {
                    end++;
                }
                end++;
            }
            
            if (end >= input.Length)
                throw CommandValueException.UnterminatedString();
            
            var lexeme = input.Slice(start, end - start).ToString();
            token = new CommandToken(CommandTokenType.String, lexeme, start - 1);
            position = end + 1;
        }
        
        [MethodImpl(256)]
        private static void ParseChar(ReadOnlySpan<char> input, ref int position, out CommandToken token)
        {
            if (input.Length > position + 2 &&
                input[position + 0] == '\'' &&
                input[position + 2] == '\'')
            {
                token = new CommandToken(CommandTokenType.Char, input[position + 1].ToString(), position);
                position += 3;
            }
            
            throw CommandTokenizationException.UnexpectedCharacterAt(input[position], position);
        }
        
        [MethodImpl(256)]
        private static void ParseIdentifier(ReadOnlySpan<char> input, ref int position, out CommandToken token)
        {
            var start = position;
            
            var c = input[position];
            if (!(char.IsLetter(c) || c == '_'))
            {
                throw CommandTokenizationException.UnexpectedCharacterAt(c, position);
            }
            
            position++;
            
            while (position < input.Length)
            {
                c = input[position];
                if (char.IsWhiteSpace(c) || c == ':') break;
                
                if (!(char.IsLetterOrDigit(c) || c == '_' || c == '.' || c == '-'))
                {
                    throw CommandTokenizationException.UnexpectedCharacterAt(c, position);
                }
                
                position++;
            }
            
            var lexeme = input.Slice(start, position - start).ToString();
            token = new CommandToken(CommandTokenType.Identifier, lexeme, start);
        }
        
        [MethodImpl(256)]
        private static void ParseNumber(ReadOnlySpan<char> input, ref int position, out CommandToken token)
        {
            var start = position;
            var hasDecimal = false;
            var hasExponent = false;
            
            if (input[position] is '-') position++;

            while (position < input.Length)
            {
                var c = input[position];
                if (char.IsDigit(c))
                {
                    position++;
                }
                else if (c == '.' && !hasDecimal && !hasExponent)
                {
                    hasDecimal = true;
                    position++;
                }
                else if (c is 'e' or 'E' && !hasExponent)
                {
                    hasExponent = true;
                    position++;
                    if (position < input.Length && input[position] is '+' or '-')
                    {
                        position++;
                    }
                }
                else
                {
                    break;
                }
            }
            
            var lexeme = input.Slice(start, position - start).ToString();
            token = new CommandToken(CommandTokenType.Number, lexeme, start);
        }
        
        #endregion
    }
}