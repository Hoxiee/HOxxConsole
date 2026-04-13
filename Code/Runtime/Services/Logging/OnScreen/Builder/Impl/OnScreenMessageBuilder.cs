using HOxxConsole.Logging.OnScreen.Conditions;
using HOxxConsole.Logging.OnScreen.Messages;
using UnityEngine;

namespace HOxxConsole.Logging.OnScreen.Builder
{
    public sealed class OnScreenMessageBuilder : IOnScreenMessageBuilder
    {
        private readonly IOnScreenMessage _message;
        
        private MessageStyle _style = MessageStyle.Default;
        private IMessageDisplayCondition _condition;

        internal OnScreenMessageBuilder(IOnScreenMessage message)
        {
            _message = message;
        }

        public IOnScreenMessageBuilder WithColor(Color color)
        {
            _style.Color = color;
            return this;
        }

        public IOnScreenMessageBuilder WithMark(Color mark)
        {
            _style.Mark = mark;
            return this;
        }

        public IOnScreenMessageBuilder WithSize(uint size)
        {
            _style.Size = size;
            return this;
        }

        public IOnScreenMessageBuilder WithAlpha(float alpha)
        {
            _style.Alpha = Mathf.Clamp01(alpha);
            return this;
        }

        public IOnScreenMessageBuilder WithBold(bool isBold = true)
        {
            _style.IsBold = isBold;
            return this;
        }

        public IOnScreenMessageBuilder WithItalic(bool isItalic = true)
        {
            _style.IsItalic = isItalic;
            return this;
        }
        
        public IOnScreenMessageBuilder WithCondition(IMessageDisplayCondition condition)
        {
            _condition = condition;
            return this;
        }
        
        public void Build()
        {
            _message.SetData(_style, _condition);
        }
    }
}