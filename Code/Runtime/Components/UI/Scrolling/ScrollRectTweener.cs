// Credit Martin Sharkbomb 
// Sourced from - http://www.sharkbombs.com/2015/08/26/unity-ui-scrollrect-tools/

using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace HOxxConsole.Components.UI
{
    [RequireComponent(typeof(ScrollRect))]
	[AddComponentMenu(Constants.Menu.UI + "ScrollRect Tweener")]
    public class ScrollRectTweener : MonoBehaviour, IDragHandler
    {
        [SerializeField] public float _moveSpeed = 5000f;
        [SerializeField] public bool _disableDragWhileTweening = false;
        
        private ScrollRect _scrollRect;
        private Vector2 _startPos;
        private Vector2 _targetPos;
        
        private bool _wasHorizontal;
        private bool _wasVertical;
        
        private void Awake()
        {
            _scrollRect = GetComponent<ScrollRect>();
            
            _wasHorizontal = _scrollRect.horizontal;
            _wasVertical = _scrollRect.vertical;
        }

        public void ScrollHorizontal(float normalizedX)
        {
            Scroll(new Vector2(normalizedX, _scrollRect.verticalNormalizedPosition));
        }

        public void ScrollHorizontal(float normalizedX, float duration)
        {
            Scroll(new Vector2(normalizedX, _scrollRect.verticalNormalizedPosition), duration);
        }

        public void ScrollVertical(float normalizedY)
        {
            Scroll(new Vector2(_scrollRect.horizontalNormalizedPosition, normalizedY));
        }

        public void ScrollVertical(float normalizedY, float duration)
        {
            Scroll(new Vector2(_scrollRect.horizontalNormalizedPosition, normalizedY), duration);
        }

        public void Scroll(Vector2 normalizedPos)
        {
            Scroll(normalizedPos, GetScrollDuration(normalizedPos));
        }

        private float GetScrollDuration(Vector2 normalizedPos)
        {
            var currentPos = GetCurrentPos();
            
            return Vector2.Distance(DeNormalize(currentPos), DeNormalize(normalizedPos)) / _moveSpeed;
        }

        private Vector2 DeNormalize(Vector2 normalizedPos)
        {
            return new Vector2(normalizedPos.x * _scrollRect.content.rect.width, normalizedPos.y * _scrollRect.content.rect.height);
        }

        private Vector2 GetCurrentPos()
        {
            return new Vector2(_scrollRect.horizontalNormalizedPosition, _scrollRect.verticalNormalizedPosition);
        }

        public void Scroll(Vector2 normalizedPos, float duration)
        {
            _startPos = GetCurrentPos();
            _targetPos = normalizedPos;

            if (_disableDragWhileTweening)
            {
                LockScrollability();
            }

            StopAllCoroutines();
            StartCoroutine(DoMove(duration));
        }

        private IEnumerator DoMove(float duration)
        {
            if (duration < 0.05f) yield break;

            var posOffset = _targetPos - _startPos;

            var currentTime = 0f;
            while (currentTime < duration)
            {
                currentTime += Time.deltaTime;
                
                _scrollRect.normalizedPosition = EaseVector(currentTime, _startPos, posOffset, duration);
                
                yield return null;
            }

            _scrollRect.normalizedPosition = _targetPos;

            if (_disableDragWhileTweening)
            {
                RestoreScrollability();
            }
        }

        private static Vector2 EaseVector(float currentTime, Vector2 startValue, Vector2 changeInValue, float duration)
        {
            return new Vector2(
                changeInValue.x * Mathf.Sin(currentTime / duration * (Mathf.PI / 2)) + startValue.x,
                changeInValue.y * Mathf.Sin(currentTime / duration * (Mathf.PI / 2)) + startValue.y
                );
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!_disableDragWhileTweening)
            {
                StopScroll();
            }
        }

        private void StopScroll()
        {
            StopAllCoroutines();

            if (_disableDragWhileTweening)
            {
                RestoreScrollability();
            }
        }

        private void LockScrollability()
        {
            _scrollRect.horizontal = false;
            _scrollRect.vertical = false;
        }

        private void RestoreScrollability()
        {
            _scrollRect.horizontal = _wasHorizontal;
            _scrollRect.vertical = _wasVertical;
        }

    }
}