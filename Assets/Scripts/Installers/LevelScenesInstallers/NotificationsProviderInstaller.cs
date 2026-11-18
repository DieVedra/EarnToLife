using Reflex.Core;
using UnityEngine;

public class NotificationsProviderInstaller : MonoBehaviour, IInstaller
{
    public void InstallBindings(ContainerBuilder containerBuilder)
    {
        containerBuilder.RegisterValue(new NotificationsProvider());
    }
}