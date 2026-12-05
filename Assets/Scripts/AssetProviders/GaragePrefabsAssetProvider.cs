using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.UI;

public class GaragePrefabsAssetProvider
{
    private const string _carAddressPrefix = "CarToGarage";
    private const string _segmentAddress = "SegmentIconUpgradeButtonIconPrefab";
    private const string _segmentPoolName = "Garage Segment Pool";

    private readonly List<PrefabInstaller<CarInGarage>> _carInstallers = new List<PrefabInstaller<CarInGarage>>();
    private readonly List<PrefabInstaller<Image>> _segmentInstallers = new List<PrefabInstaller<Image>>();
    private GameObject _segmentPoolRoot;

    public GarageSegmentPool SegmentPool { get; private set; }

    public async UniTask<IReadOnlyList<string>> FindCarAddresses(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        AsyncOperationHandle<IList<IResourceLocation>> segmentLocationsHandle = Addressables.LoadResourceLocationsAsync(_segmentAddress, typeof(GameObject));
        try
        {
            IList<IResourceLocation> segmentLocations = await segmentLocationsHandle.ToUniTask(cancellationToken: cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();

            SortedDictionary<int, string> addresses = new SortedDictionary<int, string>();
            foreach (IResourceLocator locator in Addressables.ResourceLocators)
            {
                foreach (object key in locator.Keys)
                {
                    if (key is string address && address.StartsWith(_carAddressPrefix, StringComparison.Ordinal) &&
                        int.TryParse(address.AsSpan(_carAddressPrefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out int number) &&
                        number > 0 && address == _carAddressPrefix + number.ToString(CultureInfo.InvariantCulture) &&
                        !addresses.ContainsKey(number) && locator.Locate(address, typeof(GameObject), out var locations) && locations.Count > 0)
                    {
                        addresses.Add(number, address);
                    }
                }
            }

            if (addresses.Count > 0 && segmentLocations.Count == 0)
            {
                throw new InvalidOperationException($"Addressable '{_segmentAddress}' is required for garage upgrades.");
            }

            return new List<string>(addresses.Values);
        }
        finally
        {
            if (segmentLocationsHandle.IsValid())
            {
                Addressables.Release(segmentLocationsHandle);
            }
        }
    }

    public UniTask<CarInGarage> CreateCar(string address, Transform parkingLot, CancellationToken cancellationToken)
    {
        return CreateInstance(_carInstallers, address, parkingLot, cancellationToken);
    }

    public async UniTask PreloadSegmentIcons(Transform parent, int count, CancellationToken cancellationToken)
    {
        _segmentPoolRoot = new GameObject(_segmentPoolName, typeof(RectTransform));
        _segmentPoolRoot.SetActive(false);
        _segmentPoolRoot.transform.SetParent(parent, false);

        List<Image> segments = new List<Image>(count);
        for (int i = 0; i < count; i++)
        {
            segments.Add(await CreateInstance(_segmentInstallers, _segmentAddress, _segmentPoolRoot.transform, cancellationToken));
        }

        SegmentPool = new GarageSegmentPool(segments, _segmentPoolRoot.transform);
    }

    public void Shutdown()
    {
        SegmentPool?.Shutdown();
        SegmentPool = null;
        UnloadInstances(_segmentInstallers);
        UnloadInstances(_carInstallers);
        if (_segmentPoolRoot != null)
        {
            UnityEngine.Object.Destroy(_segmentPoolRoot);
            _segmentPoolRoot = null;
        }
    }

    private async UniTask<T> CreateInstance<T>(List<PrefabInstaller<T>> installers, string address, Transform parent,
        CancellationToken cancellationToken) where T : Component
    {
        PrefabInstaller<T> installer = new PrefabInstaller<T>();
        installers.Add(installer);
        try
        {
            return await installer.Load(address, parent, cancellationToken);
        }
        catch
        {
            installers.Remove(installer);
            throw;
        }
    }

    private void UnloadInstances<T>(List<PrefabInstaller<T>> installers) where T : Component
    {
        while (installers.Count > 0)
        {
            int index = installers.Count - 1;
            PrefabInstaller<T> installer = installers[index];
            installers.RemoveAt(index);
            installer.Unload();
        }
    }
}
