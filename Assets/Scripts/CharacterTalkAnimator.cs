using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Menganimasikan mulut karakter (bergantian antara sprite Normal dan Talk)
/// serta gerakan halus saat TextCreator sedang mengetik dialog.
/// </summary>
[RequireComponent(typeof(Image))]
public class CharacterTalkAnimator : MonoBehaviour
{
    [Header("Sprites")]
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite talkSprite;

    [Header("Timing & Gerakan")]
    [SerializeField] private float talkToggleInterval = 0.12f;
    [SerializeField] private float talkBobAmplitude = 3.5f;
    [SerializeField] private float talkBobSpeed = 14f;

    private Image _image;
    private RectTransform _rectTransform;
    private Vector2 _baseAnchoredPos;
    private bool _hasBasePos;

    private float _toggleTimer;
    private float _bobTime;
    private bool _mouthOpen;
    private bool _wasTyping;

    private void Awake()
    {
        CacheComponents();
    }

    private void OnEnable()
    {
        CacheComponents();
        ResetToIdle();
    }

    private void OnDisable()
    {
        ResetToIdle();
    }

    private void CacheComponents()
    {
        if (_image == null)
        {
            _image = GetComponent<Image>();
        }

        if (_rectTransform == null)
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        if (!_hasBasePos && _rectTransform != null)
        {
            _baseAnchoredPos = _rectTransform.anchoredPosition;
            _hasBasePos = true;
        }

        if (normalSprite == null && _image != null)
        {
            normalSprite = _image.sprite;
        }
    }

    private void Update()
    {
        if (_image == null || normalSprite == null || talkSprite == null)
        {
            return;
        }

        bool typing = TextCreator.isTyping;

        if (typing)
        {
            if (!_wasTyping)
            {
                // Mulai bicara: langsung buka mulut pada frame pertama agar responsif
                _mouthOpen = true;
                _toggleTimer = 0f;
                _bobTime = 0f;
                _image.sprite = talkSprite;
            }
            else
            {
                _toggleTimer += Time.deltaTime;
                if (_toggleTimer >= talkToggleInterval)
                {
                    _toggleTimer -= talkToggleInterval;
                    _mouthOpen = !_mouthOpen;
                    _image.sprite = _mouthOpen ? talkSprite : normalSprite;
                }
            }

            if (_hasBasePos && _rectTransform != null && talkBobAmplitude > 0f)
            {
                _bobTime += Time.deltaTime;
                float yOffset = Mathf.Abs(Mathf.Sin(_bobTime * talkBobSpeed)) * talkBobAmplitude;
                _rectTransform.anchoredPosition = _baseAnchoredPos + new Vector2(0f, yOffset);
            }
        }
        else
        {
            if (_wasTyping || _mouthOpen)
            {
                _mouthOpen = false;
                _toggleTimer = 0f;
                _image.sprite = normalSprite;
            }

            if (_hasBasePos && _rectTransform != null)
            {
                _rectTransform.anchoredPosition = Vector2.Lerp(
                    _rectTransform.anchoredPosition,
                    _baseAnchoredPos,
                    Time.deltaTime * 18f);
            }
        }

        _wasTyping = typing;
    }

    private void ResetToIdle()
    {
        _wasTyping = false;
        _mouthOpen = false;
        _toggleTimer = 0f;
        _bobTime = 0f;

        if (_image != null && normalSprite != null)
        {
            _image.sprite = normalSprite;
        }

        if (_hasBasePos && _rectTransform != null)
        {
            _rectTransform.anchoredPosition = _baseAnchoredPos;
        }
    }
}
