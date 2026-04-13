namespace HOxxConsole.Exceptions
{
    public class ConsoleModuleNotFoundException : ConsoleException
    {
        public readonly string ModuleName;
        
        public ConsoleModuleNotFoundException(string moduleName)
        {
            ModuleName = moduleName;
        }
    }
}