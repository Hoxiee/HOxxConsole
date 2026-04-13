namespace HOxxConsole.CommandDSL.Command
{
    public interface ICommand
    {
        object Execute(string[] args);
    }
}