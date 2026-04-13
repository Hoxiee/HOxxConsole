using HOxxConsole.DataTypes.Versioning;

namespace HOxxConsole.Workflow.Module
{
    public interface IConsoleModule
    {
        string Name { get; }
        SemVer Version { get; }
        UnityVer UnityVersion { get; }
        
        void OnLoad(IConsoleHost host);
        void OnUnload(IConsoleHost host);
    }
}