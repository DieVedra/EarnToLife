using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

public class SceneAssetLoader
{
    public const string EntrySceneAddress = "EntryScene";

    public async UniTask Load(string address)
    {
        ThreadPriority previousPriority = Application.backgroundLoadingPriority;
        Application.backgroundLoadingPriority = ThreadPriority.Low;
        AsyncOperationHandle<SceneInstance> scene = default;
        try
        {
            scene = Addressables.LoadSceneAsync(address, LoadSceneMode.Single);
            await scene.ToUniTask();
        }
        catch
        {
            if (scene.IsValid())
            {
                Addressables.Release(scene);
            }

            throw;
        }
        finally
        {
            Application.backgroundLoadingPriority = previousPriority;
        }
    }
}