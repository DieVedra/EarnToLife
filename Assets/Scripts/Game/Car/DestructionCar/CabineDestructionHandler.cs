using System;
using UnityEngine;

public class CabineDestructionHandler : DestructionHandler, IDispose
{
    private readonly CoupAnalyzer _coupAnalyzer;
    private readonly SafetyFrameworkDestructionHandler _safetyFramework;
    private readonly DestructionAudioHandler _destructionAudioHandler;
    private readonly Transform _headrest;
    private readonly Collider2D _helmetCollider;
    private readonly Collider2D _headrestCollider;
    private bool _isBroken = false;
    public event Action OnDriverCrushed;
    public event Action<Collision2D> OnFrameworkHit;
    public bool IsExposed { get; private set; }

    public void ExposeDriver()
    {
        IsExposed = true;
    }

    public CabineDestructionHandler(CabineRef cabineRef, DestructionHandlerContent destructionHandlerContent,
        DestructionAudioHandler destructionAudioHandler, CoupAnalyzer coupAnalyzer, SafetyFrameworkDestructionHandler safetyFramework)
        : base(cabineRef, destructionHandlerContent)
    {
        _coupAnalyzer = coupAnalyzer;
        _safetyFramework = safetyFramework;
        _destructionAudioHandler = destructionAudioHandler;
        _headrest = cabineRef.Headrest;
        _helmetCollider = cabineRef.Helmet.GetComponent<Collider2D>();
        _headrestCollider = cabineRef.Headrest.GetComponent<Collider2D>();
        SubscribeCollider(_helmetCollider, CollisionHandlingCabine, TryDriverDestruction);
        SubscribeCollider(_headrestCollider, CollisionHandlingCabine, TryDriverDestruction);
    }

    private bool CollisionHandlingCabine(Collision2D collision)
    {
        if (CheckCollision(collision) == false)
        {
            return false;
        }
        if (_coupAnalyzer.CarIsCoup && _safetyFramework?.IsAttached == true)
        {
            OnFrameworkHit?.Invoke(collision);
            return false;
        }
        return true;
    }

    public void TryDriverDestruction()
    {
        if (_isBroken == false)
        {
            _isBroken = true;
            CompositeDisposable.Clear();
            TryAddRigidBody(_headrest.gameObject);
            SetParentDebris(_headrest);
            _destructionAudioHandler.PlayDriverNeckBroke();
            OnDriverCrushed?.Invoke();
            // Debug.Log("game over driver crushed");
        }
    }
    public void Dispose()
    {
        CompositeDisposable.Clear();
    }
}
