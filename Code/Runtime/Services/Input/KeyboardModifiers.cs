using System;

namespace HOxxConsole.Input
{
    [Flags]
    public enum KeyboardModifiers
    {
        None = 0,
        Alt = 1,
        Ctrl = 1 << 1,
        Shift = 1 << 2,
        
        AltCtrl = Alt | Ctrl,
        AltShift = Alt | Shift,
        CtrlShift = Ctrl | Shift,
        CtrlAltShift = Ctrl | Alt | Shift,
    }
    
    public static class KeyModifierExtensions
    {
        public static bool HasAlt(this KeyboardModifiers modifier) => (modifier & KeyboardModifiers.Alt) != 0;
        public static bool HasCtrl(this KeyboardModifiers modifier) => (modifier & KeyboardModifiers.Ctrl) != 0;
        public static bool HasShift(this KeyboardModifiers modifier) => (modifier & KeyboardModifiers.Shift) != 0;
    }
}