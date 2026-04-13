using System.Reflection;

namespace HOxxConsole.Security.Auth
{
    [Obfuscation]
    internal interface IConsoleAuthService
    {
        bool Login(string id, string password);
        bool Login(string token);
        void Logout();
    }
}