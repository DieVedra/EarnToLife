using Cysharp.Threading.Tasks;
using UnityEngine;

public class SceneBootstrap : MonoBehaviour
{
    private void Awake()
    {
        SceneAssetLoader loader = new SceneAssetLoader();
        loader.Load(SceneAssetLoader.EntrySceneAddress).Forget();
    }
}