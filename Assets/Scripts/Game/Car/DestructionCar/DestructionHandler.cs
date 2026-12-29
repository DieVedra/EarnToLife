using System;
using R3;
using R3.Triggers;
using UnityEngine;

public abstract class DestructionHandler
{
    protected readonly CompositeDisposable CompositeDisposable = new CompositeDisposable();
    private int _carDebrisLayerNonInteractionWithCar;
    private int _carDebrisInteractingWithCar;
    private readonly float _backwardMoveDamageMultiplier = 0.42f;
    private readonly float _halfStrengthMultiplier = 0.7f;
    private readonly float _minStrengthMultiplier = 0.2f;
    private readonly DebrisKeeper _debrisKeeper;
    private readonly Speedometer _speedometer;
    private readonly LayerMask _canCollisionsLayerMasks;
    private readonly MonoBehaviour _monoBehaviour;
    private readonly float _minSpeedForDestruct = 10f;
    private readonly float _reducingStrengthMultiplier = 0.7f;
    protected DestructionMode DestructionMode = DestructionMode.ModeDefault;
    protected Vector2 HitPosition;
    protected float MaxStrength;
    protected float HalfStrength;
    protected float MinStrength;
    protected float ImpulseNormalValue;
    private readonly DestructionAudioHandler _destructionAudioHandler;
    protected virtual bool SumContactImpulses => false;

    protected DestructionHandler(MonoBehaviour monoBehaviour, DestructionHandlerContent destructionHandlerContent,
        DestructionAudioHandler destructionAudioHandler = null,
        int maxStrength = 0)
    {
        _destructionAudioHandler = destructionAudioHandler;
        _carDebrisLayerNonInteractionWithCar = destructionHandlerContent.CarDebrisLayerNonInteractionWithCar;
        _carDebrisInteractingWithCar = destructionHandlerContent.CarDebrisInteractingWithCar;
        CalculateStrength(maxStrength);
        _debrisKeeper = destructionHandlerContent.debrisKeeper;
        _speedometer = destructionHandlerContent.Speedometer;
        _canCollisionsLayerMasks = destructionHandlerContent.CanCollisionsLayerMasks;
        _monoBehaviour = monoBehaviour;
    }
    protected virtual void TrySwitchMode(){}
    protected void PlaySoftHitSound()
    {
        _destructionAudioHandler?.PlaySoftHit(ImpulseNormalValue);
    }

    protected bool CollisionHandling(Collision2D collision)
    {
        SetImpulseNormalAndHitPosition(collision);
        if (CheckCollisionAndMinSpeed(collision) == true)
        {
            return true;
        }
        else
        {
            PlaySoftHitSound();
            return false;
        }

    }
    protected void SubscribeCollider(Collider2D collider2D, Predicate<Collision2D> condition, Action operation)
    {
        collider2D.OnCollisionEnter2DAsObservable()
            .Where(condition.Invoke)
            .Subscribe(_ =>
            {
                operation?.Invoke();
            })
            .AddTo(CompositeDisposable);
    }

    protected void ThrowPart(Transform part)
    {
        part.gameObject.layer = _carDebrisLayerNonInteractionWithCar;
        TryAddRigidBody(part.gameObject);
        SetParentDebris(part);
    }

    protected void SetParentDebris(Transform transform = null)
    {
        if (transform == null)
        {
            _debrisKeeper.AddDebris(_monoBehaviour.transform);
        }
        else
        {
            _debrisKeeper.AddDebris(transform);
        }
    }
    protected void SetCarDebrisLayerNonInteractableWithCar(Transform transform = null)
    {
        SetCarDebrisLayer(_carDebrisLayerNonInteractionWithCar, transform);
    }
    protected void SetCarDebrisLayerInteractableWithCar(Transform transform = null)
    {
        SetCarDebrisLayer(_carDebrisInteractingWithCar, transform);
    }

    protected bool CheckCollision(Collision2D collision)
    {
        if ((1 << collision.gameObject.layer & _canCollisionsLayerMasks.value) == 1 << collision.gameObject.layer)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    protected bool CheckCollisionAndMinSpeed(Collision2D collision)
    {
        if ((1 << collision.gameObject.layer & _canCollisionsLayerMasks.value) == 1 << collision.gameObject.layer
            && _speedometer.CurrentSpeedFloat >= _minSpeedForDestruct)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    protected void RecalculateStrength()
    {
        CalculateStrength(MaxStrength - ImpulseNormalValue * _reducingStrengthMultiplier);
    }

    protected void SetImpulseNormalAndHitPosition(Collision2D collision)
    {
        float total = 0f;
        float strongest = 0f;
        for (int i = 0; i < collision.contactCount; i++)
        {
            ContactPoint2D contact = collision.GetContact(i);
            total += contact.normalImpulse;
            if (strongest < contact.normalImpulse)
            {
                strongest = contact.normalImpulse;
                SetHitPosition(contact.point);
            }
        }

        float result = SumContactImpulses ? total : strongest;
        if (_speedometer.IsMovementForward == false)
        {
            result *= _backwardMoveDamageMultiplier;
        }
        ImpulseNormalValue = result;
    }

    protected void TryAddRigidBody(GameObject gameObject)
    {
        if (gameObject.TryGetComponent(out Rigidbody2D rigidbody2D) == false)
        {
            gameObject.AddComponent<Rigidbody2D>();
        }
    }
    protected Rigidbody2D GetNotSimulatedRigidBodyOrTryAdd(GameObject gameObject)
    {
        if (gameObject.TryGetComponent(out Rigidbody2D rigidbody2D) == true)
        {
            rigidbody2D.simulated = false;
            return rigidbody2D;
        }
        else
        {
            Rigidbody2D rb = gameObject.AddComponent<Rigidbody2D>();
            rb.simulated = false;
            return rb;
        }
    }
    protected void RigidBodySetSimulated(Rigidbody2D rigidbody2D)
    {
        rigidbody2D.simulated = true;
    }
    private void CalculateStrength(float strength)
    {
        if (strength > 0)
        {
            MaxStrength = strength;
            HalfStrength = strength * _halfStrengthMultiplier;
            MinStrength = strength * _minStrengthMultiplier;
        }
    }

    private void SetHitPosition(Vector2 pos)
    {
        HitPosition = pos;
    }

    private void SetCarDebrisLayer(int layer, Transform transform)
    {
        Transform transformCarPart;
        if (transform == null)
        {
            transformCarPart = _monoBehaviour.transform;
        }
        else
        {
            transformCarPart = transform;
        }

        if (transformCarPart.childCount > 0)
        {
            for (int i = 0; i < transformCarPart.childCount; i++)
            {
                transformCarPart.GetChild(i).gameObject.layer = layer;
            }
        }
        else
        {
            transformCarPart.gameObject.layer = layer;
        }
    }
}