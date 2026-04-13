using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Security;

namespace HOxxConsole.CommandDSL.Access
{
    [Obfuscation]
    public sealed class LocalAccessService : ICommandAccessService
    {
        public event Action<CommandAccessLevel> AccessLevelChanged;
        
        public CommandAccessLevel AccessLevel { get; private set; }
        
        private CommandAccessLevel _initialAccessLevel;
        
        private readonly Dictionary<string, CommandAccessLevel> _accessLevels;
        
        public LocalAccessService(Dictionary<string, CommandAccessLevel> accessLevels)
        {
            _accessLevels = accessLevels;
        }

        public bool Login(string token)
        {
            if (!_accessLevels.TryGetValue(token, out var access)) 
                return false;
            
            AccessLevel = access;
            AccessLevelChanged?.Invoke(AccessLevel);
            
            return true;
        }

        public void Logout()
        {
            if (AccessLevel == CommandAccessLevel.Functional) 
                return;
            
            AccessLevel = CommandAccessLevel.Functional;
            AccessLevelChanged?.Invoke(AccessLevel);
        }

        public bool HasAccess(CommandAccessLevel required)
        {
            return (AccessLevel & required) == required;
        }
    }
}