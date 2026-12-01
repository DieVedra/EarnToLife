using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine.UI;

public class GarageUI
{
    private readonly Garage _garage;
    private readonly ButtonsUpgradeCar _buttonsUpgradeCar;
    private readonly SwitchingArrows _switchingArrows;
    private readonly TextMeshProUGUI _cash;
    private readonly Button _playButton;
    private ParkingLot _currentParkingLot => _garage.ParkingLots[_garage.CurrentSelectLotCarIndex];
    public GarageUI(GaragePanel garagePanel, Garage garage, ButtonsUpgradeCar buttonsUpgradeCar, AudioHandlerUI audioHandlerUI)
    {
        _garage = garage;
        _buttonsUpgradeCar = buttonsUpgradeCar;
        _cash = garagePanel.Cash;
        _playButton = garagePanel.ButtonGO;
        _switchingArrows = new SwitchingArrows(buttonsUpgradeCar, garage, garagePanel, audioHandlerUI);
    }

    public void Shutdown()
    {
        _switchingArrows.Shutdown();
    }
    public async UniTask Activate()
    {
        _garage.Wallet.OnTakeCashSuccess += DisplayCashValue;
        _garage.Wallet.OnAddCashSuccess += DisplayCashValue;
        _garage.Activate();
        _switchingArrows.Activate();
        DisplayCashValue(_garage.Wallet.Money);
        _playButton.interactable = _garage.ParkingLots.Count > 0;
        if (_playButton.interactable)
        {
            await _buttonsUpgradeCar.ActivateButtons(_currentParkingLot, _garage.CurrentSelectLotCarIndex);
        }
    }
    public void Deactivate()
    {
        _garage.Wallet.OnTakeCashSuccess -= DisplayCashValue;
        _garage.Wallet.OnAddCashSuccess -= DisplayCashValue;
        _switchingArrows.Deactivate();
        _garage.Deactivate();
    }

    public void SetInputEnabled(bool isEnabled)
    {
        _switchingArrows.SetInputEnabled(isEnabled);
    }

    public async UniTask DeactivateUpgradeButtons()
    {
        await _buttonsUpgradeCar.DeactivateButtons();
    }
    private void DisplayCashValue(int cash)
    {
        _cash.text = cash.ToString();
    }
}