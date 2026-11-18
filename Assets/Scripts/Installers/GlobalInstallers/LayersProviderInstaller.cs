using Reflex.Core;
using UnityEngine;

public class LayersProviderInstaller : MonoBehaviour, IInstaller
{
    [SerializeField] private LayersProvider _layersProvider;

    public void InstallBindings(ContainerBuilder containerBuilder)
    {
        containerBuilder.RegisterValue(_layersProvider);
    }
}