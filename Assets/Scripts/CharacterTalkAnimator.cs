using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Daftar ekspresi karakter yang didukung oleh CharacterTalkAnimator.
/// </summary>
public enum CharacterExpression
{
    Normal,
    Sad,
    Shocked,
    Angry,
    Doubt,
    Ready,
    Smile,
    Serious,
    Ambitious,
    Smirk
}

/// <summary>
/// Menganimasikan mulut karakter (bergantian antara sprite Normal dan Talk),
/// pergantian sprite ekspresi sambil menjaga rasio aspek, serta gerakan halus
/// saat TextCreator sedang mengetik dialog.
/// </summary>
[RequireComponent(typeof(Image))]
public class CharacterTalkAnimator : MonoBehaviour
{
    private const float FallbackHeight = 900f;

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
    private Vector2 _activeAnchoredPos;
    private float _baseHeight;
    private bool _hasBaseLayout;

    private readonly Dictionary<CharacterExpression, Sprite> _expressionCache = new Dictionary<CharacterExpression, Sprite>();
    private readonly Dictionary<CharacterExpression, Sprite> _expressionTalkCache = new Dictionary<CharacterExpression, Sprite>();
    private CharacterExpression _currentExpression = CharacterExpression.Normal;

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

    /// <summary>
    /// Mengubah ekspresi aktif karakter pada GameObject ini (null-safe).
    /// </summary>
    public static void SetExpression(GameObject characterObject, CharacterExpression expression)
    {
        if (characterObject == null)
        {
            return;
        }

        CharacterTalkAnimator animator = characterObject.GetComponent<CharacterTalkAnimator>();
        if (animator != null)
        {
            animator.SetExpression(expression);
        }
    }

    /// <summary>
    /// Mengubah ekspresi karakter dan langsung menerapkan sprite beserta rasio aspeknya.
    /// </summary>
    public void SetExpression(CharacterExpression expression)
    {
        CacheComponents();
        _currentExpression = expression;
        _mouthOpen = false;
        _toggleTimer = 0f;

        Sprite targetSprite = GetIdleSpriteForCurrentExpression();
        ApplySpriteAndAspect(targetSprite);
    }

    private void CacheComponents()
    {
        if (_image == null)
        {
            _image = GetComponent<Image>();
            if (_image != null)
            {
                _image.preserveAspect = true;
            }
        }

        if (_rectTransform == null)
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        if (!_hasBaseLayout && _rectTransform != null)
        {
            _baseAnchoredPos = _rectTransform.anchoredPosition;
            _activeAnchoredPos = _baseAnchoredPos;
            _baseHeight = _rectTransform.sizeDelta.y > 0f ? _rectTransform.sizeDelta.y : FallbackHeight;
            _hasBaseLayout = true;
        }

        if (normalSprite == null && _image != null)
        {
            normalSprite = _image.sprite;
        }
    }

    private void Update()
    {
        if (_image == null || normalSprite == null)
        {
            return;
        }

        bool typing = TextCreator.isTyping;
        Sprite idleSprite = GetIdleSpriteForCurrentExpression();

        if (typing)
        {
            Sprite activeTalkSprite = GetTalkSpriteForCurrentExpression();
            bool hasMouthAnimation = activeTalkSprite != null && activeTalkSprite != idleSprite;

            if (hasMouthAnimation)
            {
                if (!_wasTyping)
                {
                    // Mulai bicara: langsung buka mulut pada frame pertama agar responsif
                    _mouthOpen = true;
                    _toggleTimer = 0f;
                    _bobTime = 0f;
                    ApplySpriteAndAspect(activeTalkSprite);
                }
                else
                {
                    _toggleTimer += Time.deltaTime;
                    if (_toggleTimer >= talkToggleInterval)
                    {
                        _toggleTimer -= talkToggleInterval;
                        _mouthOpen = !_mouthOpen;
                        ApplySpriteAndAspect(_mouthOpen ? activeTalkSprite : idleSprite);
                    }
                }
            }
            else if (!_wasTyping)
            {
                _bobTime = 0f;
                ApplySpriteAndAspect(idleSprite);
            }

            if (_hasBaseLayout && _rectTransform != null && talkBobAmplitude > 0f)
            {
                _bobTime += Time.deltaTime;
                float yOffset = Mathf.Abs(Mathf.Sin(_bobTime * talkBobSpeed)) * talkBobAmplitude;
                _rectTransform.anchoredPosition = _activeAnchoredPos + new Vector2(0f, yOffset);
            }
        }
        else
        {
            if (_wasTyping || _mouthOpen)
            {
                _mouthOpen = false;
                _toggleTimer = 0f;
                ApplySpriteAndAspect(idleSprite);
            }

            if (_hasBaseLayout && _rectTransform != null)
            {
                _rectTransform.anchoredPosition = Vector2.Lerp(
                    _rectTransform.anchoredPosition,
                    _activeAnchoredPos,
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

        ApplySpriteAndAspect(GetIdleSpriteForCurrentExpression());

        if (_hasBaseLayout && _rectTransform != null)
        {
            _rectTransform.anchoredPosition = _activeAnchoredPos;
        }
    }

    private Sprite GetIdleSpriteForCurrentExpression()
    {
        if (_currentExpression == CharacterExpression.Normal)
        {
            return normalSprite;
        }

        if (_expressionCache.TryGetValue(_currentExpression, out Sprite cached) && cached != null)
        {
            return cached;
        }

        string resourcePrefix = GetCharacterResourcePrefix();
        Sprite loaded = Resources.Load<Sprite>(resourcePrefix + _currentExpression.ToString());
        Sprite resolved = loaded != null ? loaded : normalSprite;
        _expressionCache[_currentExpression] = resolved;
        return resolved;
    }

    private Sprite GetTalkSpriteForCurrentExpression()
    {
        if (_currentExpression == CharacterExpression.Normal)
        {
            return talkSprite != null ? talkSprite : normalSprite;
        }

        if (_expressionTalkCache.TryGetValue(_currentExpression, out Sprite cached) && cached != null)
        {
            return cached;
        }

        string resourcePrefix = GetCharacterResourcePrefix();
        Sprite loaded = Resources.Load<Sprite>(resourcePrefix + _currentExpression.ToString() + "_Talk");
        Sprite resolved = loaded != null ? loaded : GetIdleSpriteForCurrentExpression();
        _expressionTalkCache[_currentExpression] = resolved;
        return resolved;
    }

    private string GetCharacterResourcePrefix()
    {
        if (gameObject.name.IndexOf("Wahyu", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            return "Characters/Pak Wahyu/Wahyu_";
        }

        return "Characters/Raka/Raka_";
    }

    private void ApplySpriteAndAspect(Sprite sprite)
    {
        if (_image == null || sprite == null)
        {
            return;
        }

        _image.sprite = sprite;

        if (_rectTransform != null && sprite.rect.height > 0f)
        {
            float targetHeight = _baseHeight > 0f ? _baseHeight : FallbackHeight;
            float aspect = sprite.rect.width / sprite.rect.height;
            float targetWidth = targetHeight * aspect;
            _rectTransform.sizeDelta = new Vector2(targetWidth, targetHeight);

            float minCenterX = targetWidth * _rectTransform.pivot.x + 20f;
            _activeAnchoredPos = new Vector2(Mathf.Max(_baseAnchoredPos.x, minCenterX), _baseAnchoredPos.y);
            if (!TextCreator.isTyping)
            {
                _rectTransform.anchoredPosition = _activeAnchoredPos;
            }
        }
    }
}
