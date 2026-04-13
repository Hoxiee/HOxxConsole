using System;
using System.Reflection;

namespace HOxxConsole.Commands
{
    public readonly struct CommandData
    {
        public readonly string Name;
        public readonly string Description;
        public readonly CommandCallLevel Level;
        
        public readonly Func<object[], object> Handler;
        
        public readonly CommandSignature Signature;
        
        public readonly bool Hidden;
        
        public CommandData(string name, string description, CommandCallLevel level) : this()
        {
            Name = name;
            Description = description;
            Level = level;
        }

        public CommandData(string name, string description, CommandCallLevel level, 
            MethodInfo method, object instance, bool hidden = false) 
            : this(name, description, level)
        {
            instance = method.IsStatic ? null : instance;
            
            Handler = args => method.Invoke(instance, args);
            Signature = new CommandSignature(method);
            Hidden = hidden;
        }
        
        public CommandData(string name, string description, CommandCallLevel level, 
            Func<object[], object> handler, CommandArgumentSignature[] arguments, bool hidden = false) 
            : this(name, description, level)
        {
            Handler = handler;
            Signature = new CommandSignature(arguments);
            Hidden = hidden;
        }

        public bool IsValid()
        {
            return !string.IsNullOrEmpty(Name) && Handler != null;
        }
        
        public override string ToString() => $"{Name}:{Signature.OverloadKey}  (Level: {Level.ToString()}, Description: \"{Description}\")";
        
        public static readonly CommandData Invalid = new();
    }

    public static class CommandDataExtensions
    {
        public static object Invoke(this CommandData command, object[] args)
        {
            return command.Handler?.Invoke(command.Signature.HasArguments ? args : null);
        }
    }
}