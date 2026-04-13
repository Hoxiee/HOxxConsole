using HOxxConsole.Console.Settings;
using HOxxConsole.Workflow;
using UnityEngine;

#if UNITY_EDITOR
using System.Reflection;
using UnityEditor;
#endif

namespace HOxxConsole.Console
{
    [RequireComponent(typeof(ConsoleTabDef))]
    public abstract class ConsoleTab : MonoBehaviour
    {
        public bool Initialized { get; private set; }
        public bool NewerShown { get; private set; } = true;
        
        public void Initialize(IConsoleHost host, ConsoleTabConfig config)
        {
            if (Initialized) return;
            
            if (this is IConsoleTabSettings tabSettings && config != null)
            {
                tabSettings.Config = config;
            }
            
            OnInitialize(host);
            
            Initialized = true;
        }

        public void Show(bool show = true)
        {
            if (!Initialized) return;
            
            if (show)
            {
                if (NewerShown)
                {
                    OnShowFirstTime();

                    NewerShown = false;
                }
                
                OnShow();
            }
            else
            {
                OnHide();
            }
        }

        public void Select(bool select = true)
        {
            if (!Initialized) return;
            
            if (select)
            {
                OnSelected();
            }
            else
            {
                OnDeselected();
            }
            
            Show(select);
        }
        
        /// <summary>
        /// Called on initial initiation at the time the tab is added.
        /// </summary>
        protected abstract void OnInitialize(IConsoleHost host);
        
        /// <summary>
        /// Called out when showing for the first time.
        /// </summary>
        protected abstract void OnShowFirstTime();
        
        /// <summary>
        /// Called at every show. (Includes opening the console)
        /// </summary>
        protected abstract void OnShow();
        
        /// <summary>
        /// Called at every hide. (Includes closing the console)
        /// </summary>
        protected abstract void OnHide();
        
        /// <summary>
        /// Called when switching to the tab
        /// </summary>
        protected abstract void OnSelected();
        
        /// <summary>
        /// Called when switching from the tab
        /// </summary>
        protected abstract void OnDeselected();

#if UNITY_EDITOR
        private ConsoleTabDef _def;
        private ConsoleTabDataAttribute _attr;
        private SerializedObject _defSo;
        private void OnValidate()
        {
            if (_def && _def.gameObject != gameObject) _def = null;
            
            if (!_def) _def = GetComponent<ConsoleTabDef>();
            if (!_def) return;
            
            if (_attr == null) _attr = GetType().GetCustomAttribute<ConsoleTabDataAttribute>();
            if (_attr == null) return;
            
            if (_def.Key == _attr.Key) return;
            
            if (_defSo == null) _defSo = new SerializedObject(_def);
            
            _defSo.Update();
            _defSo.FindProperty("_configuration.Key").stringValue = _attr.Key;
            _defSo.FindProperty("_configuration.DisplayName").stringValue = _attr.Key;
            _defSo.ApplyModifiedPropertiesWithoutUndo();
        }
#endif
    }
}