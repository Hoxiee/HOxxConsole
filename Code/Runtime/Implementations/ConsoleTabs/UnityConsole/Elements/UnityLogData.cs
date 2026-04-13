using UnityEngine;

namespace HOxxConsole.Implementations.ConsoleTabs.UnityConsole.Elements
{
    public sealed class UnityLogData
    {
        public readonly LogType LogType;
        public readonly string Message;
        public readonly string StackTrace;

        public int Count { get; private set; }
        
        public UnityLogData(LogType logType, string message, string stackTrace = null, int count = -1)
        {
            LogType = logType;
            Message = message;
            StackTrace = stackTrace;
        }
        
        public void Increase(int amount = 1) => Count += amount;
        public void Decrease(int amount = 1) => Count -= amount;
        public void ResetCount() => Count = 1;
    }
}