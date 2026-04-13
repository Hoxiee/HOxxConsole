using System;
using HOxxConsole.Configuration;
using HOxxConsole.Console;
using HOxxConsole.Console.Settings;
using HOxxConsole.Implementations.ConsoleTabs.UnityConsole;
using HOxxConsole.Workflow;
using JetBrains.Annotations;
using UnityEngine;

namespace HOxxConsole.Implementations.ConsoleTabs.UnityConsole
{
    public abstract class ConsoleTab<TAPI, TConfig> : MonoBehaviour
    {
        
    }
    
    public sealed class UnityConsoleTab : ConsoleTab<TabAPI, TabConfig>
    {
        
    }
    
    [ConsoleTabData("console:unity-console", null)]
    public sealed class UnityConsoleTab : ConsoleTab, IConsoleTabSettings
    {
        [SerializeField] private UnityConsoleView _view;
        
        public TabAPI API { get; private set; }
        public ConsoleTabConfig Config { get; set; }
        
        protected override void OnInitialize(IConsoleHost host)
        {
            API = new TabAPI(this);
            
            _view.Initialize(API.Config);
            
            Debug.developerConsoleEnabled = API.Config.EnableUnityConsoleInBuild;
        }
        
        protected override void OnShowFirstTime()
        {
        }

        protected override void OnShow()
        {
            _view.OnShow();
        }

        protected override void OnHide()
        {
            _view.OnHide();
        }

        protected override void OnSelected()
        {
            _view.OnSelectTab();
        }

        protected override void OnDeselected()
        {
            _view.OnDeselectTab();
        }

        [PublicAPI]
        public readonly struct TabAPI
        {
            public bool Valid => (bool) TabInstance;
            
            internal UnityConsoleTab TabInstance { get; }
            internal TabConfig Config => (TabConfig)TabInstance?.Config;
            
            public TabAPI(UnityConsoleTab tab)
            {
                TabInstance = tab;
            }
            
            // API methods here.
            
            
        }
        
        [Serializable]
        public sealed class TabConfig : ConsoleTabConfig, IConsoleConfigExtension
        {
            [Tooltip("If active, clearing the console also clears the console in the Unity editor")]
            [SerializeField] private bool _syncCleanupWithUnityConsole;
            
            [Tooltip("Enables or disables the built-in unity console in the build")]
            [SerializeField] private bool _enableUnityConsoleInBuild;

            [Header("Visual")]
            [SerializeField] private bool _enableTwoLogLine;
            [SerializeField] private bool _richTextEnabled = true;
            [SerializeField] private bool _collapseEntries = true;

            [Header("Visual - Icons")]
            [SerializeField] private Sprite _infoIcon;
            [SerializeField] private Sprite _warnIcon;
            [SerializeField] private Sprite _errorIcon;
            
            public bool SyncCleanupWithUnityConsole => _syncCleanupWithUnityConsole;
            public bool EnableUnityConsoleInBuild => _enableUnityConsoleInBuild;
            
            public bool EnableTwoLogLine => _enableTwoLogLine;
            public bool RichTextEnabled => _richTextEnabled;
            public bool CollapseEntries => _collapseEntries;
            
            public Sprite InfoIcon => _infoIcon;
            public Sprite WarnIcon => _warnIcon;
            public Sprite ErrorIcon => _errorIcon;
        }
    }
}

namespace HOxxConsole
{
    public sealed partial class ConsoleTabContainer
    {
        private UnityConsoleTab.TabAPI _unityConsole;
        public UnityConsoleTab.TabAPI UnityConsole
        {
            get
            {
                if (_unityConsole.Valid) return _unityConsole;
                
                var key = ConsoleTabHelper.GetTabKey<UnityConsoleTab>();
                
                if (_console.ContainsTab(key))
                {
                    _unityConsole = _console.GetTab<UnityConsoleTab>(key).API;
                }
                
                return _unityConsole;
            }
        }
    }
}