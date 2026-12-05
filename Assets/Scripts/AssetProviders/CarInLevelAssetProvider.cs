using System;
using System.Globalization;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class CarInLevelAssetProvider : PrefabInstaller<CarInLevel>
{
    private const string _carAddressPrefix = "CarToGame";
    private const int _firstCarNumber = 1;

    public UniTask<CarInLevel> CreateCar(int lotIndex, Transform startPoint, CancellationToken cancellationToken)
    {
        if (lotIndex < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(lotIndex));
        }

        string address = _carAddressPrefix + (lotIndex + _firstCarNumber).ToString(CultureInfo.InvariantCulture);
        return Load(address, startPoint.position, startPoint.rotation, cancellationToken);
    }
}
