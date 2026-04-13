using System;
using HOxxConsole.Logging.OnScreen.Builder;

namespace HOxxConsole.Logging.OnScreen.Logger
{
    public interface IOnScreenLogger
    {
        IOnScreenMessageBuilder CreateMessage(int key, string message);
        IOnScreenMessageBuilder CreateMessage(int key, Func<string> message);
        void RemoveMessage(int key);
        void Update();
        void Clear();
    }
}