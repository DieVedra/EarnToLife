using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class DestructionHandlerContentNew
{
    private readonly Dictionary<DestructionHandlerNew, int> _currentModes = new Dictionary<DestructionHandlerNew, int>();
    private readonly Dictionary<GameObject, bool> _original = new Dictionary<GameObject, bool>();
    private readonly Dictionary<GameObject, bool> _desired = new Dictionary<GameObject, bool>();
    private readonly Action<GameObject, bool> _setActive;
    private readonly HashSet<GameObject> _detached = new HashSet<GameObject>();
    private readonly Action<HashSet<GameObject>> _updateDebris;

    public DestructionHandlerNew[] Parts { get; }

    public DestructionHandlerContentNew(DestructionHandlerNew[] parts, Action<GameObject, bool> setActive,
        Action<HashSet<GameObject>> updateDebris = null)
    {
        Parts = parts;
        _setActive = setActive;
        _updateDebris = updateDebris;
        foreach (DestructionHandlerNew part in parts)
        {
            _currentModes.Add(part, part.FindMode(0f));
            foreach (DestructionModeNew mode in part.Modes)
            {
                Remember(mode);
                Remember(mode.Armor);
            }
        }
    }

    public int GetMode(DestructionHandlerNew part)
    {
        return _currentModes[part];
    }

    public void Hit(DestructionHandlerNew part, float impulse)
    {
        int next = part.FindMode(impulse, _detached);
        int current = GetMode(part);
        if (next < 0 || (current >= 0 && part.Modes[next].Threshold <= part.Modes[current].Threshold))
        {
            return;
        }
        Show(part, next);
    }

    public void Show(DestructionHandlerNew part, int mode)
    {
        if (!_currentModes.ContainsKey(part) || mode < 0 || mode >= part.Modes.Length)
        {
            return;
        }
        _currentModes[part] = mode;
        Refresh();
    }

    public void ShowAll(int mode)
    {
        foreach (DestructionHandlerNew part in Parts)
        {
            _currentModes[part] = Mathf.Clamp(mode, -1, part.Modes.Length - 1);
        }
        Refresh();
    }

    public void ResetDamage()
    {
        foreach (DestructionHandlerNew part in Parts)
        {
            _currentModes[part] = part.FindMode(0f);
        }
        Refresh();
    }

    public float GetMultiplier(DestructionHandlerNew part)
    {
        return part.Armor.GetMultiplier(_detached);
    }

    private void Remember(DestructionEffectsNew effects)
    {
        Remember(effects.Enable);
        Remember(effects.Disable);
        Remember(effects.Detach);
        foreach (DestructionCombinationNew combination in effects.Combinations)
        {
            Remember(combination.Enable);
            Remember(combination.Disable);
        }
    }

    private void Remember(GameObject[] objects)
    {
        foreach (GameObject item in objects)
        {
            if (item != null)
            {
                _original.TryAdd(item, item.activeSelf);
            }
        }
    }

    public void RefreshArmor()
    {
        foreach (DestructionHandlerNew part in Parts)
        {
            if (part.Armor.Root != null)
            {
                Refresh();
                return;
            }
        }
    }

    private void Refresh()
    {
        // Compute the complete result before switching objects with colliders on them.
        foreach (var item in _original)
        {
            _desired[item.Key] = item.Value;
        }
        foreach (var entry in _currentModes)
        {
            if (entry.Value < 0)
            {
                continue;
            }

            foreach (DestructionModeNew mode in entry.Key.Modes)
            {
                HideVariants(mode);
                if (entry.Key.Armor.Equipped)
                {
                    HideVariants(mode.Armor);
                }
            }
        }
        foreach (var entry in _currentModes)
        {
            if (entry.Value >= 0)
            {
                DestructionModeNew mode = entry.Key.Modes[entry.Value];
                Apply(mode);
                if (entry.Key.Armor.Equipped)
                {
                    Apply(mode.Armor);
                }
            }
        }
        foreach (var entry in _currentModes)
        {
            if (entry.Value >= 0)
            {
                DestructionModeNew mode = entry.Key.Modes[entry.Value];
                ApplyCombination(mode);
                if (entry.Key.Armor.Equipped)
                {
                    ApplyCombination(mode.Armor);
                }
            }
        }

        // A direct heavy hit also removes the parts lost at earlier thresholds.
        _detached.Clear();
        foreach (var entry in _currentModes)
        {
            for (int i = 0; i <= entry.Value; i++)
            {
                DestructionModeNew mode = entry.Key.Modes[i];
                Detach(mode.Detach);
                if (entry.Key.Armor.Equipped)
                {
                    Detach(mode.Armor.Detach);
                }
            }
        }
        _updateDebris?.Invoke(_detached);

        foreach (var item in _desired)
        {
            if (item.Key != null && item.Key.activeSelf != item.Value)
            {
                _setActive(item.Key, item.Value);
            }
        }
    }

    private void HideVariants(DestructionEffectsNew effects)
    {
        Set(effects.Enable, false);
        foreach (DestructionCombinationNew combination in effects.Combinations)
        {
            Set(combination.Enable, false);
        }
    }

    private void Detach(GameObject[] parts)
    {
        foreach (GameObject part in parts)
        {
            if (part != null)
            {
                _detached.Add(part);
                _desired[part] = false;
            }
        }
    }

    private void ApplyCombination(DestructionEffectsNew mode)
    {
        DestructionCombinationNew selected = null;
        foreach (DestructionCombinationNew combination in mode.Combinations)
        {
            if (combination.Source != null && _currentModes.TryGetValue(combination.Source, out int sourceMode)
                && sourceMode >= combination.MinimumMode
                && (selected == null || combination.MinimumMode > selected.MinimumMode))
            {
                selected = combination;
            }
        }
        if (selected != null)
        {
            Apply(selected);
        }
    }

    private void Apply(DestructionObjectsNew objects)
    {
        Set(objects.Enable, true);
        Set(objects.Disable, false);
    }

    private void Set(GameObject[] objects, bool active)
    {
        foreach (GameObject item in objects)
        {
            if (item != null)
            {
                _desired[item] = active;
            }
        }
    }
}
