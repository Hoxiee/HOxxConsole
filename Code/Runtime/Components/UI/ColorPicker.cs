using System;
using System.Collections.Generic;
using NiGames.Essentials;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HOxxConsole.Components.UI
{
    [AddComponentMenu(Constants.Menu.UI + "Color Picker")]
    public sealed class ColorPicker : MonoBehaviour
    {
        [Title("General")]
        [SerializeField] private RectTransform _container;
        
        [Title("Config")]
        [SerializeField] private bool _useAlpha;
        [SerializeField] private bool _closeAfterTheEnd;
        [SerializeField] private bool _setupInitialColor;
        [SerializeField] private Color _initialColor;

        [Title("Components")]
        [SerializeField] private Slider _mainColorSlider;
        [SerializeField] private RawImage _brightnessColorImage;
        [SerializeField] private RectTransform _positionIndicator;
        
        [Space]
        [SerializeField] private RectTransform _rComponent;
        [SerializeField] private RectTransform _gComponent;
        [SerializeField] private RectTransform _bComponent;
        [SerializeField] private RectTransform _aComponent;
        
        [Space]
        [SerializeField] private TMP_InputField _hexaInput;
        [SerializeField] private Image _colorPreview;
        
        [Space]
        [SerializeField] private Button _applyButton;
        [SerializeField] private Button _cancelButton;

        public event Action<Color> ColorSelected;
        public event Action<Color> ColorChanged;
        
        private Camera _canvasCamera;
        
        public Slider RSlider { get; private set; }
        public Slider GSlider { get; private set; }
        public Slider BSlider { get; private set; }
        public Slider ASlider { get; private set; }
        
        public TMP_InputField RInput { get; private set; }
        public TMP_InputField GInput { get; private set; }
        public TMP_InputField BInput { get; private set; }
        public TMP_InputField AInput { get; private set; }

        public RawImage RSliderImage { get; private set; }
        public RawImage GSliderImage { get; private set; }
        public RawImage BSliderImage { get; private set; }
        public RawImage ASliderImage { get; private set; }

        public RawImage RSliderImageSecondary { get; private set; }
        public RawImage GSliderImageSecondary { get; private set; }
        public RawImage BSliderImageSecondary { get; private set; }

        private bool _canInteract;
        private Color32 _originalColor;
        private Color32 _modifiedColor;
        private ColorHsv _hsvColor;
        
        private readonly List<Action> _applyCallbacks = new List<Action>(3);
        private readonly List<Action> _cancelCallbacks = new List<Action>(3);
        
        public Slider MainColorSlider => _mainColorSlider;
        public TMP_InputField HEXAInput => _hexaInput;
        
        private void Awake()
        {
            _canInteract = true;
            _canvasCamera = GetComponentInParent<Canvas>().worldCamera;
            
            RSlider = _rComponent.GetComponentInChildren<Slider>();
            GSlider = _gComponent.GetComponentInChildren<Slider>();
            BSlider = _bComponent.GetComponentInChildren<Slider>();
            ASlider = _aComponent.GetComponentInChildren<Slider>();
            
            RInput = _rComponent.GetComponentInChildren<TMP_InputField>();
            GInput = _gComponent.GetComponentInChildren<TMP_InputField>();
            BInput = _bComponent.GetComponentInChildren<TMP_InputField>();
            AInput = _aComponent.GetComponentInChildren<TMP_InputField>();
            
            if (RSlider) RSliderImage = RSlider.GetComponentInChildren<RawImage>();
            if (GSlider) GSliderImage = GSlider.GetComponentInChildren<RawImage>();
            if (BSlider) BSliderImage = BSlider.GetComponentInChildren<RawImage>();
            if (ASlider) ASliderImage = ASlider.GetComponentsInChildren<RawImage>()[1];
            
            if (RSliderImage) RSliderImageSecondary = RSliderImage.GetComponentsInChildren<RawImage>()[1];
            if (GSliderImage) GSliderImageSecondary = GSliderImage.GetComponentsInChildren<RawImage>()[1];
            if (BSliderImage) BSliderImageSecondary = BSliderImage.GetComponentsInChildren<RawImage>()[1];
            
            if (_setupInitialColor)
            {
                Refresh(true);
                SetColor(_initialColor);
            }
            
            _originalColor = _initialColor;
            
            if (_mainColorSlider) _mainColorSlider.onValueChanged.AddListener(SetMain);
            
            if (RSlider) RSlider.onValueChanged.AddListener(SetR);
            if (GSlider) GSlider.onValueChanged.AddListener(SetG);
            if (BSlider) BSlider.onValueChanged.AddListener(SetB);
            if (ASlider) ASlider.onValueChanged.AddListener(SetA);
            
            if (RInput) RInput.onEndEdit.AddListener(SetR);
            if (GInput) GInput.onEndEdit.AddListener(SetG);
            if (BInput) BInput.onEndEdit.AddListener(SetB);
            if (AInput) AInput.onEndEdit.AddListener(SetA);

            if (_hexaInput)
            {
                _hexaInput.placeholder.GetComponent<TMP_Text>().SetText("RRGGBB" + (_useAlpha ? "AA" : ""));
                _hexaInput.characterLimit = _useAlpha ? 8 : 6;

                _hexaInput.onEndEdit.AddListener(TrySetColorFromInput);

                void TrySetColorFromInput(string value)
                {
                    if (ColorUtility.TryParseHtmlString($"#{value}", out var color))
                    {
                        SetColor(color);
                    }
                }
            }

            if (_cancelButton)
            {
                _cancelButton.onClick.AddListener(Cancel);
            }

            if (_applyButton)
            {
                _applyButton.onClick.AddListener(Apply);
            }
        }

        public void AddApplyCallback(Action callback)
        {
            _applyCallbacks.Add(callback);
        }

        public void AddCancelCallback(Action callback)
        {
            _cancelCallbacks.Add(callback);
        }
        
        public void Show()
        {
            _container.gameObject.SetActive(true);
        }
        
        public void Hide()
        {
            _container.gameObject.SetActive(false);
        }
        
        public void Apply()
        {
            _originalColor = _modifiedColor;
            
            foreach (var callback in _applyCallbacks)
            {
                callback?.Invoke();
            }

            Done();
        }

        public void Cancel()
        {
            _modifiedColor = _originalColor;
            
            foreach (var callback in _cancelCallbacks)
            {
                callback?.Invoke();
            }
            
            Refresh(true);

            Done();
        }

        public Color GetOriginalColor()
        {
            return _originalColor;
        }

        public Color GetCurrentColor()
        {
            return _modifiedColor;
        }

        public void SetIndicator()
        {
            var pointerPosition = Vector2.zero;

#if ENABLE_INPUT_SYSTEM
            if (UnityEngine.InputSystem.Touchscreen.current != null)
            {
                pointerPosition = UnityEngine.InputSystem.Touchscreen.current.position.ReadValue();
            }
            
            if (UnityEngine.InputSystem.Mouse.current != null)
            {
                pointerPosition = UnityEngine.InputSystem.Mouse.current.position.ReadValue();
            }
#elif ENABLE_LEGACY_INPUT_MANAGER
            if (Input.touchCount > 0)
            {
                pointerPosition = Input.GetTouch(0).position;
            }

            if (Input.mousePresent)
            {
                pointerPosition = Input.mousePosition;
            }
#endif

            var rect = (RectTransform) _positionIndicator.parent;
            
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, pointerPosition, _canvasCamera, out var localPoint);
            localPoint = Rect.PointToNormalized(rect.rect, localPoint);

            if (_positionIndicator.anchorMin == localPoint) return;
            
            _positionIndicator.anchorMin = localPoint;
            _positionIndicator.anchorMax = localPoint;

            _hsvColor.S = localPoint.x;
            _hsvColor.V = localPoint.y;
                
            Refresh();
        }

        public void SetOriginalColor(Color color)
        {
            _originalColor = color;
        }
        
        public void SetColor(Color color)
        {
            if (!_canInteract) return;
            
            SetValue(color);
        }
        
        public void SetMain(float value)
        {
            if (!_canInteract) return;

            _hsvColor.H = value / 360;
            
            Refresh();
        }
        
        public void SetR(string value) => SetValue(ColorElement.R, value);
        public void SetR(float value) => SetValue(ColorElement.R, value);
        public void SetR(byte value) => SetValue(ColorElement.R, value);

        public void SetG(string value) => SetValue(ColorElement.G, value);
        public void SetG(float value) => SetValue(ColorElement.G, value);
        public void SetG(byte value) => SetValue(ColorElement.G, value);

        public void SetB(string value) => SetValue(ColorElement.B, value);
        public void SetB(float value) => SetValue(ColorElement.B, value);
        public void SetB(byte value) => SetValue(ColorElement.B, value);
        
        public void SetA(string value) => SetValue(ColorElement.A, value);
        public void SetA(float value) => SetValue(ColorElement.A, value);
        public void SetA(byte value) => SetValue(ColorElement.A, value);
        
        public void SetRGB(string value) => SetValue(ColorElement.RGB, value);
        public void SetRGB(float value) => SetValue(ColorElement.RGB, value);
        public void SetRGB(byte value) => SetValue(ColorElement.RGB, value);

        public void SetRGBA(string value) => SetValue(ColorElement.RGBA, value);
        public void SetRGBA(float value) => SetValue(ColorElement.RGBA, value);
        public void SetRGBA(byte value) => SetValue(ColorElement.RGBA, value);

        public void SetHEXA(string value)
        {
            if (ColorUtility.TryParseHtmlString($"#{value}", out var color))
            {
                if (!_useAlpha) color.a = 1f;
                
                SetValue(color);
            }
            else
            {
                _hexaInput.text = _useAlpha 
                    ? ColorUtility.ToHtmlStringRGBA(_modifiedColor) 
                    : ColorUtility.ToHtmlStringRGB(_modifiedColor);
            }
        }
        
        private void Done()
        {
            ColorSelected?.Invoke(_modifiedColor);
            ColorChanged?.Invoke(_modifiedColor);
            
            if (_closeAfterTheEnd)
            {
                Hide();
            }
        }

        private void SetValue(ColorElement colorElement, string value)
        {
            if (!_canInteract) return;
            
            if (int.TryParse(value, out var num))
            {
                SetValue(colorElement, (byte) Mathf.Clamp(num, 0, 255));
            }
        }
        
        private void SetValue(ColorElement colorElement, float value)
        {
            if (!_canInteract) return;
            
            var finalValue = (byte) Mathf.Clamp(value, 0, 255);
            
            SetValue(colorElement, finalValue);
        }
        
        private void SetValue(ColorElement colorElement, byte value)
        {
            if (!_canInteract) return;
            
            var setR = (colorElement & ColorElement.R) != 0;
            var setG = (colorElement & ColorElement.G) != 0;
            var setB = (colorElement & ColorElement.B) != 0;
            var setA = _useAlpha && (colorElement & ColorElement.A) != 0;

            if (setR || setG || setB)
            {
                if (setR) _modifiedColor.r = value;
                if (setG) _modifiedColor.g = value;
                if (setB) _modifiedColor.b = value;
                
                Refresh(true);
            }
            
            if (setA)
            {
                _hsvColor.A = (float) value / 255;
                    
                Refresh();
            }
        }
        
        private void SetValue(Color32 color)
        {
            if (!_canInteract) return;
            
            _modifiedColor.r = color.r;
            _modifiedColor.g = color.g;
            _modifiedColor.b = color.b;

            Refresh(true);
            
            if (_useAlpha)
            {
                _hsvColor.A = (float) color.a / 255;
                
                Refresh();
            }
        }
        
        private void Refresh(bool refreshHSV = false)
        {
            _canInteract = false;
            
            if (refreshHSV)
            {
                _hsvColor = _modifiedColor;
            }
            else
            {
                _modifiedColor = _hsvColor;
            }
            
            _mainColorSlider.value = _hsvColor.H * 360;

            if (_rComponent)
            {
                RSlider.value = _modifiedColor.r;
                RInput.text = _modifiedColor.r.ToString();
                RSliderImage.color = new Color32(255, _modifiedColor.g, _modifiedColor.b, 255);
                RSliderImageSecondary.color = new Color32(0, _modifiedColor.g, _modifiedColor.b, 255);
            }

            if (_rComponent)
            {
                GSlider.value = _modifiedColor.g;
                GInput.text = _modifiedColor.g.ToString();
                GSliderImage.color = new Color32(_modifiedColor.r, 255, _modifiedColor.b, 255);
                GSliderImageSecondary.color = new Color32(_modifiedColor.r, 0, _modifiedColor.b, 255);
            }

            if (_rComponent)
            {
                BSlider.value = _modifiedColor.b;
                BInput.text = _modifiedColor.b.ToString();
                BSliderImage.color = new Color32(_modifiedColor.r, _modifiedColor.g, 255, 255);
                BSliderImageSecondary.color = new Color32(_modifiedColor.r, _modifiedColor.g, 0, 255);
            }
            
            if (_useAlpha && _aComponent)
            {
               ASlider.value = _modifiedColor.a;
               AInput.text = _modifiedColor.a.ToString();
               ASliderImage.color = new Color32(_modifiedColor.r, _modifiedColor.g, _modifiedColor.b, 255);
            }
            
            _brightnessColorImage.color = Color.HSVToRGB(_hsvColor.H, 1f, 1f);
            
            _positionIndicator.anchorMin = new Vector2(_hsvColor.S, _hsvColor.V);
            _positionIndicator.anchorMax = _positionIndicator.anchorMin;
            
            _hexaInput.text = _useAlpha
                ? ColorUtility.ToHtmlStringRGBA(_modifiedColor)
                : ColorUtility.ToHtmlStringRGB(_modifiedColor);
            _colorPreview.color = _modifiedColor;
            
            ColorSelected?.Invoke(_modifiedColor);
            
            _canInteract = true;
        }

        [Flags]
        private enum ColorElement
        {
            RGBA = R | G | B | A,
            RGB = R | G | B,
            R = 1,
            G = 1 << 1,
            B = 1 << 2,
            A = 1 << 3,
        }
    }
}