using TMPro;
using UnityEngine.UI;

public class AppStartupHandler
{
    private Image _loadIndicator;
    private Image _loadIcon;
    private TextMeshProUGUI _loadInfo;

    public AppStartupHandler(AppStartupView  appStartupView)
    {
        _loadIndicator = appStartupView.LoadIndicator;
        _loadIcon = appStartupView.LoadIcon;
        _loadInfo = appStartupView.LoadInfo;
        appStartupView.gameObject.SetActive(true);

    }
}