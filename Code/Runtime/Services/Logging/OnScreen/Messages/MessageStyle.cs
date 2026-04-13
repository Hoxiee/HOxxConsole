using UnityEngine;

namespace HOxxConsole.Logging.OnScreen.Messages
{
    internal struct MessageStyle
    {
        public Color Color;
        public Color Mark;
        public uint Size;
        public float Alpha;
        public bool IsBold;
        public bool IsItalic;
        
        public static MessageStyle Default => new()
        {
            Color = Color.white,
            Mark = Color.clear,
            Size = 12,
            Alpha = 1f,
            IsBold = false,
            IsItalic = false,
        };
    }
}