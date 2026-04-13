using System;
using System.Collections.Generic;
using System.Linq;

namespace HOxxConsole.Input.Shortcuts.Registry
{
    public sealed class ShortcutRegistry : IShortcutRegistry
    {
        public event Action OnRegistryChanged;

        private readonly Dictionary<string, Shortcut> _shortcuts;
        
        private IReadOnlyList<Shortcut> _cachedShortcuts;
        private bool _isDirty = true;

        public ShortcutRegistry()
        {
            _shortcuts = new Dictionary<string, Shortcut>();
        }

        public ShortcutRegistry(IReadOnlyList<Shortcut> shortcuts)
        {
            _shortcuts = new Dictionary<string, Shortcut>(shortcuts.Count + 2);
            
            foreach (var shortcut in shortcuts)
            {
                _shortcuts.Add(shortcut.Id, shortcut);
            }
        }
        
        public void RegisterShortcut(Shortcut shortcut)
        {
            if (string.IsNullOrEmpty(shortcut.Id))
            {
                throw new ArgumentException("Shortcut ID cannot be null or empty", nameof(shortcut));
            }

            if (!_shortcuts.TryAdd(shortcut.Id, shortcut))
            {
                throw new InvalidOperationException($"Shortcut with ID '{shortcut.Id}' is already registered");
            }

            _isDirty = true;
            
            OnRegistryChanged?.Invoke();
        }

        public void UnregisterShortcut(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                throw new ArgumentException("Shortcut ID cannot be null or empty", nameof(id));
            }

            if (!_shortcuts.ContainsKey(id))
            {
                throw new InvalidOperationException($"Shortcut with ID '{id}' is not registered");
            }

            _shortcuts.Remove(id);
            _isDirty = true;
            
            OnRegistryChanged?.Invoke();
        }

        public bool TryGetShortcut(string shortcutId, out Shortcut shortcut)
        {
            return _shortcuts.TryGetValue(shortcutId, out shortcut);
        }

        public IReadOnlyList<Shortcut> GetAllShortcuts()
        {
            if (!_isDirty) return _cachedShortcuts;
            
            _cachedShortcuts = _shortcuts.Values.ToList().AsReadOnly();
            _isDirty = false;

            return _cachedShortcuts;
        }
    }
}