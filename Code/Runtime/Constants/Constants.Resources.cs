using System.Diagnostics.CodeAnalysis;

namespace HOxxConsole
{
    [SuppressMessage("ReSharper", "MemberHidesStaticFromOuterClass")]
    [SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [SuppressMessage("ReSharper", "UnusedMember.Global")]
    [SuppressMessage("ReSharper", "UnusedType.Global")]
    internal static partial class Constants
    {
        public static class Resources
        {
            private const string INTERNAL_DIRECTORY = CONSOLE_NAME + "/_Internal/";
            
            public static class Internal
            {
                public const string LOADER_PATH = INTERNAL_DIRECTORY + Menu.Internal.LOADER;
                
                // public const string CONFIG_PATH = INTERNAL_DIRECTORY + CONFIG;
                // public const string CONFIG_PROFILE_PATH = INTERNAL_DIRECTORY + CONFIG_PROFILE;
                // public const string CONFIG_STARTUP_PATH = INTERNAL_DIRECTORY + CONFIG_STARTUP;
                // public const string CONFIG_EDITOR_PATH = INTERNAL_DIRECTORY + CONFIG_EDITOR;
            }
            
            public static class Config
            {
                
            }
        }
    }
}