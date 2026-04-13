using System.Runtime.Serialization;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace HOxxConsole.Components.UI
{
    [AddComponentMenu(Constants.Menu.UI + "Mixed Condition Button")]
    public class MixedConditionButton : Button
    {
        public ClickMode mode;
        public UnityEvent onSuccess;
        
        public byte clickCount = 1;
        public float pressDuration = 0.9f;
        public float swipeThreshold = 100f;
        
        private bool _isPressed;
        private bool _isHandled;
        private float _pressedTime;
        private int _clickCounter;
        private Vector2 _pressStartPosition;
        
        public override void OnPointerDown(PointerEventData eventData)
        {
            base.OnPointerDown(eventData);

            if (eventData.button != PointerEventData.InputButton.Left) return;

            _isPressed = true;
            _isHandled = false;
            _pressedTime = Time.realtimeSinceStartup;
            _pressStartPosition = eventData.position;
        }
        
        public override void OnPointerUp(PointerEventData eventData)
        {
            if (!_isHandled)
            {
                base.OnPointerUp(eventData);
            }

            _isPressed = false;
        }
        
        public override void OnPointerClick(PointerEventData eventData)
        {
            if (_isHandled) return;

            base.OnPointerClick(eventData);

            switch (mode)
            {
                case ClickMode.Tap:
                {
                    if (eventData.clickCount < clickCount) return;
                    
                    InvokeSuccess();
                    
                    break;
                }

                case ClickMode.TapAndHold:
                {
                    ++_clickCounter;
                    
                    break;
                }
            }
        }
        
        public override void OnPointerExit(PointerEventData eventData)
        {
            base.OnPointerExit(eventData);

            if (!_isPressed)
            {
                ResetState();
            }
        }

        private void Update()
        {
            switch (mode)
            {
                case ClickMode.Hold:
                {
                    if (!_isPressed) return;

                    if (Hold())
                    {
                        InvokeSuccess();
                    }
                    
                    break;
                }
                case ClickMode.TapAndHold:
                {
                    if (_clickCounter < clickCount) return;

                    if (Hold())
                    {
                        InvokeSuccess();
                    }
                    
                    break;
                }
                case ClickMode.Swipe:
                {
                    if (!_isPressed) return;
                    
                    if (Swipe())
                    {
                        InvokeSuccess();
                    }
                    
                    break;
                }
                case ClickMode.HoldAndSwipe:
                {
                    if (!_isPressed) return;

                    if (Hold() && Swipe())
                    {
                        InvokeSuccess();
                    }
                    
                    break;
                }
            }
        }
        
        private bool Hold()
        {
            if (Time.realtimeSinceStartup - _pressedTime >= pressDuration)
            {
                _isHandled = true;
                
                return true;
            }

            return false;
        }
        
        private bool Swipe()
        {
            var currentPos = (Vector2)UnityEngine.Input.mousePosition;
            var swipeDistance = Vector2.Distance(_pressStartPosition, currentPos);
            
            if (swipeDistance >= swipeThreshold)
            {
                _isHandled = true;
                
                return true;
            }

            return false;
        }
        
        private void InvokeSuccess()
        {
            onSuccess?.Invoke();
            
            ResetState();
        }
        
        private void ResetState()
        {
            _isPressed = false;
            _isHandled = false;
            _clickCounter = 0;
        }
        
        public enum ClickMode
        {
            Tap,
            Hold,
            [EnumMember(Value = "Tap & Hold")]
            TapAndHold,
            Swipe,
            [FormerlySerializedAs("Hold & Swipe")]
            HoldAndSwipe,
        }
    }
}