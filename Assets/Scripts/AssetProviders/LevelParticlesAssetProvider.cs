using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class LevelParticlesAssetProvider
{
    private const string _barrelExplosionAddress = "EffectExplosion";
    private const string _burnEffectAddress = "FireParticleSystem";
    private const string _bloodHitEffectAddress = "BloodHit";
    private const string _bloodEffectAddress = "BloodEffect";
    private const string _smokeEffectAddress = "SmokeEffect 1";
    private const string _debrisEffectAddress = "DebrisEffect";

    private readonly List<AssetLoader<GameObject>> _loaders = new List<AssetLoader<GameObject>>();

    public ParticleSystem BarrelExplosion { get; private set; }
    public ParticleSystem BurnEffect { get; private set; }
    public ParticleSystem BloodHitEffect { get; private set; }
    public ParticleSystem BloodEffect { get; private set; }
    public ParticleSystem SmokeEffect { get; private set; }
    public DebrisEffect DebrisEffect { get; private set; }

    public async UniTask Load(CancellationToken cancellationToken)
    {
        try
        {
            BarrelExplosion = await LoadEffect<ParticleSystem>(_barrelExplosionAddress, cancellationToken);
            BurnEffect = await LoadEffect<ParticleSystem>(_burnEffectAddress, cancellationToken);
            BloodHitEffect = await LoadEffect<ParticleSystem>(_bloodHitEffectAddress, cancellationToken);
            BloodEffect = await LoadEffect<ParticleSystem>(_bloodEffectAddress, cancellationToken);
            SmokeEffect = await LoadEffect<ParticleSystem>(_smokeEffectAddress, cancellationToken);
            DebrisEffect = await LoadEffect<DebrisEffect>(_debrisEffectAddress, cancellationToken);
        }
        catch
        {
            Unload();
            throw;
        }
    }

    public void Unload()
    {
        foreach (AssetLoader<GameObject> loader in _loaders)
        {
            loader.Unload();
        }

        _loaders.Clear();
        BarrelExplosion = null;
        BurnEffect = null;
        BloodHitEffect = null;
        BloodEffect = null;
        SmokeEffect = null;
        DebrisEffect = null;
    }

    private async UniTask<T> LoadEffect<T>(string address, CancellationToken cancellationToken) where T : Component
    {
        AssetLoader<GameObject> loader = new AssetLoader<GameObject>();
        _loaders.Add(loader);
        GameObject prefab = await loader.Load(address, cancellationToken);
        if (!prefab.TryGetComponent(out T effect))
        {
            throw new InvalidOperationException($"Addressable '{address}' is missing {typeof(T).Name} on its root.");
        }

        return effect;
    }
}