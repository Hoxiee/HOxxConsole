using HOxxConsole.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace HOxxConsole.Components.UI
{
    [RequireComponent(typeof(Scrollbar))]
    [AddComponentMenu(Constants.Menu.UI + "Scrollbar Ex")]
    public sealed class ScrollbarEx : UIBehaviour, IPointerEnterHandler, IPointerExitHandler, IBeginDragHandler, IEndDragHandler
    {
        [SerializeField] private float _shrinkDelay = 1f;
        
        [Header("Components")]
        [SerializeField] private Button _stepPrevButton;
        [SerializeField] private Image _stepPrevButtonImage;
        
        [Space]
        [SerializeField] private Button _stepNextButton;
        [SerializeField] private Image _stepNextButtonImage;
        
        [Header("Animations")]
        [SerializeField] private AnimationClip _animVertical;
        [SerializeField] private AnimationClip _animHorizontal;
        
        private Scrollbar _scrollbar;
        
        private float? _shrinkTime;
        private bool _isPointerEntered;
        private bool _isDragging;
        
        private float StepSize => _scrollbar.numberOfSteps > 1 ? 1f / (_scrollbar.numberOfSteps - 1) : 0.1f;
        
        protected override void Awake()
        {
            _scrollbar = GetComponent<Scrollbar>();
            
            // switch (_scrollbar.direction)
            // {
            //     case Scrollbar.Direction.LeftToRight:
            //         _stepPrevButtonImage.transform.eulerAngles = Vector3.zero;
            //         _stepNextButtonImage.transform.eulerAngles = new Vector3(0f, 0f, 180f);
            //         break;
            //     case Scrollbar.Direction.RightToLeft:
            //         _stepPrevButtonImage.transform.eulerAngles = new Vector3(0f, 0f, 180f);
            //         _stepNextButtonImage.transform.eulerAngles = Vector3.zero;
            //         break;
            //     case Scrollbar.Direction.BottomToTop:
            //         _stepPrevButtonImage.transform.eulerAngles = new Vector3(0f, 0f, 90f);
            //         _stepNextButtonImage.transform.eulerAngles = new Vector3(0f, 0f, 270f);
            //         break;
            //     case Scrollbar.Direction.TopToBottom:
            //         _stepPrevButtonImage.transform.eulerAngles = new Vector3(0f, 0f, 270f);
            //         _stepNextButtonImage.transform.eulerAngles = new Vector3(0f, 0f, 90f);
            //         break;
            // }
            
            _stepPrevButton.onClick.AddListener(() =>
            {
                _scrollbar.value = Mathf.Clamp01(_scrollbar.value + StepSize);
            });
            
            _stepNextButton.onClick.AddListener(() =>
            {
                _scrollbar.value = Mathf.Clamp01(_scrollbar.value - StepSize);
            });
        }

        protected override void Start()
        {
            switch (_scrollbar.direction)
            {
                case Scrollbar.Direction.LeftToRight:
                    _stepPrevButtonImage.transform.eulerAngles = Vector3.zero;
                    _stepNextButtonImage.transform.eulerAngles = new Vector3(0f, 0f, 180f);
                    break;
                case Scrollbar.Direction.RightToLeft:
                    _stepPrevButtonImage.transform.eulerAngles = new Vector3(0f, 0f, 180f);
                    _stepNextButtonImage.transform.eulerAngles = Vector3.zero;
                    break;
                case Scrollbar.Direction.BottomToTop:
                    _stepPrevButtonImage.transform.eulerAngles = new Vector3(0f, 0f, 90f);
                    _stepNextButtonImage.transform.eulerAngles = new Vector3(0f, 0f, 270f);
                    break;
                case Scrollbar.Direction.TopToBottom:
                    _stepPrevButtonImage.transform.eulerAngles = new Vector3(0f, 0f, 270f);
                    _stepNextButtonImage.transform.eulerAngles = new Vector3(0f, 0f, 90f);
                    break;
            }

            switch (_scrollbar.direction)
            {
                case Scrollbar.Direction.LeftToRight:
                case Scrollbar.Direction.RightToLeft:
                    _animHorizontal.SampleAnimation(gameObject, 0f);
                    break;
                case Scrollbar.Direction.BottomToTop:
                case Scrollbar.Direction.TopToBottom:
                    _animVertical.SampleAnimation(gameObject, 0f);
                    break;
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _isPointerEntered = true;
            
            if (_shrinkTime.HasValue)
            {
                _shrinkTime = 0;
                return;
            }
            
            switch (_scrollbar.direction)
            {
                case Scrollbar.Direction.LeftToRight:
                case Scrollbar.Direction.RightToLeft:
                    AnimationClipUtility.RunClip(_animHorizontal, gameObject, 0.15f);
                    break;
                case Scrollbar.Direction.BottomToTop:
                case Scrollbar.Direction.TopToBottom:
                    AnimationClipUtility.RunClip(_animVertical, gameObject, 0.15f);
                    break;
            }
        }
        
        public void OnPointerExit(PointerEventData eventData)
        {
            _shrinkTime = 0;
            _isPointerEntered = false;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            _isDragging = true;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            _isDragging = false;
        }

        private void Update()
        {
            if (_isDragging) return;
            if (_isPointerEntered) return;
            if (!_shrinkTime.HasValue) return;
            
            _shrinkTime += Time.unscaledDeltaTime;

            if (_shrinkTime >= _shrinkDelay)
            {
                switch (_scrollbar.direction)
                {
                    case Scrollbar.Direction.LeftToRight:
                    case Scrollbar.Direction.RightToLeft:
                        AnimationClipUtility.RunClipReversed(_animHorizontal, gameObject, 0.15f);
                        break;
                    case Scrollbar.Direction.BottomToTop:
                    case Scrollbar.Direction.TopToBottom:
                        AnimationClipUtility.RunClipReversed(_animVertical, gameObject, 0.15f);
                        break;
                }
                
                _shrinkTime = null;
            }
        }
    }
}