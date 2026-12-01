using R3;
using Reflex.Attributes;
using Unity.Cinemachine;
using UnityEngine;

public class CameraShaker : MonoBehaviour
{
    [SerializeField] private float _duration = 1f;
    [SerializeField] private float _intensity = 5f;
    private CinemachineCamera _cinemachineCamera;
    private CinemachineBasicMultiChannelPerlin _noise;
    private CompositeDisposable _compositeDisposable = new CompositeDisposable();
    private float _currentDuration = 0f;
    [Inject] private ExplodeSignal _explodeSignal;

    private void Awake()
    {
        _cinemachineCamera = GetComponent<CinemachineCamera>();
        _noise = _cinemachineCamera.GetComponent<CinemachineBasicMultiChannelPerlin>();
        if (_explodeSignal != null)
        {
            _explodeSignal.OnExplosion += Shake;
        }

        SetDefault();
    }

    private void Shake(Vector2 position)
    {
        _compositeDisposable.Clear();
        _currentDuration = _duration;
        _noise.FrequencyGain = _duration;

        Observable.EveryUpdate().Subscribe(_ =>
        {
            if (_currentDuration > 0f)
            {
                _currentDuration -= Time.deltaTime * Time.timeScale;
                _noise.AmplitudeGain = Mathf.Lerp(0f, _intensity, _currentDuration / _duration);
            }
            else
            {
                _compositeDisposable.Clear();
                SetDefault();
            }
        }).AddTo(_compositeDisposable);
    }

    private void SetDefault()
    {
        _noise.AmplitudeGain = 0f;
        _noise.FrequencyGain = 0f;
    }

    private void OnDestroy()
    {
        if (_explodeSignal != null)
        {
            _explodeSignal.OnExplosion -= Shake;
        }
        _compositeDisposable?.Clear();
    }
}