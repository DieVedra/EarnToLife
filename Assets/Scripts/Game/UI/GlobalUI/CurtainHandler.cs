using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class CurtainHandler
{
    private const float _opaque = 1f;
    private const float _transparent = 0f;

    private readonly Image _curtain;
    private readonly CanvasActivityCounter _canvasActivity;
    private readonly CancellationToken _lifetimeToken;
    private CancellationTokenSource _activeFade;

    public CurtainHandler(Image curtain, CanvasActivityCounter canvasActivity, CancellationToken lifetimeToken)
    {
        _curtain = curtain;
        _canvasActivity = canvasActivity;
        _lifetimeToken = lifetimeToken;
        _curtain.color = Color.black;
        _curtain.raycastTarget = true;
        _canvasActivity.SetContentActive(_curtain.gameObject, true);
    }

    public UniTask Cover(float duration, CancellationToken cancellationToken)
    {
        float remainingOpacity = _opaque - _curtain.color.a;
        return Fade(_opaque, duration * remainingOpacity, cancellationToken);
    }

    public UniTask Reveal(float duration, Func<float, CancellationToken, UniTask> fadeIndicator, CancellationToken cancellationToken)
    {
        return Fade(_transparent, duration, cancellationToken, fadeIndicator);
    }

    private async UniTask Fade(float opacity, float duration, CancellationToken cancellationToken,
        Func<float, CancellationToken, UniTask> fadeIndicator = null)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _lifetimeToken.ThrowIfCancellationRequested();
        _activeFade?.Cancel();
        using CancellationTokenSource fade = CancellationTokenSource.CreateLinkedTokenSource(_lifetimeToken, cancellationToken);
        _activeFade = fade;
        CancellationToken fadeToken = fade.Token;
        bool isOpening = opacity == _transparent;
        _curtain.raycastTarget = !isOpening;
        _canvasActivity.SetContentActive(_curtain.gameObject, true);

        try
        {
            if (isOpening)
            {
                await UniTask.NextFrame(cancellationToken: fadeToken);
            }

            UniTask curtainFade = _curtain.DOFade(opacity, duration).SetUpdate(true).WithCancellation(fadeToken);
            if (isOpening)
            {
                await UniTask.WhenAll(curtainFade, fadeIndicator(duration, fadeToken));
            }
            else
            {
                await curtainFade;
            }
            fadeToken.ThrowIfCancellationRequested();
            if (isOpening)
            {
                _canvasActivity.SetContentActive(_curtain.gameObject, false);
            }
        }
        finally
        {
            if (_activeFade == fade)
            {
                _activeFade = null;
            }
        }
    }
}
