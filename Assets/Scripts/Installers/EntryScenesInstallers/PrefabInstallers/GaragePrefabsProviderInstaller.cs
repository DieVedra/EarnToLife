using Reflex.Core;
using UnityEngine;

public class GaragePrefabsProviderInstaller : MonoBehaviour, IInstaller
{
    [SerializeField] private GaragePrefabsProvider garagePrefabsProvider;
    public void InstallBindings(ContainerBuilder containerBuilder)
    {
        containerBuilder.RegisterValue(garagePrefabsProvider);
    }
}