using System;
using System.Collections;
using HOxxConsole.Commands;
using HOxxConsole.Utility;
using UnityEngine;
using UnityEngine.Profiling;

namespace HOxxConsole.User.Commands
{
    internal static partial class CommonCommands
    {
        public static class MemoryCmd
        {
            [ConsoleCommand("mem.gc", "Force garbage collection")]
            public static string GCCollect()
            {
                var before = GC.GetTotalMemory(false);
                
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                
                var after = GC.GetTotalMemory(true);
                var delta = after - before;
                
                return $"GC collected: {ValueStr(FormatUtility.FormatBytes(delta))}";
            }
            
            [ConsoleCommand("mem.mono", "Mono memory usage")]
            public static string MonoMemory()
            {
                var value = Profiler.GetMonoUsedSizeLong();
                
                return $"Mono Used: {ValueStr(FormatUtility.FormatBytes(value))}";
            }

            [ConsoleCommand("mem.total", "Total allocated memory")]
            public static string TotalMemory()
            {
                var value = GC.GetTotalMemory(false);
                
                return $"GC Total Memory: {ValueStr(FormatUtility.FormatBytes(value))}";
            }

            [ConsoleCommand("mem.reserved", "Reserved Unity memory")]
            public static string ReservedMemory()
            {
                var value = Profiler.GetTotalReservedMemoryLong();
                
                return $"Unity Reserved: {ValueStr(FormatUtility.FormatBytes(value))}";
            }

            [ConsoleCommand("mem.alloc", "Allocated Unity memory")]
            public static string AllocatedMemory()
            {
                var value = Profiler.GetTotalAllocatedMemoryLong();
                
                return $"Unity Allocated: {ValueStr(FormatUtility.FormatBytes(value))}";
            }
            
            [ConsoleCommand("mem.clear_cache", "Clear unused resources")]
            public static IEnumerator ClearCache()
            {
                yield return "Unloading unused assets...";
                
                var op = Resources.UnloadUnusedAssets();
                while (!op.isDone)
                {
                    yield return null;
                }
                
                GC.Collect();
                GC.WaitForPendingFinalizers();
                
                yield return "Cache cleared and GC collected.";
            }
        }
    }
}