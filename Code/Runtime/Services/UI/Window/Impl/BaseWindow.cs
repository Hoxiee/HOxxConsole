using System;
using System.Collections;
using HOxxConsole.Tweening;
using HOxxConsole.Tweening.Easing;
using HOxxConsole.Utility;
using UnityEngine;

namespace HOxxConsole.UI.Window
{
#if !HOXXCONSOLE_DEV
    [AddComponentMenu("")]
#endif
    [DisallowMultipleComponent]
    public abstract class BaseWindow : MonoBehaviour, IWindow
    {
        public bool IsVisible { get; protected set; }
        public bool IsMaximized { get; protected set; }
        public bool IsBottomVisible { get; protected set; }
        
        public bool NewerShown { get; private set; } = true;
        
        private WindowData _data;
        protected WindowData Data => _data ? _data : _data = GetComponent<WindowData>();
        
        private Vector2 _cachedAnchoredPosition;
        private Vector2 _cachedSizeDelta;
        private Vector2 _cachedAnchorMin;
        private Vector2 _cachedAnchorMax;
        
        protected virtual void Awake()
        {
            _cachedAnchoredPosition = Data.Containers.Root.anchoredPosition;
            _cachedSizeDelta = Data.Containers.Root.sizeDelta;
            _cachedAnchorMin = Data.Containers.Root.anchorMin;
            _cachedAnchorMax = Data.Containers.Root.anchorMax;
            
            Data.Animation.ShowWindowClip.SampleAnimation(gameObject, 0);
            
            Data.Control.MaximizeToggle.onValueChanged.AddListener(v => MaximizeWindow(v));
            Data.Control.CloseButton.onClick.AddListener(() => ShowWindow(false));
        }
        
        public virtual void Dispose()
        {
        }
        
        public void ShowWindow(bool show = true, bool instant = false)
        {
            IsVisible = ShowContentAnimated(IsVisible, gameObject, 
                Data.Animation.ShowWindowClip, Data.Animation.HideWindowClip, show, instant);

            if (show)
            {
                if (NewerShown)
                {
                    OnShowFirstTime();
                
                    NewerShown = false;
                }
            
                OnShow();
            }
            else
            {
                OnHide();
            }
        }
        
        public void ShowBottomBar(bool show = true, bool instant = false)
        {
            IsBottomVisible = ShowContentAnimated(IsBottomVisible, gameObject, 
                Data.Animation.ShowBottomClip, Data.Animation.HideBottomClip, show, instant);
        }
        
        public void MaximizeWindow(bool maximize = true, bool instant = false)
        {
            if (IsMaximized && maximize) return;
            
            if (maximize)
            {
                _cachedAnchoredPosition = Data.Containers.Root.anchoredPosition;
                _cachedSizeDelta = Data.Containers.Root.sizeDelta;
                _cachedAnchorMin = Data.Containers.Root.anchorMin;
                _cachedAnchorMax = Data.Containers.Root.anchorMax;
            }
            
            if (Data.Control.MaximizeToggle.isOn != maximize)
            {
                Data.Control.MaximizeToggle.isOn = maximize;
            }
            
            if (instant)
            {
                Data.Containers.Root.anchoredPosition = maximize ? Vector2.zero : _cachedAnchoredPosition;
                Data.Containers.Root.sizeDelta = maximize ? Vector2.one * 3 : _cachedSizeDelta;
                Data.Containers.Root.anchorMin = maximize ? Vector2.zero : _cachedAnchorMin;
                Data.Containers.Root.anchorMax = maximize ? Vector2.one : _cachedAnchorMax;
            }
            else
            {
                var (from, to) = (maximize ? 0f : 1f, maximize ? 1f : 0f);
                var tween = Tween.CreateTween(from, to, Constants.ANIMATION_TIME)
                    .WithEase(Ease.InOutCubic)
                    .WithTimeKind(TimeKind.UnscaledTime);
                
                tween.Run(Data.Containers.Root, (v, target) =>
                {
                    target.anchoredPosition = Vector2.Lerp(_cachedAnchoredPosition, Vector2.zero, v);
                    target.sizeDelta = Vector2.Lerp(_cachedSizeDelta, Vector2.one * 3, v);
                    target.anchorMin = Vector2.Lerp(_cachedAnchorMin, Vector2.zero, v);
                    target.anchorMax = Vector2.Lerp(_cachedAnchorMax, Vector2.one, v);
                });
            }
            
            IsMaximized = maximize;
        }
        
        public void AppendContent(RectTransform content, RectTransform headerLeft, RectTransform headerRight, 
            RectTransform bottom)
        {
            Append(content, Data.Containers.Content);
            Append(headerLeft, Data.Containers.HeaderLeftContent);
            Append(headerRight, Data.Containers.HeaderRightContent);
            Append(bottom, Data.Containers.BottomContent);
            
            return;
            
            void Append(RectTransform target, RectTransform container)
            {
                if (!target || !container) return;
                
                if (target.parent != container)
                {
                    target.SetParent(container, false);
                }
                
                target.gameObject.SetActive(false);
            }
        }
        
        public void ChangeContent(RectTransform content, RectTransform headerLeft, RectTransform headerRight, 
            RectTransform bottom, string title = null, Action changeCallback = null, bool instant = false)
        {
            if (instant)
            {
                Data.Animation.SwapContentClip.SampleAnimation(gameObject, Data.Animation.SwapContentClip.length);
                
                ActivateContent(content, Data.Containers.Content);
                ActivateContent(headerLeft, Data.Containers.HeaderLeftContent);
                ActivateContent(headerRight, Data.Containers.HeaderRightContent);
                ActivateContent(bottom, Data.Containers.BottomContent);
                
                OnChangeContent();
                
                ShowBottomBar(bottom, true);
                
                SetTitle(title);
            }
            else
            {
                AnimationClipUtility.RunClip(Data.Animation.SwapContentClip, gameObject);
                
                StartCoroutine(SwapContentCoroutine());
            }
            
            return;
            
            IEnumerator SwapContentCoroutine()
            {
                yield return new WaitForSeconds(Constants.ANIMATION_TIME * 0.5f);
                
                ActivateContent(content, Data.Containers.Content);
                ActivateContent(headerLeft, Data.Containers.HeaderLeftContent);
                ActivateContent(headerRight, Data.Containers.HeaderRightContent);
                ActivateContent(bottom, Data.Containers.BottomContent);
                
                changeCallback?.Invoke();
                OnChangeContent();
                
                ShowBottomBar(bottom);
                
                SetTitle(title);
            }
            
            void ActivateContent(RectTransform target, RectTransform container)
            {
                if (!target || !container)
                {
                    for (var i = 0; i < container.childCount; i++)
                    {
                        container.GetChild(i).gameObject.SetActive(false);
                    }
                    
                    return;
                }
                
                for (var i = 0; i < container.childCount; i++)
                {
                    var child = container.GetChild(i).gameObject;
                    child.SetActive(target.gameObject == child);
                }
            }
        }
        
        public virtual void SetTitle(string title)
        {
            Data.Title.text = title;

            var hasTitle = !string.IsNullOrEmpty(title);
            var x = hasTitle ? Data.Title.rectTransform.sizeDelta.x / 2f : 0f;

            var lRT = (RectTransform)Data.Containers.HeaderLeftContent.parent;
            var rRT = (RectTransform)Data.Containers.HeaderRightContent.parent;
            
            lRT.sizeDelta = new Vector2(-x, lRT.sizeDelta.y);
            rRT.sizeDelta = new Vector2(-x, rRT.sizeDelta.y);
            
            Data.Title.gameObject.SetActive(hasTitle);
        }
        
        protected abstract void OnShowFirstTime();
        protected abstract void OnShow();
        protected abstract void OnHide();
        protected abstract void OnChangeContent();
        
        protected static bool ShowContentAnimated(bool cachedValue, GameObject go,
            AnimationClip showClip, AnimationClip hideClip,
            bool show = true, bool instant = false)
        {
            if (cachedValue && show) 
                return false;
            
            var clip = show ? showClip : hideClip;
            
            if (instant)
            {
                clip.legacy = true;
                clip.SampleAnimation(go, clip.length);
            }
            else
            {
                
                AnimationClipUtility.RunClip(clip, go);
            }

            return show;
        }
    }
}