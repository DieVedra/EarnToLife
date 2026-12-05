using System;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;

public class LevelBlock : MonoBehaviour
{
    [SerializeField] private Transform _content;

    [InfoBox("PointEnableNextBlock", EInfoBoxType.Normal)]
    [SerializeField] private Transform _pointEnableNextBlock;

    [InfoBox("PointDisablePreviousBlock", EInfoBoxType.Normal)]
    [SerializeField] private Transform _pointDisablePreviousBlock;

    private readonly FrameByFrameDivider _frameByFrameDivider = new FrameByFrameDivider();
    private readonly ArraySeparator<ActivityObject> _arraySeparator = new ArraySeparator<ActivityObject>();
    private Action[] _activityUpdates;

    public float PointEnableNextBlockX => _pointEnableNextBlock.position.x;
    public float PointDisablePreviousBlockX => _pointDisablePreviousBlock.position.x;

    public void Init(ActivityHandler activityHandler, LevelBlockContentGrouper levelBlockContentGrouper)
    {
        List<ActivityObject> content = levelBlockContentGrouper.GetActivityContent(_content);
        List<List<ActivityObject>> groups = _arraySeparator.Separate(content);
        _activityUpdates = new Action[content.Count == 0 ? 0 : groups.Count];
        for (int i = 0; i < _activityUpdates.Length; i++)
        {
            List<ActivityObject> group = groups[i];
            _activityUpdates[i] = () => activityHandler.UpdateActivityFromList(group);
        }

        gameObject.SetActive(false);
    }

    public void Activate()
    {
        if (gameObject.activeSelf)
        {
            return;
        }

        gameObject.SetActive(true);
        if (_activityUpdates.Length > 0)
        {
            _frameByFrameDivider.FrameByFrameSeparatedOperation(true, _activityUpdates);
        }
    }

    public void Deactivate()
    {
        gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        _frameByFrameDivider.Dispose();
    }
}