using System;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;

public class TimeScaler : MonoBehaviour
{
    [SerializeField, HorizontalLine(color:EColor.White)] private AnimationCurve _downTimeCurve;
    [SerializeField, MinMaxSlider(0.0f, 1f)] private Vector2 _downDuration;
    [SerializeField, HorizontalLine(color:EColor.White)] private AnimationCurve _upTimeCurve;
    [SerializeField, MinMaxSlider(0.0f, 2f)] private Vector2 _upDuration;
    [SerializeField, HorizontalLine(color:EColor.White), MinMaxSlider(0.0f, 1f)] private Vector2 _downTargerTime;
    private TimeScalerState _currentState;
    private TimeScalerFSM _timeScalerFsm;
    private TimeScalerValues _timeScalerValues;
    private bool _isOn;

    public void Init(TimeScaleSignal timeScaleSignal, bool isOn)
    {
        _isOn = isOn;
        _timeScalerValues = new TimeScalerValues(_downDuration, _upDuration, _downTargerTime);
        Dictionary<Type, TimeScalerState> dictionaryStates = new Dictionary<Type, TimeScalerState>
        {
            {typeof(TimeScalerRunState), new TimeScalerRunState(_timeScalerValues, timeScaleSignal)},
            {typeof(TimeScalerStopState), new TimeScalerStopState(_timeScalerValues, timeScaleSignal)},
            {typeof(TimeScalerWarpState), new TimeScalerWarpState(_downTimeCurve, _upTimeCurve, _timeScalerValues, timeScaleSignal,
                ()=>{_timeScalerFsm.SetState<TimeScalerRunState>();})}
        };
        _timeScalerFsm = new TimeScalerFSM(dictionaryStates);
        _timeScalerFsm.SetState<TimeScalerRunState>();
    }

    public void TryStartTimeWarp()
    {
        if (_isOn == true)
        {
            _timeScalerFsm.SetState<TimeScalerWarpState>();
        }
    }

    public void SetStopTime()
    {
        _timeScalerFsm.SetState<TimeScalerStopState>();
    }

    public void SetRunTime()
    {
        if (_timeScalerFsm.PreviousStateIsWarp == true)
        {
            _timeScalerFsm.SetState<TimeScalerWarpState>();
        }
        else
        {
            _timeScalerFsm.SetState<TimeScalerRunState>();
        }
    }

    private void OnDestroy()
    {
        _timeScalerFsm?.Dispose();
        _timeScalerValues?.ApplyTimeScale(TimeScalerValues.NORMAL_VALUE_TIME);
    }
}