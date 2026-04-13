using System;
using System.Runtime.CompilerServices;
using HOxxConsole.InfiniteScrollView;
using HOxxConsole.Tweening;
using HOxxConsole.Utility;
using TMPro;
using UnityEngine;
using TimeKind = HOxxConsole.Tweening.TimeKind;

namespace HOxxConsole.Implementations.ConsoleTabs.DevConsole.Elements
{
    internal sealed class ConsoleLogEntry : InfiniteCell
    {
        [SerializeField] private TextMeshProUGUI _inputText;
        [SerializeField] private TextMeshProUGUI _outputText;
        [SerializeField] private TextMeshProUGUI _waitIndicator;
        
        private ConsoleLogData _data;
        
        private static readonly char[] _waitChars = "...".ToCharArray();
        
        private void Awake()
        {
            Tween.CreateTween(0f, 3f, 2f)
                .WithTimeKind(TimeKind.UnscaledTime)
                .WithLoops(-1, NLoopType.Restart)
                .Run(_waitIndicator, (v, target) =>
                {
                    target.SetText(_waitChars, 0, Mathf.CeilToInt(v));
                });
        }
        
        private void Update()
        {
            if (_data == null) return;
            
            UpdateData();
        }
        
        public override void OnUpdate()
        {
            _data = (ConsoleLogData)CellData.data;
            
            _inputText.SetText(_data.Input);
            _inputText.color = _data.InputColor;
            _outputText.color = _data.OutputColor;
            
            UpdateData();
            UpdateHeight();
        }
        
        public override void OnReset()
        {
            _data = null;
            _inputText.text = "";
            _inputText.color = Color.white;
            _outputText.text = "";
            _outputText.color = Color.white;
            _waitIndicator.gameObject.SetActive(false);
            _outputText.gameObject.SetActive(false);
        }
        
        [MethodImpl(256)]
        private void UpdateHeight()
        {
            ((RectTransform)transform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, _data.Height);
        }
        
        private string _lastOutput;
        
        [MethodImpl(256)]
        private void UpdateData()
        {
            if (_data.Operation.IsDone)
            {
                if (_waitIndicator.gameObject.activeSelf) _waitIndicator.gameObject.SetActive(false);
            }
            else
            {
                if (!_waitIndicator.gameObject.activeSelf) _waitIndicator.gameObject.SetActive(true);
            }
            
            if (string.IsNullOrEmpty(_data.Operation.Output))
            {
                if (_outputText.gameObject.activeSelf) _outputText.gameObject.SetActive(false);
            }
            else
            {
                if (!_outputText.gameObject.activeSelf) _outputText.gameObject.SetActive(true);
            }
            
            if (_data.Operation.Output != _inputText.text)
            {
                _outputText.text = _data.Operation.Output;
            }
            
            if (_lastOutput != _outputText.text)
            {
                var cache = _data.Height;
                var height = ConsoleLogEntryHeightInstrument.CalculateHeight(_inputText.text, _outputText.text);
                
                if (!Mathf.Approximately(cache, height))
                {
                    _data.ChangeHeight(height);
                    UpdateHeight();
                }
            }
            
            // Перерасчет высоты при необходимости и передача нового значения через Observable<Height> для подгона виртуального списка.
            // (Ширина родительского канваса может изменяться, ввод так же может изменяться в каждом кадре)
        }
    }
}