using Reflex.Core;
using UnityEngine;

public class GlobalUIInstaller : MonoBehaviour, IInstaller
{
    public void InstallBindings(ContainerBuilder containerBuilder)
    {
        GlobalUIAssetProvider globalUIAssetProvider = new GlobalUIAssetProvider();
        containerBuilder.RegisterValue(new GlobalUIHandler(globalUIAssetProvider));
    }
}
