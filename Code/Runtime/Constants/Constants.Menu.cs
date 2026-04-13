using System.Diagnostics.CodeAnalysis;

namespace HOxxConsole
{
    [SuppressMessage("ReSharper", "MemberHidesStaticFromOuterClass")]
    [SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [SuppressMessage("ReSharper", "UnusedMember.Global")]
    [SuppressMessage("ReSharper", "UnusedType.Global")]
    internal static partial class Constants
    {
        public static class Menu
        {
            public const string ROOT = CONSOLE_NAME + "/";
            
            public const string UI = ROOT + "UI/";
            public const string CONFIG = ROOT + "Config/";
            public const string INTERNAL = ROOT + "_Internal/";

            public static class Internal
            {
                public const string LOADER = "Console Loader";
            }

            public static class Config
            { 
                public const string CONFIG = "Console Config";
                public const string PROFILE = "Console Profile Config";
                public const string STARTUP = "Console Startup Config";
                public const string EDITOR = "Console Editor Config";
            }

            public static class Order
            {
                public const int INTERNAL = 256;
                public const int INTERNAL_MODULES = 224;
                public const int DEV = 164;
                public const int CONFIGURATION = 128;
            }
        }
    }
}