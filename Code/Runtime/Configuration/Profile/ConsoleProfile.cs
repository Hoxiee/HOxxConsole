using System;
using System.Collections.Generic;
using HOxxConsole.CommandDSL.Access;
using HOxxConsole.Console;
using HOxxConsole.Exceptions;
using HOxxConsole.Helpers;
using HOxxConsole.Input;
using HOxxConsole.Input.Shortcuts;
using HOxxConsole.Workflow.Events;
using UnityEngine;

namespace HOxxConsole.Configuration
{
    [CreateAssetMenu(
        menuName = Constants.Menu.CONFIG + Constants.Menu.Config.PROFILE, 
        fileName = Constants.Menu.Config.PROFILE, 
        order = Constants.Menu.Order.CONFIGURATION)]
    public sealed class ConsoleProfile : ScriptableObject, IConsoleProfile
    {
        #region Contants (Default values)
        
        internal const CommandAccessLevel INITIAL_COMMAND_ACCESS = CommandAccessLevel.Functional;
        internal const CommandAccessLevel MAX_COMMAND_ACCESS = CommandAccessLevel.Super;
        
        internal const DebugLogCategory LOGGING = DebugLogCategory.All ^ DebugLogCategory.GenEventSystem;
        
        #endregion
        
        #region IConsoleProfileConfig Inspector
        
        [SerializeField] private string _id;
        [SerializeField] private string _displayName;
        [SerializeField] private string _password;
        
        [Header("Security")]
        [SerializeField] private CommandAccessLevel _initialCommandAccess = INITIAL_COMMAND_ACCESS;
        [SerializeField] private CommandAccessLevel _maxCommandAccess = MAX_COMMAND_ACCESS;
        
        [Header("Logging")]
        [SerializeField] private DebugLogCategory _logging = LOGGING;
        
        [Header("Elements")]
        [SerializeField] private ConsoleTabEntry[] _tabs;
        
        [Header("Input")]
        [SerializeField] private Shortcut[] _shortcuts = GetDefaultShortcuts();
        
        [Header("Custom")]
        [SerializeField] private IConsoleProfileExtension[] _extensions;
        
        #endregion
        
        #region IConsoleProfileConfig Getters Implementation
        
        public string Id => _id;
        public string DisplayName => _displayName;
        public string Password => _password;
        
        public CommandAccessLevel InitialCommandAccess 
            => _initialCommandAccess;
        
        public CommandAccessLevel MaxCommandAccess
            => _maxCommandAccess;
        
        public DebugLogCategory Logging
            => _logging;
        
        public IReadOnlyList<ConsoleTabEntry> Tabs 
            => _tabs;
        
        #endregion
        
        #region IConsoleProfileConfig Methods Implementation
        
        public T Ex<T>() 
            where T : IConsoleProfileExtension
        {
            foreach (var ex in _extensions)
            {
                return (T)ex;
            }
            
            throw new ConsoleProfileExtensionNotFoundException(typeof(T));
        }

        public string GetAccessToken()
        {
            return 
                ConsoleSecurityHelper.GetSavedSessionToken() ??
                ConsoleSecurityHelper.GetTokenFromCredentials(Id, Password);
        }

        public IReadOnlyList<Shortcut> GetAllShortcuts()
        {
            var shortcuts = PopulateShortcutList(_shortcuts);
            
            return shortcuts;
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
        
        #region Helpers
        
        internal static Shortcut[] GetDefaultShortcuts()
        {
            return new[]
            {
                ShortcutFactory.Command("cmd:quit", KeyboardModifiers.CtrlShift, KeyboardKey.Q, "quit"),
                ShortcutFactory.Command("cmd:pause", KeyboardModifiers.CtrlShift, KeyboardKey.P, "toggle-pause"),
            };
        }
        
        internal static List<Shortcut> PopulateShortcutList(IReadOnlyList<Shortcut> shortcuts)
        {
            var result = new List<Shortcut>(shortcuts.Count + 1)
            {
                ShortcutFactory.GlobalEvent<ToggleConsoleRequest>("evt:toggle-console", KeyboardKey.Backquote)
            };
            result.AddRange(shortcuts);
            
            return result;
        }

        #endregion
    }
}