namespace HOxxConsole.Commands.History
{
    public interface ICommandHistory
    {
        int CurrentIndex { get; }
        int Count { get; }
        
        void AddCommandString(string command);
        
        bool HasNextCommand();
        bool HasPreviousCommand();
        
        string GetNextCommand();
        string GetPreviousCommand();
        
        string PeekNextCommand();
        string PeekPreviousCommand();
        
        void ResetCurrentIndex();
    }
}