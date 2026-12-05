using System.Threading;
using Cysharp.Threading.Tasks;

public class LevelCanvasAssetProvider : PrefabInstaller<ViewUILevel>
{
    private const string _name = "LevelCanvas";

    public UniTask<ViewUILevel> CreateViewUILevel(CancellationToken cancellationToken)
    {
        return Load(_name, cancellationToken);
    }
}
