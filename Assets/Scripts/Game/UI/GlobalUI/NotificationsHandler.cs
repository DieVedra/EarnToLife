using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;

public class NotificationsHandler
{
    private const float _dayDelay = 1f;
    private const float _duration = 2f;
    private const float _fontSizeMultiplier = 0.9f;
    private const float _explosionFontSize = 100f;
    private const int _preloadCount = 3;

    private readonly TextMeshProUGUI _template;
    private readonly RectTransform _parent;
    private readonly CanvasActivityCounter _canvasActivity;
    private readonly PoolBase<TextMeshProUGUI> _texts;
    private readonly Queue<(string Text, float Delay)> _queue = new Queue<(string, float)>();

    private NotificationsProvider _provider;
    private Camera _levelCamera;
    private CancellationTokenSource _session;
    private bool _showingQueued;

    public NotificationsHandler(TextMeshProUGUI template, CanvasActivityCounter canvasActivity)
    {
        _template = template;
        _parent = (RectTransform)template.transform.parent;
        _canvasActivity = canvasActivity;
        _template.gameObject.SetActive(false);
        _texts = new PoolBase<TextMeshProUGUI>(CreateText, _ => { }, HideText, _preloadCount);
    }

    public void Bind(NotificationsProvider provider, Camera levelCamera)
    {
        Unbind(_provider);
        _provider = provider;
        _levelCamera = levelCamera;
        _session = new CancellationTokenSource();
        _provider.OnShowNotification += Enqueue;
        _provider.OnShowNotificationWithDelay += EnqueueWithDelay;
        _provider.OnShowNotificationExplosion += ShowExplosion;
    }

    public void Unbind(NotificationsProvider provider)
    {
        if (_provider == null || _provider != provider)
        {
            return;
        }

        _provider.OnShowNotification -= Enqueue;
        _provider.OnShowNotificationWithDelay -= EnqueueWithDelay;
        _provider.OnShowNotificationExplosion -= ShowExplosion;
        _provider = null;
        _levelCamera = null;
        _queue.Clear();
        _showingQueued = false;

        CancellationTokenSource session = _session;
        _session = null;
        session.Cancel();
        session.Dispose();
    }

    public void Dispose()
    {
        Unbind(_provider);
    }

    private TextMeshProUGUI CreateText()
    {
        TextMeshProUGUI text = Object.Instantiate(_template, _parent);
        text.transform.SetSiblingIndex(_template.transform.GetSiblingIndex());
        return text;
    }

    private void HideText(TextMeshProUGUI text)
    {
        _canvasActivity.SetContentActive(text.gameObject, false);
    }

    private void Enqueue(string text)
    {
        Enqueue(text, 0f);
    }

    private void EnqueueWithDelay(string text)
    {
        Enqueue(text, _dayDelay);
    }

    private void Enqueue(string text, float delay)
    {
        _queue.Enqueue((text, delay));
        if (!_showingQueued)
        {
            ShowQueue(_session, _session.Token).Forget();
        }
    }

    private async UniTask ShowQueue(CancellationTokenSource session, CancellationToken token)
    {
        _showingQueued = true;
        try
        {
            while (_queue.Count > 0)
            {
                (string text, float delay) = _queue.Dequeue();
                if (delay > 0f)
                {
                    await UniTask.Delay(TimeSpan.FromSeconds(delay), ignoreTimeScale: true, cancellationToken: token);
                }

                token.ThrowIfCancellationRequested();
                await Show(text, token);
                token.ThrowIfCancellationRequested();
            }
        }
        finally
        {
            if (_session == session)
            {
                _showingQueued = false;
            }
        }
    }

    private void ShowExplosion(string text, Vector2 position)
    {
        if (_levelCamera != null)
        {
            Show(text, _session.Token, position, _levelCamera).Forget();
        }
    }

    private async UniTask Show(string message, CancellationToken token, Vector2? worldPosition = null, Camera levelCamera = null)
    {
        TextMeshProUGUI text = _texts.Get();
        try
        {
            float fontSize = worldPosition.HasValue ? _explosionFontSize : _template.fontSize;
            text.text = message;
            text.alpha = 1f;
            text.fontSize = fontSize;
            text.rectTransform.anchoredPosition = _template.rectTransform.anchoredPosition;

            Vector2 position = worldPosition.GetValueOrDefault();
            if (worldPosition.HasValue)
            {
                UpdateScreenPosition(text.rectTransform, position, levelCamera);
            }

            _canvasActivity.SetContentActive(text.gameObject, true);

            Sequence animation = DOTween.Sequence().SetUpdate(UpdateType.Late, true);
            _ = animation.Join(DOTween.To(() => text.fontSize, size => text.fontSize = size, fontSize * _fontSizeMultiplier, _duration)
                .SetEase(Ease.OutCubic));
            _ = animation.Join(text.DOFade(0f, _duration).SetEase(Ease.InExpo));
            if (worldPosition.HasValue)
            {
                _ = animation.OnUpdate(() => UpdateScreenPosition(text.rectTransform, position, levelCamera));
            }

            await animation.WithCancellation(token);
        }
        finally
        {
            _texts.Return(text);
        }
    }

    private void UpdateScreenPosition(RectTransform text, Vector2 worldPosition, Camera levelCamera)
    {
        if (levelCamera != null)
        {
            Vector2 screenPosition = levelCamera.WorldToScreenPoint(worldPosition);
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_parent, screenPosition, null, out Vector2 position))
            {
                text.localPosition = position;
            }
        }
    }
}
