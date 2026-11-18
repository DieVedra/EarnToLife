using UnityEngine;

public class AppStartup : MonoBehaviour
{
    [SerializeField] private AppStartupView _appStartupView;

    private AppStartupHandler  _appStartupHandler;
    private void Awake()
    {
        _appStartupHandler = new AppStartupHandler(_appStartupView);
    }
}
