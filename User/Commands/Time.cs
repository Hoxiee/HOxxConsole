using HOxxConsole.Commands;
using UnityEngine;

namespace HOxxConsole.User.Commands
{
    internal static partial class CommonCommands
    {
        private static class TimeCmd
        {
            #region Time scale
            
            [ConsoleCommand("time.scale", "Get time scale")]
            public static string TimeScale()
            {
                return $"Time scale: {ValueStr(Time.timeScale.ToString("0.00"))}";
            }
            
            [ConsoleCommand("time.scale", "Set time scale", CommandCallLevel.Dev)]
            public static string TimeScale(float value)
            {
                var from = Time.timeScale.ToString("0.00");
                
                Time.timeScale = value;
                
                var to = Time.timeScale.ToString("0.00");
                
                return $"Time scale changed: {from} {CHANGE_ARROW} {to}";
            }
            
            #endregion
        }
    }
}