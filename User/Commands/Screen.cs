using HOxxConsole.Commands;
using HOxxConsole.Utility;
using UnityEngine;

namespace HOxxConsole.User.Commands
{
    internal static partial class CommonCommands
    {
        public static class ScreenCmd
        {
            #region Resolution
            
            [ConsoleCommand("screen.resolution", "Get current screen resolution")]
            public static string Resolution()
            {
                var width = Screen.width.ToString();
                var height = Screen.height.ToString();
                var refreshRate = Screen.currentResolution.refreshRateRatio.value.ToString("N0");
                
                return $"{ValueKeyStr("Resolution")}: {ValueStr(width)}x{ValueStr(height)}@{ValueStr(refreshRate)}hz";
            }
            
            [ConsoleCommand("screen.resolution", "Set screen resolution")]
            public static string Resolution(int width, int height, double hertz = 0)
            {
                var refreshRate = hertz > 0 
                    ? ResolutionUtility.ConvertToRefreshRateRatio(hertz) 
                    : Screen.currentResolution.refreshRateRatio;
                
                var cache = Screen.currentResolution;
                var from = $"{ValueStr(cache.width)}x{ValueStr(cache.height)}@" +
                           $"{ValueStr(cache.refreshRateRatio.value.ToString("0.00"))}hz";
                
                if (hertz > 0)
                {
                    Screen.SetResolution(width, height, Screen.fullScreenMode, refreshRate);
                }
                else
                {
                    Screen.SetResolution(width, height, Screen.fullScreenMode);
                }
                
                var to = $"{ValueStr(width)}x{ValueStr(height)}@{ValueStr(refreshRate.value.ToString("N0"))}hz";
                
                return $"Resolution changed: {from} {CHANGE_ARROW} {to}";
            }
            
            #endregion
            
            #region Fullscreen
            
            [ConsoleCommand("screen.fullscreen", "Show current fullscreen mode")]
            public static string Fullscreen()
            {
                return $"{ValueKeyStr("Fullscreen")}: {ValueStr(Screen.fullScreen)} ({ValueStr(Screen.fullScreenMode)})";
            }
            
            [ConsoleCommand("screen.fullscreen", "Set fullscreen")]
            public static string Fullscreen(bool enable)
            {
                var from = $"{ValueStr(Screen.fullScreen)} ({ValueStr(Screen.fullScreenMode)})";
                
                Screen.SetResolution(Screen.width, Screen.height, enable);
                
                var to = $"{ValueStr(Screen.fullScreen)} ({ValueStr(Screen.fullScreenMode)})";
                
                return $"Fullscreen changed: {from} {CHANGE_ARROW} {to}";
            }
            
            [ConsoleCommand("screen.fullscreen", "Set fullscreen mode")]
            public static string Fullscreen(FullScreenMode mode)
            {
                var from = $"{ValueStr(Screen.fullScreenMode)} ({ValueStr(Screen.fullScreen)})";
                
                Screen.SetResolution(Screen.width, Screen.height, mode);
                
                var to = $"{ValueStr(Screen.fullScreenMode)} ({ValueStr(Screen.fullScreen)})";
                
                return $"Fullscreen Mode changed: {from} {CHANGE_ARROW} {to}";
            }

            #endregion
        }
    }
}