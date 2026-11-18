using Reflex.Core;
using UnityEngine;

public class SignalsInstaller : MonoBehaviour, IInstaller
{
    public void InstallBindings(ContainerBuilder containerBuilder)
    {
        containerBuilder.RegisterValue(new KillsSignal());
        containerBuilder.RegisterValue(new DestructionsSignal());
        containerBuilder.RegisterValue(new GameOverSignal());
        containerBuilder.RegisterValue(new ExplodeSignal());
        containerBuilder.RegisterValue(new TimeScaleSignal());
    }
}