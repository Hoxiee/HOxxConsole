using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HOxxConsole.DataTypes;
using HOxxConsole.Exceptions;
using HOxxConsole.Helpers;
using NiGames.Essentials;
using UnityEngine;

namespace HOxxConsole.Configuration
{
    [CreateAssetMenu(
        menuName = Constants.Menu.CONFIG + Constants.Menu.Config.CONFIG, 
        fileName = Constants.Menu.Config.CONFIG, 
        order = Constants.Menu.Order.CONFIGURATION)]
    public sealed class ConsoleConfig : ScriptableObject, IConsoleConfig
    {
        #region Contants (Default values)
        
        internal const bool ENABLE_SHORTCUTS = true;
        internal const bool COLLECT_GARBAGE_AFTER_STARTUP = true;
        internal const bool HIDE_IN_HIERARCHY = false;
        internal const bool STAY_LOGGING_IN = false;
        
        internal const bool START_MAXIMIZED = false;
        internal const float BACKGROUND_ALPHA = 1f;
        internal const bool AUTO_SHOW_CURSOR = true;
        internal const bool AUTO_GEN_EVENT_SYSTEM = true;
        internal const EventSystemType GEN_EVENT_SYSTEM_TYPE = 
#if ENABLE_INPUT_SYSTEM
            EventSystemType.NewInputSystem;

#else
            EventSystemType.LegacyInputSystem;
#endif
        
        #endregion
        
        #region Cache Fields
        
        private List<IConsoleProfile> _profilesCache;
        
        #endregion
        
        #region IConsoleConfig Inspector
        
        [Header("About")]
        [SerializeField, TextArea] private string _description;
        
        [Header("System")]
        [SerializeField] private bool _enableShortcuts = ENABLE_SHORTCUTS;
        [SerializeField] private bool _collectGarbageAfterStartup = COLLECT_GARBAGE_AFTER_STARTUP;
        [SerializeField] private bool _hideInHierarchy = HIDE_IN_HIERARCHY;
        
        [Space]
        [SerializeField] private bool _stayLoggingIn = STAY_LOGGING_IN;
        [SerializeField] private Impl<IConsoleProfile>[] _profiles;
        
        [Header("UI")]
        [SerializeField] private bool _startMaximized = START_MAXIMIZED;
        [SerializeField] private float _backgroundAlpha = BACKGROUND_ALPHA;
        
        [Space]
        [SerializeField] private bool _autoShowCursor = AUTO_SHOW_CURSOR;
        [SerializeField] private bool _autoGenEventSystem = AUTO_GEN_EVENT_SYSTEM;
        [SerializeField] private EventSystemType _genEventSystemType = GEN_EVENT_SYSTEM_TYPE;
        
        [Header("Logging")]
        [ColorUsage(false)]
        [SerializeField] private Color _categoryLogColor = new Color(0, 255, 255);
        
        [Header("Custom")]
        [SerializeReference] private IConsoleProfileExtension[] _extensions;
        
        #endregion
        
        #region IConsoleConfig Getters Implementation
        
        public string Description
            => _description;
        
        public bool EnableShortcuts
            => _enableShortcuts;
        
        public bool CollectGarbageAfterStartup 
            => _collectGarbageAfterStartup;
        
        public bool HideInHierarchy 
            => _hideInHierarchy;

        public bool StayLoggingIn 
            => _stayLoggingIn;

        public IReadOnlyList<IConsoleProfile> Profiles
            => _profilesCache ??= _profiles.Select(t => t.Value).ToList();
        
        public bool StartMaximized 
            => _startMaximized;
        
        public float BackgroundAlpha 
            => _backgroundAlpha;
        
        public bool AutoShowCursor 
            => _autoShowCursor;
        
        public bool AutoGenEventSystem 
            => _autoGenEventSystem;
        
        public EventSystemType GenEventSystemType 
            => _genEventSystemType;
        
        public ColorHex CategoryLogColor
            => _categoryLogColor;

        #endregion
        
        #region IConsoleConfig Methods Implementation
        
        public T Ex<T>() 
            where T : IConsoleConfigExtension
        {
            foreach (var ex in _extensions)
            {
                return (T)ex;
            }
            
            throw new ConsoleConfigExtensionNotFoundException(typeof(T));
        }
        
        public IConsoleProfile GetDefaultProfile()
        {
            return GetOrCreateDefaultProfile(Profiles);
        }
        
        [Obfuscation]
        public bool TryGetProfile(string token, out IConsoleProfile profile)
        {
            return TryGetProfileInternal(Profiles, token, out profile);
        }
        
        #endregion
        
        #region Helpers
        
        [Obfuscation]
        internal static IConsoleProfile GetOrCreateDefaultProfile(IReadOnlyList<IConsoleProfile> profiles)
        {
            var profile = profiles.FirstOrDefault(t => string.IsNullOrEmpty(t.Password));
            
            if (profile == null)
            {
                Debug.LogWarning($"[{Constants.CONSOLE_NAME}] It is necessary to have at least one profile without password in the config");
                
                profile = CreateInstance<ConsoleProfile>();
            }
            
            return profile;
        }
        
        [Obfuscation]
        internal static bool TryGetProfileInternal(IReadOnlyList<IConsoleProfile> profiles, string token, 
            out IConsoleProfile profile)
        {
            profile = null;
            
            if (string.IsNullOrEmpty(token))
                return false;
            
            foreach (var prof in profiles)
            {
                var profToken = ConsoleSecurityHelper.GetTokenFromCredentials(prof.Id, prof.Password);
                
                if (profToken == token)
                {
                    profile = prof;
                    return true;
                }
            }
            
            return false;
        }

        #endregion
    }
}