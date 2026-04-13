using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using HOxxConsole.Commands.Exceptions;

namespace HOxxConsole.Commands.Parsing.Tokenization
{
    public static class CommandTokenExtensions
    {
        private static readonly char[] _numChars = { '.', 'e', 'E' };
        
        [MethodImpl(256)]
        public static string GetValueIf(this CommandToken token, CommandTokenType type)
        {
            return token.Type == type ? token.Value : null;
        }
        
        public static Type InferType(this CommandToken token)
        {
            switch (token.Type)
            {
                case CommandTokenType.True:
                case CommandTokenType.False:
                    return typeof(bool);
                case CommandTokenType.String:
                    return typeof(string);
                case CommandTokenType.Char:
                    return typeof(char);
                case CommandTokenType.Null:
                    return null;
                case CommandTokenType.Number:
                    return InferNumberType(token);
                case CommandTokenType.Identifier:
                    return typeof(Enum); // TODO: Возможно, нужно изменить, поскольку есть [ArgChoices] где Identifier может представлять разные типы.
                default:
                    return null;
            }
        }
        
        public static Type InferNumberType(this CommandToken token)
        {
            if (token.Type != CommandTokenType.Number)
            {
                throw new CommandTokenMismatchException("Invalid token type. Only Numbers are supported");
            }
            
            const NumberStyles styles = NumberStyles.AllowLeadingSign;
            var culture = CultureInfo.InvariantCulture;
            
            if (token.Value.IndexOfAny(_numChars) >= 0)
            {
                if (double.TryParse(token.Value, NumberStyles.Float | styles, culture, out _)) return typeof(double);
                if (decimal.TryParse(token.Value, NumberStyles.Float | styles, culture, out _)) return typeof(decimal);
                
                return null;
            }
            
            if (int.TryParse(token.Value, styles, culture, out _)) return typeof(int);
            if (long.TryParse(token.Value, styles, culture, out _)) return typeof(long);
            if (decimal.TryParse(token.Value, styles, culture, out _)) return typeof(decimal);
            
            return null;
        }
        
        public static Type InferEnumType(this CommandToken token)
        {
            if (token.Type != CommandTokenType.Identifier)
            {
                throw new CommandTokenMismatchException("Invalid token type. Only Identifiers are supported");
            }
            
            var parts = token.Value.Split('.');
            var enumType = parts.Length > 1 ? Type.GetType(parts[0]) : null;
            
            return Enum.TryParse(enumType, parts[1], true, out var result) 
                ? result.GetType() 
                : null;
        }
        
        [MethodImpl(256)]
        public static bool TryInferSequenceType(this ReadOnlySpan<CommandToken> tokens, int startIndex, out Type type,
            out int consumed)
        {
            return TryInferSequenceType(tokens.ToArray(), startIndex, out type, out consumed);
        }
        
        [MethodImpl(256)]
        public static bool TryInferSequenceType(this CommandToken[] tokens, int startIndex, out Type type,
            out int consumed)
        {
            return TryInferSequenceType(tokens.ToList(), startIndex, out type, out consumed);
        }
        
        public static bool TryInferSequenceType(this IReadOnlyList<CommandToken> tokens, int startIndex, out Type type, 
            out int consumed)
        {
            type = null;
            consumed = 0;
            
            // [...]
            if (tokens[startIndex].Type == CommandTokenType.OpenBracket)
            {
                if (!ProcessGroup(out var elementTypes, out consumed,
                        CommandTokenType.OpenBracket, CommandTokenType.CloseBracket))
                {
                    return false;
                }
                
                var distinct = elementTypes.Distinct().ToList();
                type = distinct.Count == 1 ? distinct[0].MakeArrayType() : typeof(object[]);
                
                return true;
            }
            
            // (...)
            if (tokens[startIndex].Type == CommandTokenType.OpenParen)
            {
                if (!ProcessGroup(out var elementTypes, out consumed,
                        CommandTokenType.OpenParen, CommandTokenType.CloseParen))
                {
                    return false;
                }
                
                type = typeof(Action).MakeGenericType(elementTypes.ToArray());
                
                return true;
            }
            
            return false;
            
            bool ProcessGroup(out List<Type> elementTypes, out int consumedCount, 
                CommandTokenType openToken, CommandTokenType closeToken)
            {
                elementTypes = new List<Type>();
                var index = startIndex + 1;
                var count = tokens.Count;

                while (index < count && tokens[index].Type == closeToken)
                {
                    Type elementType;

                    if (tokens[index].Type == openToken)
                    {
                        if (!tokens.TryInferSequenceType(index, out var nestedType, out var nestedConsumed))
                        {
                            consumedCount = 0;
                            return false;
                        }

                        elementType = nestedType;
                        index += nestedConsumed;
                    }
                    else
                    {
                        elementType = tokens[index].InferType();
                        if (elementType == null)
                        {
                            consumedCount = 0;
                            return false;
                        }

                        index++;
                    }
                    
                    elementTypes.Add(elementType);
                    if (index < count) tokens.SkipOptionalComma(ref index);
                }
                
                if (index >= tokens.Count || tokens[index].Type != closeToken)
                {
                    consumedCount = 0;
                    return false;
                }
                
                consumedCount = index + 1 - startIndex;
                return true;
            }
        }
        
        public static void SkipOptionalComma(this IReadOnlyList<CommandToken> tokens, ref int index)
        {
            if (tokens[index].Type == CommandTokenType.Comma) index++;
        }
        
        public static void SkipOptionalComma(this ReadOnlySpan<CommandToken> tokens, ref int index)
        {
            if (tokens[index].Type == CommandTokenType.Comma) index++;
        }
        
        public static void SkipOptionalComma(this CommandToken[] tokens, ref int index)
        {
            if (tokens[index].Type == CommandTokenType.Comma) index++;
        }
    }
}