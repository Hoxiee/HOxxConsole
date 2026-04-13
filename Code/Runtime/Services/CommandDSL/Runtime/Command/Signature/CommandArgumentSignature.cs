using System;
using System.Reflection;

namespace HOxxConsole.CommandDSL.Command.Signature
{
    public readonly struct CommandArgumentSignature : IEquatable<CommandArgumentSignature>
    {
        public readonly string Name;
        public readonly Type Type;
        public readonly object DefaultValue;
        public readonly bool IsOptional;
        public readonly bool IsParams;
        public readonly int Position;
        
        public CommandArgumentSignature(string name, Type type, bool isOptional, object defaultValue, 
            bool isParams, int position)
        {
            Name = name;
            Type = type;
            DefaultValue = defaultValue;
            IsOptional = isOptional;
            IsParams = isParams;
            Position = position;
        }
        
        public CommandArgumentSignature(ParameterInfo parameterInfo)
        {
            Name = parameterInfo.Name;
            Type = parameterInfo.ParameterType;
            DefaultValue = parameterInfo.DefaultValue;
            IsOptional = parameterInfo.IsOptional;
            IsParams = parameterInfo.IsDefined(typeof(ParamArrayAttribute), false);
            Position = parameterInfo.Position;
        }

        public bool Equals(CommandArgumentSignature other)
        {
            return Name == other.Name && Type == other.Type && 
                   Equals(DefaultValue, other.DefaultValue) && 
                   IsOptional == other.IsOptional && 
                   IsParams == other.IsParams && 
                   Position == other.Position;
        }

        public override bool Equals(object obj)
        {
            return obj is CommandArgumentSignature other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name, Type, DefaultValue, IsOptional, IsParams, Position);
        }
    }
}