using System;
using HOxxConsole.Commands;
using HOxxConsole.Commands.Suggestions;
using HOxxConsole.Implementations.ConsoleTabs.DevConsole.Elements;
using HOxxConsole.InfiniteScrollView;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HOxxConsole.Implementations.ConsoleTabs.DevConsole
{
    internal sealed class DevConsoleView : MonoBehaviour
    {
        [SerializeField] private VerticalInfiniteScrollView _entryScrollView;
        [SerializeField] private ConsoleLogEntryHeightInstrument _heightInstrument;
        
        [Header("Control")]
        [SerializeField] private TMP_InputField _inputField;
        
        [Space]
        [SerializeField] private Button _sendButton;
        [SerializeField] private Button _pasteButton;
        [SerializeField] private Button _historyButton;
        [SerializeField] private RectTransform _historyContext;
        
        public event Action<string> ExecuteCommandCallback;

        private DevConsoleTab.TabConfig _config;
        
        private bool _isDirty;
        private float _timeRemaining;
        
        private void Awake()
        {
            _inputField.onSubmit.AddListener(v => ExecuteCommand(v));
            _sendButton.onClick.AddListener(() => ExecuteCommand(_inputField.text));
            _pasteButton.onClick.AddListener(() => PasteCommand(GUIUtility.systemCopyBuffer));
            
            _inputField.onValueChanged.AddListener(v => _isDirty = true);
            _inputField.onValidateInput += ValidateInputCommand;
        }
        
        private ISuggestionProvider _suggestionProvider;
        
        public void Initialize(DevConsoleTab.TabConfig config, ISuggestionProvider suggestionProvider)
        {
            _config = config;
            _suggestionProvider = suggestionProvider;

            _entryScrollView.spacing = _config.SpacingBetweenCommands;
            
            _entryScrollView.cellPoolSize = Mathf.FloorToInt(
                Screen.currentResolution.height / ConsoleLogEntryHeightInstrument.BaseLineHeight + _entryScrollView.spacing);
        }

        public void OnShow()
        {
            _inputField.ActivateInputField();
        }
        
        public void OnHide()
        {
            _inputField.DeactivateInputField(true);
            
            if (_inputField.text.EndsWith('`'))
            {
                _inputField.text = _inputField.text[..^1];
            }
        }
        
        public void OnSelectTab()
        {
        }
        
        public void OnDeselectTab()
        {
            _inputField.text = string.Empty;
        }
        
        public void Update()
        {
            if (_isDirty)
            {
                _sendButton.interactable = !string.IsNullOrWhiteSpace(_inputField.text);

                // var suggs = _suggestionProvider.GetSuggestions(_inputField.text, HOxxConsole.Config.Console.InitialCallLevel);
                //
                // Debug.ClearDeveloperConsole();
                // foreach (var sugg in suggs)
                // {
                //     Debug.LogWarning(sugg);
                // }
                
                _isDirty = false;
            }
            
            _timeRemaining -= Time.unscaledDeltaTime;
            if (_timeRemaining <= 0)
            {
                _pasteButton.interactable = !string.IsNullOrWhiteSpace(GUIUtility.systemCopyBuffer);
                
                _timeRemaining = 1f;
            }
        }
        
        public void ExecuteCommand(string command)
        {
            if (string.IsNullOrWhiteSpace(command)) return;
            
            ExecuteCommandCallback?.Invoke(command);
            
            _inputField.text = string.Empty;
            _inputField.ActivateInputField();
            _inputField.MoveTextEnd(false);
        }
        
        public void PasteCommand(string command)
        {
            _inputField.text = command;
        }
        
        public void InsertCommandToInput(string command)
        {
            _inputField.text = command;
            _inputField.ActivateInputField();
            _inputField.MoveTextEnd(false);
        }
        
        public void ApplyExecutionResult(string command, CommandCallOperation result)
        {
            var inputPrefixColor = ColorUtility.ToHtmlStringRGB(_config.InputPrefixColor);
            
            var prefixStr = _config.ShowTimestamp 
                ? $"[{DateTime.Now.ToString(_config.TimestampFormat)}] >" 
                : ">";
            
            var prefix = string.IsNullOrEmpty(inputPrefixColor)
                ? prefixStr
                : $"<color=#{inputPrefixColor}>{prefixStr}</color>";
            
            var input = $"{prefix} {command}";
            
            // var height = ConsoleLogEntry.MeasureHeight(input, result.Output, _entryScrollView.scrollRect.content.rect.width);
            var height = ConsoleLogEntryHeightInstrument.CalculateHeight(input, result.Output);
            
            var logData = new ConsoleLogData(input, result, height, _config.InputColor, _config.OutputColor);
            var cellData = new InfiniteCellData(new Vector2(0, height), logData);
            
            logData.OnHeightChanged += () =>
            {
                cellData.cellSize = new Vector2(cellData.cellSize.x, logData.Height);
                _entryScrollView.Refresh();
            };
            
            _entryScrollView.Add(cellData);
            _entryScrollView.Refresh();
            _entryScrollView.SnapLast(0.1f);
        }
        
        public void ClearAll()
        {
            _entryScrollView.Clear();
            _entryScrollView.Refresh();
        }
        
        private static char ValidateInputCommand(string text, int index, char added)
        {
            if (index == 0 && char.IsWhiteSpace(added)) 
                return '\0';
            
            return added;
        }
    }
}