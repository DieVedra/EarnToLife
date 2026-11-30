using UnityEngine;

public class ResolutionSpriteScaler : MonoBehaviour
{
    private const float _referenceViewHeight = 10f;
    private const float _referenceAspect = 16f / 9f;
    private const float _referenceViewWidth = _referenceViewHeight * _referenceAspect;
    private const float _fullHeightMultiplier = 2f;

    [SerializeField] private Camera _camera;
    [SerializeField] private SpriteRenderer _startMenu;
    [SerializeField] private float _startMenuScaleDefault = 0.95f;
    [SerializeField] private SpriteRenderer _map;
    [SerializeField, Range(0f, 1f)] private float _mapViewportFill = 0.95f;
    [SerializeField] private SpriteRenderer _garage;
    [SerializeField] private float _garageScaleDefault = 0.95f;
    [SerializeField] private SpriteRenderer _background;

    private Vector2 _lastViewSize;

    public void Refresh()
    {
        if (_camera == null || _camera.orthographic == false)
        {
            return;
        }

        float viewHeight = _camera.orthographicSize * _fullHeightMultiplier;
        Vector2 viewSize = new Vector2(viewHeight * _camera.aspect, viewHeight);
        if (_lastViewSize.Equals(viewSize) || viewSize.x <= 0f || viewSize.y <= 0f)
        {
            return;
        }

        // Scale the reference framing uniformly so it covers the current viewport.
        float layoutScale = Mathf.Max(viewSize.x / _referenceViewWidth, viewSize.y / _referenceViewHeight);
        SetScale(_startMenu, _startMenuScaleDefault * layoutScale);
        SetMapScale(viewSize);
        SetScale(_garage, _garageScaleDefault * layoutScale);
        SetBackgroundSize(viewSize);

        _lastViewSize = viewSize;
    }

    private void SetScale(SpriteRenderer spriteRenderer, float scale)
    {
        Transform spriteTransform = spriteRenderer.transform;
        Vector3 localScale = spriteTransform.localScale;
        spriteTransform.localScale = new Vector3(scale, scale, localScale.z);
    }

    private void SetMapScale(Vector2 viewSize)
    {
        if (_map.sprite == null)
        {
            return;
        }

        Transform parent = _map.transform.parent;
        Vector3 parentScale = parent != null ? parent.lossyScale : Vector3.one;
        Vector3 spriteSize = _map.sprite.bounds.size;
        float unscaledWidth = spriteSize.x * Mathf.Abs(parentScale.x);
        float unscaledHeight = spriteSize.y * Mathf.Abs(parentScale.y);
        if (unscaledWidth <= 0f || unscaledHeight <= 0f)
        {
            return;
        }

        float scale = Mathf.Min(viewSize.x / unscaledWidth, viewSize.y / unscaledHeight);
        SetScale(_map, scale * _mapViewportFill);
    }

    private void SetBackgroundSize(Vector2 viewSize)
    {
        Vector3 worldScale = _background.transform.lossyScale;
        _background.size = new Vector2(viewSize.x / Mathf.Abs(worldScale.x), viewSize.y / Mathf.Abs(worldScale.y));
    }
}
