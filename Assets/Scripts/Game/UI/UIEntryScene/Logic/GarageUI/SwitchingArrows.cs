using Cysharp.Threading.Tasks;
using UnityEngine.UI;

public class SwitchingArrows
{
    public const int NextLot = 1;
    public const int PreviousLot = -1;

    private readonly Garage _garage;
    private readonly GaragePanel _garagePanel;
    private readonly ButtonsUpgradeCar _buttonsUpgradeCar;
    private readonly LockLotIndicator _lockLotIndicator;
    private readonly SwitchGarageLot _switchGarageLot;
    private readonly AudioHandlerUI _audioHandlerUI;
    private readonly GarageSwipeInput _swipeInput;

    private bool _isActive;
    private bool _isInputEnabled;
    private bool _isSwitching;
    private bool _isSwipePressed;

    public SwitchingArrows(ButtonsUpgradeCar buttonsUpgradeCar, Garage garage, GaragePanel garagePanel, AudioHandlerUI audioHandlerUI)
    {
        _buttonsUpgradeCar = buttonsUpgradeCar;
        _garage = garage;
        _garagePanel = garagePanel;
        _lockLotIndicator = new LockLotIndicator(garagePanel.Lock, garage);
        _switchGarageLot = garage.SwitchGarageLot;
        _audioHandlerUI = audioHandlerUI;
        _swipeInput = new GarageSwipeInput(garagePanel, BeginSwipe, SwitchFromSwipe, EndSwipe);
    }

    private bool CanStartSwitch => _isActive && _isInputEnabled && !_isSwitching && _garage.ParkingLots.Count > 1 &&
                                   !_garagePanel.PanelConfirmationUpgrade.FrameBackground.gameObject.activeInHierarchy;

    public void Activate()
    {
        if (_isActive)
        {
            return;
        }

        _isActive = true;
        _garagePanel.ButtonSlideRight.onClick.AddListener(SwitchRight);
        _garagePanel.ButtonSlideLeft.onClick.AddListener(SwitchLeft);
        _lockLotIndicator.CheckStatus();
        UpdateArrows();
        UpdateInteraction();
    }

    public void Deactivate()
    {
        _isActive = false;
        SetInputEnabled(false);
        _garagePanel.ButtonSlideRight.onClick.RemoveListener(SwitchRight);
        _garagePanel.ButtonSlideLeft.onClick.RemoveListener(SwitchLeft);
    }

    public void Shutdown()
    {
        Deactivate();
    }

    public void SetInputEnabled(bool isEnabled)
    {
        _isInputEnabled = isEnabled;
        _swipeInput.SetEnabled(isEnabled && _garage.ParkingLots.Count > 1);
        if (isEnabled == false)
        {
            _isSwipePressed = false;
        }

        UpdateInteraction();
    }

    private void SwitchRight()
    {
        if (_isSwipePressed == false)
        {
            SwitchLot(NextLot).Forget();
        }
    }

    private void SwitchLeft()
    {
        if (_isSwipePressed == false)
        {
            SwitchLot(PreviousLot).Forget();
        }
    }

    private bool BeginSwipe()
    {
        if (CanStartSwitch == false)
        {
            return false;
        }

        _isSwipePressed = true;
        UpdateInteraction();
        return true;
    }

    private void SwitchFromSwipe(int step)
    {
        SwitchLot(step).Forget();
    }

    private void EndSwipe()
    {
        _isSwipePressed = false;
        UpdateInteraction();
    }

    private async UniTask SwitchLot(int step)
    {
        if (CanStartSwitch == false || _switchGarageLot.CanSwitch(step) == false)
        {
            return;
        }

        _isSwitching = true;
        UpdateInteraction();
        try
        {
            _audioHandlerUI.PlayClick();
            UniTask hideUpgrades = _buttonsUpgradeCar.DeactivateButtons();
            UniTask moveLot = _switchGarageLot.SwitchLot(step);
            _lockLotIndicator.CheckStatus();
            await UniTask.WhenAll(hideUpgrades, moveLot);

            if (_isActive)
            {
                UpdateArrows();
                int lotIndex = _garage.CurrentSelectLotCarIndex;
                ParkingLot parkingLot = _garage.ParkingLots[lotIndex];
                if (parkingLot.IsBlocked == false)
                {
                    await _buttonsUpgradeCar.ActivateButtons(parkingLot, lotIndex);
                }
            }
        }
        finally
        {
            _isSwitching = false;
            UpdateInteraction();
        }
    }

    private void UpdateArrows()
    {
        SetArrow(_garagePanel.ButtonSlideRight, _switchGarageLot.CanSwitch(NextLot));
        SetArrow(_garagePanel.ButtonSlideLeft, _switchGarageLot.CanSwitch(PreviousLot));
    }

    private void SetArrow(Button button, bool isAvailable)
    {
        button.interactable = isAvailable;
        button.gameObject.SetActive(isAvailable);
    }

    private void UpdateInteraction()
    {
        bool isInteractable = _isActive && _isInputEnabled && !_isSwitching && !_isSwipePressed;
        _garagePanel.InputGroup.interactable = isInteractable;
        _garagePanel.InputGroup.blocksRaycasts = isInteractable;
    }
}
