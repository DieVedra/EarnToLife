using Reflex.Core;
using UnityEngine;

public class GarageDataInstaller : MonoBehaviour, IInstaller
{
    [SerializeField] private GarageData _garageData;

    public void InstallBindings(ContainerBuilder containerBuilder)
    {
        containerBuilder.RegisterValue(_garageData);
    }
}
