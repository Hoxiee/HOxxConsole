using HOxxConsole.Configuration;
using HOxxConsole.Workflow.Bootstrap;

namespace HOxxConsole.Workflow
{
    internal sealed class ConsoleHost : IConsoleHost
    {
        public bool Initialized { get; private set; }
        
        public IConsoleConfig Config { get; private set; }
        public IConsoleProfile Profile { get; private set; }
        public IServiceRegistry Services { get; private set; }
        
        public ICoroutineRunner CoroutineRunner { get; private set; }
        
        private readonly IConsoleBootstrap _bootstrap;
        
        public ConsoleHost(
            IConsoleBootstrap bootstrap, 
            IConsoleConfig config, IConsoleProfile profile, 
            ICoroutineRunner coroutineRunner)
        {
            _bootstrap = bootstrap;
            
            Config = config;
            Profile = profile;
            
            CoroutineRunner = coroutineRunner;
        }
        
        public void Initialize()
        {
            if (Initialized) return;
            
            var result = _bootstrap.ConfigureCoreServices(Config, Profile);
            
            Services = result;
            
            Initialized = true;
            
            _bootstrap.Configure(this);
        }
        
        public void Dispose()
        {
            CoroutineRunner.StopAllCoroutines();
            Services.Dispose();
            
            Initialized = false;
        }
        
        public void Restart()
        {
            if (!Initialized) return;
            
            Dispose();
            Initialize();
        }
        
        public bool Login(string name, string password)
        {
            if (!Initialized) 
                return false;
            
            var success = Services.Core.AuthService.Login(name, password);
            
            return success;
        }
        
        public bool Login(string token)
        {
            if (!Initialized) 
                return false;
            
            var result = Services.Core.AuthService.Login(token);
            
            return result;
        }
        
        public void Logout()
        {
            if (!Initialized) return;
            
            Services.Core.AuthService.Logout();
        }
    }
}