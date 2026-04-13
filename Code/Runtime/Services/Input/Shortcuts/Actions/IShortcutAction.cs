using HOxxConsole.Events;

namespace HOxxConsole.Input.Shortcuts
{
    public interface IShortcutAction
    {
        // TODO: Remove dependency on IEventBus, move GlobalEventAction outside this service (in Console.Implementations)
        void Execute(IEventBus eventBus);
    }
}