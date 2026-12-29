using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;

[CreateAssetMenu(fileName = "GarageData", menuName = "Data/GarageData", order = 51)]
public class GarageData : ScriptableObject
{
    [SerializeField, Min(1), BoxGroup("ParkingLots")] private int _initiallyAvailableLots = 1;
    [SerializeField, Expandable, HorizontalLine(color: EColor.Red), BoxGroup("ParkingLots")]
    private ParkingLotConfiguration[] _parkingLots;
    [SerializeField, HorizontalLine(color: EColor.Red), BoxGroup("LevelConfigs")]
    private LevelConfig[] _levelConfigs;
    [SerializeField, Expandable, HorizontalLine(color: EColor.Red), BoxGroup("UpgradeButtonsGarageContent")]
    private UpgradeButtonsGarageContent[] _upgradeButtonsGarageContent;
    [SerializeField, Expandable, HorizontalLine(color: EColor.Red), BoxGroup("DescriptionsButtonsUpgrades")]
    private DescriptionsButtonsUpgrades _descriptionsButtonsUpgrades;
    public int InitiallyAvailableLots => _initiallyAvailableLots;
    public IReadOnlyList<ParkingLotConfiguration> ParkingLotsConfigurations => _parkingLots;
    public IReadOnlyList<LevelConfig> LevelConfigs => _levelConfigs;
    public IReadOnlyList<UpgradeButtonsGarageContent> UpgradeButtonsGarageContent => _upgradeButtonsGarageContent;
    public DescriptionsButtonsUpgrades DescriptionsButtonsUpgrades => _descriptionsButtonsUpgrades;
}
