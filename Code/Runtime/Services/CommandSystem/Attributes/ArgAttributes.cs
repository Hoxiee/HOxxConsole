using System;

namespace HOxxConsole.Commands
{
    [AttributeUsage(AttributeTargets.Parameter)]
    public sealed class ArgAttribute : Attribute
    {
        public ArgAttribute()
        {
        }
    }
    
    [AttributeUsage(AttributeTargets.Parameter)]
    public sealed class ArgChoicesAttribute : Attribute
    {
        public string[] Choices;
        
        public ArgChoicesAttribute(params string[] choices)
        {
            Choices = choices;
        }
    }
    
    [AttributeUsage(AttributeTargets.Parameter)]
    public sealed class ArgRangeAttribute : Attribute
    {
        public readonly double Min;
        public readonly double Max;
        
        public ArgRangeAttribute(double min, double max)
        {
            Min = min;
            Max = max;
        }
    }
    
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class ArgEnumAttribute : Attribute
    {
        public string Name;
    }
}