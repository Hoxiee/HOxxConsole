using HOxxConsole.Commands;
using UnityEngine;

namespace HOxxConsole.User.Commands
{
    internal static partial class CommonCommands
    {
        public static class GraphicsCmd
        {
            #region VSync
            
            [ConsoleCommand("gfx.vsync")]
            public static string VSync()
            {
                return $"VSync: {ValueStr(QualitySettings.vSyncCount)}";
            }
            
            [ConsoleCommand("gfx.vsync")]
            public static string VSync(int count)
            {
                count = Mathf.Clamp(count, 0, 2);
                
                var from = QualitySettings.vSyncCount.ToString();
                
                QualitySettings.vSyncCount = count;
                
                var to = QualitySettings.vSyncCount.ToString();

                return $"VSync changed: {from} {CHANGE_ARROW} {to}";
            }   
            
            [ConsoleCommand("gfx.vsync")]
            public static string VSync(bool enable)
            {
                var from = QualitySettings.vSyncCount > 0 ? "On" : "Off";
                
                QualitySettings.vSyncCount = enable ? 1 : 0;
                
                var to = enable ? "On" : "Off";
                
                return $"VSync changed: {from} {CHANGE_ARROW} {to}";
            }
            
            #endregion
            
            #region Quality

            public enum QualityLevel
            {
                Low = 0,
                Medium = 1,
                High = 2,
                Ultra = 3,
            }
            
            [ConsoleCommand("gfx.quality", "Show graphics quality level")]
            public static string Quality()
            {
                var lv = QualitySettings.GetQualityLevel();
                var lvs = FormatQualityLevel((QualityLevel)lv);
                
                return $"Quality: {ValueStr(lvs)} ({ValueStr(lv)})";
            }
            
            [ConsoleCommand("gfx.quality", "Set graphics quality level")]
            public static string Quality(QualityLevel level)
            {
                var lv = (int)level;
                
                if (lv >= 0)
                {
                    var cache = (QualityLevel)QualitySettings.GetQualityLevel();
                    QualitySettings.SetQualityLevel(lv);
                    
                    var from = $"{ValueStr(FormatQualityLevel(cache))} ({ValueStr((int)cache)})";
                    var to = $"{ValueStr(FormatQualityLevel(level))} ({ValueStr((int)level)})";
                    
                    return $"Quality changed: {from} {CHANGE_ARROW} {to}";
                }
                
                return "Invalid Quality level";
            }
            
            [ConsoleCommand("gfx.quality", "Set graphics quality level")]
            public static string Quality(int level)
            {
                var lv = (QualityLevel)level;
                
                if (lv >= 0)
                {
                    var cache = QualitySettings.GetQualityLevel();
                    QualitySettings.SetQualityLevel(level);
                    
                    var from = $"{ValueStr(cache)} ({ValueStr(FormatQualityLevel((QualityLevel)cache))})";
                    var to = $"{ValueStr(level)} ({ValueStr(FormatQualityLevel(lv))})";
                    
                    return $"Quality changed: {from} {CHANGE_ARROW} {to}";
                }
                
                return "Invalid Quality level";
            }
            
            private static string FormatQualityLevel(QualityLevel level)
            {
                return level switch
                {
                    QualityLevel.Low => "Low",
                    QualityLevel.Medium => "Medium",
                    QualityLevel.High => "High",
                    QualityLevel.Ultra => "Ultra",
                    _ => "Unknown"
                };
            }
            
            #endregion
            
            #region Anti-Aliasing
            
            public enum AntiAliasingLevel
            {
                Off = 0,
                [ArgEnum(Name = "2x")] MSAAx2 = 2,
                [ArgEnum(Name = "4x")] MSAAx4 = 3,
                [ArgEnum(Name = "8x")] MSAAx8 = 4,
            }
            
            [ConsoleCommand("gfx.msaa", "Show anti-aliasing level")]
            public static string AntiAliasing()
            {
                var lv = QualitySettings.antiAliasing;
                var lvs = FormatAntiAliasingLevel((AntiAliasingLevel)lv);
                
                return $"Anti-Aliasing: {ValueStr(lvs)} ({ValueStr(lv)})";
            }

            [ConsoleCommand("gfx.msaa", "Set MSAA anti-aliasing level")]
            public static string AntiAliasing(AntiAliasingLevel level)
            {
                if ((int)level is >= 0 and <= 3)
                {
                    var cache = (AntiAliasingLevel)QualitySettings.antiAliasing;
                    QualitySettings.antiAliasing = (int)level;
                    
                    var from = $"{ValueStr(FormatAntiAliasingLevel(cache))} ({ValueStr((int)cache)})";
                    var to = $"{ValueStr(FormatAntiAliasingLevel(level))} ({ValueStr((int)level)})";
                    
                    return $"Anti-Aliasing changed: {from} {CHANGE_ARROW} {to}";
                }
                
                return "Invalid MSAA Anti-Aliasing level";
            }
            
            private static string FormatAntiAliasingLevel(AntiAliasingLevel level)
            {
                return level switch
                {
                    AntiAliasingLevel.Off => "off",
                    AntiAliasingLevel.MSAAx2 => "2x",
                    AntiAliasingLevel.MSAAx4 => "4x",
                    AntiAliasingLevel.MSAAx8 => "8x",
                    _ => "unknown"
                };
            }
            
            #endregion
            
            #region Anisotropic Filtering
            
            [ConsoleCommand("gfx.anisotropic_filtering", "Show anisotropic filtering mode")]
            public static string AnisotropicFiltering()
            {
                var lv = QualitySettings.anisotropicFiltering;
                
                return $"Anisotropic Filtering: {ValueStr(lv.ToString())}";
            }
            
            #endregion
            
            [ConsoleCommand("gfx.shadows", "Shows or sets shadows")]
            public static string Shadows(ShadowQuality? shadows = null)
            {
                if (!shadows.HasValue)
                {
                    return $"Current Shadows: {QualitySettings.shadows.ToString()}";
                }
                
                QualitySettings.shadows = shadows.Value;
                
                return $"Shadows set to {QualitySettings.shadows.ToString()}";
            }

            [ConsoleCommand("gfx.shadow_distance", "Shows or sets shadow distance level")]
            public static string ShadowDistance(float count = -1)
            {
                if (count < 0)
                {
                    return $"Current Shadow Distance: {QualitySettings.shadowDistance}";
                }

                QualitySettings.shadowDistance = count;

                return $"Shadow Distance set to {count}";
            }

            [ConsoleCommand("gfx.shadow_cascades", "Shows or sets number shadow cascades (1-4)")]
            public static string ShadowCascades(int count = -1)
            {
                if (count <= 0)
                {
                    return $"Current Shadow Cascades: {QualitySettings.shadowCascades}";
                }
                
                QualitySettings.shadowCascades = Mathf.Clamp(count, 1, 4);
                
                return $"Shadow Cascades number set to {count}";
            }
        }
    }
}