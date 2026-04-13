using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HOxxConsole.UI.Window
{
#if !HOXXCONSOLE_DEV
    [AddComponentMenu("")]
#endif
    [DisallowMultipleComponent]
    public sealed class WindowData : MonoBehaviour
    {
        [SerializeField] private TMP_Text _title;
        [SerializeField] private ContainersData _containers;
        [SerializeField] private ControlData _control;
        [SerializeField] private AnimationData _animation;
        
        public TMP_Text Title => _title;
        public ContainersData Containers => _containers;
        public ControlData Control => _control;
        public AnimationData Animation => _animation;
        
        [Serializable]
        public struct ContainersData
        {
            public RectTransform Root;
            public RectTransform Content;
            
            [Space]
            public RectTransform HeaderLeftContent;
            public RectTransform HeaderRightContent;
            
            [Space]
            public RectTransform BottomContent;
        }
        
        [Serializable]
        public struct ControlData
        {
            public Button CloseButton;
            public Toggle MaximizeToggle;
            public Button MoreButton;
        }
        
        [Serializable]
        public struct AnimationData
        {
            public AnimationClip ShowWindowClip;
            public AnimationClip HideWindowClip;
            
            [Space]
            public AnimationClip ShowBottomClip;
            public AnimationClip HideBottomClip;
            
            [Space]
            public AnimationClip SwapContentClip;
        }
    }
}