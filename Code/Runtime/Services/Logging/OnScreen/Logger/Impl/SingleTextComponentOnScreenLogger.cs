using System;
using System.Collections.Generic;
using System.Text;
using HOxxConsole.Logging.OnScreen.Builder;
using HOxxConsole.Logging.OnScreen.Messages;
using TMPro;

namespace HOxxConsole.Logging.OnScreen.Logger
{
    internal sealed class SingleTextComponentOnScreenLogger : IOnScreenLogger
    {
        private const int INITIAL_POOL_SIZE = 8;

        private readonly TextMeshPro _text;
        
        private readonly SortedDictionary<int, IOnScreenMessage> _activeMessages = new();
        private readonly Stack<IOnScreenMessage> _messageStack = new();
        private readonly StringBuilder _stringBuilder = new();

        public SingleTextComponentOnScreenLogger(TextMeshPro text, uint initialPoolSize = INITIAL_POOL_SIZE)
        {
            _text = text;
            
            for (var i = 0; i < initialPoolSize; i++)
            {
                _messageStack.Push(new OnScreenMessage());
            }
        }
        
        public IOnScreenMessageBuilder CreateMessage(int key, string message)
        {
            var onScreenMessage = GetOrCreateMessage(key);
            onScreenMessage.SetMessage(message);
            
            return new OnScreenMessageBuilder(onScreenMessage);
        }

        public IOnScreenMessageBuilder CreateMessage(int key, Func<string> message)
        {
            var onScreenMessage = GetOrCreateMessage(key);
            onScreenMessage.SetMessage(message);
            
            return new OnScreenMessageBuilder(onScreenMessage);
        }

        public void RemoveMessage(int key)
        {
            if (_activeMessages.TryGetValue(key, out var message))
            {
                message.Reset();
                _messageStack.Push(message);
                _activeMessages.Remove(key);
            }
            
            UpdateTextContent();
        }

        public void Update()
        {
            var keysToRemove = new List<int>();
            
            foreach (var pair in _activeMessages)
            {
                if (!pair.Value.IsActive())
                {
                    pair.Value.Reset();
                    _messageStack.Push(pair.Value);
                    keysToRemove.Add(pair.Key);
                }
            }
            
            foreach (var key in keysToRemove)
            {
                _activeMessages.Remove(key);
            }
            
            UpdateTextContent();
        }

        public void Clear()
        {
            foreach (var message in _activeMessages.Values)
            {
                message.Reset();
                _messageStack.Push(message);
            }
            
            _activeMessages.Clear();
            UpdateTextContent();
        }
        
        private IOnScreenMessage GetOrCreateMessage(int key)
        {
            if (_activeMessages.TryGetValue(key, out var existingMessage))
            {
                return existingMessage;
            }
            
            var message = _messageStack.Count > 0 
                ? _messageStack.Pop() 
                : new OnScreenMessage();
            
            message.Key = key;
            _activeMessages[key] = message;
            
            return message;
        }
        
        private void UpdateTextContent()
        {
            _stringBuilder.Clear();
            
            foreach (var message in _activeMessages.Values)
            {
                var messageText = message.GetMessageText();
                if (!string.IsNullOrEmpty(messageText))
                {
                    _stringBuilder.AppendLine(messageText);
                }
            }
            
            _text.text = _stringBuilder.ToString();
        }
    }
}