using System;
using R3;
using UnityEngine;
using Random = UnityEngine.Random;

public class AudioPlayer
{
    public readonly AudioSource AudioSource;
    private int _previousRandomValue = 0;
    private CompositeDisposable _compositeDisposable;

    public bool SoundOn { get; private set; }
    private bool _paused;

    public AudioPlayer(AudioSource audioSource, ReactiveProperty<bool> soundReactiveProperty, ReactiveProperty<bool> audioPauseReactiveProperty)
    {
        AudioSource = audioSource;
        if (soundReactiveProperty != null)
        {
            soundReactiveProperty.Subscribe(SetSoundStatus).AddTo(audioSource);
            audioPauseReactiveProperty.Subscribe(SetPauseStatus).AddTo(audioSource);
            SoundOn = soundReactiveProperty.Value;
        }
    }
    public void StartCyclePlaySound(Action operation, float nextDelay)
    {
        _compositeDisposable = new CompositeDisposable();
        Observable.Interval(TimeSpan.FromSeconds(nextDelay)).Subscribe(_=>
        {
            operation.Invoke();
        }).AddTo(_compositeDisposable);
    }
    public void StopCyclePlaySound()
    {
        _compositeDisposable.Clear();
    }
    public void TryPlayClip(AudioClip audioClip, bool loop = true)
    {
        SetClip(audioClip);
        TryPlayClip(loop);
    }

    public void TryPlayClip(bool loop = true)
    {
        if (AudioSource.clip != null && (loop || SoundOn))
        {
            AudioSource.loop = loop;
            AudioSource.Play();
            if (_paused)
            {
                AudioSource.Pause();
            }
        }
    }

    public void SetClip(AudioClip audioClip)
    {
        AudioSource.clip = audioClip;
    }

    public void TryPlayOneShotClip(AudioClip audioClip)
    {
        if (SoundOn && !_paused)
        {
            AudioSource.PlayOneShot(audioClip);
        }
    }
    public void TryPlayOneShotClipWithRandomSectionVolumeAndPitch(AudioClip audioClip, float volume, Vector2 pitchSection)
    {
        if (SoundOn && !_paused)
        {
            SetPitch(GetRandomFloatValue(pitchSection.x, pitchSection.y));
            SetVolume(volume);
            AudioSource.PlayOneShot(audioClip);
            // Debug.Log($"                                  PlayHitWoodSound   {audioClip.name}  {AudioSource.volume}  {AudioSource.pitch}");

        }
    }
    public void SetVolume(float volume)
    {
        AudioSource.volume = volume;

    }
    public void SetPitch(float pitch)
    {
        AudioSource.pitch = pitch;
    }
    public void StopPlay()
    {
        AudioSource.Stop();
    }
    public void StopPlayAndSetNull()
    {
        AudioSource.Stop();
        SetClip(null);
    }
    protected AudioClip GetRandomAudioClip(AudioClip[] clips)
    {
        int value = GetRandomIntValue(0, clips.Length);
        AudioClip result = null;
        for (int i = 0; i < clips.Length; i++)
        {
            if (value == i)
            {
                result = clips[i];
                break;
            }
        }
        return result;
    }
    private void SetSoundStatus(bool value)
    {
        SoundOn = value;
        if (AudioSource != null)
        {
            AudioSource.mute = !value;
        }
    }
    public void SetPauseStatus(bool value)
    {
        _paused = value;
        if (AudioSource != null && AudioSource.isActiveAndEnabled)
        {
            if (value == true)
            {
                AudioSource.Pause();
            }
            else
            {
                AudioSource.UnPause();
            }
        }
    }
    private int GetRandomIntValue(int min, int max)
    {
        int newValue = max;
        while (_previousRandomValue == newValue)
        {
            newValue = Random.Range(min, max);
        }
        return Random.Range(min, max);
    }
    public float GetRandomFloatValue(float min, float max)
    {
        return Random.Range(min, max);
    }
    private float GetRandomFloatValue(Vector2 range)
    {
        return Random.Range(range.x, range.y);
    }
}