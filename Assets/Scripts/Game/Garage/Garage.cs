using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Garage : MonoBehaviour
{
    private const float _defaultLotSpacing = 20f;
    private const int _upgradeIndicatorCount = 8;

    [SerializeField] private Transform _lotsParent;
    [SerializeField] private List<ParkingLot> _parkingLots;
    [SerializeField, HorizontalLine(color: EColor.Pink)] private Light2D _lamp1;
    [SerializeField] private Light2D _lamp2;
    [SerializeField] private Light2D _globalLight2D;
    [SerializeField] private Color _colorForGarage;

    private readonly List<ParkingLot> _availableLots = new List<ParkingLot>();
    private readonly List<ParkingLot> _createdLots = new List<ParkingLot>();
    private readonly List<ParkingLotConfiguration> _lotConfigurations = new List<ParkingLotConfiguration>();
    private GarageConfig _garageConfig;
    private GaragePrefabsAssetProvider _prefabsProvider;
    private CancellationTokenSource _initialization;

    public int CurrentSelectLotCarIndex { get; private set; }
    public SwitchGarageLot SwitchGarageLot { get; private set; }
    public GarageLight GarageLight { get; private set; }
    public Wallet Wallet { get; private set; }
    public UpgradeParkingLot UpgradeParkingLot { get; private set; }
    public IReadOnlyList<ParkingLot> ParkingLots => _availableLots;
    public GarageSegmentPool SegmentPool => _prefabsProvider.SegmentPool;

    public async UniTask Init(IPlayerData playerData, GarageData garageData, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        using CancellationTokenSource initialization = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _initialization = initialization;
        CancellationToken token = initialization.Token;
        try
        {
            gameObject.SetActive(false);
            Wallet = playerData.Wallet;
            _garageConfig = playerData.GarageConfig;
            GarageLight = new GarageLight(_lamp1, _lamp2, _globalLight2D, _colorForGarage);
            UpgradeParkingLot = new UpgradeParkingLot(Wallet);
            _prefabsProvider = new GaragePrefabsAssetProvider();

            IReadOnlyList<string> addresses = await _prefabsProvider.FindCarAddresses(token);
            _garageConfig.EnsureParkingLotCount(addresses.Count);
            int lastInitialLot = Mathf.Min(garageData.InitiallyAvailableLots, addresses.Count) - 1;
            if (lastInitialLot > _garageConfig.AvailableLotCarIndex)
            {
                _garageConfig.SetAvailableCarLotIndex(lastInitialLot);
            }
            InitParkingLots(garageData, addresses.Count);
            for (int i = 0; i < addresses.Count; i++)
            {
                ParkingLot parkingLot = _availableLots[i];
                CarInGarage car = await _prefabsProvider.CreateCar(addresses[i], parkingLot.transform, token);
                parkingLot.SetCar(car);
            }

            int segmentCount = addresses.Count > 0 ? _upgradeIndicatorCount * ProgressIndicator.MaxCountSegments : 0;
            await _prefabsProvider.PreloadSegmentIcons(_lotsParent, segmentCount, token);
            SwitchGarageLot = new SwitchGarageLot(ParkingLots, _lotsParent);
            CurrentSelectLotCarIndex = _garageConfig.CurrentSelectLotCarIndex;
        }
        catch
        {
            Shutdown();
            throw;
        }
        finally
        {
            _initialization = null;
        }
    }

    public void Shutdown()
    {
        _initialization?.Cancel();
        if (SwitchGarageLot != null)
        {
            SwitchGarageLot.OnSwitch -= SetCurrentSelectLotCar;
            SwitchGarageLot.ShutDown();
            SwitchGarageLot = null;
        }

        GarageLight?.ShutDown();
        GarageLight = null;
        _prefabsProvider?.Shutdown();
        _prefabsProvider = null;

        for (int i = 0; i < _lotConfigurations.Count; i++)
        {
            Destroy(_lotConfigurations[i]);
        }
        _lotConfigurations.Clear();

        for (int i = 0; i < _createdLots.Count; i++)
        {
            if (_createdLots[i] != null)
            {
                Destroy(_createdLots[i].gameObject);
            }
        }
        _createdLots.Clear();
        _availableLots.Clear();
    }

    public void Activate()
    {
        GarageLight.SetColorForGarage();
        SwitchGarageLot.OnSwitch += SetCurrentSelectLotCar;
        if (_availableLots.Count > 0)
        {
            int lastAvailableLot = Mathf.Min(_garageConfig.AvailableLotCarIndex, _availableLots.Count - 1);
            int selectedLot = Mathf.Clamp(_garageConfig.CurrentSelectLotCarIndex, 0, lastAvailableLot);
            SwitchGarageLot.SwitchToLotDirectly(selectedLot);
        }

        gameObject.SetActive(true);
    }

    public void Deactivate()
    {
        GarageLight.SetDefaultColor();
        gameObject.SetActive(false);
        SwitchGarageLot.OnSwitch -= SetCurrentSelectLotCar;
        _garageConfig.SetCurrentSelectLotCarIndex(CurrentSelectLotCarIndex);
    }

    private void SetCurrentSelectLotCar(int index)
    {
        CurrentSelectLotCarIndex = index;
        UpgradeParkingLot.SetParkingLot(_availableLots[index]);
    }

    private void InitParkingLots(GarageData garageData, int count)
    {
        for (int i = 0; i < _parkingLots.Count; i++)
        {
            _parkingLots[i].gameObject.SetActive(false);
        }

        if (count > 0 && (_parkingLots.Count == 0 || garageData.ParkingLotsConfigurations.Count == 0))
        {
            throw new InvalidOperationException("The garage needs a parking lot template and a parking lot configuration.");
        }

        for (int i = 0; i < count; i++)
        {
            ParkingLot parkingLot = i < _parkingLots.Count ? _parkingLots[i] : CreateParkingLot(i);
            int configurationIndex = Mathf.Min(i, garageData.ParkingLotsConfigurations.Count - 1);
            ParkingLotConfiguration configuration = Instantiate(garageData.ParkingLotsConfigurations[configurationIndex]);
            _lotConfigurations.Add(configuration);
            parkingLot.Construct(configuration, _garageConfig.CarConfigurationsInParkingLotsIndexes[i], i > _garageConfig.AvailableLotCarIndex);
            _availableLots.Add(parkingLot);
        }
    }

    private ParkingLot CreateParkingLot(int index)
    {
        int last = _parkingLots.Count - 1;
        ParkingLot template = _parkingLots[last];
        float spacing = last > 0
            ? template.transform.localPosition.x - _parkingLots[last - 1].transform.localPosition.x
            : _defaultLotSpacing;
        ParkingLot parkingLot = Instantiate(template, _lotsParent);
        Vector3 position = template.transform.localPosition;
        position.x += spacing * (index - last);
        parkingLot.transform.localPosition = position;
        _createdLots.Add(parkingLot);
        return parkingLot;
    }

    private void OnDestroy()
    {
        Shutdown();
    }
}
