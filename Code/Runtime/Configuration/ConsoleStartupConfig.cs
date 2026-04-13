using System;
using NiGames.Essentials;
using UnityEngine;

namespace HOxxConsole.Configuration
{
#if HOXXCONSOLE_DEV
    [CreateAssetMenu(
        menuName = Constants.Menu.INTERNAL + Constants.Menu.Config.STARTUP, 
        fileName = Constants.Menu.Config.STARTUP, 
        order = Constants.Menu.Order.INTERNAL)]
#endif
    internal sealed class ConsoleStartupConfig : ScriptableObject
    {
        [SerializeField] private StartupMode _startupMode = StartupMode.Automatic;
        
        [Space]
        [SerializeField] private PlatformData _config;
        
        private IConsoleConfig _currentConfig;
        
        /// <remarks>Setter only for Editor!</remarks>
        public StartupMode StartupMode
        {
            get => _startupMode;
#if UNITY_EDITOR
            internal set => _startupMode = value;
#endif
        }
        
        public IConsoleConfig GetConfigForTargetPlatform()
        {
            return _currentConfig ??= _config.GetConfig();
        }
        
        [Serializable]
        private struct PlatformData
        {
            [SerializeField] private PlatformOverrideData _default;
            
            [Space]
            [SerializeField] private Optional<PlatformOverrideData> _editor;
            [SerializeField] private Optional<PlatformOverrideData> _windows;
            [SerializeField] private Optional<PlatformOverrideData> _osx;
            [SerializeField] private Optional<PlatformOverrideData> _linux;
            [SerializeField] private Optional<PlatformOverrideData> _webgl;
            [SerializeField] private Optional<PlatformOverrideData> _android;
            [SerializeField] private Optional<PlatformOverrideData> _ios;
            
            public IConsoleConfig GetConfig()
            {
                var @override =
#if UNITY_EDITOR
                _editor;
#elif UNITY_STANDALONE_WIN
                _windows;
#elif UNITY_STANDALONE_OSX
                _osx;
#elif UNITY_STANDALONE_LINUX
                _linux;
#elif UNITY_WEBGL
                _webgl;
#elif UNITY_ANDROID
                _android;
#elif UNITY_IOS
                _ios;
#else
                default(Optional<PlatformOverrideData>);
#endif
                
                if (!@override.HasValue)
                    return _default.GetConfig() ?? throw new NullReferenceException("Not found any valid config");
                
                var config = @override.Value.GetConfig();
                
                if (config == null)
                    return _default.GetConfig() ?? throw new NullReferenceException("Not found any valid config");
                
                if (!_default.IsValid())
                {
                    Debug.LogWarning("The default config is not set, this may cause an error");
                }
                
                return config;
            }
        }
        
        [Serializable]
        private struct PlatformOverrideData
        {
            [SerializeField] private Impl<IConsoleConfig> _release;
            [SerializeField] private Impl<IConsoleConfig> _dev;
            
            public bool IsValid()
            {
                return _release.IsValid() || _dev.IsValid();
            }
            
            public IConsoleConfig GetConfig()
            {
                if (!IsValid())
                    return null;
                
                var hasDev = _dev.TryGetValue(out var dev);
                var hasRelease = _release.TryGetValue(out var release);
                
                return Debug.isDebugBuild && hasDev 
                    ? dev 
                    : hasRelease 
                        ? release 
                        : null;
            }
        }
    }
}