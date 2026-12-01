using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

public class SwitchGarageLot
{
    private const float _durationInSeconds = 1f;

    private readonly Transform _lotsParent;
    private readonly float _firstLotPosition;
    private readonly IReadOnlyList<ParkingLot> _parkingLots;
    private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
    private int _currentLotIndex;

    public event Action<int> OnSwitch;

    public SwitchGarageLot(IReadOnlyList<ParkingLot> parkingLots, Transform lotsParent)
    {
        _parkingLots = parkingLots;
        _lotsParent = lotsParent;
        _firstLotPosition = lotsParent.localPosition.x;
    }

    public void ShutDown()
    {
        _cancellationTokenSource.Cancel();
        _cancellationTokenSource.Dispose();
    }

    public bool CanSwitch(int step)
    {
        int lotIndex = _currentLotIndex + step;
        return step != 0 && lotIndex >= 0 && lotIndex < _parkingLots.Count;
    }

    public async UniTask SwitchLot(int step)
    {
        if (CanSwitch(step) == false)
        {
            return;
        }

        ParkingLot previousLot = _parkingLots[_currentLotIndex];
        _currentLotIndex += step;
        _parkingLots[_currentLotIndex].gameObject.SetActive(true);
        try
        {
            OnSwitch?.Invoke(_currentLotIndex);
            float position = GetLotPosition(_currentLotIndex);
            await _lotsParent.DOLocalMoveX(position, _durationInSeconds).SetEase(Ease.OutCubic)
                .WithCancellation(_cancellationTokenSource.Token);
        }
        finally
        {
            if (previousLot != null)
            {
                previousLot.gameObject.SetActive(false);
            }
        }
    }

    public void SwitchToLotDirectly(int lotIndex)
    {
        if (_currentLotIndex != lotIndex)
        {
            _parkingLots[_currentLotIndex].gameObject.SetActive(false);
        }

        _currentLotIndex = lotIndex;
        Vector3 position = _lotsParent.localPosition;
        position.x = GetLotPosition(lotIndex);
        _lotsParent.localPosition = position;
        _parkingLots[lotIndex].gameObject.SetActive(true);
        OnSwitch?.Invoke(lotIndex);
    }

    private float GetLotPosition(int lotIndex)
    {
        return _firstLotPosition + _parkingLots[0].transform.localPosition.x - _parkingLots[lotIndex].transform.localPosition.x;
    }
}
