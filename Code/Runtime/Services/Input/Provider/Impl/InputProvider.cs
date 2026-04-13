using System;
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace HOxxConsole.Input.Provider
{
    internal sealed class InputProvider : IInputProvider
    {
#if ENABLE_INPUT_SYSTEM
        public event Action OnInputBackEvent;
        
        private readonly Keyboard _keyboard;
        private readonly Mouse _mouse;
        
        public InputProvider() : this(Keyboard.current, Mouse.current)
        {
        }
        
        public InputProvider(Keyboard keyboard, Mouse mouse)
        {
            _keyboard = keyboard;
            _mouse = mouse;
        }

        public void Tick()
        {
            if (_keyboard.escapeKey.wasPressedThisFrame)
            {
                OnInputBackEvent?.Invoke();
            }
        }
        
        public bool IsPressed(KeyboardKey key)
        {
            return _keyboard[(Key)key].wasPressedThisFrame;
        }
        
        public bool IsHeld(KeyboardKey key)
        {
            return _keyboard[(Key)key].isPressed;
        }

        public bool IsReleased(KeyboardKey key)
        {
            return _keyboard[(Key)key].wasReleasedThisFrame;
        }

        public bool IsPressed(MouseButton button) => button switch
        {
            MouseButton.Left => _mouse.leftButton.wasPressedThisFrame,
            MouseButton.Right => _mouse.rightButton.wasPressedThisFrame,
            MouseButton.Middle => _mouse.middleButton.wasPressedThisFrame,
            _ => false
        };

        public bool IsHeld(MouseButton button) => button switch
        {
            MouseButton.Left => _mouse.leftButton.isPressed,
            MouseButton.Right => _mouse.rightButton.isPressed,
            MouseButton.Middle => _mouse.middleButton.isPressed,
            _ => false
        };

        public bool IsReleased(MouseButton button) => button switch
        {
            MouseButton.Left => _mouse.leftButton.wasReleasedThisFrame,
            MouseButton.Right => _mouse.rightButton.wasReleasedThisFrame,
            MouseButton.Middle => _mouse.middleButton.wasReleasedThisFrame,
            _ => false
        };

        public Vector2 GetMousePosition()
        {
            return _mouse.position.ReadValue();
        }
        
        public void Dispose() { }
#else
        private static readonly IInputProvider Provider = new LegacyInputProvider();
        
        public event Action OnInputBackEvent
        {
            add => Provider.OnInputBackEvent += value;
            remove => Provider.OnInputBackEvent -= value;
        }
        
        public void Tick() => Provider.Tick();

        public bool IsPressed(KeyboardKey key) => Provider.IsPressed(key);
        public bool IsHeld(KeyboardKey key) => Provider.IsHeld(key);
        public bool IsReleased(KeyboardKey key) => Provider.IsReleased(key);
        
        public bool IsPressed(MouseButton button) => Provider.IsPressed(button);
        public bool IsHeld(MouseButton button) => Provider.IsHeld(button);
        public bool IsReleased(MouseButton button) => Provider.IsReleased(button);
        
        public Vector2 GetMousePosition() => Provider.GetMousePosition();

        public void Dispose() => Provider.Dispose();
#endif
    }
}