using System.Text;
using HOxxConsole.Commands;

namespace HOxxConsole.User.Commands
{
    internal static partial class CommonCommands
    {
        public static class DevConsole
        {
            // [ConsoleCommand("clear")]
            // public static void Clear()
            // {
            //     HOxxConsole.Tabs.DevConsole.ClearAll();
            // }
            
            [ConsoleCommand("help")]
            public static string Help()
            {
                return $"For help on the desired command, type {ValueKeyStr("help")} {ValueStr("command name")}";
            }
            
            // [ConsoleCommand("help")]
            // public static string Help(string command)
            // {
            //     var registry = ConsoleAPI.Host.CoreServices.CommandRegistry;
            //     var has = registry.TryGetCommandsWithOverload(command, out var commands);
            //     // var has = HOxxConsole.Services.CommandRegistry.TryGetCommandsWithOverload(command, out var commands);
            //
            //     if (!has) return ValueErrStr("Help: Unknown command");
            //
            //     var sb = new StringBuilder();
            //     foreach (var cmd in commands)
            //     {
            //         sb.Append(ValueKeyStr(cmd.Name))
            //             .Append(":")
            //             .Append(ValueStr(cmd.Signature.OverloadKey))
            //             .Append(" - ")
            //             .Append(cmd.Description)
            //             .AppendLine();
            //     }
            //     
            //     return sb.ToString();
            // }
            
            // [ConsoleCommand("cmd-list", CommandCallLevel.Dev)]
            // public static string AllCommands()
            // {
            //     var registry = ConsoleAPI.Host.CoreServices.CommandRegistry;
            //     // var registry = HOxxConsole.Services.CommandRegistry;
            //     
            //     var sb = new StringBuilder();
            //     foreach (var cmd in registry.GetCommandsForLevel(CommandCallLevel.Max))
            //     {
            //         sb.Append(ValueKeyStr(cmd.Name))
            //             .Append(":")
            //             .Append(ValueStr(cmd.Signature.OverloadKey))
            //             .Append(" - ")
            //             .Append(ValueKeyStr("Level")).Append(": ").Append(ValueStr(cmd.Level.ToString()))
            //             .Append(" / ")
            //             .Append(ValueKeyStr("Desc")).Append(": ").Append(ValueStr(cmd.Description))
            //             .AppendLine();
            //         
            //     }
            //     
            //     return sb.ToString();
            // }
        }
    }
}