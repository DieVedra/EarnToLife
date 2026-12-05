using System.Collections.Generic;
using UnityEngine;

public class DebrisKeeper : MonoBehaviour
{
    [SerializeField] private float _addXRange = 30f;

    private readonly List<Transform> _debris = new List<Transform>();
    private Transform _cameraTransform;

    public void Init(Transform cameraTransform)
    {
        _cameraTransform = cameraTransform;
    }

    public void DebrisCheckActivity()
    {
        if (_cameraTransform == null)
        {
            return;
        }

        float cutoffX = _cameraTransform.position.x - _addXRange;
        for (int i = _debris.Count - 1; i >= 0; i--)
        {
            Transform debris = _debris[i];
            if (debris == null || !debris.gameObject.activeSelf)
            {
                RemoveAt(i);
            }
            else if (debris.position.x < cutoffX)
            {
                RemoveAt(i);
                debris.gameObject.SetActive(false);
            }
        }
    }

    public void Dispose()
    {
        _debris.Clear();
        _cameraTransform = null;
    }

    public void AddDebris(Transform debrisTransform)
    {
        if (debrisTransform != null && !_debris.Contains(debrisTransform))
        {
            debrisTransform.SetParent(transform);
            _debris.Add(debrisTransform);
        }
    }

    private void RemoveAt(int index)
    {
        int lastIndex = _debris.Count - 1;
        _debris[index] = _debris[lastIndex];
        _debris.RemoveAt(lastIndex);
    }
}