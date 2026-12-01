using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class PanelBackgroundHandler
{
    private const string _blurAmountName = "_BlurAmount";
    private const float _fullBlur = 0.5f;
    private readonly RawImage _view;
    private readonly ValuesPanelHandler _values;
    private readonly Material _originalMaterial;
    private readonly Material _blurMaterial;
    private Texture2D _screenshot;
    private RenderTexture _cachedFrame;
    private Tween _transition;
    private int _version;

    public PanelBackgroundHandler(RawImage view, ValuesPanelHandler values)
    {
        _view = view;
        _values = values;
        _originalMaterial = view.material;
        _blurMaterial = new Material(_originalMaterial);
        _view.gameObject.SetActive(false);
        Application.focusChanged += OnFocusChanged;
    }

    public async UniTask Show(CancellationToken cancellationToken)
    {
        int version = ++_version;
        _transition?.Kill();
        _view.texture = null;
        ReleaseTextures();
        _view.color = Color.clear;
        _view.material = _blurMaterial;
        _blurMaterial.SetFloat(_blurAmountName, 0f);
        _view.raycastTarget = true;
        _view.gameObject.SetActive(true);

        await UniTask.WaitForEndOfFrame(cancellationToken);
        if (version != _version) return;

        _screenshot = ScreenCapture.CaptureScreenshotAsTexture();
        _view.texture = _screenshot;
        await Animate(_fullBlur, _values.DarkenedFrameBackgroundColor, cancellationToken);
        if (version == _version && !cancellationToken.IsCancellationRequested)
        {
            CacheFrame();
        }
    }

    public async UniTask Hide(CancellationToken cancellationToken)
    {
        int version = ++_version;
        _transition?.Kill();
        _view.raycastTarget = false;
        _view.texture = _screenshot;
        _view.material = _blurMaterial;
        if (_screenshot != null)
        {
            await Animate(0f, _values.ClearFrameBackgroundColor, cancellationToken);
        }
        if (version != _version) return;

        _view.gameObject.SetActive(false);
        _view.texture = null;
        ReleaseTextures();
    }

    public void Dispose()
    {
        ++_version;
        Application.focusChanged -= OnFocusChanged;
        _transition?.Kill();
        if (_view != null)
        {
            _view.texture = null;
            _view.material = _originalMaterial;
        }
        ReleaseTextures();
        Object.Destroy(_blurMaterial);
    }

    private UniTask Animate(float endBlur, Color endColor, CancellationToken cancellationToken)
    {
        float startBlur = _blurMaterial.GetFloat(_blurAmountName);
        Color startColor = _view.color;
        _transition = DOVirtual.Float(0f, 1f, _values.FrameBackgroundDurationFade, progress =>
        {
            _blurMaterial.SetFloat(_blurAmountName, Mathf.Lerp(startBlur, endBlur, progress));
            _view.color = Color.Lerp(startColor, endColor, progress);
        }).SetUpdate(true);
        return _transition.WithCancellation(cancellationToken);
    }

    private void CacheFrame()
    {
        if (_cachedFrame == null)
        {
            _cachedFrame = new RenderTexture(_screenshot.width, _screenshot.height, 0, RenderTextureFormat.ARGB32)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
        }
        if (!_cachedFrame.IsCreated() && !_cachedFrame.Create()) return;

        RenderTexture previousTarget = RenderTexture.active;
        bool previousSrgbWrite = GL.sRGBWrite;
        try
        {
            GL.sRGBWrite = _cachedFrame.sRGB;
            Graphics.Blit(_screenshot, _cachedFrame, _blurMaterial, 0);
        }
        finally
        {
            RenderTexture.active = previousTarget;
            GL.sRGBWrite = previousSrgbWrite;
        }

        _view.texture = _cachedFrame;
        _view.material = null;
    }

    private void OnFocusChanged(bool focused)
    {
        if (focused && _cachedFrame != null && _view.texture == _cachedFrame && !_cachedFrame.IsCreated())
        {
            CacheFrame();
        }
    }

    private void ReleaseTextures()
    {
        if (_cachedFrame != null)
        {
            _cachedFrame.Release();
            Object.Destroy(_cachedFrame);
            _cachedFrame = null;
        }
        if (_screenshot != null)
        {
            Object.Destroy(_screenshot);
            _screenshot = null;
        }
    }
}
