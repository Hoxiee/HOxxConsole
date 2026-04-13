namespace HOxxConsole.Commands.Access
{
    public sealed class CommandAccess : ICommandAccess
    {
        private CommandCallLevel _currentCallLevel;
        
        public CommandAccess()
        {
        }
        
        public CommandAccess(CommandCallLevel level)
        {
            _currentCallLevel = level;
        }
        
        public CommandCallLevel GetCurrentCallLevel()
        {
            return _currentCallLevel;
        }
        
        public void SetCallLevel(CommandCallLevel level)
        {
            _currentCallLevel = level;
        }
        
        public bool CheckAccess(CommandCallLevel level)
        {
            return level <= _currentCallLevel;
        }
    }
}