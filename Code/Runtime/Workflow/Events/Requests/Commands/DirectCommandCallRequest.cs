using HOxxConsole.Events;

namespace HOxxConsole.Workflow.Events
{
    public struct DirectCommandCallRequest : IEventObject
    {
        public readonly string Command;
        public readonly object[] Args;

        public DirectCommandCallRequest(string command) : this()
        {
            Command = command;
        }

        public DirectCommandCallRequest(string command, object[] args) : this()
        {
            Command = command;
            Args = args;
        }
    }
}