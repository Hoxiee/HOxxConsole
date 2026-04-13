using HOxxConsole.Events;

namespace HOxxConsole.Workflow.Events
{
    public struct ShowConsoleRequest : IEventObject
    {
        public readonly bool Show;
        
        public ShowConsoleRequest(bool show)
        {
            Show = show;
        }
    }
}