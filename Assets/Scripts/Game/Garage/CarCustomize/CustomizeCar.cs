using System;
using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using UnityEngine;

public class CustomizeCar : MonoBehaviour
{
    [SerializeField, BoxGroup("CorpusUpgrades"), HorizontalLine(color: EColor.Red)] protected List<CombinedImprovement> CorpusUpgrades;
    [SerializeField, BoxGroup("WheelsUpgrades"), HorizontalLine(color: EColor.Green)] protected List<CombinedImprovement> WheelsUpgrades;
    [SerializeField, BoxGroup("Gun"), HorizontalLine(color: EColor.Yellow)] protected GameObject Gun;
    [SerializeField, BoxGroup("Gun")] private CombinedImprovement _gunImprovement = new CombinedImprovement();
    [SerializeField, BoxGroup("Booster"), HorizontalLine(color: EColor.Violet)] protected CombinedImprovement BoosterImprovement;
    [ShowNativeProperty] public int CorpusIndex => _currentCorpusIndex;
    private CarConfiguration _carConfiguration;
    [SerializeField, HideInInspector] private int _currentCorpusIndex;
    private bool GunEnabled => Gun != null ? Gun.activeSelf : IsImprovementEnabled(_gunImprovement);
    public IReadOnlyList<CombinedImprovement> UpgradesWheels => WheelsUpgrades;
    public event Action<IReadOnlyList<GameObject>> OnSetWheels;
    public void Construct(CarConfiguration carConfiguration)
    {
        _carConfiguration = carConfiguration;
        SetBooster(_carConfiguration.BoosterCountFuelQuantity > 0);
        SetCorpusParts(_carConfiguration.CorpusIndex, _carConfiguration.GunCountAmmo > 0);
        SetWheels();
    }
    private void SetWheels()
    {
        WheelsUpgrades[_carConfiguration.WheelsIndex].ImprovementSwitch();
        OnSetWheels?.Invoke(WheelsUpgrades[_carConfiguration.WheelsIndex].PartsToON);
    }
    private void SetCorpusParts(int level, bool gunEnabled)
    {
        // Reset first so the selected body level restores only its own door variant.
        if (!gunEnabled)
        {
            SetGun(false);
        }

        for (int i = 0; i <= level; i++)
        {
            CorpusUpgrades[i].ImprovementSwitch();
        }

        _currentCorpusIndex = level;
        if (gunEnabled)
        {
            SetGun(true);
        }
    }
    private void SetGun(bool enabled)
    {
        if (Gun != null)
        {
            Gun.SetActive(enabled);
        }

        if (enabled)
        {
            _gunImprovement.ImprovementSwitch();
        }
        else
        {
            _gunImprovement.ResetImprovement();
        }
    }
    private void SetBooster(bool enabled)
    {
        if (enabled)
        {
            BoosterImprovement.ImprovementSwitch();
        }
        else
        {
            BoosterImprovement.ResetImprovement();
        }
    }

    private bool IsImprovementEnabled(CombinedImprovement improvement)
    {
        GameObject part = improvement.PartsToON?.FirstOrDefault(item => item != null);
        if (part != null)
        {
            return part.activeSelf;
        }

        part = improvement.PartsToOFF?.FirstOrDefault(item => item != null);
        return part != null && !part.activeSelf;
    }

    [Button("Gun ON / OFF")]
    private void ToggleGun()
    {
        bool enable = !GunEnabled;
        SetGun(enable);
        if (!enable)
        {
            RestoreCorpusParts(_gunImprovement.PartsToON);
            RestoreCorpusParts(_gunImprovement.PartsToOFF);
        }
    }

    private void RestoreCorpusParts(IReadOnlyList<GameObject> parts)
    {
        if (parts == null || CorpusUpgrades == null)
        {
            return;
        }

        foreach (GameObject part in parts)
        {
            if (part == null)
            {
                continue;
            }

            for (int i = Math.Min(_currentCorpusIndex, CorpusUpgrades.Count - 1); i >= 0; i--)
            {
                CombinedImprovement upgrade = CorpusUpgrades[i];
                bool show = upgrade.PartsToON?.Contains(part) == true;
                if (show || upgrade.PartsToOFF?.Contains(part) == true)
                {
                    part.SetActive(show);
                    break;
                }
            }
        }
    }

    [Button("Booster ON / OFF")]
    private void ToggleBooster() => SetBooster(!IsImprovementEnabled(BoosterImprovement));

#if UNITY_EDITOR
    public int CorpusUpgradeCount => CorpusUpgrades?.Count ?? 0;

    public void SelectCorpus(int level)
    {
        if (level >= 0 && level < CorpusUpgradeCount)
        {
            SetCorpusParts(level, GunEnabled);
        }
    }
#endif
}
