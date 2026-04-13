using System.Collections.Generic;
using System.Security;
using HOxxConsole.CommandDSL.Access;
using HOxxConsole.Console;
using HOxxConsole.Input.Shortcuts;

namespace HOxxConsole.Configuration
{
    public interface IConsoleProfile : IEqualityComparer<IConsoleProfile>
    {
        // === Getters === //
        string Id { get; }
        string DisplayName { get; }
        string Password { get; }
        
        CommandAccessLevel InitialCommandAccess { get; }
        CommandAccessLevel MaxCommandAccess { get; }
        // bool 
        
        DebugLogCategory Logging { get; }
        
        IReadOnlyList<ConsoleTabEntry> Tabs { get; }
        
        // === Methods === //
        T Ex<T>() where T : IConsoleProfileExtension;
        
        IReadOnlyList<Shortcut> GetAllShortcuts();
        string GetAccessToken();
    }
}