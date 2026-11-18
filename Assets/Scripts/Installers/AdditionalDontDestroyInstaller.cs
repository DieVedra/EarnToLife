using Reflex.Core;
using UnityEngine;

public class AdditionalDontDestroyInstaller : MonoBehaviour, IInstaller
{
    [SerializeField] private GameObject[] _toInstall;

    public void InstallBindings(ContainerBuilder containerBuilder)
    {
        foreach (var installable in _toInstall)
        {
            DontDestroyOnLoad(Instantiate(installable, transform));
        }
    }
}
