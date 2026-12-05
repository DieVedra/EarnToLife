using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;

public class PrefabInstaller<T> where T : Component
{
    private AsyncOperationHandle<GameObject> _instanceHandle;
    private CancellationTokenSource _loadCancellation;

    public T Instance { get; private set; }

    public UniTask<T> Load(string assetId, CancellationToken cancellationToken = default)
    {
        return Load(assetId, null, cancellationToken);
    }

    public UniTask<T> Load(string assetId, Transform parent, CancellationToken cancellationToken = default)
    {
        InstantiationParameters parameters = parent == null
            ? new InstantiationParameters(null, false)
            : new InstantiationParameters(parent.position, parent.rotation, parent);
        return Load(assetId, parameters, cancellationToken);
    }

    protected UniTask<T> Load(string assetId, Vector3 position, Quaternion rotation, CancellationToken cancellationToken)
    {
        return Load(assetId, new InstantiationParameters(position, rotation, null), cancellationToken);
    }

    private async UniTask<T> Load(string assetId, InstantiationParameters parameters, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (_loadCancellation != null || _instanceHandle.IsValid())
        {
            throw new InvalidOperationException("Unload the current prefab before loading another instance.");
        }

        using CancellationTokenSource loadCancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _loadCancellation = loadCancellation;
        AsyncOperationHandle<GameObject> handle = default;
        try
        {
            handle = Addressables.InstantiateAsync(assetId, parameters);
            CancellationToken loadToken = loadCancellation.Token;
            GameObject instance = await handle.ToUniTask(cancellationToken: loadToken, cancelImmediately: true);
            loadToken.ThrowIfCancellationRequested();
            if (instance.TryGetComponent(out T component) == false)
            {
                throw new InvalidOperationException($"Addressable '{assetId}' is missing {typeof(T).Name} on its root.");
            }

            _instanceHandle = handle;
            Instance = component;
            return Instance;
        }
        catch
        {
            if (handle.IsValid())
            {
                Addressables.ReleaseInstance(handle);
            }

            throw;
        }
        finally
        {
            _loadCancellation = null;
        }
    }

    public void Unload()
    {
        _loadCancellation?.Cancel();
        AsyncOperationHandle<GameObject> handle = _instanceHandle;
        _instanceHandle = default;
        Instance = null;
        if (handle.IsValid())
        {
            Addressables.ReleaseInstance(handle);
        }
    }
}
