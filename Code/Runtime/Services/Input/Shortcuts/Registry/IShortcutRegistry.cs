using System;
using System.Collections.Generic;

namespace HOxxConsole.Input.Shortcuts.Registry
{
    public interface IShortcutRegistry
    {
        void RegisterShortcut(Shortcut shortcut);
        void UnregisterShortcut(string id);
        bool TryGetShortcut(string shortcutId, out Shortcut shortcut);
        IReadOnlyList<Shortcut> GetAllShortcuts();
        
        event Action OnRegistryChanged;
    }
}
