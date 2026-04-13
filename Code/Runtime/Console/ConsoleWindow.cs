using System;
using System.Collections.Generic;
using System.Linq;
using HOxxConsole.UI.Window;
using HOxxConsole.Workflow;
using HOxxConsole.Workflow.Events;
using UnityEngine;
using UnityEngine.UI;

namespace HOxxConsole.Console
{
#if !HOXXCONSOLE_DEV
    [AddComponentMenu("")]
#endif
    [DisallowMultipleComponent]
    internal sealed class ConsoleWindow : BaseWindow
    {
        [SerializeField] private Toggle _showSidePanelToggle;
        
        [SerializeField] private PrefabsData _prefabs;
        [SerializeField] private ContainersData _containers;
        [SerializeField] private AnimationData _animation;
        
        public event Action<ConsoleTab> SelectedTabChanged;
        
        public bool IsSidePanelVisible { get; private set; }
        
        private readonly Dictionary<string, (ConsoleTab Tab, ConsoleTabDef Def, ConsoleTabButton Btn)> _tabs = new();

        private IConsoleHost _host;
        private string _selectedTabKey;
        private ConsoleTab _selectedTabInstance;

        public void Initialize(IConsoleHost host, IReadOnlyList<ConsoleTabEntry> tabs, bool startMaximized)
        {
            _host = host;
            
            if (startMaximized)
            {
                MaximizeWindow(true, true);
            }
            
            foreach (var entry in tabs)
            {
                AddTab(entry);
            }
            
            var eventBus = host.Services.Core.EventBus;
            
            eventBus.Subscribe<ShowConsoleRequest>(args => ShowWindow(args.Show));
            eventBus.Subscribe<ToggleConsoleRequest>(() => ShowWindow(!IsVisible));
        }

        public override void Dispose()
        {
            
        }

        protected override void OnShowFirstTime()
        {
            _showSidePanelToggle.onValueChanged.AddListener(v => ShowSidePanel(v));
            
            SelectTab(_tabs.Keys.First(), true);
        }

        protected override void OnShow()
        {
            if (_selectedTabInstance)
            {
                _selectedTabInstance.Show();
            }
        }
        
        protected override void OnHide()
        {
            if (_selectedTabInstance)
            {
                _selectedTabInstance.Show(false);
            }
        }
        
        protected override void OnChangeContent()
        {
            if (_selectedTabInstance)
            {
                _selectedTabInstance.Select();
            }
        }
        
        public void AddTab(ConsoleTabEntry entry)
        {
            var tab = Instantiate(entry.Tab, _containers.TabsContent, false);
            var def = tab.GetComponent<ConsoleTabDef>();
            
            var btn = def.Configuration.ButtonLocation switch
            {
                ConsoleTabDef.ConsoleTabButtonLocation.Header => Instantiate(_prefabs.HeaderButtonPrefab)
                    .Attach(_containers.HeaderButtonContainer),
                ConsoleTabDef.ConsoleTabButtonLocation.SidePanel => Instantiate(_prefabs.SidePanelButtonPrefab)
                    .Attach(_containers.SidePanelButtonContainer),
                ConsoleTabDef.ConsoleTabButtonLocation.MoreMenu => Instantiate(_prefabs.MoreMenuButtonPrefab)
                    .Attach(_containers.MoreMenuButtonContainer),
                _ => null
            };
            
            if (btn)
            {
                btn.Initialize(def.Key, def.Configuration.Icon);
                btn.OnClick += key => SelectTab(key);
            }
            
            AppendContent(def.Content, def.HeaderLeft, def.HeaderRight, def.BottomBar); 
            
            tab.Initialize(_host, entry.Config);
            
            _tabs.Add(def.Key, (tab, def, btn));
        }
        
        public void RemoveTab(string key)
        {
            
        }
        
        public void SelectTab(string key, bool instant = false)
        {
            if (_selectedTabKey == key) return;
            if (!_tabs.TryGetValue(key, out var tab)) return;
            
            ChangeContent(tab.Def.Content, tab.Def.HeaderLeft, tab.Def.HeaderRight, tab.Def.BottomBar, tab.Def.DisplayName, instant: instant);
            
            if (!string.IsNullOrEmpty(_selectedTabKey) && _tabs.TryGetValue(_selectedTabKey, out var prevTab))
            {
                prevTab.Tab.gameObject.SetActive(false);
                prevTab.Btn.SetSelected(false);
                prevTab.Tab.Select(false);
            }
            
            tab.Tab.gameObject.SetActive(true);
            tab.Btn.SetSelected(true);
            
            SelectedTabChanged?.Invoke(tab.Tab);
            
            _selectedTabKey = key;
            _selectedTabInstance = tab.Tab;
        }
        
        public bool ContainsTab(string key)
        {
            return _tabs.ContainsKey(key);
        }
        
        public ConsoleTab GetTab(string key)
        {
            return _tabs.TryGetValue(key, out var tab) ? tab.Tab : null;
        }
        
        public T GetTab<T>(string key) where T : ConsoleTab
        {
            return _tabs.TryGetValue(key, out var tab) ? tab.Tab as T : null;
        }
        
        public void ShowSidePanel(bool show = true, bool instant = false)
        {
            IsSidePanelVisible = ShowContentAnimated(IsSidePanelVisible, gameObject, 
                _animation.ShowSidePanelClip, _animation.HideSidePanelClip, show, instant);
        }
        
        [Serializable]
        private struct AnimationData
        {
            public AnimationClip ShowSidePanelClip;
            public AnimationClip HideSidePanelClip;
        }
        
        [Serializable]
        private struct PrefabsData
        {
            [Header("Button")]
            public ConsoleTabButton HeaderButtonPrefab;
            public ConsoleTabButton SidePanelButtonPrefab;
            public ConsoleTabButton MoreMenuButtonPrefab;
        }

        [Serializable]
        private struct ContainersData
        {
            public RectTransform TabsContent;
            
            [Header("Button")]
            public RectTransform HeaderButtonContainer;
            public RectTransform SidePanelButtonContainer;
            public RectTransform MoreMenuButtonContainer;
        }
    }
}