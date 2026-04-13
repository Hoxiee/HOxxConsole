namespace HOxxConsole.CommandDSL
{
    public interface ICommandHistory
    {
        int CurrentIndex { get; }
        int Count { get; }
        
        void AddCommandString(string command);
        
        bool HasNext();
        bool HasPrevious();
        
        string GetNext();
        string GetPrevious();
        
        string PeekNext();
        string PeekPrevious();
        
        void ResetCurrentIndex();
    }
}