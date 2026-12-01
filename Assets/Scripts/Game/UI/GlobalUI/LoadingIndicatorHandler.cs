using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class LoadingIndicatorHandler
{
    private const float _rotationDuration = 0.5f;
    private const float _rotationAngle = -180f;
    private const int _infiniteLoops = -1;

    private readonly Image _icon;
    private readonly CanvasActivityCounter _canvasActivity;
    private CancellationTokenSource _rotation;

    public LoadingIndicatorHandler(Image icon, CanvasActivityCounter canvasActivity)
    {
        _icon = icon;
        _canvasActivity = canvasActivity;
        _canvasActivity.SetContentActive(_icon.gameObject, false);
    }

    public void Show()
    {
        if (_rotation != null)
        {
            return;
        }

        _canvasActivity.SetContentActive(_icon.gameObject, true);
        _rotation = new CancellationTokenSource();
        Rotate(_rotation).Forget();
    }

    public void Hide()
    {
        _rotation?.Cancel();
        _rotation = null;
        _canvasActivity.SetContentActive(_icon.gameObject, false);
    }

    private async UniTask Rotate(CancellationTokenSource rotation)
    {
        try
        {
            await _icon.rectTransform.DORotate(new Vector3(0f, 0f, _rotationAngle), _rotationDuration)
                .SetEase(Ease.Linear).SetLoops(_infiniteLoops, LoopType.Incremental).SetUpdate(true)
                .WithCancellation(rotation.Token);
        }
        finally
        {
            if (_rotation == rotation)
            {
                _rotation = null;
                _canvasActivity.SetContentActive(_icon.gameObject, false);
            }

            rotation.Dispose();
        }
    }
}
