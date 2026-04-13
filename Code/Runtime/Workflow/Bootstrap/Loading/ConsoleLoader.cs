using HOxxConsole.Configuration;
using HOxxConsole.Helpers;
using HOxxConsole.Workflow.Components;
using NiGames.Essentials;
using UnityEngine;

namespace HOxxConsole.Workflow.Bootstrap.Loading
{
#if HOXXCONSOLE_DEV
    [CreateAssetMenu(
        menuName = Constants.Menu.INTERNAL + Constants.Menu.Internal.LOADER,
        fileName = Constants.Menu.Internal.LOADER,
        order = Constants.Menu.Order.INTERNAL)]
#endif
    [ScriptableObjectSingleton(ResourcesPath = Constants.Resources.Internal.LOADER_PATH)]
    internal sealed class ConsoleLoader : ScriptableObjectSingleton<ConsoleLoader>, IConsoleLoader
    {
        [SerializeField] private ConsoleRoot _root;
        [SerializeField] private ConsoleStartupConfig _startupConfig;
        
        public ConsoleRoot Root => _root;
        public ConsoleStartupConfig StartupConfig => _startupConfig;
        
        #region Auto Loading
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void PreInitialization()
        {
            Instance.PreInitialize();
        }
        
        #endregion
        
        private void PreInitialize()
        {
            var config = _startupConfig.GetConfigForTargetPlatform();
            var sessionToken = ConsoleSecurityHelper.GetSavedSessionToken();
            
            if (!config.TryGetProfile(sessionToken, out var profile))
                return;
            
            ConsoleAPI.PreInitialize(this, config, profile);
            
            if (_startupConfig.StartupMode != StartupMode.Automatic) 
                return;
            
            ConsoleAPI.Initialize();
        }
    }
}