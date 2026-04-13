using System;
using UnityEngine;
using UnityEngine.UI;

namespace HOxxConsole.Console
{
    public class ConsoleTabButton : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private Toggle _toggle;
        [SerializeField] private Button _buttonOn;
        [SerializeField] private Button _buttonOff;
        
        public string Key { get; private set; }
        
        public event Action<string> OnClick;
        
        private void Awake()
        {
            _buttonOff.onClick.AddListener(() => OnClick?.Invoke(Key));
        }
        
        internal void Initialize(string key, Sprite icon)
        {
            Key = key;
            _icon.sprite = icon;
            
            name = Key;
        }
        
        public void SetSelected(bool selected)
        {
            _toggle.isOn = selected;
        }
        
        public ConsoleTabButton Attach(RectTransform container)
        {
            transform.SetParent(container, false);
            
            return this;
        }
    }
}