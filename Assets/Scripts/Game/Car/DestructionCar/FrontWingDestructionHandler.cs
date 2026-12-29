using System;
using UnityEngine;

public class FrontWingDestructionHandler : DestructionHandler, IDispose
{
    private readonly FrontWingRef _frontWingRef;
    private readonly FrontDoorDestructionHandler _frontDoor;
    private readonly CabineDestructionHandler _cabine;
    private readonly ArmoredFrontFrameRef _armoredFrontFrameRef;
    private readonly GlassDestructionHandler _glassDestructionHandler;
    private readonly HotWheelDestructionHandler _hotWheelDestructionHandler;
    private readonly BumperDestructionHandler _bumperDestructionFrontHandler;
    private readonly DestructionEffectsHandler _destructionEffectsHandler;
    private readonly Transform _wingNormal;
    private readonly Transform _lighterWingNormal;
    private readonly Transform _wingDamaged1;
    private readonly Transform _wingDamaged2;
    private readonly Transform _bottomNormal;
    private readonly Transform _bottomDamaged;
    private readonly Transform _armoredFrontNormal;
    private readonly Transform _armoredFrontDamaged;
    private readonly Collider2D _wingDamaged1Collider;
    private readonly Collider2D _damagedBody;
    private readonly Collider2D _armoredFrontDamagedCollider;
    private readonly bool _isArmored;
    private readonly Transform _damaged2Hood;
    public event Action OnEngineBroken;

    public FrontWingDestructionHandler(FrontWingRef frontWingRef, ArmoredFrontFrameRef armoredFrontFrameRef, 
        GlassDestructionHandler glassDestructionHandler, HotWheelDestructionHandler hotWheelDestructionHandler,
        BumperDestructionHandler bumperDestructionFrontHandler, DestructionHandlerContent destructionHandlerContent,
        DestructionEffectsHandler destructionEffectsHandler, DestructionAudioHandler destructionAudioHandler,
        FrontDoorDestructionHandler frontDoor, CabineDestructionHandler cabine,
        int strength, bool isArmored)
        :base(frontWingRef, destructionHandlerContent, destructionAudioHandler, strength)
    {
        _frontWingRef = frontWingRef;
        _frontDoor = frontDoor;
        _cabine = cabine;
        _glassDestructionHandler = glassDestructionHandler;
        _hotWheelDestructionHandler = hotWheelDestructionHandler;
        _bumperDestructionFrontHandler = bumperDestructionFrontHandler;
        _destructionEffectsHandler = destructionEffectsHandler;
        _wingNormal = frontWingRef.WingNormal;
        _lighterWingNormal = frontWingRef.LighterWingNormal;
        _lighterWingNormal.gameObject.SetActive(false);
        _damaged2Hood = frontWingRef.WingFrontDamaged2TrunkCover;
        _wingDamaged1 = frontWingRef.WingDamaged1;
        _wingDamaged2 = frontWingRef.WingDamaged2;
        _bottomNormal = frontWingRef.BottomNormal;
        _bottomDamaged = frontWingRef.BottomDamaged;
        _wingDamaged1Collider = _wingDamaged1.GetComponent<Collider2D>();
        _damagedBody = frontWingRef.DamagedBody;
        _bottomDamaged.gameObject.SetActive(false);
        _isArmored = isArmored;
        if (_isArmored == true)
        {
            _armoredFrontFrameRef = armoredFrontFrameRef;
            _armoredFrontNormal = armoredFrontFrameRef.ArmoredFrontNormal;
            _armoredFrontDamaged = armoredFrontFrameRef.ArmoredFrontDamaged;
            _armoredFrontDamagedCollider = _armoredFrontDamaged.GetComponent<Collider2D>();
            SubscribeCollider(_armoredFrontNormal.GetComponent<Collider2D>(), CollisionHandling, TrySwitchMode);
        }
        SubscribeCollider(_wingNormal.GetComponent<Collider2D>(), CollisionHandling, TrySwitchMode);
    }

    public void Dispose()
    {
        CompositeDisposable.Clear();
    }
    protected override void TrySwitchMode()
    {
        if (ImpulseNormalValue > MaxStrength)
        {
            PlayEffect();
            DestructionMode3();
        }
        else if (ImpulseNormalValue > HalfStrength)
        {
            PlayEffect();
            RecalculateStrength();
            if (DestructionMode != DestructionMode.Mode2)
            {
                DestructionMode2AndSubscribe();
            }
        }
        else if (ImpulseNormalValue > MinStrength)
        {
            PlayEffect();
            RecalculateStrength();
            if (DestructionMode == DestructionMode.ModeDefault)
            {
                DestructionMode1AndSubscribe();
            }
        }
        else
        {
            PlaySoftHitSound();
        }
    }

    private void PlayEffect()
    {
        _destructionEffectsHandler.HitBrokenEffect(HitPosition, ImpulseNormalValue);
    }

    private void DestructionMode1AndSubscribe()
    {
        DestructionMode1();
        if (_isArmored == true)
        {
            SubscribeCollider(_armoredFrontDamagedCollider, CollisionHandling, TrySwitchMode);
        }
        SubscribeCollider(_wingDamaged1Collider, CollisionHandling, TrySwitchMode);
    }
    private void DestructionMode1()
    {
        CompositeDisposable.Clear();
        _bumperDestructionFrontHandler.TryThrow().Forget();
        _lighterWingNormal.gameObject.SetActive(true);
        ThrowPart(_lighterWingNormal);
        SwitchSprites1();
        TrySwitchSpriteArmoredFrame();
        _glassDestructionHandler?.TryBreakGlassFromWings();
        DestructionMode = DestructionMode.Mode1;
        StartSmoke(DestructionMode);
    }

    private void DestructionMode2AndSubscribe()
    {
        DestructionMode2();
        Collider2D collider = _damagedBody != null ? _damagedBody : _wingDamaged2.GetComponent<Collider2D>();
        SubscribeCollider(collider, CollisionHandling, TrySwitchMode);
    }
    private void DestructionMode2()
    {
        if (DestructionMode == DestructionMode.ModeDefault)
        {
            DestructionMode1();
        }
        CompositeDisposable.Clear();
        SwitchSprites2();
        SwitchBottom();
        TrySwitchSpriteArmoredFrame();
        if (_isArmored == true)
        {
            TryAddRigidBody(_armoredFrontDamaged.gameObject);
            SetParentDebris(_armoredFrontFrameRef.transform);
            SetCarDebrisLayerNonInteractableWithCar(_armoredFrontFrameRef.transform);
        }
        if (_hotWheelDestructionHandler != null)
        {
            _hotWheelDestructionHandler.Destruct();
        }
        _glassDestructionHandler?.TryThrowGlass();
        ThrowPart(_damaged2Hood);
        if (_damagedBody != null)
        {
            ThrowPart(_wingDamaged2);
            _damagedBody.gameObject.SetActive(true);
        }
        DestructionMode = DestructionMode.Mode2;
        StartSmoke(DestructionMode);
    }
    private void DestructionMode3()
    {
        if (DestructionMode == DestructionMode.Mode3)
        {
            return;
        }
        CompositeDisposable.Clear();
        if (DestructionMode != DestructionMode.Mode2)
        {
            DestructionMode2();
        }
        DestructionMode = DestructionMode.Mode3;
        if (_frontWingRef.EngineOutsideFront)
        {
            BreakCab();
            return;
        }
        StartFire();
        OnEngineBroken?.Invoke();
    }

    private void BreakCab()
    {
        _cabine.ExposeDriver();
        _frontDoor.BreakCabDoor();
        ThrowPart(_damagedBody != null ? _damagedBody.transform : _wingDamaged2);
        Rigidbody2D body = _frontWingRef.GetComponentInParent<Rigidbody2D>();
        foreach (Transform part in _frontWingRef.CabParts)
        {
            if (part == null || part.GetComponentInParent<Rigidbody2D>(true) != body)
            {
                continue;
            }
            if (part.gameObject.activeInHierarchy)
            {
                ThrowPart(part);
            }
            else
            {
                // Later roof damage must not restore a section of the lost cab.
                part.gameObject.SetActive(false);
            }
        }
        foreach (GameObject part in _frontWingRef.ExposedCabParts)
        {
            if (part != null && part.GetComponentInParent<Rigidbody2D>(true) == body)
            {
                part.SetActive(true);
            }
        }
    }
    private void SwitchSprites1()
    {
        _wingNormal.gameObject.SetActive(false);
        _wingDamaged1.gameObject.SetActive(true);
    }
    private void SwitchSprites2()
    {
        _wingDamaged1.gameObject.SetActive(false);
        _wingDamaged2.gameObject.SetActive(true);
    }

    private void TrySwitchSpriteArmoredFrame()
    {
        if (_isArmored == true)
        {
            _armoredFrontNormal.gameObject.SetActive(false);
            _armoredFrontDamaged.gameObject.SetActive(true);
        }
    }

    private void SwitchBottom()
    {
        _bottomNormal.gameObject.SetActive(false);
        _bottomDamaged.gameObject.SetActive(true);
    }

    private void StartSmoke(DestructionMode destructionMode)
    {
        if (_frontWingRef.EngineOutsideFront == false)
        {
            _destructionEffectsHandler.TryPlayEngineSmokeEffect(destructionMode);
        }
    }
    private void StartFire()
    {
        _destructionEffectsHandler.TryPlayEngineBurnEffect();
    }
}
