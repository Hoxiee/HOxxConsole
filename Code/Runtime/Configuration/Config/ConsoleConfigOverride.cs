using System.Collections.Generic;
using System.Linq;
using HOxxConsole.DataTypes;
using NiGames.Essentials;
using UnityEngine;

namespace HOxxConsole.Configuration
{
    [CreateAssetMenu(
        menuName = Constants.Menu.CONFIG + Constants.Menu.Config.CONFIG + " (Override)", 
        fileName = Constants.Menu.Config.CONFIG + " (Override)", 
        order = Constants.Menu.Order.CONFIGURATION)]
    public sealed class ConsoleConfigOverride : ScriptableObject, IConsoleConfig
    {
        [SerializeField] private ConsoleConfig _source;
        
        #region IConsoleConfig Inspector
        
        [Space]
        [SerializeField, TextArea] private Optional<string> _description;
        
        [Header("System")]
        [SerializeField] private Optional<bool> _enableShortcuts = ConsoleConfig.ENABLE_SHORTCUTS;
        [SerializeField] private Optional<bool> _collectGarbageAfterStartup = ConsoleConfig.COLLECT_GARBAGE_AFTER_STARTUP;
        [SerializeField] private Optional<bool> _hideInHierarchy = ConsoleConfig.HIDE_IN_HIERARCHY;
        
        [Space]
        [SerializeField] private Optional<bool> _stayLoggingIn = ConsoleConfig.STAY_LOGGING_IN;
        [SerializeField] private Optional<Impl<IConsoleProfile>[]> _profiles;
        
        [Header("UI")]
        [SerializeField] private Optional<bool> _startMaximized = ConsoleConfig.START_MAXIMIZED;
        [SerializeField] private Optional<float> _backgroundAlpha = ConsoleConfig.BACKGROUND_ALPHA;
        
        [Space]
        [SerializeField] private Optional<bool> _autoShowCursor = ConsoleConfig.AUTO_SHOW_CURSOR;
        [SerializeField] private Optional<bool> _autoGenEventSystem = ConsoleConfig.AUTO_GEN_EVENT_SYSTEM;
        [SerializeField] private Optional<EventSystemType> _genEventSystemType = ConsoleConfig.GEN_EVENT_SYSTEM_TYPE;
        
        [Header("Logging")]
        [ColorUsage(false)]
        [SerializeField] private Optional<Color> _categoryLogColor = new Color(0, 255, 255);
        
        #endregion
        
        #region IConsoleConfig Getters Implementation
        
        public string Description
            => _description.GetValueOrDefault(_source.Description);
        
        public bool EnableShortcuts
            => _enableShortcuts.GetValueOrDefault(_source.EnableShortcuts);
        
        public bool CollectGarbageAfterStartup 
            => _collectGarbageAfterStartup.GetValueOrDefault(_source.CollectGarbageAfterStartup);
        
        public bool HideInHierarchy 
            => _hideInHierarchy.GetValueOrDefault(_source.HideInHierarchy);
        
        public bool StayLoggingIn
            => _stayLoggingIn.GetValueOrDefault(_source.StayLoggingIn);

        public IReadOnlyList<IConsoleProfile> Profiles
            => _profiles.HasValue ? _profiles.Value.Select(t => t.Value).ToList() : _source.Profiles;

        public bool StartMaximized 
            => _startMaximized.GetValueOrDefault(_source.StartMaximized);
        
        public float BackgroundAlpha 
            => _backgroundAlpha.GetValueOrDefault(_source.BackgroundAlpha);
        
        public bool AutoShowCursor
            => _autoShowCursor.GetValueOrDefault(_source.AutoShowCursor);
        
        public bool AutoGenEventSystem
            => _autoGenEventSystem.GetValueOrDefault(_source.AutoGenEventSystem);
        
        public EventSystemType GenEventSystemType
            => _genEventSystemType.GetValueOrDefault(_source.GenEventSystemType);
        
        public ColorHex CategoryLogColor
            => _categoryLogColor.HasValue ? (ColorHex)_categoryLogColor.Value : _source.CategoryLogColor;
        
        #endregion
        
        #region IConsoleConfig Methods Implementation
        
        public T Ex<T>() 
            where T : IConsoleConfigExtension
        {
            return _source.Ex<T>();
        }
        
        public bool TryGetProfile(string token, out IConsoleProfile profile)
        {
            return ConsoleConfig.TryGetProfileInternal(Profiles, token, out profile);
        }
        
        #endregion
    }
}