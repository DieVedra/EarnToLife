using System.Collections.Generic;
using UnityEngine;

public class BlastWave
{
    private const float _maxDirectionMagnitude = 1f;
    private readonly float _pointReference = 0f;
    private readonly float _force;
    private readonly float _radiusShockWave;
    private readonly float _radiusBurnWave;
    private readonly DebrisPool _debrisPoolEffects;
    private readonly Transform _transformPointReference;
    private readonly AnimationCurve _extinctionBlastWaveCurve;
    private readonly ContactFilter2D _contactFilter;
    
    private readonly List<Collider2D> _hitCollidersAfterSphereCast = new List<Collider2D>();
    private readonly HashSet<IExplosive> _affectedObjects = new HashSet<IExplosive>();
    private readonly HashSet<DebrisFragment> _debrisFragments = new HashSet<DebrisFragment>();
    private readonly FrameByFrameDivider _frameByFrameDivider;

    public BlastWave(DebrisPool debrisPool, Transform transformPointReference, AnimationCurve extinctionBlastWaveCurve, LayerMask blastWaveMask,
        float radiusShockWave, float radiusBurnWave, float force)
    {
        _debrisPoolEffects = debrisPool;
        _transformPointReference = transformPointReference;
        _extinctionBlastWaveCurve = extinctionBlastWaveCurve;
        _radiusShockWave = radiusShockWave;
        _radiusBurnWave = radiusBurnWave;
        _force = force;
        _frameByFrameDivider = new FrameByFrameDivider();
        _contactFilter = new ContactFilter2D();
        _contactFilter.SetLayerMask(blastWaveMask);
    }

    public void Dispose()
    {
        _frameByFrameDivider.Dispose();
        _hitCollidersAfterSphereCast.Clear();
        _affectedObjects.Clear();
        _debrisFragments.Clear();
    }
    public void InteractWithBlastWave()
    {
        if (TryCastSphere())
        {
            Vector2 origin = _transformPointReference.position;
            _frameByFrameDivider.FrameByFrameSeparatedOperation(false,
                () => CollectTargets(origin),
                () => ApplyForces(origin));
        }
    }

    private void CollectTargets(Vector2 origin)
    {
        foreach (Collider2D collider in _hitCollidersAfterSphereCast)
        {
            if (collider == null || collider.isActiveAndEnabled == false)
            {
                continue;
            }

            if (collider.TryGetComponent(out DebrisFragment debrisFragment))
            {
                _debrisFragments.Add(debrisFragment);
                continue;
            }

            Transform parent = collider.transform.parent;
            if (parent != null && parent.TryGetComponent(out IExplosive explosive) && _affectedObjects.Add(explosive))
            {
                Vector2 offset = explosive.Position - origin;
                if (explosive.TryBreakOnExplosion(Vector2.ClampMagnitude(offset, _maxDirectionMagnitude), CalculateForceShockWaveInRadius(offset.magnitude)))
                {
                    _debrisFragments.UnionWith(explosive.DebrisFragments);
                }
            }
        }

        _hitCollidersAfterSphereCast.Clear();
        _affectedObjects.Clear();
    }

    private void ApplyForces(Vector2 origin)
    {
        foreach (DebrisFragment debrisFragment in _debrisFragments)
        {
            if (debrisFragment == null || debrisFragment.isActiveAndEnabled == false)
            {
                continue;
            }

            Vector2 offset = (Vector2)debrisFragment.FragmentTransform.position - origin;
            float distance = offset.magnitude;
            debrisFragment.TryAddForce(Vector2.ClampMagnitude(offset, _maxDirectionMagnitude) * CalculateForceShockWaveInRadius(distance));
            TryAddEffectToDebrisPiece(debrisFragment, distance);
        }

        _debrisFragments.Clear();
    }
    
    private void TryAddEffectToDebrisPiece(DebrisFragment debrisFragment, float distance)
    {
        if (distance <= _radiusBurnWave)
        {
            _debrisPoolEffects.GetDebrisBarrelEffect().PlayEffectTo(debrisFragment, CalculateIntensity(distance), true);
        }
        else
        {
            _debrisPoolEffects.GetDebrisBarrelEffect().PlayEffectTo(debrisFragment, CalculateIntensity(distance), false);
        }
    }
    private bool TryCastSphere()
    {
        if (Physics2D.OverlapCircle(_transformPointReference.position, _radiusShockWave, _contactFilter, _hitCollidersAfterSphereCast) > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    private float CalculateForceShockWaveInRadius(float distance)
    {
        float valueForCurve = Mathf.InverseLerp(_radiusShockWave, _pointReference, distance);
        float forceMultiplier = _extinctionBlastWaveCurve.Evaluate(valueForCurve);
        float forceShockWave = _force * forceMultiplier;
        return forceShockWave;
    }

    private float CalculateIntensity(float distance)
    {
        return Mathf.InverseLerp(_radiusShockWave, _pointReference, distance);
    }
}