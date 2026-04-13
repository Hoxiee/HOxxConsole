using System.Diagnostics.CodeAnalysis;

namespace HOxxConsole
{
    [SuppressMessage("ReSharper", "MemberHidesStaticFromOuterClass")]
    [SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [SuppressMessage("ReSharper", "UnusedMember.Global")]
    [SuppressMessage("ReSharper", "UnusedType.Global")]
    internal static partial class Constants
    {
        public static class Assembly
        {
            public const string RUNTIME = "HOxxConsole";
            public const string USER = RUNTIME + ".User";
        }
    }
}