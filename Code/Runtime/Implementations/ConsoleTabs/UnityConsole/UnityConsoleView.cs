using HOxxConsole.InfiniteScrollView;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HOxxConsole.Implementations.ConsoleTabs.UnityConsole
{
    internal sealed class UnityConsoleView : MonoBehaviour
    {
        [SerializeField] private VerticalInfiniteScrollView _scrollView;
        [SerializeField] private ScrollRect _scrollRect;
        [SerializeField] private Button _adjustButton;
        
        [Header("Toolbar")]
        [SerializeField] private Button _clearButton;
        [SerializeField] private Toggle _collapseToggle;
        [SerializeField] private TMP_InputField _searchField;
        
        [Header("Filters")]
        [SerializeField] private Toggle _showInfoLogs;
        [SerializeField] private TextMeshProUGUI _infoLogCounter;
        
        [Space]
        [SerializeField] private Toggle _showWarningLogs;
        [SerializeField] private TextMeshProUGUI _warningLogCounter;
        
        [Space]
        [SerializeField] private Toggle _showErrorLogs;
        [SerializeField] private TextMeshProUGUI _errorLogCounter;

        private UnityConsoleTab.TabConfig _config;

        public void Initialize(UnityConsoleTab.TabConfig config)
        {
            _config = config;
            
            _clearButton.onClick.AddListener(() => ClearConsole());
        }
        
        public void OnShow()
        {
        }
        
        public void OnHide()
        {
        }
        
        public void OnSelectTab()
        {
        }
        
        public void OnDeselectTab()
        {
        }
        
        private void ClearConsole()
        {
            if (_config.SyncCleanupWithUnityConsole)
            {
                Debug.ClearDeveloperConsole();
            }
        }
    }
}