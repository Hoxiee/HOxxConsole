using System;
using System.ComponentModel;
using HOxxConsole.Events;
using UnityEngine;

namespace HOxxConsole.Input.Shortcuts.Actions
{
    [Serializable]
    [Category("")]
    [DisplayName("Global Event")]
    internal sealed class GlobalEventAction : IShortcutAction
    {
        [SerializeReference] private IEventObject _event;
        
        public GlobalEventAction()
        {
        }
        
        public GlobalEventAction(IEventObject @event)
        {
            _event = @event;
        }
        
        public void Execute(IEventBus eventBus)
        {
            eventBus.Fire(_event);
        }
    }
}