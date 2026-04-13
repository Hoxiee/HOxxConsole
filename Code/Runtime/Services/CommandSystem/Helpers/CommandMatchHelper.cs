using System;
using System.Collections.Generic;
using HOxxConsole.Commands.Parsing.Tokenization;

namespace HOxxConsole.Commands
{
    public static class CommandMatchHelper
    {
        public static CommandData FindBestCommand(IReadOnlyList<CommandData> candidates, 
            IReadOnlyList<CommandToken> argTokens)
        {
            if (candidates.Count == 0)
                return CommandData.Invalid;
            
            if (candidates.Count == 1)
                return candidates[0];
            
            var bestMatchScore = -1;
            var bestMatch = CommandData.Invalid;
            for (var i = 0; i < candidates.Count; i++)
            {
                var candidate = candidates[i];
                var matchScore = CalculateMatchScore(candidate.Signature, argTokens);

                if (matchScore > bestMatchScore)
                {
                    bestMatchScore = matchScore;
                    bestMatch = candidate;
                }
            }

            if (bestMatchScore >= 0) 
                return bestMatch;
            
            return CommandData.Invalid;
        }

        public static int CalculateMatchScore(CommandSignature signature, IReadOnlyList<CommandToken> args)
        {
            var score = 0;
            var tokenIndex = 0;

            for (var i = 0; i < signature.ArgumentCount && tokenIndex < args.Count; i++)
            {
                var argSignature = signature.Arguments[i];

                // Complex types: arrays, groups, etc.
                if (argSignature.Type.IsArray ||
                    (argSignature.Type.IsGenericType &&
                     argSignature.Type.GetGenericTypeDefinition() == typeof(Action<>)))
                {
                    if (args[tokenIndex].Type == CommandTokenType.OpenBracket ||
                        args[tokenIndex].Type == CommandTokenType.OpenParen)
                    {
                        if (args.TryInferSequenceType(tokenIndex, out var resolvedType, out var consumed))
                        {
                            if (TypesMatch(argSignature.Type, resolvedType, args[tokenIndex]))
                            {
                                score += 10;
                            }
                            else
                            {
                                return -1;
                            }

                            tokenIndex += consumed;
                            continue;
                        }

                        return -1;
                    }
                }

                // if (argSignature.Type.IsClass || argSignature.Type.IsValueType)
                // {
                //     if (argSignature.Type.IsValueType)
                //     {
                //         // TODO: Implement 
                //     }
                // }

                // simple types
                var tokenType = args[tokenIndex].InferType();

                if (tokenType == null)
                {
                    if (argSignature.IsOptional)
                    {
                        score += 1;
                    }
                    else
                    {
                        return -1;
                    }
                }
                else if (TypesMatch(argSignature.Type, tokenType, args[tokenIndex]))
                {
                    score += 5;
                }
                else
                {
                    return -1;
                }

                tokenIndex++;
            }

            if (tokenIndex < args.Count)
            {
                return -1;
            }

            return score;
        }

        public static bool TypesMatch(Type targetType, Type sourceType, CommandToken token)
        {
            if (targetType == sourceType) return true;

            if (targetType.IsArray && sourceType.IsArray)
            {
                return TypesMatch(targetType.GetElementType(), sourceType.GetElementType(), token);
            }

            if (targetType.IsGenericType && sourceType.IsGenericType &&
                targetType.GetGenericTypeDefinition() == sourceType.GetGenericTypeDefinition())
            {
                var targetArgs = targetType.GetGenericArguments();
                var sourceArgs = sourceType.GetGenericArguments();

                if (targetArgs.Length != sourceArgs.Length) return false;

                for (var i = 0; i < targetArgs.Length; i++)
                {
                    if (!TypesMatch(targetArgs[i], sourceArgs[i], token)) return false;
                }

                return true;
            }

            if (IsNumericType(targetType) && IsNumericType(sourceType))
            {
                return true;
            }
            
            if (targetType.IsEnum && sourceType.IsEnum)
            {
                return token.Type == CommandTokenType.Identifier &&
                       Enum.TryParse(targetType, token.Value, true, out _);
            }
            
            if (targetType == typeof(string) && sourceType.IsEnum)
            {
                return token.Type == CommandTokenType.Identifier;
            }

            return targetType.IsAssignableFrom(sourceType);
        }

        public static bool IsNumericType(Type type)
        {
            return type == typeof(int) || type == typeof(long) || type == typeof(float) || type == typeof(double) ||
                   type == typeof(decimal) || type == typeof(short) || type == typeof(byte) || type == typeof(uint) ||
                   type == typeof(ulong) || type == typeof(ushort) || type == typeof(sbyte);
        }
    }
}