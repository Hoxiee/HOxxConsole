using System.IO;
using System.Text;
using HOxxConsole.Commands;
using HOxxConsole.Utility;
using UnityEngine;

namespace HOxxConsole.User.Commands
{
    internal static partial class CommonCommands
    {
        public static class SystemCmd
        {
            [ConsoleCommand("sys.os", "Get operating system name")]
            public static string OS() 
                => $"{ValueKeyStr("Operating System")}: {ValueStr(SystemInfo.operatingSystem)}";
            
            [ConsoleCommand("sys.platform", "Get current platform")]
            public static string Platform() 
                => $"{ValueKeyStr("Platform")}: {ValueStr(Application.platform)}";
            
            [ConsoleCommand("sys.device", "Get device summary")]
            public static string Device()
            {
                var name = SystemInfo.deviceName;
                var model = SystemInfo.deviceModel;
                var type = SystemInfo.deviceType;
                
                return $"{name}\n" +
                       $"{ValueKeyStr("Model")}: {ValueStr(model)}\n" +
                       $"{ValueKeyStr("Type")}: {ValueStr(type)})";
            }
            
            [ConsoleCommand("sys.cpu", "Get CPU summary")]
            public static string CPU()
            {
                var name = SystemInfo.processorType;
                var cores = SystemInfo.processorCount;
                var freq = SystemInfo.processorFrequency;
                
                return $"{name}\n" +
                       $"{ValueKeyStr("Cores")}: {ValueStr($"x{cores}")}\n" +
                       $"{ValueKeyStr("Frequency")}: {ValueStr($"{freq} MHz")}";
            }
            
            [ConsoleCommand("sys.gpu", "Get GPU summary")]
            public static string GPU()
            {
                var name = SystemInfo.graphicsDeviceName;
                var version = SystemInfo.graphicsDeviceVersion;
                var memory = SystemInfo.graphicsMemorySize;
                
                return $"{name}\n" +
                       $"{ValueKeyStr("Driver")}: {ValueStr(version)}\n" +
                       $"{ValueKeyStr("Memory")}: {ValueStr(FormatUtility.FormatBytes(memory))}";
            }
            
            [ConsoleCommand("sys.ram", "Get RAM summary")]
            public static string RAM()
            {
                var totalMemory = ValueStr(FormatUtility.FormatBytes(SystemInfo.systemMemorySize));
                
                return $"{ValueKeyStr("Total RAM")}: {totalMemory}";
            }
            
            [ConsoleCommand("sys.display", "Get display summary")]
            public static string Display()
            {
                var resolution = $"{ValueStr(Screen.width)}x{ValueStr(Screen.height)}";
                
#if UNITY_2022_2_OR_NEWER
                var refresh = $"{ValueStr($"{Screen.currentResolution.refreshRateRatio.value:N0}Hz")}";
#else
                var refresh = $"{ValueStr($"{Screen.currentResolution.refreshRate}Hz")}";
#endif
                
                var vsync = QualitySettings.vSyncCount switch
                {
                    0 => "Off",
                    1 => "On",
                    _ => $"x{QualitySettings.vSyncCount.ToString()}"
                };
                
                return $"{ValueKeyStr("Resolution")}: {resolution}@{refresh}\n" +
                       $"{ValueKeyStr("VSync")}: {ValueStr(vsync)}\n" +
                       $"{ValueKeyStr("DPI")}: {ValueStr(Screen.dpi)}\n" +
                       $"{ValueKeyStr("Orientation")}: {ValueStr(Screen.orientation)}";
            }
            
            [ConsoleCommand("sys.language", "Get system language")]
            public static string Language()
                => $"{ValueKeyStr("Language")}: {ValueStr(Application.systemLanguage)}";

            [ConsoleCommand("sys.install_mode", "Get install mode")]
            public static string InstallMode() 
                => $"{ValueKeyStr("Install Mode")}: {ValueStr(Application.installMode)}";
            
            [ConsoleCommand("sys.internet", "Internet connectivity")]
            public static string Internet() 
                => $"{ValueKeyStr("Internet")}: {ValueStr(Application.internetReachability)}";
            
            [ConsoleCommand("sys.sandbox_type", "Get sandbox type")]
            public static string Sandbox() 
                => $"{ValueKeyStr("Sandbox")}: {ValueStr(Application.sandboxType)}";
            
            [ConsoleCommand("sys.debug_build", "Check if this is a debug build")]
            public static string DebugBuild() 
                => $"{ValueKeyStr("Debug Build")}: {ValueStr(Debug.isDebugBuild)}";
            
            [ConsoleCommand("sys.unity_version", "Get Unity version")]
            public static string UnityVersion() 
                => $"{ValueKeyStr("Unity")}: {ValueStr(Application.unityVersion)}";
            
            [ConsoleCommand("sys.unity_license", "Get Unity license type")]
            public static string UnityLicense() 
                => $"{ValueKeyStr("Unity Pro License")}: {ValueStr(Application.HasProLicense())}";
            
            [ConsoleCommand("sys.unity_il2cpp", "Check if IL2CPP is enabled")]
            public static string UnityIL2CPP()
            {
#if ENABLE_IL2CPP
                return $"{ValueKeyStr("IL2CPP")}: {ValueStr("true")}";
#else
                return $"{ValueKeyStr("IL2CPP")}: {ValueStr("false")}";
#endif
            }
            
            [ConsoleCommand("sys.battery", "Battery status (level and state)")]
            public static string Battery()
            {
                var level = SystemInfo.batteryLevel >= 0 ? $"{SystemInfo.batteryLevel * 100:N0}%" : "Unavailable";
                var status = SystemInfo.batteryStatus;
                
                return $"{ValueKeyStr("Battery")}: {ValueStr(level)} ({ValueStr(status)})";
            }
            
#if UNITY_STANDALONE
            [ConsoleCommand("sys.drives", "List available drives and free space")]
            public static string DriveList()
            {
                var drives = DriveInfo.GetDrives();
                
                if (drives.Length == 0) return "No drives detected";
                
                var sb = new StringBuilder();
                foreach (var d in drives)
                {
                    if (!d.IsReady) continue;
                    
                    var drive = ValueStr(d.Name);
                    var free = ValueStr(FormatUtility.FormatBytes(d.TotalFreeSpace));
                    var total = ValueStr(FormatUtility.FormatBytes(d.TotalSize));
                    
                    sb.Append(drive)
                        .Append(" - ")
                        .Append(ValueKeyStr("Free")).Append(": ").Append(free)
                        .Append(" / ")
                        .Append(ValueKeyStr("Total")).Append(": ").Append(total)
                        .AppendLine();
                }
                
                return sb.ToString();
            }
#endif
            
            [ConsoleCommand("sys.features", "Get supported device features")]
            public static string Features()
            {
                return $"{ValueKeyStr("Audio")}: {ValueStr(SystemInfo.supportsAudio)}, " +
                       $"{ValueKeyStr("Gyro")}: {ValueStr(SystemInfo.supportsGyroscope)}, " +
                       $"{ValueKeyStr("Accelerometer")}: {ValueStr(SystemInfo.supportsAccelerometer)}, " +
                       $"{ValueKeyStr("Location")}: {ValueStr(SystemInfo.supportsLocationService)}, " +
                       $"{ValueKeyStr("Vibration")}: {ValueStr(SystemInfo.supportsVibration)}";
            }
        }
    }
}