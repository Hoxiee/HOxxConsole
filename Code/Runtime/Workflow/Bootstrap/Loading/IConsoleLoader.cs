using HOxxConsole.Configuration;
using HOxxConsole.Workflow.Components;

namespace HOxxConsole.Workflow.Bootstrap.Loading
{
    internal interface IConsoleLoader
    {
        ConsoleRoot Root { get; }
        ConsoleStartupConfig StartupConfig { get; }
    }
}