using UnityEngine;

public class FarBackgroundParallax
{
    private readonly SpriteRenderer _panorama;
    private readonly Camera _camera;
    private readonly Transform _start;
    private readonly Transform _end;

    public FarBackgroundParallax(SpriteRenderer panorama, Camera camera, Transform start, Transform end)
    {
        _panorama = panorama;
        _camera = camera;
        _start = start;
        _end = end;
    }

    public void UpdatePosition()
    {
        float cameraX = _camera.transform.position.x;
        float progress = Mathf.InverseLerp(_start.position.x, _end.position.x, cameraX);
        float halfViewWidth = _camera.orthographicSize * _camera.aspect;
        Bounds bounds = _panorama.bounds;
        float scrollRange = bounds.size.x - halfViewWidth * 2f;
        float leftEdge = cameraX - halfViewWidth - progress * scrollRange;
        Transform layer = _panorama.transform;
        Vector3 position = layer.position;
        position.x += leftEdge - bounds.min.x;
        layer.position = position;
    }
}
