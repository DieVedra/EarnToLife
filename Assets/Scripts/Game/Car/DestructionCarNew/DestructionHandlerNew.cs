using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class DestructionArmorNew
{
    [SerializeField, InspectorName("Объект улучшения"), Tooltip("Группа брони, которую включает Customize Car. Её дочерние детали указываются на стадиях.")]
    private GameObject _root;
    [SerializeField, Min(1f), InspectorName("Множитель порогов")] private float _multiplier = 1f;
    [SerializeField, InspectorName("Коллайдеры брони")] private Collider2D[] _colliders = Array.Empty<Collider2D>();

    public GameObject Root => _root;
    public float Multiplier => Mathf.Max(1f, _multiplier);
    public bool Equipped => _root != null && _root.activeInHierarchy;
    public Collider2D[] Colliders => _colliders;

    public float GetMultiplier(HashSet<GameObject> detached = null)
    {
        if (!Equipped)
        {
            return 1f;
        }

        // A detached plate remains visible in pink during preview, but no longer protects the body.
        foreach (Collider2D collider in _colliders)
        {
            if (collider != null && collider.isActiveAndEnabled && !collider.isTrigger
                && (detached == null || !detached.Contains(collider.gameObject)))
            {
                return Multiplier;
            }
        }
        return _colliders.Length == 0 ? Multiplier : 1f;
    }

#if UNITY_EDITOR
    public void Configure(GameObject root, float multiplier, Collider2D[] colliders)
    {
        _root = root;
        _multiplier = multiplier;
        _colliders = colliders;
    }
#endif
}

[DisallowMultipleComponent]
public sealed class DestructionHandlerNew : MonoBehaviour
{
    [SerializeField, InspectorName("Коллайдеры детали")] private Collider2D[] _colliders = Array.Empty<Collider2D>();
    [SerializeField, InspectorName("Настройки брони")] private DestructionArmorNew _armorSettings = new DestructionArmorNew();
    [SerializeField, InspectorName("Стадии повреждения")] private DestructionModeNew[] _modes = Array.Empty<DestructionModeNew>();

    public Collider2D[] Colliders => _colliders;
    public DestructionArmorNew Armor => _armorSettings;
    public DestructionModeNew[] Modes => _modes;

    public int FindMode(float impulse, HashSet<GameObject> detached = null)
    {
        float multiplier = _armorSettings.GetMultiplier(detached);
        int result = -1;
        for (int i = 0; i < _modes.Length; i++)
        {
            float threshold = _modes[i].Threshold;
            if ((threshold == 0f || impulse > threshold * multiplier) &&
                (result < 0 || threshold > _modes[result].Threshold))
            {
                result = i;
            }
        }
        return result;
    }

#if UNITY_EDITOR
    private void Reset()
    {
        Collider2D[] colliders = Array.FindAll(GetComponentsInChildren<Collider2D>(true), collider => !collider.isTrigger);
        Configure(colliders,
            new DestructionModeNew("Без повреждений", 0f, Array.Empty<GameObject>()),
            new DestructionModeNew("Повреждение 1", 100f, Array.Empty<GameObject>()),
            new DestructionModeNew("Повреждение 2", 350f, Array.Empty<GameObject>()));
    }

    public void Configure(Collider2D[] colliders, params DestructionModeNew[] modes)
    {
        _colliders = colliders;
        _modes = modes;
    }
#endif
}
