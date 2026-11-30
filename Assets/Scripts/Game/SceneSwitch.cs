using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitch
{
    private GameData _gameData;
    private readonly GlobalUIHandler _globalUIHandler;
    private PlayerDataHandler _playerDataHandler;
    private AsyncOperation _asyncOperation;
    public float LoadProgress => _asyncOperation.progress;
    public SceneSwitch(PlayerDataHandler playerDataHandler, GameData gameData, GlobalUIHandler globalUIHandler)
    {
        _playerDataHandler = playerDataHandler;
        _gameData = gameData;
        _globalUIHandler = globalUIHandler;
    }
    private void StartLoadSceneAsync(int index)
    {
        if (_asyncOperation == null)
        {
            _asyncOperation = SceneManager.LoadSceneAsync(index);
            _asyncOperation.allowSceneActivation = false;
            _asyncOperation.completed += OnCompleteOperation;
        }
    }
    public void StartLoadLastLevel()
    {
        
        StartLoadSceneAsync(_playerDataHandler.PlayerData.Level);
        // StartLoadSceneAsync(1);



        //Debug.Log("Level start load: " + _gameData.PlayerConfig.Level);
    }
    public void StartLoadGarage()
    {
        StartLoadSceneAsync(0);
        _gameData.StartPanelInMenu = PanelsInMenu.GaragePanel;
    }
    public void StartLoadMap()
    {
        StartLoadSceneAsync(0);
        _gameData.StartPanelInMenu = PanelsInMenu.MapPanel;
    }
    public void EndLoadingSceneAsync()
    {
        if (_asyncOperation != null)
        {
            _globalUIHandler.ShowLoadingIcon();
            _asyncOperation.allowSceneActivation = true;
        }
    }

    private void OnCompleteOperation(AsyncOperation asyncOperation)
    {
        asyncOperation.completed -= OnCompleteOperation;
        _globalUIHandler.HideLoadingIcon();
    }
}
