using Reflex.Attributes;
using Reflex.Core;
using Reflex.Enums;
using UnityEngine;
using Resolution = Reflex.Enums.Resolution;

public class PauseInstaller : MonoBehaviour, IInstaller
{
    public void InstallBindings(ContainerBuilder containerBuilder)
    {
        containerBuilder.RegisterType(typeof(GamePause), new []{typeof(GamePause), typeof(IGamePause)}, Lifetime.Singleton, Resolution.Lazy);
    }
}