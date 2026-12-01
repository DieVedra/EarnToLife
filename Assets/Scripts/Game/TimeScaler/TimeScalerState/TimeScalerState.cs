
public abstract class TimeScalerState
{
    protected readonly TimeScalerValues TimeScalerValues;
    protected readonly TimeScaleSignal TimeScaleSignal;
    protected TimeScalerState(TimeScalerValues timeScalerValues, TimeScaleSignal timeScaleSignal)
    {
        TimeScalerValues = timeScalerValues;
        TimeScaleSignal = timeScaleSignal;
    }

    protected void SetTimeScale(float scale)
    {
        TimeScalerValues.ApplyTimeScale(scale);
        TimeScaleSignal.OnTimeScaleChange?.Invoke(scale);
    }

    public abstract void Enter();
    public abstract void Exit();
}