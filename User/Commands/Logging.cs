using HOxxConsole.Commands;
using UnityEngine;

namespace HOxxConsole.User.Commands
{
    internal static partial class CommonCommands
    {
        public static class LoggingCmd
        {
            [ConsoleCommand("log.info")]
            public static void Info(string message)
            {
                Debug.Log(message);
            }
            
            [ConsoleCommand("log.warn")]
            public static void Warn(string message)
            {
                Debug.LogWarning(message);
            }
            
            [ConsoleCommand("log.error")]
            public static void Error(string message)
            {
                Debug.LogError(message);
            }
        }
    }
}