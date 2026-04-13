using HOxxConsole.Configuration;

namespace HOxxConsole.Workflow.Bootstrap
{
    internal interface IConsoleBootstrap
    {
        IServiceRegistry ConfigureCoreServices(IConsoleConfig config, IConsoleProfile profile);
        void Configure(IConsoleHost host);
    }
}