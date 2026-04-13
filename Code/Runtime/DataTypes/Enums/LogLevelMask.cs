using System;

namespace HOxxConsole
{
    [Flags]
    public enum LogLevelMask
    {
        None,
        Log = 1,
        Warning = 1 << 1,
        Error = 1 << 2,
    }
    
    [Flags]
    public enum DebugLogCategory
    {
        Disabled = 0,
        Info = 1 << 0,
        Warning = 1 << 1,
        Error = 1 << 2,
        
        GenEventSystem = 1 << 3,
        B = 1 << 4,
        C = 1 << 5,
        
        All = int.MaxValue,
    }
}