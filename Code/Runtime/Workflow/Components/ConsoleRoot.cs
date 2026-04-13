using System;
using System.Collections;
using HOxxConsole.Console;
using UnityEngine;

namespace HOxxConsole.Workflow.Components
{
#if !HOXXCONSOLE_DEV
    [AddComponentMenu("")]
#endif
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ConsolePlayModeRestartListener))]
    internal sealed class ConsoleRoot : MonoBehaviour, ICoroutineRunner, IDisposable
    {
        [Header("Containers")]
        [SerializeField] private RectTransform _mainContainer;
        [SerializeField] private RectTransform _headUpContainer;
        [SerializeField] private RectTransform _toolsContainer;
        
        [Header("Prefabs")]
        [SerializeField] private ConsoleWindow _window;
        
        public RectTransform MainContainer => _mainContainer;
        public RectTransform HeadUpContainer => _headUpContainer;
        public RectTransform ToolsContainer => _toolsContainer;
        
        private IConsoleHost _host;
        
        private bool _initialized;
        
        private void Awake()
        {
            name = Constants.ROOT_OBJECT_NAME;
        }
        
        public ConsoleWindow Initialize(IConsoleHost host)
        {
            if (_initialized)
            {
                return FindAnyObjectByType<ConsoleWindow>();
            }
            
            _host = host;
            
            var window = Instantiate(_window, MainContainer, false);
            window.name = _window.name;
            window.Initialize(_host, _host.Profile.Tabs, _host.Config.StartMaximized);
            
            _initialized = true;
            
            return window;
        }
        
        public void Dispose()
        {
            _window?.Dispose();
        }
        
        private void Update()
        {
            if (!_initialized) return;
            
            if (_host.Config.EnableShortcuts)
            {
                _host.CoreServices.InputProvider.Tick();
                _host.CoreServices.ShortcutListener.Tick();
            }
        }
        
        void ICoroutineRunner.StartCoroutine(IEnumerator coroutine)
        {
            base.StartCoroutine(coroutine);
        }
        
        void ICoroutineRunner.StopAllCoroutines()
        {
            base.StopAllCoroutines();
        }
    }
}