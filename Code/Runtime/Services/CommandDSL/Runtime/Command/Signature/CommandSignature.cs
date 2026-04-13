using System;
using System.Linq;
using System.Reflection;
using System.Text;

namespace HOxxConsole.CommandDSL.Command.Signature
{
    public readonly struct CommandSignature
    {
        private static readonly StringBuilder _sb = new();
        
        #region Constants
        
        public const string ARGS_BEGIN = "[";
        public const string ARGS_END = "]";
        public const string ARGS_SEPARATOR = ", ";
        public const string ARGS_EMPTY = ARGS_BEGIN + ARGS_END;
        public const string OPTIONAL = "*";
        
        #endregion
        
        public readonly CommandArgumentSignature[] Arguments;
        
        public readonly string OverloadKey;
        public readonly int RequiredArgumentCount;
        public readonly int OptionalArgumentCount;
        
        public int ArgumentCount => Arguments.Length;
        public bool HasArguments => Arguments is { Length: > 0 };
        public bool HasParams => HasArguments && Arguments[ArgumentCount - 1].IsParams;
        public bool HasRequiredArguments => RequiredArgumentCount > 0;
        public bool HasOptionalArguments => OptionalArgumentCount > 0;
        
        public Span<CommandArgumentSignature> OptionalArguments => 
            Arguments.AsSpan(RequiredArgumentCount);
        
        public Span<CommandArgumentSignature> RequiredArguments => 
            Arguments.AsSpan(0, RequiredArgumentCount);
        
        public CommandSignature(CommandArgumentSignature[] arguments)
        {
            RequiredArgumentCount = 0;
            OptionalArgumentCount = 0;
            Arguments = arguments;
            
            if (arguments is { Length: > 0 })
            {
                _sb.Clear();
                _sb.Append(ARGS_BEGIN);
                
                foreach (var arg in arguments)
                {
                    if (_sb.Length > ARGS_BEGIN.Length)
                    {
                        _sb.Append(ARGS_SEPARATOR);
                    }

                    var typeName = GetFriendlyTypeName(arg.Type);
                    
                    _sb.Append(typeName);

                    if (arg.IsOptional)
                    {
                        _sb.Append(OPTIONAL);
                        OptionalArgumentCount++;
                    }
                    else RequiredArgumentCount++;
                }
                
                _sb.Append(ARGS_END);
                OverloadKey = _sb.ToString();
            }
            else
            {
                OverloadKey = ARGS_EMPTY;
            }
        }
        
        public CommandSignature(MethodInfo methodInfo) : 
            this(methodInfo.GetParameters()
                .Select(t => new CommandArgumentSignature(t)).ToArray())
        {
        }
        
        private static string GetFriendlyTypeName(Type type)
        {
            if (!type.IsGenericType) 
                return type.Name;
            
            var genericType = type.GetGenericTypeDefinition();
            var genericArgs = type.GetGenericArguments().Select(static type => GetFriendlyTypeName(type));
            var name = genericType.Name.Split('`')[0];
            
            return $"{name}<{string.Join(",", genericArgs)}>";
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