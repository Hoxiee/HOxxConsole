using System;

namespace HOxxConsole.Input.Shortcuts.Listener
{
    public interface IShortcutListener : IDisposable
    {
        bool Active { get; set; }
        
        void Tick();
    }
}