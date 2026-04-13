using System.Text;
using HOxxConsole.Logging.OnScreen.Conditions;
using UnityEngine;

namespace HOxxConsole.Logging.OnScreen.Messages
{
    internal sealed class OnScreenMessage : IOnScreenMessage
    {
        private const float FADE_DURATION = 0.25f;
        
        public int Key { get; set; }

        private MessageData _message;
        private MessageStyle _style;
        private IMessageDisplayCondition _condition;
        
        private float _fadeStartTime;
        private bool _isFading;
        
        private readonly StringBuilder _stringBuilder = new();
        
        private float FadeDelta => Time.realtimeSinceStartup - _fadeStartTime;
        
        public void SetMessage(MessageData message)
        {
            _message = message;
            _isFading = false;
            _stringBuilder.Clear();
        }

        public void SetData(MessageStyle style, IMessageDisplayCondition condition)
        {
            _style = style;
            _condition = condition;
        }
        
        public void Reset()
        {
            _message = default;
            _isFading = false;
            _stringBuilder.Clear();
        }

        public string GetMessageText()
        {
            if (!IsActive()) 
                return string.Empty;
            
            var alpha = _isFading 
                ?  Mathf.Lerp(_style.Alpha, 0f, FadeDelta / FADE_DURATION)
                : _style.Alpha;
            
            var color = _style.Color;
            color.a = alpha;
            var colorHex = ColorUtility.ToHtmlStringRGBA(color);
            
            if (_style.Size > 0)
            {
                _stringBuilder.Append("<size=")
                    .Append(_style.Size)
                    .Append(">");
            }

            if (_style.Color != Color.clear)
            {
                _stringBuilder.Append("<color=#")
                    .Append(colorHex)
                    .Append(">");
            }
            
            if (_style.Mark != Color.clear)
            {
                var markColor = _style.Mark;
                markColor.a = alpha;
                var markColorHex = ColorUtility.ToHtmlStringRGBA(markColor);
                
                _stringBuilder.Append("<mark=#")
                    .Append(markColorHex)
                    .Append(">");
            }
            
            if (_style.IsBold) _stringBuilder.Append("<b>");
            if (_style.IsItalic) _stringBuilder.Append("<i>");
            
            _stringBuilder.Append(_message.Message);
            
            if (_style.IsItalic) _stringBuilder.Append("</i>");
            if (_style.IsBold) _stringBuilder.Append("</b>");
            if (_style.Mark != Color.clear) _stringBuilder.Append("</mark>");
            if (_style.Color != Color.clear) _stringBuilder.Append("</color>");
            if (_style.Size > 0) _stringBuilder.Append("</size>");
            
            return _stringBuilder.ToString();
        }

        public bool IsActive()
        {
            if (_message.Message == null) return false;
            
            var isActive = _condition?.ShouldDisplay() ?? true;
            if (!isActive && !_isFading)
            {
                _fadeStartTime = Time.realtimeSinceStartup;
                _isFading = true;
                return true;
            }
            
            if (_isFading && FadeDelta > FADE_DURATION)
                return false;
            
            return isActive || _isFading;
        }
    }
}