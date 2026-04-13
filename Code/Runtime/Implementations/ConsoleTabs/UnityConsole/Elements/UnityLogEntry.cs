using System.Linq;
using HOxxConsole.InfiniteScrollView;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HOxxConsole.Implementations.ConsoleTabs.UnityConsole.Elements
{
    internal sealed class UnityLogEntry : InfiniteCell
    {
        [SerializeField] private Button _button;
        [SerializeField] private Image _typeIcon;
        [SerializeField] private TextMeshProUGUI _messageText;
        [SerializeField] private TextMeshProUGUI _stackTraceText;
        [SerializeField] private TextMeshProUGUI _countText;
        
        #region Icon Static Cache
        
        private static Sprite _infoIcon;
        private static Sprite InfoIcon => _infoIcon ??= HOxxConsole.Tabs.UnityConsole.Settings.InfoIcon;
        
        private static Sprite _warnIcon;
        private static Sprite WarnIcon => _warnIcon ??= HOxxConsole.Tabs.UnityConsole.Settings.WarnIcon;
        
        private static Sprite _errorIcon;
        private static Sprite ErrorIcon => _errorIcon ??= HOxxConsole.Tabs.UnityConsole.Settings.ErrorIcon;
        
        #endregion
        
        private UnityLogData _data;
        
        public override void OnUpdate()
        {
            _data = (UnityLogData)CellData.data;
            
            switch (_data.LogType)
            {
                case LogType.Log:     _typeIcon.sprite = InfoIcon;  break;
                case LogType.Warning: _typeIcon.sprite = WarnIcon;  break;
                case LogType.Error:   _typeIcon.sprite = ErrorIcon; break;
            }

            var isTwoLogLineMode = HOxxConsole.Tabs.UnityConsole.Settings.EnableTwoLogLine;
            
            _messageText.SetText(_data.Message);

            if (isTwoLogLineMode)
            {
                _stackTraceText.SetText(_data.StackTrace);
            }
            
            _countText.SetText(_data.Count > 1 ? _data.Count.ToString() : string.Empty);

            if (!string.IsNullOrEmpty(_data.StackTrace))
            {
                _button.interactable = true;
                // _button.onClick.AddListener(ShowFullStackTrace);

                if (isTwoLogLineMode)
                {
                    RectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 40);

                    var text = _data.StackTrace.Split('\n').FirstOrDefault();
                    
                    _stackTraceText.SetText(_data.StackTrace);
                    _stackTraceText.gameObject.SetActive(!string.IsNullOrEmpty(text));
                }
            }
            else
            {
                _stackTraceText.gameObject.SetActive(false);
            }
        }

        public override void OnReset()
        {
            
        }
    }
}