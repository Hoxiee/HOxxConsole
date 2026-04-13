using System.Runtime.CompilerServices;
using UnityEngine;

namespace HOxxConsole.Utility
{
    internal static class ColorUtilityEx
    {
        [MethodImpl(256)]
        public static Color ParseColor(string color)
        {
            return ColorUtility.TryParseHtmlString(color, out var c) ? c : default;
        }
    }
}