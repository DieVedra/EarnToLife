using UnityEngine;

public class DisplayFrameRate
{
    private const int _fallbackFrameRate = 60;

    public void Apply()
    {
        RefreshRate displayRefreshRate = Screen.currentResolution.refreshRateRatio;
        int frameRate = displayRefreshRate.denominator > 0
            ? Mathf.RoundToInt((float)displayRefreshRate.value)
            : _fallbackFrameRate;

        Application.targetFrameRate = frameRate > 0 ? frameRate : _fallbackFrameRate;
    }
}
