using UnityEngine;
using NaughtyAttributes;

public class ParkingLot : MonoBehaviour
{
    [SerializeField, Expandable] private ParkingLotConfiguration _parkingLotConfiguration;
    [SerializeField] private BoxCollider2D _floor;
    private readonly CarConfigurationProvider _carConfigurationProvider = new CarConfigurationProvider();
    private CarInGarage _carInGarage;
    private bool _isBlocked;

    public ParkingLotConfiguration ParkingLotConfiguration => _parkingLotConfiguration;
    [ShowNativeProperty] public bool IsBlocked => _isBlocked;

    public void Construct(ParkingLotConfiguration parkingLotConfiguration,
        CarConfigurationInParkingLot carConfigurationInParkingLot, bool block)
    {
        _parkingLotConfiguration = parkingLotConfiguration;
        _parkingLotConfiguration.Construct(carConfigurationInParkingLot);
        _isBlocked = block;
    }

    public void SetCar(CarInGarage car)
    {
        _carInGarage = car;
        SetCarConfiguration();
    }

    public void SetCarConfiguration()
    {
        _carInGarage.Cunstruct(_carConfigurationProvider.GetCarConfiguration(_parkingLotConfiguration), _floor);
    }

    [Button("ResetLotConfigurations")]
    private void ResetLotConfigurations()
    {
        ParkingLotConfiguration.ResetIndexes();
    }
}
