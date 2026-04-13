using System;

namespace HOxxConsole.Logging.OnScreen.Messages
{
    internal readonly struct MessageData
    {
        public readonly string Text;
        public readonly Func<string> Getter;
        
        public string Message => Text ?? Getter?.Invoke();

        public MessageData(string message) : this()
        {
            Text = message;
        }

        public MessageData(Func<string> message) : this()
        {
            Getter = message;
        }
        
        public static implicit operator string(MessageData message) => message.Text;
        public static implicit operator Func<string>(MessageData message) => message.Getter;
        
        public static implicit operator MessageData(string text) => new(text);
        public static implicit operator MessageData(Func<string> message) => new(message);
    }
}