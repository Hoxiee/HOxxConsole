namespace HOxxConsole.Commands.Execution
{
    public interface ICommandExecutor
    {
        CommandCallOperation ExecuteCommand(string rawCommand);
        CommandCallOperation[] ExecuteCommands(string rawCommand);
        CommandCallOperation ExecuteCommand(CommandData command, object[] args);
    }
}