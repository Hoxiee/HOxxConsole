using HOxxConsole.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HOxxConsole.Implementations.ConsoleTabs.DevConsole.Elements
{
    internal sealed class ConsoleLogEntryHeightInstrument : MonoBehaviour
    {
        private const float FALLBACK_BASE_LINE_HEIGHT = 20f;
        
        private static ConsoleLogEntryHeightInstrument _instance;
        
        [SerializeField] private VerticalLayoutGroup _layoutGroup;
        [SerializeField] private TextMeshProUGUI _inputText;
        [SerializeField] private TextMeshProUGUI _outputText;
        
        private float _baseLineHeight;
        
        public static float BaseLineHeight
        {
            get
            {
                if (!_instance || !_instance._inputText) 
                    return FALLBACK_BASE_LINE_HEIGHT;
                
                return _instance._baseLineHeight;
            }
        }
        
        private void Awake()
        {
            if (_instance)
            {
                Destroy(gameObject);
                return;
            }
            
            _baseLineHeight = CalculateLineHeight(_inputText);
            
            _instance = this;
        }
        
        private static float CalculateLineHeight(TextMeshProUGUI text)
        {
            if (!text.font) return FALLBACK_BASE_LINE_HEIGHT;
            
            var fontAsset = text.font;
            
            var ascentLine = fontAsset.faceInfo.ascentLine;
            var descentLine = fontAsset.faceInfo.descentLine;
            
            var lineHeight = ascentLine - descentLine;
            var scaledLineHeight = lineHeight * (text.fontSize / fontAsset.faceInfo.pointSize);
            
            scaledLineHeight *= text.lineSpacing + 1f;
            
            return scaledLineHeight;
        }
        
        public static float CalculateHeight(string input, string output)
        {
            _instance._inputText.SetText(input);
            _instance._outputText.SetText(output);
            
            var inputHeight = _instance._inputText.GetPreferredValues().y;
            var outputHeight = _instance._outputText.GetPreferredValues().y;
            
            var totalHeight = inputHeight + outputHeight;
            
            if (!string.IsNullOrWhiteSpace(output)) 
                totalHeight += _instance._layoutGroup.spacing;
            
            totalHeight += _instance._layoutGroup.padding.top + _instance._layoutGroup.padding.bottom;
            
            return totalHeight;
        }
    }
}