using UnityEngine;

public class SpriteScreenFitter
{
    private SpriteRenderer _spriteRenderer;
    private Camera _camera;

    public SpriteScreenFitter(SpriteRenderer spriteRenderer, Camera camera)
    {
        _spriteRenderer = spriteRenderer;
        _camera = camera;
    }

    public void FitToScreen(Transform transform)
    {
        if (_spriteRenderer.sprite == null || _camera == null) return;

        // Размер спрайта в мировых единицах (без учёта масштаба)
        Vector2 spriteSize = _spriteRenderer.sprite.bounds.size;

        // Размер видимой области камеры в мировых единицах
        float cameraHeight = _camera.orthographicSize * 2f;
        Vector2 cameraSize = new Vector2(_camera.aspect * cameraHeight, cameraHeight);

        // Вычисляем необходимый масштаб по осям
        float scaleX = cameraSize.x / spriteSize.x;
        float scaleY = cameraSize.y / spriteSize.y;

        // Выбираем наибольший масштаб, чтобы спрайт гарантированно заполнил экран
        float scale = Mathf.Max(scaleX, scaleY);

        transform.localScale = new Vector3(scale, scale, 1f);
    }
}