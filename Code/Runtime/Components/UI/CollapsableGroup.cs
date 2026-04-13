using System.Runtime.CompilerServices;
using NiGames.Essentials;
using HOxxConsole.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace HOxxConsole.Components.UI
{
    [RequireComponent(typeof(Button))]
    [AddComponentMenu(Constants.Menu.UI + "Collapsable Group")]
    public sealed class CollapsableGroup : MonoBehaviour
    {
        [SerializeField] private Optional<bool> _collapseByDefault;
        
        [Space]
        [SerializeField] private RectTransform _content;
        [SerializeField] private RectTransform _arrow;
        
        private Button _button;
        
        private void Awake()
        {
            _button = GetComponent<Button>();
            
            _button.onClick.AddListener(() => Toggle());
        }

        private void Start()
        {
            if (!_collapseByDefault.HasValue) return;
            
            SetCollapse(_collapseByDefault.Value);
        }
        
        [MethodImpl(256)]
        public void Toggle()
        {
            SetCollapse(_content.gameObject.activeSelf);
        }

        public void SetCollapse(bool collapse)
        {
            _content.gameObject.SetActive(!collapse);
            
            if (!_arrow) return;
            
            var rotation = !collapse ? 0 : 90;
            
            Tween.CreateTween(_arrow.localEulerAngles.z, rotation).Run(_arrow, (v, target) =>
            {
                target.localEulerAngles = new Vector3(target.localEulerAngles.x, target.localEulerAngles.z, v);
            });
        }
    }
}
