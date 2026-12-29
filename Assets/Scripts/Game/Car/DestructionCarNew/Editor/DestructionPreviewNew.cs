using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

internal sealed class DestructionPreviewNew : IDisposable
{
    private const string _activeProperty = "m_IsActive";
    private readonly AnimationModeDriver _driver;
    private readonly Transform _root;
    private readonly DetachedHighlightNew _highlight;
    private readonly HashSet<GameObject> _visibleDetached = new HashSet<GameObject>();

    public DestructionHandlerContentNew Damage { get; }
    public bool Active => AnimationMode.InAnimationMode(_driver);

    public DestructionPreviewNew(Transform root, DestructionHandlerNew[] parts)
    {
        _root = root;
        _highlight = new DetachedHighlightNew(root);
        Damage = new DestructionHandlerContentNew(parts, SetDamageActive, ShowDetached);
        _driver = ScriptableObject.CreateInstance<AnimationModeDriver>();
        _driver.hideFlags = HideFlags.HideAndDontSave;
        AnimationMode.StartAnimationMode(_driver);
        Damage.ResetDamage();
    }

    public void Dispose()
    {
        _highlight.Dispose();
        if (Active)
        {
            AnimationMode.StopAnimationMode(_driver);
        }
        UnityEngine.Object.DestroyImmediate(_driver);
        SceneView.RepaintAll();
    }

    private void ShowDetached(HashSet<GameObject> detached)
    {
        _highlight.Restore();
        _visibleDetached.Clear();
        // Keep the selected variant even if an armor preview temporarily hides its parent.
        foreach (GameObject part in detached)
        {
            if (part.activeSelf && part.transform != _root && part.transform.IsChildOf(_root))
            {
                _visibleDetached.Add(part);
                _highlight.Show(part);
            }
        }
        SceneView.RepaintAll();
    }

    private void SetDamageActive(GameObject item, bool active)
    {
        if (active || !_visibleDetached.Contains(item))
        {
            SetActive(item, active);
        }
    }

    public void ShowArmor(SerializedObject settings, int level)
    {
        SerializedProperty upgrades = settings.FindProperty("CorpusUpgrades");
        Dictionary<GameObject, bool> visibility = new Dictionary<GameObject, bool>();

        void SetGroup(IReadOnlyList<GameObject> items, bool visible)
        {
            if (items == null)
            {
                return;
            }
            foreach (GameObject item in items)
            {
                if (item != null)
                {
                    visibility[item] = visible;
                }
            }
        }

        // Match CustomizeCar's door and gun mount priority without changing its saved body level.
        GameObject gun = settings.FindProperty("Gun").objectReferenceValue as GameObject;
        CombinedImprovement mount = (CombinedImprovement)settings.FindProperty("_gunImprovement").boxedValue;
        bool armed = gun != null && gun.activeSelf;
        if (!armed)
        {
            SetGroup(mount.PartsToOFF, true);
            SetGroup(mount.PartsToON, false);
        }
        for (int i = 0; i <= level; i++)
        {
            CombinedImprovement upgrade = (CombinedImprovement)upgrades.GetArrayElementAtIndex(i).boxedValue;
            SetGroup(upgrade.PartsToOFF, false);
            SetGroup(upgrade.PartsToON, true);
        }
        if (armed)
        {
            SetGroup(mount.PartsToOFF, false);
            SetGroup(mount.PartsToON, true);
        }

        foreach (var item in visibility)
        {
            SetActive(item.Key, item.Value);
        }
        Damage.RefreshArmor();
        SceneView.RepaintAll();
    }

    public void SetActive(GameObject item, bool active)
    {
        if (item.activeSelf == active || !item.transform.IsChildOf(_root) || item.transform == _root)
        {
            return;
        }

        if (!AnimationMode.IsPropertyAnimated(item, _activeProperty))
        {
            string path = AnimationUtility.CalculateTransformPath(item.transform, _root);
            EditorCurveBinding binding = EditorCurveBinding.DiscreteCurve(path, typeof(GameObject), _activeProperty);
            PropertyModification original = new PropertyModification
            {
                target = item,
                propertyPath = _activeProperty,
                value = item.activeSelf ? "1" : "0"
            };
            using SerializedObject serialized = new SerializedObject(item);
            AnimationMode.AddPropertyModification(binding, original, serialized.FindProperty(_activeProperty).prefabOverride);
        }
        item.SetActive(active);
    }
}
