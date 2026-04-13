using System;
using System.Linq;
using System.Reflection;
using System.Text;

namespace HOxxConsole.Commands
{
    public readonly struct CommandSignature
    {
        public const string BEGIN_ARGS = "[";
        public const string END_ARGS = "]";
        public const string ARGS_SEPARATOR = ", ";
        public const string ARGS_EMPTY = BEGIN_ARGS + END_ARGS;
        public const string OPTIONAL_PREFIX = "*";
        
        public readonly CommandArgumentSignature[] Arguments;
        
        public readonly string OverloadKey;
        public readonly int RequiredArgumentCount;
        public readonly int OptionalArgumentCount;
        
        public int ArgumentCount => Arguments.Length;
        public bool HasArguments => Arguments is { Length: > 0 };
        public bool HasRequiredArguments => RequiredArgumentCount > 0;
        public bool HasOptionalArguments => OptionalArgumentCount > 0;
        public Span<CommandArgumentSignature> OptionalArguments => HasOptionalArguments ? Arguments.AsSpan(RequiredArgumentCount + 1) : null;
        public Span<CommandArgumentSignature> RequiredArguments => Arguments.AsSpan(0, RequiredArgumentCount);
        
        public CommandSignature(CommandArgumentSignature[] arguments)
        {
            RequiredArgumentCount = 0;
            OptionalArgumentCount = 0;
            Arguments = arguments;
            
            if (arguments is { Length: > 0 })
            {
                var sb = new StringBuilder();
                sb.Append(BEGIN_ARGS);
                foreach (var arg in arguments)
                {
                    if (sb.Length > BEGIN_ARGS.Length)
                    {
                        sb.Append(ARGS_SEPARATOR);
                    }
                    
                    sb.Append(arg.Type.Name);

                    if (arg.IsOptional)
                    {
                        sb.Append(OPTIONAL_PREFIX);
                        OptionalArgumentCount++;
                    }
                    else RequiredArgumentCount++;
                }
                sb.Append(END_ARGS);
                OverloadKey = sb.ToString();
            }
            else
            {
                OverloadKey = BEGIN_ARGS + END_ARGS;
            }
        }
        
        public CommandSignature(MethodInfo methodInfo) : 
            this(methodInfo.GetParameters().Select(t => new CommandArgumentSignature(t)).ToArray())
        {
        }
    }
    
    public readonly struct CommandArgumentSignature
    {
        public readonly string Name;
        public readonly Type Type;
        public readonly bool IsOptional;
        public readonly object DefaultValue;
        public readonly int Position;
        
        public CommandArgumentSignature(string name, Type type, bool isOptional, object defaultValue, int position)
        {
            Name = name;
            Type = type;
            IsOptional = isOptional;
            DefaultValue = defaultValue;
            Position = position;
        }
        
        public CommandArgumentSignature(ParameterInfo parameterInfo)
        {
            Name = parameterInfo.Name;
            Type = parameterInfo.ParameterType;
            IsOptional = parameterInfo.IsOptional;
            DefaultValue = parameterInfo.DefaultValue;
            Position = parameterInfo.Position;
        }
    }
    
    public static class CommandSignatureExtensions
    {
        public static bool CanAcceptArgumentCount(this CommandSignature signature, int argCount)
        {
            if (argCount < signature.RequiredArgumentCount)
                return false;

            if (argCount > signature.ArgumentCount)
                return false;

            return true;
        }
    }
}