using System;
using System.Runtime.CompilerServices;
using System.Text;
using HOxxConsole.DataTypes;
using JetBrains.Annotations;
using UnityEngine;

namespace HOxxConsole
{
    public static partial class ConsoleAPI
    {
        private static ColorHex _categoryLogColor;
        private static DebugLogCategory _logging;
            
        #region Log
        
        /// <summary>
        /// Displays a message in the console with the added categories.
        /// </summary>
        [HideInCallstack]
        [MethodImpl(256)]
        public static void Log(string message, string category = null, 
            string category2 = null, string category3 = null,
            string category4 = null, string category5 = null)
        {
#if !FORCE_DISABLE_LOGGING
            if ((_logging & DebugLogCategory.Info) != 0) return;
            
            var logMessage = LoggingInternal.GetFormattedLogMessage(message, category, category2, category3, category4, category5);
            
            Debug.Log(logMessage);
#endif
        }
        
        /// <summary>
        /// Displays a message in the console with the added categories.
        /// </summary>
        [HideInCallstack]
        [MethodImpl(256)]
        public static void Log(string message, params string[] categories)
        {
#if !FORCE_DISABLE_LOGGING
            if ((_logging & DebugLogCategory.Info) != 0) return;
            
            var logMessage = LoggingInternal.GetFormattedLogMessage(message, categories);
            
            Debug.Log(logMessage);
#endif
        }
        
        #endregion
        
        #region LogWarning

        /// <summary>
        /// Displays a warning message in the console with the added categories.
        /// </summary>
        [HideInCallstack]
        [MethodImpl(256)]
        public static void LogWarning(string message, string category = null, 
            string category2 = null, string category3 = null,
            string category4 = null, string category5 = null)
        {
#if !FORCE_DISABLE_LOGGING
            if ((_logging & DebugLogCategory.Warning) != 0) return;
            
            var logMessage = LoggingInternal.GetFormattedLogMessage(message, category, category2, category3, category4, category5);
            
            Debug.LogWarning(logMessage);
#endif
        }
        
        /// <summary>
        /// Displays a warning message in the console with the added categories.
        /// </summary>
        [HideInCallstack]
        [MethodImpl(256)]
        public static void LogWarning(string message, params string[] categories)
        {
#if !FORCE_DISABLE_LOGGING
            if ((_logging & DebugLogCategory.Warning) != 0) return;
            
            var logMessage = LoggingInternal.GetFormattedLogMessage(message, categories);
            
            Debug.LogWarning(logMessage);
#endif
        }
        
        #endregion
        
        #region LogError

        /// <summary>
        /// Displays an error message in the console with the added categories.
        /// </summary>
        [HideInCallstack]
        [MethodImpl(256)]
        public static void LogError(string message, string category = null, 
            string category2 = null, string category3 = null,
            string category4 = null, string category5 = null)
        {
#if !FORCE_DISABLE_LOGGING
            if ((_logging & DebugLogCategory.Error) != 0) return;
            
            var logMessage = LoggingInternal.GetFormattedLogMessage(message,  category, category2, category3, category4, category5);
            
            Debug.LogError(logMessage);
#endif
        }
        
        /// <summary>
        /// Displays an error message in the console with the added categories.
        /// </summary>
        [HideInCallstack]
        [MethodImpl(256)]
        public static void LogError(string message, params string[] categories)
        {
#if !FORCE_DISABLE_LOGGING
            if ((_logging & DebugLogCategory.Error) != 0) return;
            
            var logMessage = LoggingInternal.GetFormattedLogMessage(message, categories);
            
            Debug.LogError(logMessage);
#endif
        }
        
        #endregion
        
#if !FORCE_DISABLE_LOGGING
        [PublicAPI]
        private static class LoggingInternal
        {
            [ThreadStatic]
            private static readonly StringBuilder _sb;
            
            [MethodImpl(256)]
            public static string GetFormattedLogMessage(string message, 
                string category1 = null, string category2 = null, string category3 = null, 
                string category4 = null, string category5 = null)
            {
                _sb.Clear();
                
                AppendCategory(category1);
                AppendCategory(category2);
                AppendCategory(category3);
                AppendCategory(category4);
                AppendCategory(category5);
                
                _sb.Append(' ');
                _sb.Append(message);
                
                return _sb.ToString();
            }
            
            [MethodImpl(256)]
            public static string GetFormattedLogMessage(string message, string[] categories)
            {
                _sb.Clear();

                for (var i = 0; i < categories.Length; i++)
                {
                    var category = categories[i];
                    
                    AppendCategory(category);
                }

                _sb.Append(' ');
                _sb.Append(message);
                
                return _sb.ToString();
            }
            
            [MethodImpl(256)]
            private static void AppendCategory(string category)
            {
                if (!string.IsNullOrWhiteSpace(category))
                {
                    _sb.Append("[<color=");
                    _sb.Append(_categoryLogColor.Hex);
                    _sb.Append(">");
                    _sb.Append(category);
                    _sb.Append("</color>]");
                }
            }
        }
#endif
    }
}