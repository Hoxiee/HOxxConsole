using System;
using System.Collections.Generic;
using HOxxConsole.Commands.Exceptions;
using HOxxConsole.Commands.Parsing.Tokenization;

namespace HOxxConsole.Commands.Parsing.Validation
{
    public static class CommandValidator
    {
        public static CommandValidationResult Validate(ReadOnlySpan<char> input)
        {
            try
            {
                var tokens = CommandTokenizer.Tokenize(input);
                
                return Validate(tokens);
            }
            catch (CommandTokenizationException e)
            {
                return CommandValidationResult.Error(e.Position, e.Message);
            }
            catch (Exception e)
            {
                return CommandValidationResult.Error(-1, $"Error: {e.Message}");
            }
        }

        public static CommandValidationResult Validate(IReadOnlyList<CommandToken> tokens)
        {
            if (tokens.Count == 0)
            {
                return CommandValidationResult.PartialError(0, "Empty command");
            }
            
            var index = 0;
            
            if (tokens[0].Type is CommandTokenType.Number or CommandTokenType.OpenParen ||
                (tokens[0].Type == CommandTokenType.Operator && tokens[0].Value == "-"))
            {
                if (!ValidateExpression(tokens, ref index, out var error))
                {
                    return error;
                }
                
                if (index < tokens.Count)
                {
                    return CommandValidationResult.PartialError(tokens[index].Position, "Unexpected tokens after expression");
                }
                
                return CommandValidationResult.Success;
            }

            {
                if (!ValidateCommandSequence(tokens, ref index, out var error))
                {
                    return error;
                }
            }

            if (index < tokens.Count)
            {
                return CommandValidationResult.PartialError(tokens[index].Position, "Unexpected tokens at the end");
            }
            
            return CommandValidationResult.Success;
        }
        
        #region Expression Validation
        
        private static bool ValidateExpression(IReadOnlyList<CommandToken> tokens, ref int index, 
            out CommandValidationResult result)
        {
            if (!ValidateTerm(tokens, ref index, out result)) return false;
            
            while (index < tokens.Count && 
                   tokens[index].Type == CommandTokenType.Operator && 
                   (tokens[index].Value == "+" || tokens[index].Value == "-"))
            {
                index++;
                
                if (!ValidateTerm(tokens, ref index, out result)) return false;
            }
            
            result = CommandValidationResult.Success;
            return true;
        }
        
        private static bool ValidateTerm(IReadOnlyList<CommandToken> tokens, ref int index, 
            out CommandValidationResult result)
        {
            if (!ValidateFactor(tokens, ref index, out result)) return false;
            
            while (index < tokens.Count && 
                   tokens[index].Type == CommandTokenType.Operator && 
                   (tokens[index].Value == "*" || tokens[index].Value == "/" || tokens[index].Value == "%"))
            {
                index++;
                
                if (!ValidateFactor(tokens, ref index, out result)) return false;
            }
            
            result = CommandValidationResult.Success;
            return true;
        }
        
        private static bool ValidateFactor(IReadOnlyList<CommandToken> tokens, ref int index, 
            out CommandValidationResult result)
        {
            if (index >= tokens.Count)
            {
                result = CommandValidationResult.Error(tokens.Count > 0 ? tokens[^1].Position + 1 : 0, 
                    "Unexpected end of the expression");
                return false;
            }
            
            var token = tokens[index];
            
            if (token.Type == CommandTokenType.OpenParen)
            {
                index++;
                
                if (!ValidateExpression(tokens, ref index, out result)) return false;
                
                if (index >= tokens.Count || tokens[index].Type != CommandTokenType.CloseParen)
                {
                    result = CommandValidationResult.Error(
                        index < tokens.Count ? tokens[index].Position : tokens[^1].Position + 1, 
                        "No closing bracket");
                    return false;
                }
                
                index++;
                result = CommandValidationResult.Success;
                return true;
            }

            if (token.Type == CommandTokenType.Number)
            {
                index++;
                result = CommandValidationResult.Success;
                return true;
            }

            if (token is { Type: CommandTokenType.Operator, Value: "-" })
            {
                index++;
                
                return ValidateFactor(tokens, ref index, out result);
            }
            
            result = CommandValidationResult.Error(token.Position, $"Expected 'number' or '(' but got '{token.Value}'");
            return false;
        }

        #endregion
        
        #region Command Validation
        
        private static bool ValidateCommandSequence(IReadOnlyList<CommandToken> tokens, ref int index, 
            out CommandValidationResult result)
        {
            if (!ValidateCommand(tokens, ref index, out result)) return false;

            while (index < tokens.Count && tokens[index].Type == CommandTokenType.CommandSeparator)
            {
                index++;
                
                if (!ValidateCommand(tokens, ref index, out result)) return false;
            }
            
            result = CommandValidationResult.Success;
            return true;
        }
        
        private static bool ValidateCommand(IReadOnlyList<CommandToken> tokens, ref int index,
            out CommandValidationResult result)
        {
            if (index >= tokens.Count || tokens[index].Type != CommandTokenType.Identifier)
            {
                result = CommandValidationResult.Error(
                    index < tokens.Count ? tokens[index].Position : 0,
                    "Command identifier was expected");
                return false;
            }
            index++;
            
            while (index < tokens.Count && tokens[index].Type != CommandTokenType.CommandSeparator)
            {
                var t = tokens[index].Type;

                if (t is not CommandTokenType.Identifier
                    and not CommandTokenType.Null
                    and not CommandTokenType.True
                    and not CommandTokenType.False
                    and not CommandTokenType.String
                    and not CommandTokenType.Number
                    and not CommandTokenType.OpenParen
                    and not CommandTokenType.OpenBracket)
                {
                    break;
                }

                if (!ValidateArgument(tokens, ref index, out result)) return false;
            }
            
            result = CommandValidationResult.Success;
            return true;
        }

        private static bool ValidateArgument(IReadOnlyList<CommandToken> tokens, ref int index,
            out CommandValidationResult result)
        {
            if (tokens[index].Type == CommandTokenType.Identifier && 
                index + 1 < tokens.Count &&
                tokens[index + 1].Type == CommandTokenType.Colon)
            {
                index += 2;
            }
            
            return ValidateValue(tokens, ref index, out result);
        }
        
        private static bool ValidateValue(IReadOnlyList<CommandToken> tokens, ref int index,
            out CommandValidationResult result)
        {
            if (index >= tokens.Count)
            {
                result = CommandValidationResult.Error(0, "Unexpected end of input");
                return false;
            }
            
            switch (tokens[index].Type)
            {
                case CommandTokenType.Null:
                case CommandTokenType.True:
                case CommandTokenType.False:
                case CommandTokenType.String:
                case CommandTokenType.Number:
                case CommandTokenType.Identifier:
                    index++;
                    result = CommandValidationResult.Success;
                    return true;
                case CommandTokenType.OpenParen:
                    return ValidateGroup(tokens, ref index, out result);
                case CommandTokenType.OpenBracket:
                    return ValidateArray(tokens, ref index, out result);
            }
            
            result = CommandValidationResult.Error(tokens[index].Position, $"Invalid value: {tokens[index].Value}");
            return false;
        }
        
        private static bool ValidateGroup(IReadOnlyList<CommandToken> tokens, ref int index,
            out CommandValidationResult result)
        {
            if (tokens[index].Type != CommandTokenType.OpenParen)
            {
                result = CommandValidationResult.Error(tokens[index].Position, "The  '(' was expected");
                return false;
            }
            index++;
            
            if (index < tokens.Count && tokens[index].Type == CommandTokenType.CloseParen)
            {
                index++;
                result = CommandValidationResult.Success;
                return true;
            }
            
            while (index < tokens.Count)
            {
                if (!ValidateValue(tokens, ref index, out result)) return false;
                
                if (tokens[index].Type == CommandTokenType.CloseParen)
                {
                    index++;
                    result = CommandValidationResult.Success;
                    return true;
                }
                
                if (tokens[index].Type == CommandTokenType.Comma)
                {
                    index++;
                }
            }
            
            result = CommandValidationResult.Error(tokens[^1].Position, "Missing closing bracket ')'");
            return false;
        }
        
        private static bool ValidateArray(IReadOnlyList<CommandToken> tokens, ref int index,
            out CommandValidationResult result)
        {
            if (tokens[index].Type != CommandTokenType.OpenBracket)
            {
                result = CommandValidationResult.Error(tokens[index].Position, "The bracket '[' was expected");
                return false;
            }
            index++;
            
            if (index < tokens.Count && tokens[index].Type == CommandTokenType.CloseBracket)
            {
                index++;
                result = CommandValidationResult.Success;
                return true;
            }
            
            while (index < tokens.Count)
            {
                if (!ValidateValue(tokens, ref index, out result)) return false;
                
                if (tokens[index].Type == CommandTokenType.CloseBracket)
                {
                    index++;
                    result = CommandValidationResult.Success;
                    return true;
                }
                
                if (tokens[index].Type == CommandTokenType.Comma)
                {
                    index++;
                }
            }
            
            result = CommandValidationResult.Error(tokens[^1].Position, "Missing closing bracket ']'");
            return false;
        }
        
        #endregion
    }
}