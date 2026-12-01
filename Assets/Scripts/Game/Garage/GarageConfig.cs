using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GarageConfig
{
    public int CurrentSelectLotCarIndex { get; private set; }
    public int AvailableLotCarIndex { get; private set; }

    private readonly List<CarConfigurationInParkingLot> _carConfigurations;

    public IReadOnlyList<CarConfigurationInParkingLot> CarConfigurationsInParkingLotsIndexes => _carConfigurations;

    public GarageConfig(CarConfigurationInParkingLot[] carConfigurationsInParkingLotsIndexes = null, int selectedCarLotIndex = 0, int availableCarLotIndex = 0)
    {
        CurrentSelectLotCarIndex = selectedCarLotIndex;
        AvailableLotCarIndex = availableCarLotIndex;
        _carConfigurations = carConfigurationsInParkingLotsIndexes != null
            ? new List<CarConfigurationInParkingLot>(carConfigurationsInParkingLotsIndexes)
            : new List<CarConfigurationInParkingLot>();
    }
    public void EnsureParkingLotCount(int count)
    {
        while (_carConfigurations.Count < count)
        {
            _carConfigurations.Add(new CarConfigurationInParkingLot());
        }
    }

    public void SetAvailableCarLotIndex(int value)
    {
        AvailableLotCarIndex = value;
    }
    public void SetCurrentSelectLotCarIndex(int value)
    {
        CurrentSelectLotCarIndex = value;
    }
}
