using Reflex.Core;
using UnityEngine;

public class ViewEntrySceneInstaller : MonoBehaviour, IInstaller
{
    [SerializeField] private ViewEntryScene _viewEntryScene;
    public void InstallBindings(ContainerBuilder containerBuilder)
    {
        containerBuilder.RegisterValue(_viewEntryScene);
    }
}
