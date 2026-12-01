using UnityEngine;

public class TimeScalerRunState : TimeScalerState
{
    public TimeScalerRunState(TimeScalerValues timeScalerValues, TimeScaleSignal timeScaleSignal)
        : base(timeScalerValues, timeScaleSignal) { }

    public override void Enter()
    {
        SetTimeScale(TimeScalerValues.NORMAL_VALUE_TIME);
    }

    public override void Exit() { }
}