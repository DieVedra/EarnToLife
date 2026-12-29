using R3;
using System;
using UnityEngine;

public class RoofDestructionHandler : DestructionHandler, IDispose
{
    private readonly int _fallingContentLayer;
    private readonly Vector3 _scaleSupportRoofAfterHit = new Vector3(1f, 0.9f,1f);
    private readonly RoofRef _roofRef;
    private readonly FrontDoorDestructionHandler _frontDoorDestructionHandler;
    private readonly BackDoorDestructionHandler _backDoorDestructionHandler;
    private readonly GlassDestructionHandler _frontGlassDestructionHandler;
    private readonly GlassDestructionHandler _backGlassDestructionHandler;
    private readonly ArmoredBackFrameDestructionHandler _armoredBackFrameDestructionHandler;
    private readonly GunDestructionHandler _gunDestructionHandler;
    private readonly CabineDestructionHandler _cabineDestructionHandler;
    private readonly DestructionAudioHandler _destructionAudioHandler;
    private readonly CoupAnalyzer _coupAnalyzer;
    private readonly CarMass _carMass;
    private readonly Transform _roofNormal;
    private readonly Transform _roofDamaged1;
    private readonly Transform _roofDamaged2;
    private readonly Transform _roofDamaged3;
    private readonly Transform _supportRoof;

    private readonly SafetyFrameworkDestructionHandler _safetyFrameworkDestructionHandler;
    private readonly ArmoredRoofFrameRef _armoredRoofFrameRef;
    private readonly Transform _frameNormal;
    private readonly Transform _frameDamaged;
    private readonly IDisposable _coupSubscription;

    private Transform _currentRoof;
    private Transform _currentFrame;
    private bool _isArmored = false;
    private bool _carHasBeenCoup = false;
    private bool _isCriticalDamaged = false;
    private bool _isСrushed = false;
    public RoofDestructionHandler(RoofRef roofRef, ArmoredRoofFrameRef armoredRoofFrameRef, SafetyFrameworkDestructionHandler safetyFrameworkDestructionHandler,
        CarMass carMass, CoupAnalyzer coupAnalyzer, ArmoredBackFrameDestructionHandler armoredBackFrameDestructionHandler,
        FrontDoorDestructionHandler frontDoorDestructionHandler, BackDoorDestructionHandler backDoorDestructionHandler,
        GlassDestructionHandler frontGlassDestructionHandler, GlassDestructionHandler backGlassDestructionHandler,
        GunDestructionHandler gunDestructionHandler, CabineDestructionHandler cabineDestructionHandler,
        DestructionHandlerContent destructionHandlerContent,  DestructionAudioHandler destructionAudioHandler,
        int totalStrengthRoof, int fallingContentLayer, bool isArmored)
        : base(roofRef, destructionHandlerContent, destructionAudioHandler, totalStrengthRoof)
    {
        _roofRef = roofRef;
        _coupAnalyzer = coupAnalyzer;
        _carMass = carMass;
        _frontDoorDestructionHandler = frontDoorDestructionHandler;
        _backDoorDestructionHandler = backDoorDestructionHandler;
        _frontGlassDestructionHandler = frontGlassDestructionHandler;
        _backGlassDestructionHandler = backGlassDestructionHandler;
        _armoredBackFrameDestructionHandler = armoredBackFrameDestructionHandler;
        _gunDestructionHandler = gunDestructionHandler;
        _cabineDestructionHandler = cabineDestructionHandler;
        _destructionAudioHandler = destructionAudioHandler;
        _roofNormal = roofRef.RoofNormal;
        _roofDamaged1 = roofRef.RoofDamaged1;
        _roofDamaged2 = roofRef.RoofDamaged2;
        _roofDamaged3 = roofRef.RoofDamaged3;
        _supportRoof = roofRef.SupportRoof;
        _currentRoof = _roofNormal;
        _fallingContentLayer = fallingContentLayer;
        _safetyFrameworkDestructionHandler = safetyFrameworkDestructionHandler;
        _cabineDestructionHandler.OnFrameworkHit += HandleFrameworkHit;
        _coupSubscription = _coupAnalyzer.IsCoup
            .Where(isCoup => isCoup == false)
            .Subscribe(_ => _carHasBeenCoup = false);
        _isArmored = isArmored;
        if (_isArmored == true)
        {
            _armoredRoofFrameRef = armoredRoofFrameRef;
            _frameNormal = armoredRoofFrameRef.FrameNormal;
            _frameDamaged = armoredRoofFrameRef.FrameDamaged;
            _currentFrame = _frameNormal;
        }
        SubscribeCurrentRoof();
    }

    public void Dispose()
    {
        _cabineDestructionHandler.OnFrameworkHit -= HandleFrameworkHit;
        _coupSubscription.Dispose();
        CompositeDisposable.Clear();
    }
    public void DestructNow()
    {
        Dispose();
        _gunDestructionHandler?.TryDestruct();
        _safetyFrameworkDestructionHandler?.TryThrow();
        TryThrowGlasses();
        if (_isArmored == true)
        {
            TryAddRigidBody(_currentFrame.gameObject);
            SetParentDebris(_armoredRoofFrameRef.transform);
            SetCarDebrisLayerNonInteractableWithCar(_armoredRoofFrameRef.transform);
        }
        TryAddRigidBody(_supportRoof.gameObject);
        TryAddRigidBody(_currentRoof.gameObject);
        PlaySoundHardHit();
        PlaySoundBends();
        SetParentDebris(_roofRef.transform);
        SetCarDebrisLayerInteractableWithCar(_roofRef.transform);
    }
    protected override void TrySwitchMode()
    {
        if (ImpulseNormalValue > MaxStrength)
        {
            PlaySoundHardHit();
            DestructionMode3();
        }
        else if (ImpulseNormalValue > HalfStrength)
        {
            PlaySoundHardHit();
            if (DestructionMode != DestructionMode.Mode2)
            {
                DestructionMode2();
                SubscribeCurrentRoof();
            }
            RecalculateStrength();
        }
        else if (ImpulseNormalValue > MinStrength)
        {
            PlaySoundHardHit();
            if (DestructionMode == DestructionMode.ModeDefault)
            {
                DestructionMode1();
                SubscribeCurrentRoof();
            }
            RecalculateStrength();
        }
        else
        {
            PlaySoftHitSound();
        }
    }

    private void PlaySoundHardHit()
    {
        _destructionAudioHandler.PlayHardHit(ImpulseNormalValue);
    }
    private void PlaySoundBends()
    {
        _destructionAudioHandler.PlayRoofBends();
    }

    private void SubscribeCurrentRoof()
    {
        Transform part = _isArmored ? _currentFrame : _currentRoof;
        foreach (Collider2D collider in part.GetComponentsInChildren<Collider2D>())
        {
            SubscribeCollider(collider, collision => collider.transform.IsChildOf(part) && CollisionHandlingRoof(collision), TrySwitchMode);
        }
    }
    private void DestructionMode1()
    {
        CompositeDisposable.Clear();
        SwitchSprites1();
        _gunDestructionHandler?.TryDestruct();
        SetCurrentRoof(_roofDamaged1);
        _frontDoorDestructionHandler.TryDestructionMode1();
        _backDoorDestructionHandler.DestructionMode1();
        TryThrowGlasses();
        if (_isArmored == true)
        {
            _frameNormal.gameObject.SetActive(false);
            _frameDamaged.gameObject.SetActive(true);
            _currentFrame = _frameDamaged;
        }
        DestructionMode = DestructionMode.Mode1;
    }

    private void DestructionMode2()
    {
        if (DestructionMode == DestructionMode.ModeDefault)
        {
            DestructionMode1();
        }
        CompositeDisposable.Clear();
        SwitchSprites2();
        SetCurrentRoof(_roofDamaged2);
        _frontDoorDestructionHandler.TryDestructionMode2();
        _backDoorDestructionHandler.TryDestructionMode2();
        _supportRoof.localScale = _scaleSupportRoofAfterHit;
        _safetyFrameworkDestructionHandler?.ChangeScale();
        if (_isArmored == true)
        {
            _frameNormal.gameObject.SetActive(false);
            _frameDamaged.gameObject.SetActive(true);
            TryAddRigidBody(_frameDamaged.gameObject);
            SetParentDebris(_armoredRoofFrameRef.transform);
            SetCarDebrisLayerNonInteractableWithCar(_armoredRoofFrameRef.transform);
            _armoredBackFrameDestructionHandler?.TryThrow();
            _isArmored = false;
        }
        DestructionMode = DestructionMode.Mode2;
    }

    private void DestructionMode3()
    {
        if (DestructionMode != DestructionMode.Mode2)
        {
            DestructionMode2();
        }
        CompositeDisposable.Clear();
        if (_safetyFrameworkDestructionHandler?.IsAttached == true && _isCriticalDamaged == false)
        {
            _isCriticalDamaged = true;
            SubscribeCurrentRoof();
            return;
        }
        SwitchSprites3();
        SetCurrentRoof(_roofDamaged3);
        _safetyFrameworkDestructionHandler?.TryThrow();
        _frontDoorDestructionHandler.TryThrowDoor();
        _backDoorDestructionHandler.TryThrowDoor();
        SetParentDebris(_supportRoof);
        TryAddRigidBody(_supportRoof.gameObject);
        SetCarDebrisLayerNonInteractableWithCar(_supportRoof);
        DestructionMode = DestructionMode.Mode3;
        if (_cabineDestructionHandler.IsExposed == false)
        {
            _cabineDestructionHandler.TryDriverDestruction();
        }
    }

    private void HandleFrameworkHit(Collision2D collision)
    {
        if (TryTakeRolloverHit(collision))
        {
            TrySwitchMode();
        }
    }

    private bool TryTakeRolloverHit(Collision2D collision)
    {
        if (_carHasBeenCoup)
        {
            return false;
        }
        _carHasBeenCoup = true;
        SetImpulseNormalAndHitPosition(collision);
        PlaySoundBends();
        ImpulseNormalValue += _carMass.Mass;
        return true;
    }

    private bool CollisionHandlingRoof(Collision2D collision)
    {
        if (1 << _fallingContentLayer == 1 << collision.gameObject.layer && _isСrushed == false)
        {
            if (collision.gameObject.TryGetComponent(out Rigidbody2D rigidbody2D))
            {
                SetImpulseNormalAndHitPosition(collision);
                ImpulseNormalValue += rigidbody2D.mass;
                if (rigidbody2D.mass > MaxStrength)
                {
                    _isCriticalDamaged = true;
                    _isСrushed = true;
                }
                return true;
            }
            return false;
        }
        if (_coupAnalyzer.CarIsCoup == true)
        {
            return CheckCollision(collision) && TryTakeRolloverHit(collision);
        }
        return CollisionHandling(collision);
    }

    private void SwitchSprites1()
    {
        _roofNormal.gameObject.SetActive(false);
        _roofDamaged1.gameObject.SetActive(true);
    }
    private void SwitchSprites2()
    {
        _roofDamaged1.gameObject.SetActive(false);
        _roofDamaged2.gameObject.SetActive(true);
    }
    private void SwitchSprites3()
    {
        _roofDamaged2.gameObject.SetActive(false);
        _roofDamaged3.gameObject.SetActive(true);
    }

    private void SetCurrentRoof(Transform roof)
    {
        _armoredBackFrameDestructionHandler?.TryTakeDamageFromRoof(_currentRoof, roof);
        _currentRoof = roof;
    }
    private void TryThrowGlasses()
    {
        _frontGlassDestructionHandler.TryThrowGlass();
        _backGlassDestructionHandler.TryThrowGlass();
    }
}
