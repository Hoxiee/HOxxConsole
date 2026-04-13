using System.Reflection;
using HOxxConsole.CommandDSL.Access;
using HOxxConsole.Helpers;

namespace HOxxConsole.Security.Auth
{
    [Obfuscation]
    public sealed class ConsoleAuthService : IConsoleAuthService
    {
        private readonly ICommandAccessService _commandAccessService;
        
        public ConsoleAuthService(ICommandAccessService commandAccessService)
        {
            _commandAccessService = commandAccessService;
        }
        
        // TODO: Прокидывать унифицированный токен в сервис доступа для команд.
        
        public bool Login(string id, string password)
        {
            var token = ConsoleSecurityHelper.GetTokenFromCredentials(id, password);
            
            return _commandAccessService.Login(token);
        }

        public bool Login(string token)
        {
            return _commandAccessService.Login(token);
        }

        public void Logout()
        {
            _commandAccessService.Logout();
        }
    }
}