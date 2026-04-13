using System;
using System.Diagnostics.CodeAnalysis;
using HOxxConsole.Commands.Execution;
using HOxxConsole.Commands.History;
using HOxxConsole.Commands.Parsing;
using HOxxConsole.Commands.Registry;
using HOxxConsole.Commands.Suggestions;
using HOxxConsole.Console;
using HOxxConsole.Console.Settings;
using HOxxConsole.Events;
using HOxxConsole.Implementations.ConsoleTabs.DevConsole;
using HOxxConsole.Input;
using HOxxConsole.Input.Provider;
using HOxxConsole.Workflow;
using HOxxConsole.Workflow.Events;
using JetBrains.Annotations;
using UnityEngine;

namespace HOxxConsole.Implementations.ConsoleTabs.DevConsole
{
    [ConsoleTabData("console:dev-console", "Dev Console")]
    public sealed class DevConsoleTab : ConsoleTab, IConsoleTabSettings
    {
        [SerializeField] private DevConsoleView _view;
        
        public TabAPI API { get; private set; }
        public ConsoleTabConfig Config { get; set; }
        
        private IInputProvider _input;
        private IEventBus _eventBus;
        
        private ICommandExecutor _executor;
        private ICommandRegistry _registry;
        private ICommandHistory _history;
        private ICommandParser _parser;
        private ISuggestionProvider _suggestionProvider;
        
        protected override void OnInitialize(IConsoleHost host)
        {
            API = new TabAPI(this);
            
            _input = host.CoreServices.InputProvider;
            _eventBus = host.CoreServices.EventBus;
            //
            // _executor = HOxxConsole.Services.CommandExecutor;
            // _history = HOxxConsole.Services.CommandHistory;
            // _parser = HOxxConsole.Services.CommandParser;
            // _registry = HOxxConsole.Services.CommandRegistry;
            // _suggestionProvider = HOxxConsole.Services.CommandSuggestionProvider;
            
            _eventBus.Subscribe<CommandCallRequest>(request => _executor.ExecuteCommand(request.Command));
            
            _view.Initialize(API.Config, _suggestionProvider);
        }
        
        protected override void OnShowFirstTime()
        {
            _view.ExecuteCommandCallback += command => ExecuteCommand(command);
        }
        
        protected override void OnShow()
        {
            _view.OnShow();
        }
        
        protected override void OnHide()
        {
            _view.OnHide();
        }
        
        protected override void OnSelected()
        {
            _view.OnSelectTab();
        }
        
        protected override void OnDeselected()
        {
            _view.OnDeselectTab();
        }
        
        private string _previousCommandInHistory;
        
        private void Update()
        {
            if (_input.IsPressed(KeyboardKey.UpArrow))
            {
                _view.InsertCommandToInput(_history.GetPreviousCommand());
            }
            else if (_input.IsPressed(KeyboardKey.DownArrow))
            {
                var cmd = string.Empty;
                if (_history.CurrentIndex < _history.Count - 1)
                {
                    cmd = _history.GetNextCommand();
                }
                else
                {
                    _history.ResetCurrentIndex();
                }
                
                _view.InsertCommandToInput(cmd);
            }
        }

        private void ExecuteCommand(string command)
        {
            if (string.IsNullOrWhiteSpace(command)) return;
            
            var result = _executor.ExecuteCommands(command);
            
            _history.ResetCurrentIndex();
            
            foreach (var op in result)
            {
                _view.ApplyExecutionResult(command, op);
            }
        }

        [PublicAPI]
        [SuppressMessage("ReSharper", "MemberHidesStaticFromOuterClass")]
        public readonly struct TabAPI
        {
            public bool Valid => (bool) TabInstance;
            
            internal DevConsoleTab TabInstance { get; }
            internal TabConfig Config => (TabConfig)TabInstance?.Config;
            
            public TabAPI(DevConsoleTab tab)
            {
                TabInstance = tab;
            }
            
            // API methods here.
            
            public void ClearAll()
            {
                TabInstance._view.ClearAll();
            }
        }
        
        [Serializable]
        public sealed class TabConfig : ConsoleTabConfig
        {
            [SerializeField, Range(10, 9999)] private int _maxEntryCount = 300;
            [SerializeField] private float _spacingBetweenCommands = 2f;
            
            [Header("Input & Output")]
            [SerializeField, ColorUsage(false)] private Color _inputPrefixColor = new(188, 188, 188);
            [SerializeField, ColorUsage(false)] private Color _inputColor = Color.white;
            [SerializeField, ColorUsage(false)] private Color _outputColor = Color.white;
            
            [Header("Timestamp")]
            [SerializeField] private bool _showTimestamp;
            [SerializeField] private string _timestampFormat = "HH:mm:ss";
            
            internal int MaxEntryCount => _maxEntryCount;
            internal float SpacingBetweenCommands => _spacingBetweenCommands;
            
            internal Color InputPrefixColor => _inputPrefixColor;
            internal Color InputColor => _inputColor;
            internal Color OutputColor => _outputColor;
            
            internal bool ShowTimestamp => _showTimestamp;
            internal string TimestampFormat => _timestampFormat;
        }
    }
}

namespace HOxxConsole
{
    public sealed partial class ConsoleTabContainer
    {
        private DevConsoleTab.TabAPI _devConsole;
        public DevConsoleTab.TabAPI DevConsole
        {
            get
            {
                if (_devConsole.Valid) return _devConsole;
                
                var key = ConsoleTabHelper.GetTabKey<DevConsoleTab>();
                
                if (_console.ContainsTab(key))
                {
                    _devConsole = _console.GetTab<DevConsoleTab>(key).API;
                }
                
                return _devConsole;
            }
        }
    }
}