using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public abstract class ContentLoader : LoadPercentProvider
{
    // private readonly HashSet<CancellationTokenSource> _activeLoads = new HashSet<CancellationTokenSource>();
    //
    // protected async UniTask<AsyncOperationHandle<T>> LoadContent<T>(string assetId,
    //     Func<AsyncOperationHandle<T>> createOperation, Action<T> validate,
    //     string operationName, string sourceFile, int sourceLine, bool instance = false)
    // {
    //     using CancellationTokenSource cancellation = CancellationTokenSource.CreateLinkedTokenSource(Application.exitCancellationToken);
    //     _activeLoads.Add(cancellation);
    //     try
    //     {
    //         // A missing background window must not block unrelated content already available offline.
    //         await UniTask.WaitUntil(() => !ContentLoadDiagnostics.CacheCleanupInProgress, cancellationToken: cancellation.Token);
    //         return await ContentLoadRetry.Run(async token =>
    //         {
    //             using IDisposable priority = ContentLoadPriority.RequestForeground();
    //             await ContentLoadPriority.WaitForBackground(token);
    //             await UniTask.WaitUntil(() => !ContentLoadDiagnostics.CacheCleanupInProgress, cancellationToken: token);
    //             AsyncOperationHandle<T> handle = default;
    //             bool retained = false;
    //             ContentLoadDiagnostics.BeginLoad();
    //             try
    //             {
    //                 handle = createOperation();
    //                 SetHandle(handle);
    //                 T result = await handle.ToUniTask(cancellationToken: token);
    //                 token.ThrowIfCancellationRequested();
    //                 if (handle.Status != AsyncOperationStatus.Succeeded || result == null)
    //                 {
    //                     throw handle.OperationException ?? new InvalidOperationException($"Empty content: {assetId}");
    //                 }
    //                 validate?.Invoke(result);
    //                 SetLoadComplete();
    //                 retained = true;
    //                 return handle;
    //             }
    //             finally
    //             {
    //                 if (handle.IsValid() && !handle.IsDone)
    //                 {
    //                     // Releasing a cancelled Addressables handle does not necessarily stop its request.
    //                     handle.Completed += _ => ContentLoadDiagnostics.EndLoad();
    //                 }
    //                 else
    //                 {
    //                     ContentLoadDiagnostics.EndLoad();
    //                 }
    //                 if (!retained && handle.IsValid())
    //                 {
    //                     if (instance && handle.IsDone && handle.Status == AsyncOperationStatus.Succeeded)
    //                     {
    //                         Addressables.ReleaseInstance(handle);
    //                     }
    //                     else
    //                     {
    //                         Addressables.Release(handle);
    //                     }
    //                 }
    //             }
    //         }, assetId, GetType().Name, operationName, sourceFile, sourceLine, cancellation.Token);
    //     }
    //     finally
    //     {
    //         _activeLoads.Remove(cancellation);
    //     }
    // }
    //
    // protected void AbortLoads()
    // {
    //     foreach (CancellationTokenSource cancellation in new List<CancellationTokenSource>(_activeLoads))
    //     {
    //         cancellation.Cancel();
    //     }
    // }
}
