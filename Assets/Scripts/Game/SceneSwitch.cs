using System;
using System.Globalization;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class SceneSwitch
{
    private const string _levelAddressPrefix = "Part";

    private readonly GameData _gameData;
    private readonly GlobalUIHandler _globalUIHandler;
    private readonly PlayerDataHandler _playerDataHandler;
    private readonly SceneAssetLoader _sceneLoader = new SceneAssetLoader();
    private bool _isLoading;

    public SceneSwitch(PlayerDataHandler playerDataHandler, GameData gameData, GlobalUIHandler globalUIHandler)
    {
        _playerDataHandler = playerDataHandler;
        _gameData = gameData;
        _globalUIHandler = globalUIHandler;
    }

    public UniTask<bool> LoadLastLevel()
    {
        string address = _levelAddressPrefix + _playerDataHandler.PlayerData.Level.ToString(CultureInfo.InvariantCulture);
        return Load(address);
    }

    public UniTask<bool> LoadGarage()
    {
        return Load(SceneAssetLoader.EntrySceneAddress, PanelsInMenu.GaragePanel);
    }

    private async UniTask<bool> Load(string address, PanelsInMenu? startPanel = null)
    {
        if (_isLoading)
        {
            return false;
        }

        _isLoading = true;
        PanelsInMenu previousPanel = _gameData.StartPanelInMenu;
        try
        {
            if (startPanel.HasValue)
            {
                _gameData.StartPanelInMenu = startPanel.Value;
            }

            _globalUIHandler.ShowLoadingIcon();
            await UniTask.NextFrame();
            await _sceneLoader.Load(address);
            return true;
        }
        catch (Exception exception)
        {
            _gameData.StartPanelInMenu = previousPanel;
            Debug.LogException(exception);
            return false;
        }
        finally
        {
            _isLoading = false;
        }
    }
}