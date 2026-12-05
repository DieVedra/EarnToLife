using Cysharp.Threading.Tasks;
using UnityEngine;
using Reflex.Attributes;

public class EntryPoint : MonoBehaviour
{
    [SerializeField] private Garage _garage;
    [SerializeField] private Map _map;
    [SerializeField] private ViewEntryScene _viewEntryScene;
    [SerializeField] private SpriteRenderer _startMenuBackground;
    [SerializeField] private ResolutionSpriteScaler _resolutionSpriteScaler;
    [SerializeField] private GameObject[] _toActive;
    [Inject] private GameData _gameData;
    [Inject] private SaveService _saveService;
    [Inject] private GlobalAudio _globalAudio;
    [Inject] private GarageData _garageData;
    [Inject] private PlayerDataHandler _playerDataHandler;
    [Inject] private GlobalUIHandler _globalUIHandler;

    private LogicEntryScene _logicEntryScene;
    private IPlayerData _playerData;

    private void Awake()
    {
        Initialize().Forget();
    }

    private async UniTask Initialize()
    {
        await _globalUIHandler.Init(_toActive).AttachExternalCancellation(destroyCancellationToken);
        _globalUIHandler.ShowLoadingIcon();
        DisplayFrameRate displayFrameRate = new DisplayFrameRate();
        displayFrameRate.Apply();
        Time.timeScale = 1f;
        PlayerDataHandlerInit();
        _playerData = _playerDataHandler.PlayerData;
        _globalAudio.InitFromEntryScene(_playerDataHandler);
        await _garage.Init(_playerData, _garageData, destroyCancellationToken);
        _logicEntryScene = new LogicEntryScene(_garage, _map, _startMenuBackground, _viewEntryScene, _gameData, _garageData, _globalAudio, _playerDataHandler, _globalUIHandler);
        _map.Init(_playerData.Level);
        _resolutionSpriteScaler.Refresh();

        await _logicEntryScene.StartGame().AttachExternalCancellation(destroyCancellationToken);
        Debug.Log($"Current Level: {_playerData.Level}");
    }
    private void PlayerDataHandlerInit()
    {
        if (_playerDataHandler.IsInitialized == false)
        {
            _playerDataHandler.TryInit(_saveService.GetPlayerConfigAfterLoading(_garageData.ParkingLotsConfigurations.Count, _gameData.Cash, _gameData.SaveOn));
        }
    }

    private void LateUpdate()
    {
        _resolutionSpriteScaler.Refresh();
    }

    private void OnApplicationQuit()
    {
        _globalUIHandler.Shutdown();
        if (_playerData != null)
        {
            _saveService.SetPlayerDataToSaving(_playerData, _gameData.SaveOn);
        }

        _logicEntryScene?.Shutdown();
        _garage.Shutdown();
    }
    private void OnApplicationPause(bool pause)
    {
        if (pause && _playerData != null)
        {
            _saveService.SetPlayerDataToSaving(_playerData, _gameData.SaveOn);
        }
    }
}
