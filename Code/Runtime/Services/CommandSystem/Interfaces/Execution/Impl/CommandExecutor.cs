using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using HOxxConsole.Commands.Access;
using HOxxConsole.Commands.Exceptions;
using HOxxConsole.Commands.History;
using HOxxConsole.Commands.Parsing;
using HOxxConsole.Commands.Parsing.Tokenization;
using HOxxConsole.Commands.Registry;
using NiGames.Essentials;
using UnityEngine;

namespace HOxxConsole.Commands.Execution
{
    public sealed class CommandExecutor : ICommandExecutor
    {
        private readonly ICommandRegistry _registry;
        private readonly ICommandParser _parser;
        private readonly ICommandHistory _history;
        private readonly ICommandAccess _access;
        
        internal CommandExecutor(ICommandRegistry registry, ICommandParser parser, ICommandHistory history, 
            ICommandAccess access)
        {
            _registry = registry;
            _parser = parser;
            _history = history;
            _access = access;
        }
        
        public CommandCallOperation ExecuteCommand(string rawCommand)
        {
            if (string.IsNullOrEmpty(rawCommand))
            {
                return CommandCallOperation.Fail("Command is empty");
            }
            
            _history.AddCommandString(rawCommand);
            
            var parsingResult = _parser.TryParse(rawCommand);
            if (!parsingResult)
            {
                return CommandCallOperation.Fail(parsingResult.ToString());
            }
            
            return string.IsNullOrEmpty(parsingResult[0].Name)
                ? TryEvaluateTokenizedExpression(parsingResult[0].ArgumentTokens)
                : TryExecuteTokenizedCommand(parsingResult[0]);
        }
        
        public CommandCallOperation[] ExecuteCommands(string rawCommand)
        {
            if (string.IsNullOrEmpty(rawCommand))
            {
                return new[] { CommandCallOperation.Fail("Command is empty") };
            }
            
            _history.AddCommandString(rawCommand);
            
            var parsingResult = _parser.TryParse(rawCommand);
            if (!parsingResult)
            {
                return new[] { CommandCallOperation.Fail(parsingResult.ToString()) };
            }
            
            var operations = new CommandCallOperation[parsingResult.CommandLength];
            
            for (var i = 0; i < parsingResult.CommandLength; i++)
            {
                var command = parsingResult[i];
                
                operations[i] = string.IsNullOrEmpty(command.Name)
                    ? TryEvaluateTokenizedExpression(command.ArgumentTokens)
                    : TryExecuteTokenizedCommand(command);
            }
            
            return operations;
        }
        
        public CommandCallOperation ExecuteCommand(CommandData command, object[] args)
        {
            if (!_access.CheckAccess(command.Level)) return CommandCallOperation.Fail("Unknown command");
            if (!command.IsValid()) return CommandCallOperation.Fail("Invalid command");
            
            return ExecuteCommandWithoutChecks(command, args);
        }

        #region Command Execution

        private CommandCallOperation TryExecuteTokenizedCommand(TokenizedCommand command)
        {
            if (!_registry.ContainsCommand(command.Name))
            {
                return CommandCallOperation.Fail($"Unknown command: {command.Name}");
            }
            
            if (!_registry.TryGetBestCommand(command, out var bestCommand))
            {
                return CommandCallOperation.Fail($"Unknown command signature: {command.Name}");
            }
            
            if (!_access.CheckAccess(bestCommand.Level))
            {
                return CommandCallOperation.Fail($"Unknown command: {command.Name}");
            }
            
            var args = _parser.ParseArguments(command.ArgumentTokens, bestCommand.Signature);
            
            return ExecuteCommandWithoutChecks(bestCommand, args);
        }
        
        private static CommandCallOperation ExecuteCommandWithoutChecks(CommandData command, object[] args)
        {
            if (command.Signature.HasArguments)
            {
                for (var i = 0; i < args.Length; i++)
                {
                    var argument = command.Signature.Arguments[i];
                    
                    if (argument.Type == args[i].GetType()) continue;
                    
                    var arg = ComplexConvert.ChangeType(args[i], argument.Type);
                    
                    if (arg == null)
                    {
                        return CommandCallOperation.Fail(
                            $"Invalid argument type for value `{args[i]}` expected by `{argument.Type.Name}`");
                    }
                    
                    args[i] = arg;
                }
                
                if (command.Signature.ArgumentCount > args.Length)
                {
                    return CommandCallOperation.Fail("Too few arguments");
                }
            }
            
            try
            {
                var result = command.Invoke(args);
                
                if (result is IEnumerator enumerator)
                {
                    var operation = new CommandCallOperation();
                    
                    ConsoleAPI.Host.CoroutineRunner.StartCoroutine(RunCoroutine(operation, enumerator));
                    
                    return operation;
                }
                
                var resultString = result?.ToString();
                
                return CommandCallOperation.Ok(string.IsNullOrEmpty(resultString) ? null : resultString);
            }
            catch (Exception e)
            {
                return CommandCallOperation.Fail(e.Message);
            }
            
            IEnumerator RunCoroutine(CommandCallOperation operation, IEnumerator enumerator)
            {
                while (enumerator.MoveNext())
                {
                    var value = enumerator.Current;
                    
                    if (value is YieldInstruction)
                    {
                        yield return value;
                        continue;
                    }
                    
                    var valueStr = value?.ToString();
                    operation.Output = !string.IsNullOrEmpty(valueStr) ? valueStr : null;
                }
                
                operation.IsSuccess = true;
                operation.IsDone = true;
            }
        }

        #endregion

        #region Expression Evaluation

        private CommandCallOperation TryEvaluateTokenizedExpression(IReadOnlyList<CommandToken> tokens)
        {
            if (tokens == null || tokens.Count == 0)
            {
                return CommandCallOperation.Fail("Expression is empty");
            }
            
            try
            {
                var index = 0;
                var result = EvaluateExpression(tokens, ref index);
                
                if (index < tokens.Count)
                {
                    return CommandCallOperation.Fail($"Unprocessed tokens in position {index}: {tokens[index].Value}");
                }
                
                return CommandCallOperation.Ok(result.ToString(CultureInfo.CurrentCulture));
            }
            catch (Exception ex)
            {
                return CommandCallOperation.Fail($"Calculation error: {ex.Message}");
            }
        }
        
        private decimal EvaluateExpression(IReadOnlyList<CommandToken> tokens, ref int index)
        {
            var result = EvaluateTerm(tokens, ref index);
        
            while (index < tokens.Count)
            {
                var token = tokens[index];
                
                if (token is { Type: CommandTokenType.Operator, Value: "+" or "-" })
                {
                    index++;
                    
                    if (token.Value == "+")
                    {
                        result += EvaluateTerm(tokens, ref index);
                    }
                    else
                    {
                        result -= EvaluateTerm(tokens, ref index);
                    }
                }
                else
                {
                    break;
                }
            }
            
            return result;
        }
        
        private decimal EvaluateTerm(IReadOnlyList<CommandToken> tokens, ref int index)
        {
            decimal result = EvaluateFactor(tokens, ref index);
        
            while (index < tokens.Count)
            {
                var token = tokens[index];
                
                if (token is { Type: CommandTokenType.Operator, Value: "*" or "/" or "%" })
                {
                    index++;
                    
                    if (token.Value == "*")
                    {
                        result *= EvaluateFactor(tokens, ref index);
                    }
                    else if (token.Value == "/")
                    {
                        var divisor = EvaluateFactor(tokens, ref index);
                        if (divisor == 0)
                        {
                            throw new DivideByZeroException("Division by zero");
                        }
                        result /= divisor;
                    }
                    else // "%"
                    {
                        var divisor = EvaluateFactor(tokens, ref index);
                        if (divisor == 0)
                        {
                            throw new DivideByZeroException("Modulo operation with zero divisor");
                        }
                        result %= divisor;
                    }
                }
                else
                {
                    break;
                }
            }
        
            return result;
        }
        
        private decimal EvaluateFactor(IReadOnlyList<CommandToken> tokens, ref int index)
        {
            if (index >= tokens.Count)
            {
                throw new CommandException("Unexpected end of expression");
            }
            
            var token = tokens[index];
            
            if (token.Type == CommandTokenType.OpenParen)
            {
                index++;
                var result = EvaluateExpression(tokens, ref index);
                
                if (index >= tokens.Count || tokens[index].Type != CommandTokenType.CloseParen)
                {
                    throw new InvalidOperationException("No closing bracket");
                }
                
                index++;
                return result;
            }

            if (token.Type == CommandTokenType.Number)
            {
                index++;
                if (!decimal.TryParse(token.Value, out var value))
                {
                    throw new InvalidOperationException($"Failed to convert ‘{token.Value}’ to a number");
                }
                return value;
            }
            
            if (token is { Type: CommandTokenType.Operator, Value: "-" })
            {
                index++;
                return -EvaluateFactor(tokens, ref index);
            }
            
            throw CommandValueException.ExceptedButGot("number or '('", tokens[index].Value);
        }

        #endregion
    }
}