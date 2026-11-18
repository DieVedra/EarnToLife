using Reflex.Core;
using UnityEngine;

public class PlayerDataHandlerInstaller : MonoBehaviour, IInstaller
{
    public void InstallBindings(ContainerBuilder containerBuilder)
    {
        containerBuilder.RegisterValue(new PlayerDataHandler());
    }
}