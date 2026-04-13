using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;

namespace HOxxConsole.Utility
{
    /// <summary>
    /// Utility to measure TMP text height without GC generation and UI renderer.
    /// </summary>
    internal static class TMPHeightUtility
    {
        private sealed class TMPMeasurementContext
        {
            public readonly TextMeshProUGUI MeasurementText;
            public readonly Dictionary<string, float> LineHeightCache = new();
            
            public TMPMeasurementContext(TextMeshProUGUI reference)
            {
                MeasurementText = Object.Instantiate(reference);
                MeasurementText.gameObject.hideFlags = HideFlags.HideAndDontSave;
                MeasurementText.overflowMode = TextOverflowModes.Overflow;
                MeasurementText.gameObject.SetActive(false);
            }
            
            public float GetLineHeight(TMP_FontAsset font, float fontSize, float lineSpacing)
            {
                var key = $"{font.GetInstanceID().ToString()}_{fontSize.ToString(CultureInfo.InvariantCulture)}_{lineSpacing.ToString(CultureInfo.InvariantCulture)}";
                
                if (LineHeightCache.TryGetValue(key, out var cached))
                    return cached;
                
                var faceInfo = font.faceInfo;
                var unscaledHeight = (faceInfo.ascentLine - faceInfo.descentLine) * (1 + lineSpacing);
                var scaledHeight = unscaledHeight * fontSize / faceInfo.pointSize;
                
                LineHeightCache[key] = scaledHeight;
                
                return scaledHeight;
            }
            
            public int CountLines(string text, TMP_FontAsset font, float fontSize, float lineSpacing, float width)
            {
                MeasurementText.font = font;
                MeasurementText.fontSize = fontSize;
                MeasurementText.lineSpacing = lineSpacing;
                MeasurementText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
                MeasurementText.SetText(text);
                MeasurementText.ForceMeshUpdate();
                
                return MeasurementText.textInfo.lineCount;
            }
        }
        
        private static readonly Dictionary<int, TMPMeasurementContext> _contexts = new();
        
        public static float GetLineHeight(TextMeshProUGUI reference)
        {
            var context = GetOrCreateContext(reference);
            
            var font = reference.font;
            var fontSize = reference.fontSize;
            var lineSpacing = reference.lineSpacing;
            
            return context.GetLineHeight(font, fontSize, lineSpacing);
        }
        
        public static float MeasureHeight(TextMeshProUGUI reference, string text, float width,
            float paddingTop = 0f, float paddingBottom = 0f)
        {
            var context = GetOrCreateContext(reference);
            
            var font = reference.font;
            var fontSize = reference.fontSize;
            var lineSpacing = reference.lineSpacing;
            
            var lineCount = context.CountLines(text, font, fontSize, lineSpacing, width);
            var lineHeight = context.GetLineHeight(font, fontSize, lineSpacing);
            
            return lineCount * lineHeight + paddingTop + paddingBottom;
        }
        
        public static void MeasureHeightsBatch(TextMeshProUGUI reference, 
            IReadOnlyList<string> texts, float width, List<float> results,
            float paddingTop = 0f, float paddingBottom = 0f)
        {
            if (results == null) return;
            
            var context = GetOrCreateContext(reference);
            
            var font = reference.font;
            var fontSize = reference.fontSize;
            var lineSpacing = reference.lineSpacing;
            var lineHeight = context.GetLineHeight(font, fontSize, lineSpacing);
            
            results.Clear();
            for (var i = 0; i < texts.Count; i++)
            {
                var text = texts[i];
                
                var lineCount = context.CountLines(text, font, fontSize, lineSpacing, width);
                var height = lineCount * lineHeight + paddingTop + paddingBottom;
                
                results.Add(height);
            }
        }
        
        private static TMPMeasurementContext GetOrCreateContext(TextMeshProUGUI reference)
        {
            var id = reference.GetInstanceID();
            
            if (_contexts.TryGetValue(id, out var ctx)) return ctx;
            
            _contexts[id] = new TMPMeasurementContext(reference);
            
            return _contexts[id];
        }
    }
}