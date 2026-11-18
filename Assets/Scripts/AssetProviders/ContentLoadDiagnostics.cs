using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UnityConsent;

public static class ContentLoadDiagnostics
{
    // private const string _startedEvent = "ui_load_started";
    // private const string _completedEvent = "ui_load_completed";
    // private const string _problemEvent = "ui_load_problem";
    // private const string _phaseKey = "phase";
    // private const string _assetIdKey = "asset_id";
    // private const string _loaderKey = "loader";
    // private const string _operationKey = "operation";
    // private const string _sourceKey = "source";
    // private const string _lineKey = "source_line";
    // private const string _attemptKey = "attempt";
    // private const string _errorKey = "error";
    // private const string _errorTypeKey = "error_type";
    // private const string _durationKey = "duration_ms";
    // private const string _startupPhase = "startup";
    // private const string _runtimePhase = "runtime";
    // private const string _windowPhase = "window";
    // private const string _windowKey = "window";
    // private const int _maxPendingEvents = 32;
    // private const int _maxErrorLength = 500;
    // private static readonly HashSet<string> _problems = new HashSet<string>();
    // private static readonly Queue<(string Name, IReadOnlyDictionary<string, object> Parameters)> _pending =
    //     new Queue<(string, IReadOnlyDictionary<string, object>)>();
    // private static float _startTime;
    // private static bool _starting;
    // public static int ActiveLoadCount { get; private set; }
    // public static bool CacheCleanupInProgress { get; private set; }
    // public static bool HasProblem => _problems.Count > 0;
    // public static event Action ProblemChanged;
    //
    // [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    // private static void Reset()
    // {
    //     _problems.Clear();
    //     _pending.Clear();
    //     ProblemChanged = null;
    //     _starting = false;
    //     ActiveLoadCount = 0;
    //     CacheCleanupInProgress = false;
    // }
    //
    // public static void BeginLoad() => ActiveLoadCount++;
    // public static void EndLoad() => ActiveLoadCount--;
    //
    // public static bool TryBeginCacheCleanup()
    // {
    //     if (CacheCleanupInProgress || ActiveLoadCount > 0)
    //     {
    //         return false;
    //     }
    //     CacheCleanupInProgress = true;
    //     return true;
    // }
    //
    // public static void EndCacheCleanup() => CacheCleanupInProgress = false;
    //
    // public static void BeginStartup()
    // {
    //     _starting = true;
    //     _startTime = Time.realtimeSinceStartup;
    //     Track(_startedEvent, new Dictionary<string, object> { { _phaseKey, _startupPhase } });
    // }
    //
    // public static void CompleteStartup()
    // {
    //     if (!_starting)
    //     {
    //         return;
    //     }
    //     _starting = false;
    //     Track(_completedEvent, new Dictionary<string, object>
    //     {
    //         { _phaseKey, _startupPhase },
    //         { _durationKey, (int)((Time.realtimeSinceStartup - _startTime) * 1000) }
    //     });
    // }
    //
    // public static float BeginWindow(string window)
    // {
    //     Track(_startedEvent, new Dictionary<string, object>
    //     {
    //         { _phaseKey, _windowPhase }, { _windowKey, window }
    //     });
    //     return Time.realtimeSinceStartup;
    // }
    //
    // public static void CompleteWindow(string window, float startTime)
    // {
    //     Track(_completedEvent, new Dictionary<string, object>
    //     {
    //         { _phaseKey, _windowPhase }, { _windowKey, window },
    //         { _durationKey, (int)((Time.realtimeSinceStartup - startTime) * 1000) }
    //     });
    // }
    //
    // public static void ReportProblem(string id, string assetId, string loader, string operation,
    //     string source, int sourceLine, int attempt, Exception exception, bool firstFailure)
    // {
    //     _problems.Add(id);
    //     Exception cause = exception.GetBaseException();
    //     Debug.LogWarning($"[ContentLoad] {loader}.{operation} at {source}:{sourceLine}; " +
    //         $"asset={assetId}; attempt={attempt}\n{exception}");
    //     if (firstFailure)
    //     {
    //         Track(_problemEvent, new Dictionary<string, object>
    //         {
    //             { _phaseKey, _starting ? _startupPhase : _runtimePhase },
    //             { _assetIdKey, assetId }, { _loaderKey, loader }, { _operationKey, operation },
    //             { _sourceKey, source }, { _lineKey, sourceLine }, { _attemptKey, attempt },
    //             { _errorTypeKey, cause.GetType().Name },
    //             { _errorKey, cause.Message.Length > _maxErrorLength ? cause.Message.Substring(0, _maxErrorLength) : cause.Message }
    //         });
    //     }
    //     ProblemChanged?.Invoke();
    // }
    //
    // public static void ResolveProblem(string id)
    // {
    //     if (_problems.Remove(id))
    //     {
    //         ProblemChanged?.Invoke();
    //     }
    // }
    //
    // public static void FlushPending()
    // {
    //     if (EndUserConsent.GetConsentState().AnalyticsIntent != ConsentStatus.Granted)
    //     {
    //         _pending.Clear();
    //         return;
    //     }
    //     AnalyticsHandler analytics = UnityServicesHandler.Instance?.Analytics;
    //     if (analytics == null || !analytics.IsCollecting)
    //     {
    //         return;
    //     }
    //     while (_pending.Count > 0)
    //     {
    //         var item = _pending.Dequeue();
    //         try
    //         {
    //             analytics.Track(item.Name, item.Parameters);
    //         }
    //         catch (Exception exception)
    //         {
    //             Debug.LogWarning($"[ContentLoad] Analytics: {exception.Message}");
    //         }
    //     }
    // }
    //
    // private static void Track(string name, IReadOnlyDictionary<string, object> parameters)
    // {
    //     // Do not replay activity that happened before consent was granted.
    //     if (EndUserConsent.GetConsentState().AnalyticsIntent != ConsentStatus.Granted)
    //     {
    //         return;
    //     }
    //     if (_pending.Count == _maxPendingEvents)
    //     {
    //         _pending.Dequeue();
    //     }
    //     _pending.Enqueue((name, parameters));
    //     FlushPending();
    // }
}