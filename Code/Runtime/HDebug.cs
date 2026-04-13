using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;

namespace HOxxConsole
{
    /// <summary>
    /// Class abbreviation for some functions of class <see cref="ConsoleAPI"/>
    /// </summary>
    [PublicAPI]
    public static class HDebug
    {
        #region Log
        
        /// <summary>Displays a message in the console with the added categories.</summary>
        [HideInCallstack]
        [MethodImpl(256)]
        public static void Log(string message, string category)
            => ConsoleAPI.Log(message, category);
        
        /// <summary>Displays a message in the console with the added categories.</summary>
        [HideInCallstack]
        [MethodImpl(256)]
        public static void Log(string message, string category1, string category2)
            => ConsoleAPI.Log(message, category1, category2);
        
        /// <summary>Displays a message in the console with the added categories.</summary>
        [HideInCallstack]
        [MethodImpl(256)]
        public static void Log(string message, string category1, string category2,  string category3)
            => ConsoleAPI.Log(message, category1, category2, category3);
        
        /// <summary>Displays a message in the console with the added categories.</summary>
        [HideInCallstack]
        [MethodImpl(256)]
        public static void Log(string message, params string[] categories)
            => ConsoleAPI.Log(message, categories);
        
        #endregion
        
        #region LogWarning

        /// <summary>Displays a warning message in the console with the added categories.</summary>
        [HideInCallstack]
        [MethodImpl(256)]
        public static void LogWarning(string message, string category)
            => ConsoleAPI.LogWarning(message, category);

        /// <summary>Displays a warning message in the console with the added categories.</summary>
        [HideInCallstack]
        [MethodImpl(256)]
        public static void LogWarning(string message, string category1, string category2)
            => ConsoleAPI.LogWarning(message, category1, category2);

        /// <summary>Displays a warning message in the console with the added categories.</summary>
        [HideInCallstack]
        [MethodImpl(256)]
        public static void LogWarning(string message, string category1, string category2, string category3)
            => ConsoleAPI.LogWarning(message, category1, category2, category3);

        /// <summary>Displays a warning message in the console with the added categories.</summary>
        [HideInCallstack]
        [MethodImpl(256)]
        public static void LogWarning(string message, params string[] categories)
            => ConsoleAPI.LogWarning(message, categories);
        
        #endregion
        
        #region LogError

        /// <summary>Displays an error message in the console with the added categories.</summary>
        [HideInCallstack]
        [MethodImpl(256)]
        public static void LogError(string message, string category)
            => ConsoleAPI.LogError(message, category);

        /// <summary>Displays an error message in the console with the added categories.</summary>
        [HideInCallstack]
        [MethodImpl(256)]
        public static void LogError(string message, string category1, string category2) 
            => ConsoleAPI.LogError(message, category1, category2);

        /// <summary>Displays an error message in the console with the added categories.</summary>
        [HideInCallstack]
        [MethodImpl(256)]
        public static void LogError(string message, string category1, string category2,  string category3) 
            => ConsoleAPI.LogError(message, category1, category2, category3);
        
        /// <summary>Displays an error message in the console with the added categories.</summary>
        [HideInCallstack]
        [MethodImpl(256)]
        public static void LogError(string message, params string[] categories) 
            => ConsoleAPI.LogError(message, categories);
        
        #endregion
    }
}