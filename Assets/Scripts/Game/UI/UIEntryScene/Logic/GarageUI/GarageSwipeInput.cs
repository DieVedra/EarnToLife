using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class GarageSwipeInput
{
    private const float _screenWidthFraction = 0.05f;
    private const float _minimumSwipeDistance = 24f;

    private readonly GaragePanel _garagePanel;
    private readonly Func<bool> _beginSwipe;
    private readonly Action<int> _swipe;
    private readonly Action _endSwipe;

    private int? _pointerId;
    private bool _isEnabled;
    private bool _swipeSent;

    public GarageSwipeInput(GaragePanel garagePanel, Func<bool> beginSwipe, Action<int> swipe, Action endSwipe)
    {
        _garagePanel = garagePanel;
        _beginSwipe = beginSwipe;
        _swipe = swipe;
        _endSwipe = endSwipe;
    }

    public void SetEnabled(bool isEnabled)
    {
        if (_isEnabled == isEnabled)
        {
            return;
        }

        _isEnabled = isEnabled;
        if (isEnabled)
        {
            _garagePanel.PointerDown += StartPress;
            _garagePanel.PointerDragged += UpdatePosition;
            _garagePanel.PointerUp += EndPress;
            Application.focusChanged += OnFocusChanged;
        }
        else
        {
            _garagePanel.PointerDown -= StartPress;
            _garagePanel.PointerDragged -= UpdatePosition;
            _garagePanel.PointerUp -= EndPress;
            Application.focusChanged -= OnFocusChanged;
            ReleasePointer();
        }
    }

    private void StartPress(PointerEventData eventData)
    {
        if (_pointerId.HasValue || eventData.button != PointerEventData.InputButton.Left || _beginSwipe() == false)
        {
            return;
        }

        _pointerId = eventData.pointerId;
        _swipeSent = false;
    }

    private void UpdatePosition(PointerEventData eventData)
    {
        if (_swipeSent || _pointerId != eventData.pointerId)
        {
            return;
        }

        Vector2 delta = eventData.position - eventData.pressPosition;
        float horizontalDistance = Mathf.Abs(delta.x);
        float threshold = Mathf.Max(_minimumSwipeDistance, Screen.width * _screenWidthFraction);
        if (horizontalDistance >= threshold && horizontalDistance > Mathf.Abs(delta.y))
        {
            _swipeSent = true;
            _swipe(delta.x < 0f ? SwitchingArrows.NextLot : SwitchingArrows.PreviousLot);
        }
    }

    private void EndPress(PointerEventData eventData)
    {
        if (_pointerId == eventData.pointerId)
        {
            ReleasePointer();
        }
    }

    private void OnFocusChanged(bool hasFocus)
    {
        if (hasFocus == false)
        {
            ReleasePointer();
        }
    }

    private void ReleasePointer()
    {
        if (_pointerId.HasValue)
        {
            _pointerId = null;
            _endSwipe();
        }
    }
}
