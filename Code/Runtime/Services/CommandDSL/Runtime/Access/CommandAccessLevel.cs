using System;
using System.Reflection;

namespace HOxxConsole.CommandDSL.Access
{
    [Flags]
    [Obfuscation]
    public enum CommandAccessLevel
    {
        /// <summary> Common commands without side effects (reading, visualization, etc.) </summary>
        Functional = 0,
        
        /// <summary> Safely changes game state (e.g. teleport, debug triggers) </summary>
        Cheat = 1 << 0,
        
        /// <summary> Dangerous, unstable, with potentially destructive behavior (GC, unload scene, destroy singletons) </summary>
        Dangerous = 1 << 1,
        
        /// <summary>  </summary>
        Internal = 1 << 2,
        
        Super = ~0,
    }
}