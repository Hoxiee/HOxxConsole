using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using HOxxConsole.Commands.Exceptions;
using HOxxConsole.Commands.Parsing.Tokenization;
using HOxxConsole.Commands.Parsing.Validation;
using NiGames.Essentials;
using UnityEngine;

namespace HOxxConsole.Commands.Parsing
{
    public sealed class CommandParser : ICommandParser
    {
        public CommandParsingResult TryParse(string command, bool validate = true)
        {
            if (CommandTokenizer.TryTokenize(command.AsSpan(), out var tokens))
            {
                if (validate)
                {
                    var result = CommandValidator.Validate(tokens);
                    
                    if (!result) return CommandParsingResult.Error(result.ToString());
                }
                
                if (tokens[0].Type is CommandTokenType.Number or CommandTokenType.OpenParen ||
                    (tokens[0].Type is CommandTokenType.Operator && tokens[0].Value is "-" or "+"))
                {
                    var cmd = new TokenizedCommand(null, tokens);
                    
                    return CommandParsingResult.Success(new[] { cmd });
                }
                
                var tokenSpan = tokens.ToArray().AsSpan();
                var commands = new List<TokenizedCommand>();
                var tokenIndex = 0;
                
                while (ParseNextCommand(tokenSpan, ref tokenIndex, out var result))
                {
                    commands.Add(result);
                    tokenIndex++;
                }
                
                return CommandParsingResult.Success(commands.ToArray());
            }
            
            if (validate)
            {
                var validationResult = CommandValidator.Validate(command);
                
                return CommandParsingResult.Error(validationResult.ToString());
            }
            
            return CommandParsingResult.Error("Tokenization error");
        }

        public object[] ParseArguments(IReadOnlyList<CommandToken> tokens, CommandSignature signature)
        {
            if (signature.ArgumentCount == 0) return null;
            
            var tokenArray = tokens.ToArray();
            var result = new object[signature.ArgumentCount];
            var filled = new bool[signature.ArgumentCount];
            var tokenIndex = 0;
            
            for (var i = 0; i < signature.Arguments.Length; i++)
            {
                var arg = signature.Arguments[i];

                if (i < signature.RequiredArgumentCount)
                {
                    Debug.Log($"[Notify] Required Branch:  <color=orange>{arg.Name}({arg.Position})</color>");
                    
                    result[arg.Position] = ParseNextValue(tokenArray, arg.Type, ref tokenIndex);
                    filled[arg.Position] = true;
                    tokenIndex++;
                    continue;
                }
                
                // aboba b:false       >>>  aboba a:int* b:bool* c:float*
                // aboba 32 true 14.1  >>>  aboba a:int  b:bool* c:float*
                // aboba 32 c:14.1     >>>  aboba a:int  b:bool* c:float*
                
                if (i < signature.OptionalArgumentCount && tokenIndex < tokenArray.Length)
                {
                    Debug.Log($"[Notify] Partial Optional Branch:  <color=orange>{arg.Name}({arg.Position})</color>");
                    
                    var isNamedArg =
                        tokenIndex + 2 < tokens.Count &&
                        tokens[tokenIndex + 0].Type == CommandTokenType.Identifier &&
                        tokens[tokenIndex + 1].Type == CommandTokenType.Colon;
                    
                    var position = arg.Position;
                    if (isNamedArg)
                    {
                        for (var j = signature.RequiredArgumentCount; j < signature.OptionalArgumentCount; j++)
                        {
                            var argToMatch = signature.Arguments[j];
                            
                            if (signature.Arguments[j].Name != tokens[tokenIndex].Value)
                                continue;
                            
                            position = argToMatch.Position;
                            tokenIndex += 2;
                            break;
                        }
                    }
                    
                    result[position] = ParseNextValue(tokenArray, arg.Type, ref tokenIndex);
                    filled[position] = true;
                    continue;
                }
                
                if (arg.IsOptional)
                {
                    Debug.Log($"[Notify] Full Optional Branch:  <color=orange>{arg.Name}({arg.Position})</color>");
                    
                    result[arg.Position] = arg.DefaultValue;
                    filled[arg.Position] = true;
                    continue;
                }
                
                throw new CommandException($"Required '{arg.Name}' argument of type '{arg.Type.Name}' is missing");
                

                if (i < signature.RequiredArgumentCount)
                {
                    result[arg.Position] = ParseNextValue(tokenArray, arg.Type, ref tokenIndex);
                    tokenIndex++;
                }
                else if (i < signature.OptionalArgumentCount && tokenIndex < tokens.Count)
                {
                    var beginNamedArgs = false;
                    for (var j = i; j < signature.OptionalArgumentCount; j++)
                    {
                        arg = signature.Arguments[j];

                        if (!beginNamedArgs &&
                            tokenIndex + 2 < tokens.Count &&
                            tokens[tokenIndex + 0].Type == CommandTokenType.Identifier &&
                            tokens[tokenIndex + 1].Type == CommandTokenType.Colon)
                        {
                            beginNamedArgs = true;
                        }
                        
                        var position = arg.Position;
                        if (beginNamedArgs)
                        {
                            for (var k = arg.Position; k < signature.OptionalArgumentCount; k++)
                            {
                                if (signature.Arguments[k].Name != tokens[tokenIndex].Value) continue;
                                position = signature.Arguments[k].Position;
                            }
                            tokenIndex += 2;
                        }
                        
                        
                        
                        
                        Debug.Log($"Named: {beginNamedArgs},  Position: {position}, Token: {tokens[tokenIndex].Value}, Type: {arg.Type}, TokenIndex: {tokenIndex}");
                        
                        var value = ParseNextValue(tokenArray, arg.Type, ref tokenIndex);
                        
                        result[position] = value;
                    }
                }
                else if (arg.IsOptional)
                {
                    result[arg.Position] = arg.DefaultValue;
                }
                else
                {
                    throw new CommandException($"Required '{arg.Name}' argument of type '{arg.Type.Name}' is missing");
                }
            }
            
            return result;
        }
        
        private static bool ParseNextCommand(ReadOnlySpan<CommandToken> tokens, ref int index, out TokenizedCommand result)
        {
            result = TokenizedCommand.Empty;
                    
            if (index >= tokens.Length)
                return false;
                    
            if (tokens[index].Type == CommandTokenType.Identifier)
            {
                result.Name = tokens[index].Value;
                index++;
            }
            else
            {
                return false;
            }
                    
            if (index >= tokens.Length)
                return true;
                    
            var start = index;
            while (index < tokens.Length && tokens[index].Type != CommandTokenType.CommandSeparator)
            {
                index++;
            }
                    
            var args = tokens.Slice(start, index - start).ToArray();
            result.ArgumentTokens = args;
            return true;
        }
        
        private static object ParseNextValue(ReadOnlySpan<CommandToken> tokens, Type type, ref int index)
        {
            if (type == typeof(object))
            {
                switch (tokens[index].Type)
                {
                    case CommandTokenType.Null: return null;
                    case CommandTokenType.True: return true;
                    case CommandTokenType.False: return false;
                    case CommandTokenType.String: return tokens[index].Value;
                    case CommandTokenType.Char: return tokens[index].Value[0];
                    case CommandTokenType.Number:
                        var t = tokens[index].InferNumberType();
                        return Convert.ChangeType(tokens[index].Value, t);
                    case CommandTokenType.Identifier:
                        var enumParts = tokens[index].Value.Split('.');
                        if (enumParts.Length > 1)
                        {
                            var enumType = Type.GetType(enumParts[0], false);
                            if (enumType is { IsEnum: true })
                            {
                                if (Enum.TryParse(enumType, enumParts[1], out var enumValue))
                                {
                                    return enumValue;
                                }
                                
                            }
                            return new CommandException($"Unexpected value '{tokens[index].Value}'");
                        }
                        return tokens[index].Value;
                    case CommandTokenType.OpenParen:
                        // break;
                    case CommandTokenType.OpenBrace:
                        // break;
                    case CommandTokenType.OpenBracket:
                        // break;
                    default:
                        return new CommandException($"Unexpected value '{tokens[index].Value}'");
                }
            }
            
            if (type.IsValueType)
            {
                if (type.IsPrimitive)
                {
                    if (type == typeof(bool))
                    {
                        switch (tokens[index].Type)
                        {
                            case CommandTokenType.True: return true;
                            case CommandTokenType.False: return false;
                            case CommandTokenType.Number:
                                if (int.TryParse(tokens[index].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var bv))
                                    return bv != 0;
                                
                                throw CommandValueException.ExceptedButGot("'true' or 'false'", tokens[index].Value);
                            default: 
                                throw CommandValueException.ExceptedButGot("'true' or 'false'", tokens[index].Value);
                        }
                    }
                    
                    if (type == typeof(char) && tokens[index].Type == CommandTokenType.Char)
                    {
                        if (char.TryParse(tokens[index].Value, out var cv))
                            return cv;
                        
                        throw CommandValueException.ExceptedButGot(type.Name, tokens[index].Value);
                    }
                    
                    var converted = ComplexConvert.ChangeType(tokens[index].Value, type);
                    
                    if (converted == null)
                        throw CommandValueException.ExceptedButGot(type.Name, tokens[index].Value);
                    
                    return converted;
                }
            }
            
            if (type == typeof(string))
            {
                if (tokens[index].Type == CommandTokenType.Null) return null;
                
                if (tokens[index].Type == CommandTokenType.Identifier)
                {
                    return tokens[index].Value;
                }
                
                return tokens[index].Type == CommandTokenType.String 
                    ? tokens[index].Value 
                    : throw CommandValueException.ExceptedButGot("'string' or 'null'", tokens[index].Value);
            }
            
            if (type.IsEnum)
            {
                if (tokens[index].Type == CommandTokenType.Identifier)
                {
                    if (Enum.TryParse(type, tokens[index].Value, true, out var er))
                        return er;
                }
                
                throw CommandValueException.ExceptedButGot(type.Name, tokens[index].Value);
            }
            
            if (type.IsArray || (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>)))
            {
                if (tokens[index].Type == CommandTokenType.OpenBracket)
                {
                    var elementType = type.IsArray
                        ? type.GetElementType()
                        : type.GetGenericArguments()[0];
                    
                    var list = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(elementType));
                    
                    while (index < tokens.Length && tokens[index].Type != CommandTokenType.CloseBracket)
                    {
                        list.Add(ParseNextValue(tokens, elementType, ref index));
                        tokens.SkipOptionalComma(ref index);
                    }
                    
                    if (type.IsArray)
                    {
                        var array = Array.CreateInstance(elementType, list.Count);
                        list.CopyTo(array, 0);
                
                        return array;
                    }
                    
                    return list;
                }
            }
            
            if (type.IsValueType || type.IsClass)
            {
                if (tokens[index].Type == CommandTokenType.OpenParen)
                {
                    var ctorArgs = new List<object>();
                    while (index < tokens.Length && tokens[index].Type != CommandTokenType.CloseParen)
                    {
                        ctorArgs.Add(ParseNextValue(tokens, type, ref index));
                    }
                    
                    try
                    {
                        return Activator.CreateInstance(type, ctorArgs.ToArray());
                    }
                    catch (Exception e)
                    {
                        throw new CommandException($"Failed to instantiate type '{type.Name}': {e.Message}");
                    }
                }
            }
            
            throw new CommandException($"Unsupported type '{type.Name}'");
        }
    }
}