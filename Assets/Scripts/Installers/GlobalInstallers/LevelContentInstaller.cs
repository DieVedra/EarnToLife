using NaughtyAttributes;
using Reflex.Core;
using UnityEngine;

public class LevelContentInstaller : MonoBehaviour, IInstaller
{
    [SerializeField, Expandable] private LevelPrefabsProvider _levelPrefabsProvider;

    public void InstallBindings(ContainerBuilder containerBuilder)
    {
        containerBuilder.RegisterValue(_levelPrefabsProvider);
    }
}