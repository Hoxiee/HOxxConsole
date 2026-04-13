using System;
using System.Collections.Generic;
using HOxxConsole.Events;
using HOxxConsole.Input.Provider;
using HOxxConsole.Input.Shortcuts.Registry;

namespace HOxxConsole.Input.Shortcuts.Listener
{
    internal sealed class ShortcutListener : IShortcutListener
    {
        public bool Active { get; set; } = true;
        
        private readonly IInputProvider _input;
        private readonly IEventBus _eventBus;
        private readonly IShortcutRegistry _registry;
        
        private IReadOnlyList<Shortcut> _cachedShortcuts;
        // private Func<bool> _pauseCondition;
        private bool _isDirty = true;
        
        public ShortcutListener(IInputProvider input, IEventBus eventBus, IShortcutRegistry registry)
        {
            _input = input;
            _eventBus = eventBus;
            _registry = registry;
            
            _registry.OnRegistryChanged += OnRegistryChanged;
        }
        
        private void OnRegistryChanged()
        {
            _isDirty = true;
            // HOXConsole.
            // HoxConsole.
            // HOxConsole.
        }
        
        public void Tick()
        {
            if (!Active) return;
            
            if (_isDirty)
            {
                _cachedShortcuts = _registry.GetAllShortcuts();
                _isDirty = false;
            }
            
            var alt = _input.IsHeld(KeyboardKey.LeftAlt) || _input.IsHeld(KeyboardKey.RightAlt);
            var ctrl = _input.IsHeld(KeyboardKey.LeftCtrl) || _input.IsHeld(KeyboardKey.RightCtrl);
            var shift = _input.IsHeld(KeyboardKey.LeftShift) || _input.IsHeld(KeyboardKey.RightShift);
            
            foreach (var shortcut in _cachedShortcuts)
            {
                // if (_pauseCondition != null && shortcut.Modifiers == KeyboardModifiers.None && _pauseCondition.Invoke()) continue;
                
                if ((shortcut.Alt && !alt) || (!shortcut.Alt && alt)) continue;
                if ((shortcut.Ctrl && !ctrl) || (!shortcut.Ctrl && ctrl)) continue;
                if ((shortcut.Shift && !shift) || (!shortcut.Shift && shift)) continue;
                
                if (!_input.IsPressed(shortcut.Key)) continue;
                
                shortcut.Action?.Execute(_eventBus);
                
                break;
            }
        }
        
        public void Dispose()
        {
            _registry.OnRegistryChanged -= OnRegistryChanged;
        }
    }
}