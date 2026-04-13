using HOxxConsole.Configuration;
using HOxxConsole.Console;
using HOxxConsole.Helpers;
using HOxxConsole.Workflow;
using HOxxConsole.Workflow.Bootstrap.Loading;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HOxxConsole
{
    public static partial class ConsoleAPI
    {
        private static IConsoleHost _host;
        private static ConsoleWindow _window;
        
        private static IConsoleLoader _loader;
        private static IConsoleConfig _config;
        private static IConsoleProfile _profile;
        
        internal static void PreInitialize(IConsoleLoader loader, IConsoleConfig config, IConsoleProfile profile)
        {
            _loader = loader;
            _config = config;
            _profile = profile;
            
            _logging = profile.Logging;
            _categoryLogColor = config.CategoryLogColor;
        }
        
        public static void Initialize()
        {
            var root = Object.Instantiate(_loader.Root);
            root.hideFlags = _config.HideInHierarchy ? HideFlags.HideInHierarchy : HideFlags.NotEditable;
            Object.DontDestroyOnLoad(root.gameObject);
            
            if (_config.AutoGenEventSystem)
            {
                SceneManager.sceneLoaded += (_, _) => ConsoleEventSystemHelper.EnsureEventSystem(
                    _config.GenEventSystemType,
                    logging: (_profile.Logging & DebugLogCategory.GenEventSystem) != 0);
            }
            
            var bootstrap = ConsoleHostHelper.CreateBootstrapFromUserCode();
            
            _host = new ConsoleHost(bootstrap, _config, _profile, root);
            _host.Initialize();
            
            var window = root.Initialize(_host);
            Tabs = new ConsoleTabContainer(window);
        }
    }
}