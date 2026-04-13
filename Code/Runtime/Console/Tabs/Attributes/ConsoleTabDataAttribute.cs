using System;

namespace HOxxConsole.Console
{
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class ConsoleTabDataAttribute : Attribute
    {
        public readonly string Key;
        public readonly string DisplayName;
        
        public ConsoleTabDataAttribute(string key, string displayName)
        {
            Key = key;
            DisplayName = displayName;
        }
    }
}