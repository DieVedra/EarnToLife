using System.Collections.Generic;
using UnityEngine;

public class CanvasActivityCounter
{
    private readonly GameObject _canvas;
    private readonly HashSet<GameObject> _activeContent = new HashSet<GameObject>();

    public int ActiveCount => _activeContent.Count;

    public CanvasActivityCounter(GameObject canvas)
    {
        _canvas = canvas;
    }

    public void SetContentActive(GameObject content, bool isActive)
    {
        if (isActive)
        {
            _activeContent.Add(content);
        }
        else
        {
            _activeContent.Remove(content);
        }

        content.SetActive(isActive);
        _canvas.SetActive(ActiveCount > 0);
    }
}
