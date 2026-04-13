using System.Collections.Generic;
using UnityEngine;

namespace HOxxConsole.Commands.History
{
    public class CommandHistory : ICommandHistory
    {
        private readonly List<string> _history;
        private readonly int _maxHistorySize;

        private int _currentIndex = -1;
        
        public int CurrentIndex => _currentIndex;
        public int Count => _history.Count;
        
        public CommandHistory(int maxHistorySize = 50)
        {
            _history = new List<string>(maxHistorySize);
            _maxHistorySize = maxHistorySize;
        }
        
        public void AddCommandString(string command)
        {
            if (string.IsNullOrWhiteSpace(command)) return;
            if (_history.Count > 0 && _history[^1] == command) return;
            
            if (_history.Count >= _maxHistorySize)
            {
                _history.RemoveAt(0);
            }
            
            _history.Add(command);
            
            ResetCurrentIndex();
        }

        public bool HasNextCommand()
        {
            if (_history.Count == 0) return false;
            
            return true;
        }

        public bool HasPreviousCommand()
        {
            if (_history.Count == 0) return false;

            return true;
        }

        public string GetNextCommand()
        {
            if (_currentIndex == -1 || _history.Count == 0) return string.Empty;
            
            _currentIndex = Mathf.Min(_history.Count - 1, _currentIndex + 1);
            
            return _history[_currentIndex];
        }

        public string GetPreviousCommand()
        {
            if (_history.Count == 0) return string.Empty;

            _currentIndex = _currentIndex == -1 
                ? _history.Count - 1 
                : Mathf.Max(0, _currentIndex - 1);

            return _history[_currentIndex];
        }

        public string PeekNextCommand()
        {
            if (_currentIndex == -1 || _history.Count == 0) return string.Empty;
            
            var index = Mathf.Min(_history.Count - 1, _currentIndex + 1);
            
            return _history[index];
        }

        public string PeekPreviousCommand()
        {
            if (_history.Count == 0) return string.Empty;

            var index = _currentIndex == -1 
                ? _history.Count - 1 
                : Mathf.Max(0, _currentIndex - 1);

            return _history[index];
        }

        public void ResetCurrentIndex()
        {
            _currentIndex = -1;
        }
    }
}