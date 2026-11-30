using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class AssetLoader<T>
{
    private AsyncOperationHandle<T> _handle;
    private T _cashedObject;
    public T GetAsset => _cashedObject;

    protected async UniTask<T> Load(string assetId)
    {
        _handle = Addressables.LoadAssetAsync<T>(assetId);
        await _handle;
        _cashedObject = _handle.Result;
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
