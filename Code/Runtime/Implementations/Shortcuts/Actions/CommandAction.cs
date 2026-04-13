using System;
using System.ComponentModel;
using HOxxConsole.Events;
using HOxxConsole.Input.Shortcuts;
using HOxxConsole.Workflow.Events;
using UnityEngine;

namespace HOxxConsole.Implementations.Shortcuts.Actions
{
    [Serializable]
    [Category("")]
    [DisplayName("Command")]
    internal sealed class CommandAction : IShortcutAction
    {
        [SerializeField] private string _command;
        
        public CommandAction()
        {
        }
        
        public CommandAction(string command)
        {
            _command = command;
        }
        
        public void Execute(IEventBus eventBus)
        {
            eventBus.Fire(new CommandCallRequest(_command));
        }
        
        public static implicit operator string(CommandAction action)
        {
            return action._command;
        }
        
        public static implicit operator CommandAction(string action)
        {
            return new CommandAction(action);
        }
    }
}