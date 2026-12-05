using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class LoadingIndicatorHandler
{
    private const float _rotationDuration = 1f;
    private const float _rotationAngle = -360f;
    private const int _infiniteLoops = -1;
    private const float _transparent = 0f;

    private readonly Image _icon;
    private readonly CanvasActivityCounter _canvasActivity;
    private readonly Quaternion _initialRotation;
    private readonly Color _visibleColor;
    private CancellationTokenSource _rotation;
    private CancellationTokenSource _fade;

    public LoadingIndicatorHandler(Image icon, CanvasActivityCounter canvasActivity)
    {
        _icon = icon;
        _canvasActivity = canvasActivity;
        _initialRotation = _icon.rectTransform.localRotation;
        _visibleColor = _icon.color;
        _canvasActivity.SetContentActive(_icon.gameObject, false);
    }

    public void Show()
    {
        _fade?.Cancel();
        _icon.color = _visibleColor;
        if (_rotation != null)
        {
            return;
        }

        _icon.rectTransform.localRotation = _initialRotation;
        _canvasActivity.SetContentActive(_icon.gameObject, true);
        _rotation = new CancellationTokenSource();
        Rotate(_rotation).Forget();
    }

    public async UniTask FadeOut(float duration, CancellationToken cancellationToken)
    {
        if (_rotation == null)
        {
            return;
        }

        cancellationToken.ThrowIfCancellationRequested();
        _fade?.Cancel();
        using CancellationTokenSource fade = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _fade = fade;
        try
        {
            await _icon.DOFade(_transparent, duration).SetUpdate(true).WithCancellation(fade.Token);
            fade.Token.ThrowIfCancellationRequested();
            StopRotation();
        }
        finally
        {
            if (_fade == fade)
            {
                _fade = null;
            }
        }
    }

    public void Dispose()
    {
        _fade?.Cancel();
        StopRotation();
    }

    private void StopRotation()
    {
        CancellationTokenSource rotation = _rotation;
        _rotation = null;
        rotation?.Cancel();
        _canvasActivity.SetContentActive(_icon.gameObject, false);
    }

    private async UniTask Rotate(CancellationTokenSource rotation)
    {
        try
        {
            await DOVirtual.Float(0f, _rotationAngle, _rotationDuration, angle =>
                {
                    _icon.rectTransform.localRotation = _initialRotation * Quaternion.AngleAxis(angle, Vector3.forward);
                })
                .SetEase(Ease.Linear)
                .SetLoops(_infiniteLoops, LoopType.Restart)
                .SetUpdate(true)
                .WithCancellation(rotation.Token);
        }
        finally
        {
            if (_rotation == rotation)
            {
                _rotation = null;
                if (_icon != null)
                {
                    _canvasActivity.SetContentActive(_icon.gameObject, false);
                }
            }

            rotation.Dispose();
        }
    }
}