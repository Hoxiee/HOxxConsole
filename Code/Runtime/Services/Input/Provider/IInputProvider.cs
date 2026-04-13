using System;
using UnityEngine;

namespace HOxxConsole.Input.Provider
{
    public interface IInputProvider : IDisposable
    {
        event Action OnInputBackEvent;

        void Tick();
        
        bool IsPressed(KeyboardKey key);
        bool IsHeld(KeyboardKey key);
        bool IsReleased(KeyboardKey key);
        
        bool IsPressed(MouseButton button);
        bool IsHeld(MouseButton button);
        bool IsReleased(MouseButton button);
        
        Vector2 GetMousePosition();
    }
}