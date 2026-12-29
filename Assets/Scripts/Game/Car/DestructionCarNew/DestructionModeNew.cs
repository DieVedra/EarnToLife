using System;
using UnityEngine;

[Serializable]
public class DestructionObjectsNew
{
    [SerializeField, InspectorName("Включить")] private GameObject[] _enable = Array.Empty<GameObject>();
    [SerializeField, InspectorName("Выключить")] private GameObject[] _disable = Array.Empty<GameObject>();

    public GameObject[] Enable => _enable;
    public GameObject[] Disable => _disable;

    public DestructionObjectsNew(GameObject[] enable, GameObject[] disable)
    {
        _enable = enable;
        _disable = disable ?? Array.Empty<GameObject>();
    }
}

[Serializable]
public sealed class DestructionCombinationNew : DestructionObjectsNew
{
    [SerializeField, InspectorName("Другая деталь")] private DestructionHandlerNew _source;
    [SerializeField, Min(0), InspectorName("Начиная со стадии")] private int _minimumMode = 1;

    public DestructionHandlerNew Source => _source;
    public int MinimumMode => _minimumMode;

    public DestructionCombinationNew(DestructionHandlerNew source, int minimumMode, GameObject[] enable, GameObject[] disable)
        : base(enable, disable)
    {
        _source = source;
        _minimumMode = minimumMode;
    }
}

[Serializable]
public class DestructionEffectsNew : DestructionObjectsNew
{
    [SerializeField, InspectorName("Оторвать"), Tooltip("Укажите варианты детали с коллайдером. Отлетит только активный вариант. Отрыв сохраняется на следующих стадиях.")]
    private GameObject[] _detach = Array.Empty<GameObject>();
    [SerializeField, InspectorName("Комбинации")] private DestructionCombinationNew[] _combinations = Array.Empty<DestructionCombinationNew>();

    public GameObject[] Detach => _detach;
    public DestructionCombinationNew[] Combinations => _combinations;

    public DestructionEffectsNew(GameObject[] enable = null, GameObject[] disable = null,
        GameObject[] detach = null, params DestructionCombinationNew[] combinations)
        : base(enable ?? Array.Empty<GameObject>(), disable)
    {
        _detach = detach ?? Array.Empty<GameObject>();
        _combinations = combinations;
    }
}

[Serializable]
public sealed class DestructionModeNew : DestructionEffectsNew
{
    private const float _maxImpulse = 5000f;

    [SerializeField, InspectorName("Название")] private string _name;
    [SerializeField, Range(0f, _maxImpulse), InspectorName("Порог удара")] private float _threshold;
    [SerializeField, InspectorName("Броня на этой стадии")] private DestructionEffectsNew _armor = new DestructionEffectsNew();

    public string Name => _name;
    public float Threshold => _threshold;
    public DestructionEffectsNew Armor => _armor;

    public DestructionModeNew(string name, float threshold, GameObject[] enable, GameObject[] disable = null,
        params DestructionCombinationNew[] combinations) : base(enable, disable, null, combinations)
    {
        _name = name;
        _threshold = threshold;
    }

#if UNITY_EDITOR
    public void ConfigureArmor(DestructionEffectsNew armor)
    {
        _armor = armor;
    }
#endif
}
