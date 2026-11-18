using Reflex.Core;
using UnityEngine;

public class GameDataInstaller : MonoBehaviour, IInstaller
{
    [SerializeField] private GameData _gameData;

    public void InstallBindings(ContainerBuilder containerBuilder)
    {
        containerBuilder.RegisterValue(_gameData);
    }
}

