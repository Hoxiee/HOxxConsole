using System;

namespace HOxxConsole.Workflow
{
    public interface IServiceRegistry : IDisposable
    {
        ConsoleCoreServices Core { get; }
        
        bool HasService<TService>() 
            where TService : class;
        
        void RegisterSingleton<TService, TImplementation>() 
            where TService : class 
            where TImplementation : TService;
        
        void RegisterInstance<TService>(TService instance)
            where TService : class;
        
        TService Resolve<TService>() 
            where TService : class;
        
        TService CreateInstance<TService>()
            where TService : class;
    }
}