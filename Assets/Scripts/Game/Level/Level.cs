using System.Threading;
using Cysharp.Threading.Tasks;
using NaughtyAttributes;
using Reflex.Attributes;
using UnityEngine;

public class Level : MonoBehaviour, ILevel
{
    [SerializeField, HorizontalLine(color: EColor.White)] private DebrisKeeper _debrisKeeper;
    [SerializeField] private ActivityLevelContentHandler _activityLevelContentHandler;

    [SerializeField, HorizontalLine(color: EColor.Green)] private Transform _debrisPoolEffectsParent;
    [SerializeField] private Transform _barrelPoolEffectsParent;
    [SerializeField] private Transform _bloodEffectsParent;

    [SerializeField, HorizontalLine(color: EColor.Yellow)] private LevelAudio _levelAudio;

    [SerializeField, HorizontalLine(color: EColor.Orange)] private Transform _startLevelPoint;
    [SerializeField] private Transform _endLevelPoint;

    private readonly LevelParticlesAssetProvider _particlesProvider = new LevelParticlesAssetProvider();

    public DebrisKeeper DebrisKeeper => _debrisKeeper;
    public LevelPool LevelPool { get; private set; }
    public LevelAudio LevelAudio => _levelAudio;
    public Transform StartLevelPoint => _startLevelPoint;
    public Transform EndLevelPoint => _endLevelPoint;

    [Inject]
    public void Construct(AudioClipProvider audioClipProvider, TimeScaleSignal timeScaleSignal, IGlobalAudio globalAudio)
    {
        _levelAudio.Init(audioClipProvider, timeScaleSignal, globalAudio);
        _activityLevelContentHandler.Prepare(_debrisKeeper);
    }

    public async UniTask Initialize(CancellationToken cancellationToken)
    {
        using CancellationTokenSource initialization = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken, cancellationToken);
        await _particlesProvider.Load(initialization.Token);
        initialization.Token.ThrowIfCancellationRequested();

        LevelPool = new LevelPool(
            new BarrelPool(_particlesProvider.BarrelExplosion, _particlesProvider.BurnEffect, _barrelPoolEffectsParent),
            new ZombiePool(_particlesProvider.BloodHitEffect, _particlesProvider.BloodEffect, _bloodEffectsParent),
            new DebrisPool(_particlesProvider.BurnEffect, _particlesProvider.SmokeEffect, _particlesProvider.DebrisEffect, _debrisPoolEffectsParent));

        _activityLevelContentHandler.Activate(_startLevelPoint.position.x);
    }

    private void OnDisable()
    {
        LevelPool?.Dispose();
        _levelAudio?.Dispose();
    }

    private void OnDestroy()
    {
        _particlesProvider.Unload();
    }
}