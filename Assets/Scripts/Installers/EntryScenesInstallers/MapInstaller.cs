using NaughtyAttributes;
using Reflex.Core;
using UnityEngine;

public class MapInstaller : MonoBehaviour, IInstaller
{
    [SerializeField] private Map _map;
    [SerializeField, HorizontalLine(color: EColor.Green)] private Transform _parentMapTransforms;
    [SerializeField, HorizontalLine(color: EColor.Green)] private Transform[] _pointsMapTransforms;

    public void InstallBindings(ContainerBuilder containerBuilder)
    {
        containerBuilder.RegisterValue(_map, new[] { typeof(Map) });
        containerBuilder.RegisterValue(_pointsMapTransforms, new[] { typeof(Transform[]) });
        containerBuilder.RegisterValue(_parentMapTransforms, new[] { typeof(Transform) });
    }
}