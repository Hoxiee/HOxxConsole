using System;
using System.Collections;
using System.Globalization;
using HOxxConsole.CommandDSL;
using HOxxConsole.CommandDSL.Access;
using HOxxConsole.Commands;
using HOxxConsole.Utility;
using UnityEngine;
using CommandCallLevel = HOxxConsole.Commands.CommandCallLevel;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace HOxxConsole.User.Commands
{
    internal static partial class CommonCommands
    {
        public static class AppCmd
        {
            [ConsoleCommand("version", "App version")]
            public static string Version()
            {
                return $"App Version: {ValueStr(Application.version)}";
            }
            
            [ConsoleCommand("uptime", "App uptime in seconds")]
            public static string Uptime()
            {
                var time = Time.realtimeSinceStartup;
                var formatted = FormatUtility.FormatTimeSpan(time);
                
                return formatted;
            }
            
            [CommandMeta("Aboba", CommandAccessLevel.Cheat,
                Desc = "Шел абоба через лес\n" +
                       "Видит абоба в реке эсс\n" +
                       "Сунул абоба руку в реку\n" +
                       "Эсс абобу за руку цап",
                Help = "Вот би била ЕГЭ по помощь с настройка консоси.\n" +
                       "Но жаль, что нету.\n" +
                       "Да\n" +
                       "Совсем нет",
                Hide = HideMode.HideCompletely)]
            public static string Aboba(int a = 23, bool b = true, float c = (float)Math.PI)
            {
                return $"a: [{a}] b: [{b}] C: [{c}]";
            }
            
            [ConsoleCommand("quit", "Quits the game with a specified delay")]
            public static IEnumerator Quit(int delay = 0, bool collectGarbage = false)
            {
                if (delay > 0)
                {
                    while (delay > 0)
                    {
                        yield return $"Quitting after {ValueStr(delay)} seconds...";
                        yield return new WaitForSeconds(1);
                        
                        if (collectGarbage)
                        {
                            GC.Collect();
                        }

                        delay--;
                    }
                    
                    ProcessQuit();
                    
                    yield break;
                }

                if (collectGarbage)
                {
                    GC.Collect();
                    GC.Collect();
                }
                
                ProcessQuit();
                
                yield break;
                
                void ProcessQuit()
                {
#if UNITY_EDITOR
                    EditorApplication.ExitPlaymode();
#else
                    Application.Quit();
#endif
                }
            }
            
            [ConsoleCommand("restart", "Restart the application (only works in build)")]
            public static string Restart()
            {
#if UNITY_EDITOR
                EditorPrefs.SetBool(Constants.RESTART_KEY, true);

                return "Restarting application...";
#else
                Application.Quit();
                System.Diagnostics.Process.Start(Application.dataPath.Replace("_Data", ".exe"));
                
                return "Restarting application...";
#endif
            }
            
            [ConsoleCommand("open_url", "Open a URL in the system browser")]
            public static string OpenURL(string url)
            {
                if (string.IsNullOrWhiteSpace(url)) 
                    return "URL is empty or invalid";
                
                Application.OpenURL(url);
                
                return $"Opening URL: {ValueStr(url)}";
            }
            
            #region Pause
            
            private static float _cachedTimeScale;
            
            [ConsoleCommand("pause", "Pause or Resume the game", CommandCallLevel.Dev)]
            public static string Pause()
            {
                return Pause(Time.timeScale > 0);
            }
            
            [ConsoleCommand("pause", "Pause or Resume the game", CommandCallLevel.Dev)]
            public static string Pause(bool pause)
            {
                var cache = ValueStr(Time.timeScale.ToString("0.00"));
                
                if (pause)
                {
                    if (Time.timeScale == 0)
                    {
                        return $"Game already paused ({cache})";
                    }
                    
                    _cachedTimeScale = Time.timeScale;
                    Time.timeScale = 0;
                    
                    return $"Game paused ({cache} {CHANGE_ARROW} {Time.timeScale:0.00})";
                }
                
                if (Time.timeScale > 0)
                {
                    return $"Game is not on pause ({cache})";
                }
                
                if (_cachedTimeScale == 0)
                {
                    Time.timeScale = 1;
                }
                else if (Mathf.Approximately(Time.timeScale, _cachedTimeScale))
                {
                    return $"Game is not on pause ({cache})";
                }
                else
                {
                    Time.timeScale = _cachedTimeScale;
                }

                return $"Game resumed ({cache} {CHANGE_ARROW} {Time.timeScale:0.00})";
            }
            
            #endregion
            
            #region FPS
            
            [ConsoleCommand("target_fps", "Show target frame rate")]
            public static string TargetFPS()
            {
                var fps = Application.targetFrameRate;
                var result = ValueStr(fps < 1 ? "unlimited" : fps.ToString());
                
                return $"Current Target FPS: {result}";
            }
            
            [ConsoleCommand("target_fps", "Set target frame rate")]
            public static string TargetFPS(int fps)
            {
                var cache = Application.targetFrameRate;
                Application.targetFrameRate = fps;
                
                return $"Target FPS changed: {FormatVal(cache)} {CHANGE_ARROW} {FormatVal(Application.targetFrameRate)}";
                
                string FormatVal(float v) => v < 1 ? "unlimited" : v.ToString(CultureInfo.InvariantCulture);
            }

            #endregion
        }
    }
}