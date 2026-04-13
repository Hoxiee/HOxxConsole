using System;
using HOxxConsole.Console.Settings;
using UnityEngine;

namespace HOxxConsole.Console
{
    [Serializable]
    public sealed class ConsoleTabEntry
    {
        [SerializeField] private ConsoleTab _tab;
        [SerializeReference] private ConsoleTabConfig config;
        
        public ConsoleTab Tab => _tab;
        public ConsoleTabConfig Config => config;
        
        internal ConsoleTabEntry(ConsoleTab tab)
        {
            _tab = tab;
            config = tab is IConsoleTabSettings settings ? settings.Config : null;
        }
    }
}