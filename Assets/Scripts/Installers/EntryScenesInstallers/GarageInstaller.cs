using Reflex.Core;
using UnityEngine;

public class GarageInstaller : MonoBehaviour, IInstaller
{
    [SerializeField] private Garage _garage;
    public void InstallBindings(ContainerBuilder containerBuilder)
    {
        containerBuilder.RegisterValue(_garage);
    }
}
