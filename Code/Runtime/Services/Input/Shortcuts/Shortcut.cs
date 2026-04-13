using System;
using UnityEngine;

namespace HOxxConsole.Input.Shortcuts
{
    [Serializable]
    public struct Shortcut
    {
        public string Id;
        
        public KeyboardModifiers Modifiers;
        public KeyboardKey Key;
        
        [SerializeReference]
        public IShortcutAction Action;
        
        public bool Alt => Modifiers.HasAlt();
        public bool Ctrl => Modifiers.HasCtrl();
        public bool Shift => Modifiers.HasShift();
        
        internal Shortcut(string id, KeyboardModifiers modifiers, KeyboardKey key, IShortcutAction action)
        {
            Id = id;
            Modifiers = modifiers;
            Key = key;
            Action = action;
        }

        internal Shortcut(string id, KeyboardKey key, IShortcutAction action)
        {
            Id = id;
            Modifiers = KeyboardModifiers.None;
            Key = key;
            Action = action;
        }

        public bool Equals(bool alt, bool shift, bool ctrl, KeyboardKey key)
        {
            return Alt == alt && Shift == shift && Ctrl == ctrl && Key == key;
        }
    }
}