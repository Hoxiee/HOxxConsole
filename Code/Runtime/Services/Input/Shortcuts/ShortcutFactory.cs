using System;
using System.Runtime.CompilerServices;
using HOxxConsole.Events;
using HOxxConsole.Input.Shortcuts.Actions;

namespace HOxxConsole.Input.Shortcuts
{
    public static partial class ShortcutFactory
    {
        #region Invoke
        
        [MethodImpl(256)]
        public static Shortcut Invoke(string id, KeyboardModifiers modifiers, KeyboardKey key, Action action)
        {
            return new Shortcut(id, modifiers, key, new InvokeAction(action));
        }
        
        [MethodImpl(256)]
        public static Shortcut Invoke(string id, KeyboardKey key, Action action)
        {
            return new Shortcut(id, key, new InvokeAction(action));
        }
        
        #endregion
        
        #region GlobalEvent
        
        [MethodImpl(256)]
        public static Shortcut GlobalEvent<TEvent>(string id, KeyboardModifiers modifiers, KeyboardKey key)
            where TEvent : IEventObject, new()
        {
            return new Shortcut(id, modifiers, key, new GlobalEventAction(new TEvent()));
        }
        
        [MethodImpl(256)]
        public static Shortcut GlobalEvent<TEvent>(string id, KeyboardKey key)
            where TEvent : IEventObject, new()
        {
            return new Shortcut(id, key, new GlobalEventAction(new TEvent()));
        }
        
        [MethodImpl(256)]
        public static Shortcut GlobalEvent<TEvent>(string id, KeyboardModifiers modifiers, KeyboardKey key, TEvent @event)
            where TEvent : IEventObject, new()
        {
            return new Shortcut(id, modifiers, key, new GlobalEventAction(@event));
        }
        
        [MethodImpl(256)]
        public static Shortcut GlobalEvent<TEvent>(string id, KeyboardKey key, TEvent @event)
            where TEvent : IEventObject, new()
        {
            return new Shortcut(id, key, new GlobalEventAction(@event));
        }
        
        #endregion
    }
}