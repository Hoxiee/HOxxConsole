using System;
using System.Collections.Generic;

namespace HOxxConsole.Workflow
{
    public sealed class ServiceRegistry : IServiceRegistry
    {
        private readonly Dictionary<Type, object> _services = new();
        
        public ConsoleCoreServices Core { get; }
        
        public ServiceRegistry(ConsoleCoreServices core)
        {
            Core = core;
            Core.RegisterAll(this);
        }

        public bool HasService<TService>() 
            where TService : class
        {
            return  _services.ContainsKey(typeof(TService));
        }

        public void RegisterSingleton<TService, TImplementation>() 
            where TService : class
            where TImplementation : TService
        {
            _services[typeof(TService)] = Activator.CreateInstance<TImplementation>();
        }

        public void RegisterInstance<TService>(TService instance)
            where TService : class
        {
            _services[typeof(TService)] = instance;
        }

        public TService Resolve<TService>() 
            where TService : class
        {
            return _services.TryGetValue(typeof(TService), out var service) 
                ? (TService)service 
                : throw new Exception($"Service '{typeof(TService).Name}' not registered");
        }
        
        public TService CreateInstance<TService>() where TService : class
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            foreach (var service in _services)
            {
                if (service.Value is IDisposable disposable)
                {
                    disposable.Dispose();
                }
            }
        }
    }
}