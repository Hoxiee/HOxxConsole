namespace HOxxConsole.Commands.Access
{
    public interface ICommandAccess
    {
        CommandCallLevel GetCurrentCallLevel();
        void SetCallLevel(CommandCallLevel level);
        bool CheckAccess(CommandCallLevel level);
    }
}