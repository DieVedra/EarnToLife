using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class GlobalUIHandler
{
    private const float _opaque = 1f;
    private const float _transparent = 0f;
    private const float _maxRevealFrameTime = 1f / 15f;
    private const float _iconRotationDuration = 0.5f;
    private const float _iconRotationAngle = -180f;
    private const int _infiniteLoops = -1;

    private readonly GlobalUIAssetProvider _globalUIAssetProvider;
    private readonly CancellationTokenSource _lifetime = new CancellationTokenSource();
    private GlobalUIView _view;
    private CancellationTokenSource _curtainFade;
    private Tween _loadIconRotation;
    private bool _isShutDown;

    public Image CurtainImage => _view.CurtainImage;
    public Image LoadImage => _view.LoadImage;

    public GlobalUIHandler(GlobalUIAssetProvider globalUIAssetProvider)
    {
        _globalUIAssetProvider = globalUIAssetProvider;
    }

    public async UniTask Init()
    {
        if (_view != null)
        {
            return;
        }

        _view = await _globalUIAssetProvider.CreateGlobalUIView(_lifetime.Token);
        Object.DontDestroyOnLoad(_view.gameObject);
        CurtainImage.color = Color.black;
        CurtainImage.raycastTarget = true;
        CurtainImage.gameObject.SetActive(true);
        LoadImage.gameObject.SetActive(false);
    }

    public UniTask Cover(float duration, CancellationToken cancellationToken = default)
    {
        float remainingOpacity = _opaque - CurtainImage.color.a;
        return FadeCurtain(duration * remainingOpacity, true, cancellationToken);
    }

    public UniTask Reveal(float duration, CancellationToken cancellationToken = default)
    {
        return FadeCurtain(duration, false, cancellationToken);
    }

    public void ShowLoadingIcon()
    {
        if (_loadIconRotation != null)
        {
            return;
        }

        LoadImage.gameObject.SetActive(true);
        _loadIconRotation = LoadImage.rectTransform
            .DORotate(new Vector3(0f, 0f, _iconRotationAngle), _iconRotationDuration)
            .SetEase(Ease.Linear).SetLoops(_infiniteLoops, LoopType.Incremental).SetUpdate(true);
    }

    public void HideLoadingIcon()
    {
        _loadIconRotation?.Kill();
        _loadIconRotation = null;
        if (_view != null)
        {
            LoadImage.gameObject.SetActive(false);
        }
    }

    public void Shutdown()
    {
        if (_isShutDown)
        {
            return;
        }

        _isShutDown = true;
        _lifetime.Cancel();
        HideLoadingIcon();
        _globalUIAssetProvider.Unload();
        _view = null;
        _lifetime.Dispose();
    }

    private async UniTask FadeCurtain(float duration, bool blocksInput, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _curtainFade?.Cancel();
        using CancellationTokenSource fade = CancellationTokenSource.CreateLinkedTokenSource(_lifetime.Token, cancellationToken);
        _curtainFade = fade;
        Image curtain = CurtainImage;
        curtain.raycastTarget = blocksInput;
        curtain.gameObject.SetActive(true);

        try
        {
            if (blocksInput)
            {
                await curtain.DOFade(_opaque, duration).SetUpdate(true).WithCancellation(fade.Token);
            }
            else
            {
                await RevealCurtain(curtain, duration, fade.Token);
                fade.Token.ThrowIfCancellationRequested();
                curtain.gameObject.SetActive(false);
            }
        }
        finally
        {
            if (_curtainFade == fade)
            {
                _curtainFade = null;
            }
        }
    }

    private async UniTask RevealCurtain(Image curtain, float duration, CancellationToken cancellationToken)
    {
        // Render the covered scene before starting the fade, even after a long loading frame.
        await UniTask.WaitForEndOfFrame(cancellationToken);
        Tween tween = curtain.DOFade(_transparent, duration).SetUpdate(UpdateType.Manual, true).SetAutoKill(false);
        try
        {
            while (tween.IsActive() && !tween.IsComplete())
            {
                await UniTask.NextFrame(cancellationToken);
                float frameTime = Mathf.Min(Time.unscaledDeltaTime, _maxRevealFrameTime);
                tween.ManualUpdate(frameTime, frameTime);
            }
        }
        finally
        {
            tween.Kill();
        }
    }
}
