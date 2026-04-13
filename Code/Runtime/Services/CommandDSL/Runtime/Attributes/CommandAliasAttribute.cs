using System;
using System.Diagnostics.CodeAnalysis;

namespace HOxxConsole.CommandDSL
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
    public class CommandAliasAttribute : Attribute
    {
        public readonly string Name;
        
        public CommandAliasAttribute([NotNull] string name)
        {
            Name = name;
        }
    }
}