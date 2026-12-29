using System;
using UnityEngine;

public class ArmoredBackFrameDestructionHandler : DestructionHandler
{
    public readonly ArmoredBackFrameRef ArmoredBackFrameRef;
    private readonly Transform _armoredBackDamagedRoofDamaged;
    private readonly Transform _armoredBackNormalRoofDamaged;
    private readonly Transform _armoredBackDamagedRoofNotDamaged;
    private readonly Collider2D _colliderBackDamagedRoofDamaged;
    private readonly Collider2D _colliderBackNormalRoofDamaged;
    private readonly Collider2D _colliderBackDamagedRoofNotDamaged;
    private Transform _currentActive;
    private bool _backIsDamaged = false;
    private bool _roofIsDamaged = false;
    private bool _isBroken = false;
    public Collider2D CurrentCollider { get; private set; }
    public ArmoredBackFrameDestructionHandler(ArmoredBackFrameRef armoredBackFrameRef, DestructionHandlerContent destructionHandlerContent,
        DestructionAudioHandler destructionAudioHandler)
        : base(armoredBackFrameRef, destructionHandlerContent, destructionAudioHandler)
    {
        ArmoredBackFrameRef = armoredBackFrameRef;
        _armoredBackDamagedRoofDamaged = armoredBackFrameRef.ArmoredBackDamagedRoofDamaged;
        _armoredBackNormalRoofDamaged = armoredBackFrameRef.ArmoredBackNormalRoofDamaged;
        _armoredBackDamagedRoofNotDamaged = armoredBackFrameRef.ArmoredBackDamagedRoofNotDamaged;
        _colliderBackDamagedRoofDamaged = _armoredBackDamagedRoofDamaged.GetComponent<Collider2D>();
        _colliderBackNormalRoofDamaged = _armoredBackNormalRoofDamaged.GetComponent<Collider2D>();
        _colliderBackDamagedRoofNotDamaged = _armoredBackDamagedRoofNotDamaged.GetComponent<Collider2D>();
        SetActivePart(armoredBackFrameRef.ArmoredBackNormal, armoredBackFrameRef.ArmoredBackNormal.GetComponent<Collider2D>());
    }
    public void TryTakeDamageFromBack()
    {
        if (_backIsDamaged == false)
        {
            _currentActive.gameObject.SetActive(false);
            _backIsDamaged = true;
            if (_roofIsDamaged == true)
            {
                SetActivePart(_armoredBackDamagedRoofDamaged, _colliderBackDamagedRoofDamaged);
            }
            else
            {
                SetActivePart(_armoredBackDamagedRoofNotDamaged, _colliderBackDamagedRoofNotDamaged);
            }
        }
    }
    public void TryTakeDamageFromRoof(Transform previousRoof, Transform roof)
    {
        if (_isBroken)
        {
            return;
        }

        if (_roofIsDamaged == false)
        {
            _currentActive.gameObject.SetActive(false);
            _roofIsDamaged = true;
            if (_backIsDamaged == true)
            {
                SetActivePart(_armoredBackDamagedRoofDamaged, _colliderBackDamagedRoofDamaged);
            }
            else
            {
                SetActivePart(_armoredBackNormalRoofDamaged, _colliderBackNormalRoofDamaged);
            }
            return;
        }

        if (previousRoof.TryGetComponent(out SpriteRenderer previous) && roof.TryGetComponent(out SpriteRenderer current))
        {
            // Both panels must fit the current roof even if the rear is hit later.
            Vector3 edgeShift = roof.TransformPoint(current.localBounds.min) - previousRoof.TransformPoint(previous.localBounds.min);
            FitWindowFrame(_armoredBackNormalRoofDamaged, edgeShift);
            FitWindowFrame(_armoredBackDamagedRoofDamaged, edgeShift);
        }
    }

    private void FitWindowFrame(Transform panel, Vector3 edgeShift)
    {
        if (!panel.TryGetComponent(out SpriteRenderer frame) || frame.drawMode != SpriteDrawMode.Sliced)
        {
            return;
        }

        // The bottom pivot and fixed lower border keep the wheel arch in place.
        frame.size += Vector2.up * panel.InverseTransformVector(edgeShift).y;
    }

    public bool TryThrow()
    {
        if (_isBroken == false)
        {
            _isBroken = true;
            _currentActive.gameObject.AddComponent<Rigidbody2D>();
            SetParentDebris();
            SetCarDebrisLayerNonInteractableWithCar();
            return true;
        }
        else
        {
            return false;
        }
    }

    private void SetActivePart(Transform part, Collider2D collider)
    {
        part.gameObject.SetActive(true);
        _currentActive = part;
        CurrentCollider = collider;
    }
}
