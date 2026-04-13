using HOxxConsole.Logging.OnScreen.Conditions;

namespace HOxxConsole.Logging.OnScreen.Messages
{
    internal interface IOnScreenMessage
    {
        int Key { get; set; }
        
        void SetMessage(MessageData message);
        void SetData(MessageStyle style, IMessageDisplayCondition condition);
        
        void Reset();
        bool IsActive();
        
        string GetMessageText();
    }
}