using System;
using System.Collections.Generic;
using HOxxConsole.CommandDSL.Access;
using HOxxConsole.Console;
using HOxxConsole.Helpers;
using HOxxConsole.Input.Shortcuts;
using NiGames.Essentials;
using UnityEngine;

namespace HOxxConsole.Configuration
{
    [CreateAssetMenu(
        menuName = Constants.Menu.CONFIG + Constants.Menu.Config.PROFILE + " (Override)", 
        fileName = Constants.Menu.Config.PROFILE + " (Override)", 
        order = Constants.Menu.Order.CONFIGURATION)]
    public sealed class ConsoleProfileOverride : ScriptableObject, IConsoleProfile
    {
        [SerializeField] private ConsoleProfile _source;
        
        #region IConsoleProfileConfig Inspector
        
        [Space]
        [SerializeField] private string _id;
        [SerializeField] private string _displayName;
        [SerializeField] private string _password;
        
        [Header("Security")]
        [SerializeField] private Optional<CommandAccessLevel> _initialCommandAccess = ConsoleProfile.INITIAL_COMMAND_ACCESS;
        [SerializeField] private Optional<CommandAccessLevel> _maxCommandAccess = ConsoleProfile.MAX_COMMAND_ACCESS;
        
        [Header("Logging")]
        [SerializeField] private Optional<DebugLogCategory> _logging = ConsoleProfile.LOGGING;
        
        [Header("Elements")]
        [SerializeField] private Optional<ConsoleTabEntry[]> _tabs;
        
        [Header("Input")]
        [SerializeField] private Optional<Shortcut[]> _shortcuts = ConsoleProfile.GetDefaultShortcuts();
        
        #endregion
        
        #region IConsoleProfileConfig Getters Implementation
        
        public string Id => _id;
        public string DisplayName => _displayName;
        public string Password => _password;
        
        public CommandAccessLevel InitialCommandAccess 
            => _initialCommandAccess.GetValueOrDefault(_source.InitialCommandAccess);
        
        public CommandAccessLevel MaxCommandAccess
            => _maxCommandAccess.GetValueOrDefault(_source.MaxCommandAccess);
        
        public DebugLogCategory Logging 
            => _logging.GetValueOrDefault(_source.Logging);
        
        public IReadOnlyList<ConsoleTabEntry> Tabs 
            => _tabs.HasValue ? _tabs.Value : _source.Tabs;
        
        #endregion
        
        #region IConsoleProfileConfig Methods Implementation
        
        public T Ex<T>() 
            where T : IConsoleProfileExtension
        {
            return _source.Ex<T>();
        }
        
        public string GetAccessToken()
        {
            return 
                ConsoleSecurityHelper.GetSavedSessionToken() ??
                ConsoleSecurityHelper.GetTokenFromCredentials(Id, Password);
        }

        public IReadOnlyList<Shortcut> GetAllShortcuts()
        {
            if (!_shortcuts.HasValue)
                return _source.GetAllShortcuts();
            
            return ConsoleProfile.PopulateShortcutList(_shortcuts.Value);
        }

        #endregion

        #region IEqualityComparer Implementation

        public bool Equals(IConsoleProfile x, IConsoleProfile y)
        {
            if (ReferenceEquals(x, y)) return true;
            if (x is null) return false;
            if (y is null) return false;
            if (x.GetType() != y.GetType()) return false;
            return x.Id == y.Id && x.DisplayName == y.DisplayName && x.Password == y.Password && x.InitialCommandAccess == y.InitialCommandAccess && x.MaxCommandAccess == y.MaxCommandAccess && x.Logging == y.Logging && Equals(x.Tabs, y.Tabs);
        }

        public int GetHashCode(IConsoleProfile obj)
        {
            return HashCode.Combine(obj.Id, obj.DisplayName, obj.Password, (int)obj.InitialCommandAccess, (int)obj.MaxCommandAccess, (int)obj.Logging, obj.Tabs);
        }

        #endregion
    }
}