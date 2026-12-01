using System;
using R3;
using UnityEngine;
using Random = UnityEngine.Random;

public class TimeScalerWarpState : TimeScalerState
{
    private readonly AnimationCurve _downTimeCurve;
    private readonly AnimationCurve _upTimeCurve;
    private readonly Action _setRunState;
    
    private float _currentDownDuration;
    private float _currentUpDuration;
    private float _currentDownTargetTime;
    private float _duration;
    private float _time;
    private float _currentTimeScaleValue;
    private CompositeDisposable _compositeDisposableUpdate;
    private CompositeDisposable _compositeDisposableTimer;

    private bool _timeDown = false;
    private bool _timeUp = false;

    public TimeScalerWarpState(AnimationCurve downTimeCurve, AnimationCurve upTimeCurve, TimeScalerValues timeScalerValues, TimeScaleSignal timeScaleSignal, Action setRunState)
        : base(timeScalerValues, timeScaleSignal)
    {
        _downTimeCurve = downTimeCurve;
        _upTimeCurve = upTimeCurve;
        _setRunState = setRunState;
    }

    public override void Enter()
    {
        _compositeDisposableUpdate = new CompositeDisposable();
        if (_timeDown || _timeUp)
        {
            SetTimeScale(_currentTimeScaleValue);
            if (_timeDown)
            {
                SubscribeUpdate(_duration, TimeDown);
            }
            else
            {
                SubscribeUpdate(_duration, TimeUp);
            }
            return;
        }

        SetTimeScale(TimeScalerValues.NORMAL_VALUE_TIME);
        _compositeDisposableTimer = new CompositeDisposable();
        Observable.Timer(TimeSpan.FromSeconds(0.5f)).Subscribe(_ =>
        {
            TimeScaleSignal.OnTimeWarpedOn?.Invoke();
            CalculateRandomValues();
            _timeDown = true;
            _currentTimeScaleValue = TimeScalerValues.NORMAL_VALUE_TIME;
            SubscribeUpdate(_currentDownDuration, TimeDown);
        }).AddTo(_compositeDisposableTimer);
    }

    public override void Exit()
    {
        _compositeDisposableTimer?.Clear();
        _compositeDisposableUpdate.Clear();
    }
    private void SubscribeUpdate(float duration, Action operation)
    {
        _duration = duration;
        Observable.EveryUpdate().Subscribe(_ =>
        {
            operation?.Invoke();
        }).AddTo(_compositeDisposableUpdate);
    }

    private void TimeDown()
    {
        _timeDown = true;
        SetAndCalculateCurrentTimeScale(GetTimeDown());
        if (_duration <= 0f)
        {
            _compositeDisposableUpdate.Clear();
            _timeDown = false;
            _timeUp = true;
            SubscribeUpdate(_currentUpDuration, TimeUp);
        }
    }

    private void TimeUp()
    {
        _timeUp = true;
        SetAndCalculateCurrentTimeScale(GetTimeUp());
        if (_duration <= 0f)
        {
            _compositeDisposableUpdate.Clear();
            _timeUp = false;
            TimeScaleSignal.OnTimeWarpedOff?.Invoke();
            _setRunState?.Invoke();
        }
    }

    private void SetAndCalculateCurrentTimeScale(float time)
    {
        _duration -= Time.timeScale > 0f ? Time.deltaTime : Time.unscaledDeltaTime;
        _currentTimeScaleValue = Mathf.Lerp(_currentDownTargetTime,TimeScalerValues.NORMAL_VALUE_TIME, time);
        SetTimeScale(_currentTimeScaleValue);
    }

    private float GetTimeDown()
    {
        return _downTimeCurve.Evaluate(Mathf.InverseLerp(_currentDownDuration, 0f, _duration));
    }
    private float GetTimeUp()
    {
        return _upTimeCurve.Evaluate(Mathf.InverseLerp(_currentUpDuration, 0f, _duration));
    }

    private void CalculateRandomValues()
    {
        _currentDownDuration = Random.Range(TimeScalerValues.DownDurationRange.x, TimeScalerValues.DownDurationRange.y);
        _currentUpDuration = Random.Range(TimeScalerValues.UpDurationRange.x, TimeScalerValues.UpDurationRange.y);
        _currentDownTargetTime = Random.Range(TimeScalerValues.DownTargetTimeRange.x, TimeScalerValues.DownTargetTimeRange.y);
    }
}