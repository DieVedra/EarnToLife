using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class PrefabInstaller<T> where T : Component
{
    private AsyncOperationHandle<GameObject> _instanceHandle;
    private CancellationTokenSource _loadCancellation;

    protected async UniTask<T> Load(string assetId, CancellationToken cancellationToken = default)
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
            handle = Addressables.InstantiateAsync(assetId);
            CancellationToken loadToken = loadCancellation.Token;
            GameObject instance = await handle.ToUniTask(cancellationToken: loadToken, cancelImmediately: true);
            loadToken.ThrowIfCancellationRequested();
            if (instance.TryGetComponent(out T component) == false)
            {
                throw new InvalidOperationException($"Addressable '{assetId}' is missing {typeof(T).Name} on its root.");
            }

            _instanceHandle = handle;
            return component;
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
        if (handle.IsValid())
        {
            Addressables.ReleaseInstance(handle);
        }
    }
}
