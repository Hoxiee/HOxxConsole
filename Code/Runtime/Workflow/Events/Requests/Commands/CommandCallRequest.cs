using HOxxConsole.Events;

namespace HOxxConsole.Workflow.Events
{
    public struct CommandCallRequest : IEventObject
    {
        public readonly string Command;
        
        public CommandCallRequest(string command) : this()
        {
            Command = command;
        }
    }
}