using System.Diagnostics.CodeAnalysis;

namespace HOxxConsole
{
    [SuppressMessage("ReSharper", "MemberHidesStaticFromOuterClass")]
    [SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [SuppressMessage("ReSharper", "UnusedMember.Global")]
    [SuppressMessage("ReSharper", "UnusedType.Global")]
    // [PublicAPI]
    internal static partial class Constants
    {
        public const string CONSOLE_NAME = "HOxxConsole";
        public const string ROOT_OBJECT_NAME = "[ " + CONSOLE_NAME + " ]";
        
        public const string RESTART_KEY = CONSOLE_NAME + "_RequestPlayModeRestart";
        public const float ANIMATION_TIME = 0.15f;
    }
}