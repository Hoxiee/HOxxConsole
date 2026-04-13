using System.Collections.Generic;
using HOxxConsole.DataTypes;

namespace HOxxConsole.Configuration
{
    public interface IConsoleConfig
    {
        // === Getters === //
        string Description { get; }
        
        bool EnableShortcuts { get; }
        bool CollectGarbageAfterStartup { get; }
        bool HideInHierarchy { get; }
        
        bool StayLoggingIn { get; }
        IReadOnlyList<IConsoleProfile> Profiles { get; }
        
        bool StartMaximized { get; }
        float BackgroundAlpha { get; }
        bool AutoShowCursor { get; }
        bool AutoGenEventSystem { get; }
        EventSystemType GenEventSystemType { get; }
        
        ColorHex CategoryLogColor { get; }
        
        // === Methods === //
        T Ex<T>() where T : IConsoleConfigExtension;
        
        bool TryGetProfile(string token, out IConsoleProfile profile);
    }
}