using System;
using HOxxConsole.Commands;
using UnityEngine;

namespace HOxxConsole.Implementations.ConsoleTabs.DevConsole.Elements
{
    public sealed class ConsoleLogData
    {
        public readonly string Input;
        public readonly Color InputColor;
        public readonly Color OutputColor;
        public readonly CommandCallOperation Operation;
        public float Height;
        
        public event Action OnHeightChanged;
        
        public ConsoleLogData(string input, CommandCallOperation operation, float height,
            Color inputColor = default, Color outputColor = default)
        {
            Input = input;
            Height = height;
            InputColor = inputColor == default ? Color.white : inputColor;
            OutputColor = outputColor == default ? Color.white : outputColor;
            Operation = operation;
        }
        
        public void ChangeHeight(float height)
        {
            Height = height;
            OnHeightChanged?.Invoke();
        }
    }
}