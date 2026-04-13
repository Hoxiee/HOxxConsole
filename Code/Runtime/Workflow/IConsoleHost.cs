using System;
using HOxxConsole.Configuration;

namespace HOxxConsole.Workflow
{
    public interface IConsoleHost : IDisposable
    {
        bool Initialized { get; }
        
        IConsoleConfig Config { get; }
        IConsoleProfile Profile { get; }
        
        IServiceRegistry Services { get; }
        
        ICoroutineRunner CoroutineRunner { get; }
        
        void Initialize();
        new void Dispose();
        
        bool Login(string name, string password);
        bool Login(string token);
        void Logout();
    }
}