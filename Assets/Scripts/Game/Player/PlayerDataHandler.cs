
public class PlayerDataHandler
{
    private PlayerData _playerData;
    private bool _isInitialized = false;

    public IPlayerData PlayerData => _playerData;
    public bool IsInitialized => _isInitialized;

    public void TryInit(PlayerData playerData)
    {
        if (IsInitialized == false)
        {
            _isInitialized = true;
            _playerData = playerData;
        }
    }
    public ResultLevelForSlider TryGetResultLevelForSlider()
    {
        if(_playerData.NewLevelHasBeenOpen == true)
        {
            return null;
        }
        else
        {
            return _playerData.ResultsLevel?.ResultLevelForSlider;
        }
    }

    public CarConfigurationInParkingLot GetCurrentCarConfigurationInParkingLot()
    {
        return PlayerData.GarageConfig.CarConfigurationsInParkingLotsIndexes[PlayerData.GarageConfig.CurrentSelectLotCarIndex];
    }

    public int GetCurrentSelectLotCarIndex()
    {
        return PlayerData.GarageConfig.CurrentSelectLotCarIndex;
    }
    public ResultsLevel TryGetResultLevel()
    {
        if (_playerData.NewLevelHasBeenOpen == true)
        {
            //NewLevelHasBeenOpen = false;

            return null;

        }
        else
        {
            return _playerData.ResultsLevel;
        }
    }
    public void SetResultsLevel(ResultsLevel resultsLevel = null)
    {
        _playerData.ResultsLevel = resultsLevel;
    }
    public void OpenNextLevel()
    {
        _playerData.Level++;
        _playerData.NewLevelHasBeenOpen = true;
    }
    public void AddDay()
    {
        _playerData.Days++;
    }
    public void LevelWasNotPassed()
    {
        _playerData.NewLevelHasBeenOpen = false;
    }

    public void SetSoundKey(bool key)
    {
        _playerData.SoundOn = key;
    }

    public void SetMusicKey(bool key)
    {
        _playerData.MusicOn = key;
    }
}