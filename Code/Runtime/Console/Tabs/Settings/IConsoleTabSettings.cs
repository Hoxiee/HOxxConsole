using System.Diagnostics.CodeAnalysis;
using UnityEngine.Scripting;

namespace HOxxConsole.Console.Settings
{
    [Preserve]
    public interface IConsoleTabSettings
    {
        [NotNull] public ConsoleTabConfig Config { get; set; }
    }
}