using System;
using UnityEngine;

#if ENABLE_LEGACY_INPUT_MANAGER
using System.Collections.Generic;
#endif

namespace HOxxConsole.Input.Provider
{
    internal sealed class LegacyInputProvider : IInputProvider
    {
#if ENABLE_LEGACY_INPUT_MANAGER
        #region Mapping
        
        private static readonly Lazy<Dictionary<KeyboardKey, KeyCode>> KeyMapping = new(() =>
            new Dictionary<KeyboardKey, KeyCode>
            {
                { KeyboardKey.Space, KeyCode.Space },
                { KeyboardKey.Enter, KeyCode.Return },
                { KeyboardKey.Tab, KeyCode.Tab },
                { KeyboardKey.Backquote, KeyCode.BackQuote },
                { KeyboardKey.Quote, KeyCode.Quote },
                { KeyboardKey.Semicolon, KeyCode.Semicolon },
                { KeyboardKey.Comma, KeyCode.Comma },
                { KeyboardKey.Period, KeyCode.Period },
                { KeyboardKey.Slash, KeyCode.Slash },
                { KeyboardKey.Backslash, KeyCode.Backslash },
                { KeyboardKey.LeftBracket, KeyCode.LeftBracket },
                { KeyboardKey.RightBracket, KeyCode.RightBracket },
                { KeyboardKey.Minus, KeyCode.Minus },
                { KeyboardKey.Equals, KeyCode.Equals },

                { KeyboardKey.A, KeyCode.A },
                { KeyboardKey.B, KeyCode.B },
                { KeyboardKey.C, KeyCode.C },
                { KeyboardKey.D, KeyCode.D },
                { KeyboardKey.E, KeyCode.E },
                { KeyboardKey.F, KeyCode.F },
                { KeyboardKey.G, KeyCode.G },
                { KeyboardKey.H, KeyCode.H },
                { KeyboardKey.I, KeyCode.I },
                { KeyboardKey.J, KeyCode.J },
                { KeyboardKey.K, KeyCode.K },
                { KeyboardKey.L, KeyCode.L },
                { KeyboardKey.M, KeyCode.M },
                { KeyboardKey.N, KeyCode.N },
                { KeyboardKey.O, KeyCode.O },
                { KeyboardKey.P, KeyCode.P },
                { KeyboardKey.Q, KeyCode.Q },
                { KeyboardKey.R, KeyCode.R },
                { KeyboardKey.S, KeyCode.S },
                { KeyboardKey.T, KeyCode.T },
                { KeyboardKey.U, KeyCode.U },
                { KeyboardKey.V, KeyCode.V },
                { KeyboardKey.W, KeyCode.W },
                { KeyboardKey.X, KeyCode.X },
                { KeyboardKey.Y, KeyCode.Y },
                { KeyboardKey.Z, KeyCode.Z },

                { KeyboardKey.Digit0, KeyCode.Alpha0 },
                { KeyboardKey.Digit1, KeyCode.Alpha1 },
                { KeyboardKey.Digit2, KeyCode.Alpha2 },
                { KeyboardKey.Digit3, KeyCode.Alpha3 },
                { KeyboardKey.Digit4, KeyCode.Alpha4 },
                { KeyboardKey.Digit5, KeyCode.Alpha5 },
                { KeyboardKey.Digit6, KeyCode.Alpha6 },
                { KeyboardKey.Digit7, KeyCode.Alpha7 },
                { KeyboardKey.Digit8, KeyCode.Alpha8 },
                { KeyboardKey.Digit9, KeyCode.Alpha9 },

                { KeyboardKey.LeftShift, KeyCode.LeftShift },
                { KeyboardKey.RightShift, KeyCode.RightShift },
                { KeyboardKey.LeftAlt, KeyCode.LeftAlt },
                { KeyboardKey.RightAlt, KeyCode.RightAlt },
                { KeyboardKey.LeftCtrl, KeyCode.LeftControl },
                { KeyboardKey.RightCtrl, KeyCode.RightControl },

                { KeyboardKey.Escape, KeyCode.Escape },
                { KeyboardKey.F1, KeyCode.F1 },
                { KeyboardKey.F2, KeyCode.F2 },
                { KeyboardKey.F3, KeyCode.F3 },
                { KeyboardKey.F4, KeyCode.F4 },
                { KeyboardKey.F5, KeyCode.F5 },
                { KeyboardKey.F6, KeyCode.F6 },
                { KeyboardKey.F7, KeyCode.F7 },
                { KeyboardKey.F8, KeyCode.F8 },
                { KeyboardKey.F9, KeyCode.F9 },
                { KeyboardKey.F10, KeyCode.F10 },
                { KeyboardKey.F11, KeyCode.F11 },
                { KeyboardKey.F12, KeyCode.F12 },
            });
        
        #endregion

        public event Action OnInputBackEvent;

        public void Tick()
        {
            if (UnityEngine.Input.GetKeyDown(KeyCode.Escape))
            {
                OnInputBackEvent?.Invoke();
            }
        }

        public bool IsPressed(KeyboardKey key)
        {
            return KeyMapping.Value.TryGetValue(key, out var legacyKey) && UnityEngine.Input.GetKeyDown(legacyKey);
        }

        public bool IsHeld(KeyboardKey key)
        {
            return KeyMapping.Value.TryGetValue(key, out var legacyKey) && UnityEngine.Input.GetKey(legacyKey);
        }

        public bool IsReleased(KeyboardKey key)
        {
            return KeyMapping.Value.TryGetValue(key, out var legacyKey) && UnityEngine.Input.GetKeyUp(legacyKey);
        }

        public bool IsPressed(MouseButton button)
        {
            return UnityEngine.Input.GetMouseButtonDown((int)button);
        }

        public bool IsHeld(MouseButton button)
        {
            return UnityEngine.Input.GetMouseButton((int)button);
        }

        public bool IsReleased(MouseButton button)
        {
            return UnityEngine.Input.GetMouseButtonUp((int)button);
        }

        public Vector2 GetMousePosition()
        {
            return UnityEngine.Input.mousePosition;
        }

        public void Dispose() { }
#else
        private static readonly IInputProvider Provider = new InputProvider();
        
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