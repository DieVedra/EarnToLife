using R3;

public interface IGlobalAudio
{
    public ReactiveProperty<bool> SoundReactiveProperty { get; }
    public ReactiveProperty<bool> AudioPauseReactiveProperty { get; }
}