using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

internal sealed class DetachedHighlightNew : IDisposable
{
    private const string _shaderName = "Hidden/EarnToLife/DetachedHighlightNew";
    private const string _materialProperty = "m_Materials.Array.data[0]";
    private readonly Dictionary<SpriteRenderer, Material> _originals = new Dictionary<SpriteRenderer, Material>();
    private readonly Transform _previewRoot;
    private Material _highlight;

    public DetachedHighlightNew(Transform previewRoot = null)
    {
        _previewRoot = previewRoot;
    }

    public void Show(GameObject part)
    {
        if (_highlight == null)
        {
            _highlight = new Material(Shader.Find(_shaderName)) { hideFlags = HideFlags.HideAndDontSave };
        }

        foreach (SpriteRenderer sprite in part.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (!sprite.enabled || sprite.sprite == null || !_originals.TryAdd(sprite, sprite.sharedMaterial))
            {
                continue;
            }

            if (_previewRoot != null && !AnimationMode.IsPropertyAnimated(sprite, _materialProperty))
            {
                EditorCurveBinding binding = EditorCurveBinding.PPtrCurve(
                    AnimationUtility.CalculateTransformPath(sprite.transform, _previewRoot),
                    typeof(SpriteRenderer), _materialProperty);
                PropertyModification original = new PropertyModification
                {
                    target = sprite,
                    propertyPath = _materialProperty,
                    objectReference = sprite.sharedMaterial
                };
                using SerializedObject serialized = new SerializedObject(sprite);
                bool overridden = serialized.FindProperty(_materialProperty)?.prefabOverride ?? false;
                AnimationMode.AddPropertyModification(binding, original, overridden);
            }
            sprite.sharedMaterial = _highlight;
        }
    }

    public void Restore()
    {
        foreach (var item in _originals)
        {
            if (item.Key != null && item.Key.sharedMaterial == _highlight)
            {
                item.Key.sharedMaterial = item.Value;
            }
        }
        _originals.Clear();
    }

    public void Dispose()
    {
        Restore();
        if (_highlight != null)
        {
            UnityEngine.Object.DestroyImmediate(_highlight);
        }
    }
}
