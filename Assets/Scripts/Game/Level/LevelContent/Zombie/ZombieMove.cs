using System;
using System.Collections.Generic;
using R3;
using UnityEngine;

public class ZombieMove
{
    private const float _minGroundNormalY = 0.5f; // 60 degrees from horizontal.

    private readonly CapsuleCollider2D _capsule;
    private readonly Rigidbody2D _rigidbody2D;
    private readonly GamePause _gamePause;
    private readonly ContactFilter2D _contactFilter;
    private readonly List<ContactPoint2D> _contacts = new List<ContactPoint2D>();
    private readonly float _signedSpeed;
    private IDisposable _fixedUpdateSubscription;

    public ZombieMove(CapsuleCollider2D capsule, Rigidbody2D rigidbody2D, GamePause gamePause,
        LayerMask contactMask, ZombieDirection direction, float speed)
    {
        _capsule = capsule;
        _rigidbody2D = rigidbody2D;
        _gamePause = gamePause;
        _contactFilter = new ContactFilter2D { useLayerMask = true, layerMask = contactMask, useTriggers = false };
        _signedSpeed = (float)direction * speed;
    }

    public void Init()
    {
        _rigidbody2D.bodyType = RigidbodyType2D.Dynamic;
        _rigidbody2D.simulated = true;
        _fixedUpdateSubscription ??= Observable.EveryUpdate(UnityFrameProvider.FixedUpdate).Subscribe(_ => Move());
    }

    public void Dispose()
    {
        _fixedUpdateSubscription?.Dispose();
        _fixedUpdateSubscription = null;
        _rigidbody2D.simulated = false;
    }

    private void Move()
    {
        if (_gamePause.IsPause || !TryGetGroundNormal(out Vector2 normal))
        {
            return;
        }

        Vector2 tangent = new Vector2(normal.y, -normal.x);
        float speedChange = _signedSpeed - Vector2.Dot(_rigidbody2D.linearVelocity, tangent);
        _rigidbody2D.linearVelocity += tangent * speedChange;

        // Balance gravity while supported so the walking speed is the same uphill and downhill.
        _rigidbody2D.AddForce(-Physics2D.gravity * (_rigidbody2D.gravityScale * _rigidbody2D.mass));
    }

    private bool TryGetGroundNormal(out Vector2 groundNormal)
    {
        groundNormal = Vector2.zero;
        _capsule.GetContacts(_contactFilter, _contacts);
        foreach (ContactPoint2D contact in _contacts)
        {
            if (contact.normal.y > groundNormal.y)
            {
                groundNormal = contact.normal;
            }
        }

        return groundNormal.y >= _minGroundNormalY;
    }
}
