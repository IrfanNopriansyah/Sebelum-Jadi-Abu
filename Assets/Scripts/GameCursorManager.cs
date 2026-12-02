using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Mengelola kursor kustom game di seluruh scene secara otomatis:
/// - Default : Panah hijau
/// - Hover tombol/UI interaktif : Tangan menunjuk (Pointer)
/// - Klik tombol/UI interaktif  : Tangan menggenggam (Click)
/// - Mode Inspeksi Scene 2      : Kaca pembesar (Inspect)
/// </summary>
public class GameCursorManager : MonoBehaviour
{
    private enum CursorVisualState
    {
        None,
        Default,
        Pointer,
        Click,
        Inspect
    }

    private static readonly Vector2 DefaultHotspot = new Vector2(10f, 6f);
    private static readonly Vector2 PointerHotspot = new Vector2(14f, 6f);
    private static readonly Vector2 ClickHotspot = new Vector2(18f, 12f);
    private static readonly Vector2 InspectHotspot = new Vector2(22f, 22f);

    private static GameCursorManager _instance;

    private Texture2D _defaultCursor;
    private Texture2D _pointerCursor;
    private Texture2D _clickCursor;
    private Texture2D _inspectCursor;

    private CursorVisualState _currentState = CursorVisualState.None;
    private bool _inspectionMode;

    private PointerEventData _pointerEventData;
    private EventSystem _cachedEventSystem;
    private readonly List<RaycastResult> _raycastResults = new List<RaycastResult>(16);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        EnsureInstance();
    }

    public static GameCursorManager Instance => EnsureInstance();

    private static GameCursorManager EnsureInstance()
    {
        if (_instance != null)
        {
            return _instance;
        }

        GameObject go = new GameObject("GameCursorManager");
        _instance = go.AddComponent<GameCursorManager>();
        DontDestroyOnLoad(go);
        return _instance;
    }

    /// <summary>
    /// Mengaktifkan atau menonaktifkan kursor kaca pembesar (digunakan pada fase Inspeksi Hutan di Scene02).
    /// </summary>
    public static void SetInspectionMode(bool active)
    {
        if (_instance == null && !active)
        {
            return;
        }

        GameCursorManager mgr = EnsureInstance();
        mgr._inspectionMode = active;
        mgr.RefreshCursor(force: true);
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        _defaultCursor = Resources.Load<Texture2D>("Cursors/Cursor_Default");
        _pointerCursor = Resources.Load<Texture2D>("Cursors/Cursor_Pointer");
        _clickCursor = Resources.Load<Texture2D>("Cursors/Cursor_Click");
        _inspectCursor = Resources.Load<Texture2D>("Cursors/Cursor_Inspect");

        SceneManager.sceneLoaded += OnSceneLoaded;
        ApplyState(CursorVisualState.Default, force: true);
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            _instance = null;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        _inspectionMode = false;
        _cachedEventSystem = null;
        _pointerEventData = null;
        RefreshCursor(force: true);
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus)
        {
            RefreshCursor(force: true);
        }
    }

    private void Update()
    {
        RefreshCursor(force: false);
    }

    private void RefreshCursor(bool force)
    {
        bool hoveringUiControl = IsHoveringInteractiveUI(out bool hoveringHotspot);
        bool mouseDown = Input.GetMouseButton(0);

        CursorVisualState targetState;

        if (_inspectionMode)
        {
            // Saat inspeksi Scene 2: tombol HUD/Menu tetap pakai pointer/click,
            // sedangkan area hutan dan hotspot memakai kaca pembesar.
            if (hoveringUiControl && !hoveringHotspot)
            {
                targetState = mouseDown ? CursorVisualState.Click : CursorVisualState.Pointer;
            }
            else
            {
                targetState = CursorVisualState.Inspect;
            }
        }
        else
        {
            if (hoveringUiControl)
            {
                targetState = mouseDown ? CursorVisualState.Click : CursorVisualState.Pointer;
            }
            else
            {
                targetState = CursorVisualState.Default;
            }
        }

        ApplyState(targetState, force);
    }

    private bool IsHoveringInteractiveUI(out bool hoveringHotspot)
    {
        hoveringHotspot = false;

        EventSystem currentEventSystem = EventSystem.current;
        if (currentEventSystem == null)
        {
            return false;
        }

        if (_cachedEventSystem != currentEventSystem || _pointerEventData == null)
        {
            _cachedEventSystem = currentEventSystem;
            _pointerEventData = new PointerEventData(currentEventSystem);
        }

        _pointerEventData.position = Input.mousePosition;
        _raycastResults.Clear();
        currentEventSystem.RaycastAll(_pointerEventData, _raycastResults);

        if (_raycastResults.Count == 0)
        {
            return false;
        }

        // Periksa objek teratas yang menerima raycast
        GameObject topHit = _raycastResults[0].gameObject;
        if (topHit == null)
        {
            return false;
        }

        if (topHit.GetComponentInParent<ForestHotspotItem>() != null)
        {
            hoveringHotspot = true;
            return true;
        }

        Selectable selectable = topHit.GetComponentInParent<Selectable>();
        if (selectable != null && selectable.IsInteractable() && selectable.isActiveAndEnabled)
        {
            return true;
        }

        return false;
    }

    private void ApplyState(CursorVisualState state, bool force)
    {
        if (!force && state == _currentState)
        {
            return;
        }

        _currentState = state;

        switch (state)
        {
            case CursorVisualState.Pointer:
                SetCursorSafe(_pointerCursor, PointerHotspot);
                break;
            case CursorVisualState.Click:
                SetCursorSafe(_clickCursor, ClickHotspot);
                break;
            case CursorVisualState.Inspect:
                SetCursorSafe(_inspectCursor, InspectHotspot);
                break;
            default:
                SetCursorSafe(_defaultCursor, DefaultHotspot);
                break;
        }
    }

    private void SetCursorSafe(Texture2D texture, Vector2 hotspot)
    {
        if (texture != null)
        {
            Cursor.SetCursor(texture, hotspot, CursorMode.Auto);
        }
        else if (_defaultCursor != null)
        {
            Cursor.SetCursor(_defaultCursor, DefaultHotspot, CursorMode.Auto);
        }
        else
        {
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        }
    }
}
