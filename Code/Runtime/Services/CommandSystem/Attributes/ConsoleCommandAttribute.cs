using System;
using System.Reflection;
using UnityEngine.Scripting;

namespace HOxxConsole.Commands
{
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public sealed class ConsoleCommandAttribute : PreserveAttribute
    {
        public readonly string Name;
        public readonly string Description;
        public readonly CommandCallLevel Level;
        
        public bool Hidden;
        public string Help;
        public string[] Aliases;
        
        public ConsoleCommandAttribute(string name, string description = "", CommandCallLevel level = default)
        {
            Name = name;
            Description = description;
            Level = level;
        }
        
        public ConsoleCommandAttribute(string name, CommandCallLevel level)
        {
            Name = name;
            Level = level;
        }
        
        public ConsoleCommandAttribute(CommandCallLevel level)
        {
            Name = MethodBase.GetCurrentMethod()?.Name;
            Level = level;
        }
    }
}