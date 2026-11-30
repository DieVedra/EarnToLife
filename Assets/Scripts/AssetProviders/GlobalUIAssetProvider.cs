using System.Threading;
using Cysharp.Threading.Tasks;

public class GlobalUIAssetProvider : PrefabInstaller<GlobalUIView>
{
    private const string _name = "GlobalCanvas";

    public UniTask<GlobalUIView> CreateGlobalUIView(CancellationToken cancellationToken)
    {
        return Load(_name, cancellationToken);
    }
}
