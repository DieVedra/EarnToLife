using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using R3;
using R3.Triggers;
using UnityEngine;

public class DebrisFragment : MonoBehaviour
{
    private readonly float _speedMultiplier = 2.5f;
    private readonly float _forceMinValue = 0f;
    private readonly float _forceMaxValue = 5f;
    private readonly float _defaultVolume = 0.9f;
    private readonly float _delayChangeLayer = 0.3f;
    private int _layerDebris, _layerCar;
    private readonly HashSet<EntityId> _soundedTargets = new HashSet<EntityId>();
    private double _lastSoundStep = double.NegativeInfinity;

    private CompositeDisposable _compositeDisposable;
    private CancellationTokenSource _cancellationTokenSource;
    private Transform _fragmentTransform;
    private Collider2D _fragmentCollider2D;
    private Rigidbody2D _rigidbody2D;
    private DebrisFragmentCalculate _debrisFragmentCalculate;
    private bool _isActivate = false;
    private Action<float> _debrisHitSound;

    public Transform FragmentTransform => _fragmentTransform;
    public Rigidbody2D Rigidbody2D => _rigidbody2D;

    public TypeCollider TypeCollider { get; private set;}
    public float SizeFragment { get; private set; }

    public void Init(Action<float> debrisHitSound, int layerDebris, int layerCar)
    {
        gameObject.SetActive(false);
        _layerDebris = layerDebris;
        _layerCar = layerCar;
        _debrisHitSound = debrisHitSound;
        _fragmentTransform = transform;
        InitRigidBody();
        _compositeDisposable = new CompositeDisposable();
        _debrisFragmentCalculate = new DebrisFragmentCalculate(_fragmentTransform);
        TypeCollider = _debrisFragmentCalculate.GetSizeFragmentAndSetCollider();
        SizeFragment = _debrisFragmentCalculate.SizeFragment;
        _fragmentCollider2D = _debrisFragmentCalculate.FragmentCollider2D;
        _fragmentCollider2D.enabled = false;
        _cancellationTokenSource = new CancellationTokenSource();
    }
    public void Dispose()
    {
        _compositeDisposable?.Clear();
        _cancellationTokenSource.Cancel();
    }

    public void TryAddForce(Vector2 force)
    {
        if (_rigidbody2D != null)
        {
            _rigidbody2D.AddForce(force, ForceMode2D.Force);
        }
    }

    public void Activate()
    {
        if (_isActivate == false)
        {
            _isActivate = true;
            _fragmentCollider2D.enabled = true;
            _rigidbody2D.simulated = true;
            SubscribeFragment();
            gameObject.SetActive(true);
        }
    }

    private void InitRigidBody()
    {
        if (_fragmentTransform.TryGetComponent(out Rigidbody2D rigidbody2D))
        {
            _rigidbody2D = rigidbody2D;
        }
        else
        {
            _rigidbody2D = _fragmentTransform.gameObject.AddComponent<Rigidbody2D>();
        }

        _rigidbody2D.simulated = false;
    }

    private void SubscribeFragment()
    {
        _fragmentCollider2D.OnCollisionEnter2DAsObservable().Subscribe(collision =>
        {
            OnCollisionCollider(collision);
        }).AddTo(_compositeDisposable);
            _fragmentCollider2D.OnTriggerEnter2DAsObservable().Subscribe(collider =>
            {
                OnCollisionTrigger(collider);
        }).AddTo(_compositeDisposable);
    }

    private void OnCollisionCollider(Collision2D collision2D)
    {
        OnCollision(collision2D.collider, GetVolumeValueFromForceHit(collision2D));
    }

    private void OnCollisionTrigger(Collider2D collider2D)
    {
        OnCollision(collider2D, _defaultVolume);
    }

    private void OnCollision(Collider2D collider2D, float volume)
    {
        TryPlayHitSound(collider2D, volume);
        Transform parent = collider2D.transform.parent;
        if (parent != null && parent.TryGetComponent(out Zombie zombie))
        {
            zombie.TryBreakOnImpact(_rigidbody2D.linearVelocity.magnitude * _speedMultiplier);
            SetLayerDebris();
        }
        else if (parent != null && parent.gameObject.layer == _layerCar)
        {
            SetLayerToFragments().Forget();
        }
        else
        {
            SetLayerDebris();
        }
    }

    private async UniTaskVoid SetLayerToFragments()
    {
        await UniTask.Delay(TimeSpan.FromSeconds(_delayChangeLayer), cancellationToken: _cancellationTokenSource.Token);
        SetLayerDebris();
        UnsubscribeCollider();
    }

    private void SetLayerDebris()
    {
        _fragmentTransform.gameObject.layer = _layerDebris;
    }

    private void UnsubscribeCollider()
    {
        _compositeDisposable?.Clear();
    }

    private void TryPlayHitSound(Collider2D collider, float volume)
    {
        if (volume <= 0f) return;
        double step = Time.fixedTimeAsDouble;
        if (_lastSoundStep != step)
        {
            _lastSoundStep = step;
            _soundedTargets.Clear();
        }

        Rigidbody2D body = collider.attachedRigidbody;
        EntityId target = body != null ? body.GetEntityId() : collider.GetEntityId();
        if (_soundedTargets.Add(target))
        {
            _debrisHitSound?.Invoke(volume);
        }
    }

    private float GetVolumeValueFromForceHit(Collision2D collision)
    {
        float force = 0f;
        for (int i = 0; i < collision.contactCount; i++)
        {
            force = Mathf.Max(force, collision.GetContact(i).normalImpulse);
        }
        return Mathf.InverseLerp(_forceMinValue, _forceMaxValue, force);
    }

    private void OnDisable()
    {
        UnsubscribeCollider();
    }
}