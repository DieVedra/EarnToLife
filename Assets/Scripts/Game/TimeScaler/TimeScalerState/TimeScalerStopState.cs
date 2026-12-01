
using UnityEngine;

public class TimeScalerStopState : TimeScalerState
{
    public TimeScalerStopState(TimeScalerValues timeScalerValues, TimeScaleSignal timeScaleSignal)
        : base(timeScalerValues, timeScaleSignal) { }

    public override void Enter()
    {
        SetTimeScale(TimeScalerValues.MIN_VALUE_TIME);
    }

    public override void Exit() { }
}