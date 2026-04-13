using System.Runtime.CompilerServices;
using HOxxConsole.Implementations.Shortcuts.Actions;

namespace HOxxConsole.Input.Shortcuts
{
    public static partial class ShortcutFactory
    {
        [MethodImpl(256)]
        public static Shortcut Command(string id, KeyboardModifiers modifiers, KeyboardKey key, string command)
        {
            return new Shortcut(id, modifiers, key, new CommandAction(command));
        }
        
        [MethodImpl(256)]
        public static Shortcut Command(string id, KeyboardKey key, string command)
        {
            return new Shortcut(id, key, new CommandAction(command));
        }
    }
}