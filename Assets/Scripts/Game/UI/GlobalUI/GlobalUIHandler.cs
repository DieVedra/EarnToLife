using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class GlobalUIHandler
{
    private readonly GlobalUIAssetProvider _globalUIAssetProvider;
    private readonly CancellationTokenSource _lifetime = new CancellationTokenSource();
    private GlobalUIView _view;
    private CanvasActivityCounter _canvasActivity;
    private CurtainHandler _curtainHandler;
    private LoadingIndicatorHandler _loadingIndicatorHandler;
    private NotificationsHandler _notificationsHandler;
    private bool _isInited = false;

    public Image CurtainImage => _view.CurtainImage;
    public Image LoadImage => _view.LoadImage;
    public int ActiveContentCount => _canvasActivity?.ActiveCount ?? 0;

    public GlobalUIHandler(GlobalUIAssetProvider globalUIAssetProvider)
    {
        _globalUIAssetProvider = globalUIAssetProvider;
    }

    public async UniTask Init(GameObject[] toActive)
    {
        if (_view == null && _isInited == false)
        {
            _isInited = true;
            _view = await _globalUIAssetProvider.CreateGlobalUIView(_lifetime.Token);
            Object.DontDestroyOnLoad(_view.gameObject);
            _canvasActivity = new CanvasActivityCounter(_view.gameObject);
            _curtainHandler = new CurtainHandler(_view.CurtainImage, _canvasActivity, _lifetime.Token);
            _loadingIndicatorHandler = new LoadingIndicatorHandler(_view.LoadImage, _canvasActivity);
            _notificationsHandler = new NotificationsHandler(_view.Notification, _canvasActivity);
        }
        foreach (var element in toActive)
        {
            element.SetActive(true);
        }
    }

    public UniTask Cover(float duration, CancellationToken cancellationToken = default)
    {
        return _curtainHandler.Cover(duration, cancellationToken);
    }

    public UniTask Reveal(float duration, CancellationToken cancellationToken = default)
    {
        return _curtainHandler.Reveal(duration, _loadingIndicatorHandler.FadeOut, cancellationToken);
    }

    public void ShowLoadingIcon()
    {
        _loadingIndicatorHandler?.Show();
    }

    public void BindNotifications(NotificationsProvider provider, Camera levelCamera)
    {
        _notificationsHandler.Bind(provider, levelCamera);
    }

    public void UnbindNotifications(NotificationsProvider provider)
    {
        _notificationsHandler?.Unbind(provider);
    }

    public void Shutdown()
    {
        _notificationsHandler?.Dispose();
        _notificationsHandler = null;
        _lifetime.Cancel();
        _loadingIndicatorHandler?.Dispose();
        _globalUIAssetProvider.Unload();
        _view = null;
        _canvasActivity = null;
        _curtainHandler = null;
        _loadingIndicatorHandler = null;
        _lifetime.Dispose();
    }
}
