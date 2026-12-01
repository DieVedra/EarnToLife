using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GarageSegmentPool
{
    private readonly Queue<Image> _available = new Queue<Image>();
    private readonly HashSet<Image> _rented = new HashSet<Image>();
    private readonly Transform _poolRoot;

    public GarageSegmentPool(IReadOnlyList<Image> segments, Transform poolRoot)
    {
        _poolRoot = poolRoot;
        for (int i = 0; i < segments.Count; i++)
        {
            segments[i].gameObject.SetActive(false);
            _available.Enqueue(segments[i]);
        }
    }

    public Image Rent(Transform parent)
    {
        if (_available.Count == 0)
        {
            throw new InvalidOperationException("The garage upgrade segment pool is exhausted.");
        }

        Image segment = _available.Dequeue();
        _rented.Add(segment);
        segment.rectTransform.SetParent(parent, false);
        segment.gameObject.SetActive(true);
        return segment;
    }

    public void Return(Image segment)
    {
        if (!_rented.Remove(segment) || segment == null)
        {
            return;
        }

        segment.gameObject.SetActive(false);
        segment.rectTransform.SetParent(_poolRoot, false);
        _available.Enqueue(segment);
    }

    public void Shutdown()
    {
        _rented.Clear();
        _available.Clear();
    }
}
