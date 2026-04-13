namespace HOxxConsole.Commands
{
    public enum CommandCallLevel : uint
    {
        None = 0,
        Default = 1,
        Experimental = 10,
        Slightly = 30,
        Dev = 1000,
        
        
        Max = uint.MaxValue,
    }
}