using NaughtyAttributes;
using Reflex.Core;
using UnityEngine;

public class GlobalAudioInstaller : MonoBehaviour, IInstaller
{
    [SerializeField] private GlobalAudio _globalAudio;
    [SerializeField, Expandable] private AudioClipProvider _audioClipProvider;

    public void InstallBindings(ContainerBuilder containerBuilder)
    {
        containerBuilder.RegisterValue(_audioClipProvider);
        containerBuilder.RegisterValue(_globalAudio, new []{typeof(GlobalAudio), typeof(IGlobalAudio), typeof(ISoundPause), typeof(IAudioSettingSwitch), typeof(IGlobalAudio), typeof(IUIAudio)});
    }
}
