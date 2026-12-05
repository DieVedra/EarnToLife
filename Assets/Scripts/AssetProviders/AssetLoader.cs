using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class AssetLoader<T>
{
    private AsyncOperationHandle<T> _handle;
    private T _cashedObject;
    public T GetAsset => _cashedObject;

    public async UniTask<T> Load(string assetId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _handle = Addressables.LoadAssetAsync<T>(assetId);
        _cashedObject = await _handle.ToUniTask(cancellationToken: cancellationToken, cancelImmediately: true);
        cancellationToken.ThrowIfCancellationRequested();
        return _cashedObject;
    }

    public void Unload()
    {
        if (_handle.IsValid())
        {
            Addressables.Release(_handle);
            _handle = default;
        }
        _cashedObject = default;
    }
}
