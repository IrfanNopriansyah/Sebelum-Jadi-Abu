using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Hotspot klik interaktif di atas Background hutan dengan indikator pin (? -> ✓) dan tooltip hover.
/// </summary>
public class ForestHotspotItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private ForestInspectableItem _data;
    private Action<ForestHotspotItem> _onClicked;

    private RectTransform _badgeRect;
    private Image _badgeImage;
    private TMP_Text _badgeLabel;
    private GameObject _tooltipObject;

    private bool _isInspected;
    private bool _isHovered;
    private float _pulseOffset;

    private static readonly Color UninspectedColor = new Color(0.92f, 0.56f, 0.16f, 0.95f);
    private static readonly Color InspectedColor = new Color(0.18f, 0.68f, 0.36f, 0.95f);

    public ForestInspectableItem Data => _data;
    public bool IsInspected => _isInspected;

    public void Initialize(
        ForestInspectableItem data,
        RectTransform badgeRect,
        Image badgeImage,
        TMP_Text badgeLabel,
        GameObject tooltipObject,
        Action<ForestHotspotItem> onClicked)
    {
        _data = data;
        _badgeRect = badgeRect;
        _badgeImage = badgeImage;
        _badgeLabel = badgeLabel;
        _tooltipObject = tooltipObject;
        _onClicked = onClicked;
        _pulseOffset = UnityEngine.Random.Range(0f, Mathf.PI * 2f);

        if (_tooltipObject != null)
        {
            _tooltipObject.SetActive(false);
        }

        Button button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(HandleClick);
        }

        RefreshVisual();
    }

    private void Update()
    {
        if (_badgeRect == null)
        {
            return;
        }

        float targetScale;
        if (_isHovered)
        {
            targetScale = 1.22f;
        }
        else if (!_isInspected)
        {
            targetScale = 1f + 0.10f * Mathf.Sin(Time.unscaledTime * 3.5f + _pulseOffset);
        }
        else
        {
            targetScale = 0.95f;
        }

        float current = _badgeRect.localScale.x;
        float next = Mathf.Lerp(current, targetScale, Time.unscaledDeltaTime * 12f);
        _badgeRect.localScale = new Vector3(next, next, 1f);
    }

    public void MarkInspected()
    {
        if (_isInspected)
        {
            return;
        }

        _isInspected = true;
        RefreshVisual();
    }

    private void RefreshVisual()
    {
        if (_badgeImage != null)
        {
            _badgeImage.color = _isInspected ? InspectedColor : UninspectedColor;
        }

        if (_badgeLabel != null)
        {
            _badgeLabel.text = _isInspected ? "✓" : "?";
        }
    }

    private void HandleClick()
    {
        _onClicked?.Invoke(this);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _isHovered = true;
        if (_tooltipObject != null)
        {
            _tooltipObject.SetActive(true);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _isHovered = false;
        if (_tooltipObject != null)
        {
            _tooltipObject.SetActive(false);
        }
    }
}
