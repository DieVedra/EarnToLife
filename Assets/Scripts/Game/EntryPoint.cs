using UnityEngine;
using NaughtyAttributes;
using Reflex.Attributes;

public class EntryPoint : MonoBehaviour
{
    [SerializeField] private Garage _garage;
    [SerializeField] private Map _map;
    [SerializeField] private ViewEntryScene _viewEntryScene;
    [SerializeField] private SpriteRenderer _startMenuBackground;

    [Inject, SerializeField, Expandable] private GameData _gameData;
    [Inject] private SaveService _saveService;
    [Inject] private GlobalAudio _globalAudio;
    [Inject] private GarageData _garageData;
    [Inject] private PlayerDataHandler _playerDataHandler;

    private LogicEntryScene _logicEntryScene;
    private IPlayerData _playerData;

    private void Awake()
    {
        Time.timeScale = 1f;
        PlayerDataHandlerInit();
        _playerData = _playerDataHandler.PlayerData;
        _globalAudio.InitFromEntryScene(_playerDataHandler);
        _garage.Init(_playerData, _garageData);
        _logicEntryScene = new LogicEntryScene(_garage, _map, _startMenuBackground, _viewEntryScene, _gameData, _garageData, _globalAudio, _playerDataHandler);
        _map.Init(_playerData.Level);
        Debug.Log($"Current Level: {_playerData.Level}");
    }
    private void PlayerDataHandlerInit()
    {
        if (_playerDataHandler == null)
        {
            Debug.Log(1212);
        }



        if (_playerDataHandler.IsInitialized == false)
        {
            _playerDataHandler.TryInit(_saveService.GetPlayerConfigAfterLoading(_garageData.ParkingLotsConfigurations.Count, _gameData.Cash, _gameData.SaveOn));
        }
    }

    private void OnApplicationQuit()
    {
        _saveService.SetPlayerDataToSaving(_playerData, _gameData.SaveOn);
        _logicEntryScene.Shutdown();
    }
    private void OnApplicationPause(bool pause)
    {
        if (pause is true)
        {
            _saveService.SetPlayerDataToSaving(_playerData, _gameData.SaveOn);
        }
    }
}
