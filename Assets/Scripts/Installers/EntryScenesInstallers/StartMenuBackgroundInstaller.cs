using Reflex.Core;
using UnityEngine;

public class StartMenuBackgroundInstaller : MonoBehaviour, IInstaller
{
    [SerializeField] private SpriteRenderer _startMenuBackground;

    public void InstallBindings(ContainerBuilder containerBuilder)
    {
        containerBuilder.RegisterValue(_startMenuBackground);
    }
}