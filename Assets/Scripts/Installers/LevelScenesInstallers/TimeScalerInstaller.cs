using Reflex.Core;
using UnityEngine;

public class TimeScalerInstaller : MonoBehaviour, IInstaller
{
    [SerializeField] private TimeScaler _timeScaler;

    public void InstallBindings(ContainerBuilder containerBuilder)
    {
        containerBuilder.RegisterValue(_timeScaler);
    }
}