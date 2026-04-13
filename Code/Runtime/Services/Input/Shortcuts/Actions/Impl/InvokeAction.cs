using System;
using System.ComponentModel;
using HOxxConsole.Events;
using UnityEngine;
using UnityEngine.Events;

namespace HOxxConsole.Input.Shortcuts.Actions
{
    [Serializable]
    [Category("")]
    [DisplayName("Invoke")]
    internal sealed class InvokeAction : IShortcutAction
    {
        [SerializeField] private UnityEvent _event;
        
        private Action _action;
        
        public InvokeAction()
        {
        }
        
        public InvokeAction(Action action)
        {
            _action = action;
        }
        
        public void Execute(IEventBus eventBus)
        {
            _action?.Invoke();
            _event?.Invoke();
        }
    }
}