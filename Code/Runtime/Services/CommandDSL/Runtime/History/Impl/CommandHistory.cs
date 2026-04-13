using System;
using System.Collections.Generic;

namespace HOxxConsole.CommandDSL.History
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

        public bool HasNext()
        {
            if (_history.Count == 0) return false;
            
            return true;
        }

        public bool HasPrevious()
        {
            if (_history.Count == 0) return false;

            return true;
        }

        public string GetNext()
        {
            if (_currentIndex == -1 || _history.Count == 0) return string.Empty;
            
            _currentIndex = Math.Min(_history.Count - 1, _currentIndex + 1);
            
            return _history[_currentIndex];
        }

        public string GetPrevious()
        {
            if (_history.Count == 0) return string.Empty;

            _currentIndex = _currentIndex == -1 
                ? _history.Count - 1 
                : Math.Max(0, _currentIndex - 1);

            return _history[_currentIndex];
        }

        public string PeekNext()
        {
            if (_currentIndex == -1 || _history.Count == 0) return string.Empty;
            
            var index = Math.Min(_history.Count - 1, _currentIndex + 1);
            
            return _history[index];
        }

        public string PeekPrevious()
        {
            if (_history.Count == 0) return string.Empty;

            var index = _currentIndex == -1 
                ? _history.Count - 1 
                : Math.Max(0, _currentIndex - 1);

            return _history[index];
        }

        public void ResetCurrentIndex()
        {
            _currentIndex = -1;
        }
    }
}