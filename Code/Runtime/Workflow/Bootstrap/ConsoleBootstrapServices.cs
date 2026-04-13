using System.Diagnostics.CodeAnalysis;

namespace HOxxConsole.Workflow.Bootstrap
{
    internal readonly struct ConsoleBootstrapServices
    {
        public ConsoleCoreServices Core { get; }
        
        public IServiceRegistry Registry { get; }
        
        internal ConsoleBootstrapServices(ConsoleCoreServices core, 
            [NotNull] IServiceRegistry registry)
        {
            Core = core;
            
            Registry = registry ?? new ServiceRegistry(core);
        }
    }
}