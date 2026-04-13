using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace HOxxConsole.Components.UI
{
    [RequireComponent(typeof(Selectable))]
    public sealed class ButtonInteractableHandler : MonoBehaviour
    {
        [SerializeField] private UnityEvent _onInteractableEnable;
        [SerializeField] private UnityEvent _onInteractableDisable;
        
        private Selectable _selectable;
        private bool _cachedInteractable;
        
        private void Awake()
        {
            _selectable = GetComponent<Selectable>();
            
            _cachedInteractable = _selectable.interactable;
            
            Invoke();
        }

        private void Update()
        {
            if (_selectable.interactable != _cachedInteractable)
            {
                Invoke();
                
                _cachedInteractable = _selectable.interactable;
            }
        }

        private void Invoke()
        {
            if (_selectable.interactable)
            {
                _onInteractableEnable.Invoke();
            }
            else
            {
                _onInteractableDisable.Invoke();
            }
        }
    }
}