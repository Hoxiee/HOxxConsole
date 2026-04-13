using System;
using UnityEngine;

namespace HOxxConsole.DataTypes
{
    [Serializable]
    public struct ColorHex
    {
        public Color Color;
        public string Hex;
        
        public ColorHex(Color color)
        {
            Color = color;
            Hex = $"#{ColorUtility.ToHtmlStringRGB(Color)}";
        }
        
        public ColorHex(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color);
            Hex = hex;
        }

        public static implicit operator ColorHex(Color color)
        {
            return new ColorHex(color);
        }

        public static implicit operator ColorHex(string hex)
        {
            return new ColorHex(hex);
        }

        public static implicit operator Color(ColorHex color)
        {
            return color.Color;
        }

        public static implicit operator string(ColorHex color)
        {
            return color.Hex;
        }
    }
}