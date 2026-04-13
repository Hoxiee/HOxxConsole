using System;
using System.Reflection;

namespace HOxxConsole.CommandDSL.Access
{
    [Obfuscation]
    public interface ICommandAccessService
    {
        event Action<CommandAccessLevel> AccessLevelChanged;
        
        CommandAccessLevel AccessLevel { get; }
        
        bool Login(string token);
        void Logout();
        
        bool HasAccess(CommandAccessLevel required);
    }
}