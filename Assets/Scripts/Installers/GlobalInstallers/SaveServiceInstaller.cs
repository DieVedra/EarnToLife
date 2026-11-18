using Reflex.Core;
using UnityEngine;

public class SaveServiceInstaller : MonoBehaviour, IInstaller
{
    public void InstallBindings(ContainerBuilder containerBuilder)
    {
        containerBuilder.RegisterValue(new SaveService(), new[] { typeof(SaveService) });
    }
}
