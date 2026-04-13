using System;
using UnityEngine;

namespace HOxxConsole.Console
{
#if !HOXXCONSOLE_DEV
    [AddComponentMenu("")]
#endif
    [DisallowMultipleComponent]
    public sealed class ConsoleTabDef : MonoBehaviour
    {
        [SerializeField] private TabConfigurationData _configuration;
        
        [SerializeField] private RectTransform _headerLeft;
        [SerializeField] private RectTransform _headerRight;
        [SerializeField] private RectTransform _content;
        [SerializeField] private RectTransform _bottomBar;
        
        internal TabConfigurationData Configuration => _configuration;
        
        public string Key => _configuration.Key;
        public string DisplayName => _configuration.DisplayName;
        
        public RectTransform HeaderLeft => _headerLeft;
        public RectTransform HeaderRight => _headerRight;
        public RectTransform Content => _content;
        public RectTransform BottomBar => _bottomBar;

        private void Awake()
        {
            name = Key;
            
            _content.name = Key;
            _content.gameObject.SetActive(false);
            
            if (_headerLeft)
            {
                _headerLeft.name = Key;  
                _headerLeft.gameObject.SetActive(false);
            }

            if (_headerRight)
            {
                _headerRight.name = Key;  
                _headerRight.gameObject.SetActive(false);
            }

            if (_bottomBar)
            {
                _bottomBar.name = Key;  
                _bottomBar.gameObject.SetActive(false);
            }
        }
        
        private void OnDestroy()
        {
            Destroy(_content.gameObject);
            
            if (_headerLeft) Destroy(_headerLeft.gameObject);
            if (_headerRight) Destroy(_headerRight.gameObject);
            if (_bottomBar) Destroy(_bottomBar.gameObject);
        }
        
        [Serializable]
        internal struct TabConfigurationData
        {
            public string Key;
            public string DisplayName;
            public Sprite Icon;
            
            public ConsoleTabButtonLocation ButtonLocation;
            public string ButtonLabel;
        }
        
        internal enum ConsoleTabButtonLocation
        {
            None,
            Header,
            SidePanel,
            MoreMenu,
        }
    }
}