using System.Collections.Generic;
using UnityEngine;

public class ActivityHandler
{
    private readonly Transform _cameraTransform;

    public ActivityHandler(Transform cameraTransform)
    {
        _cameraTransform = cameraTransform;
    }

    public void UpdateActivityFromList(IReadOnlyList<ActivityObject> activityObjects)
    {
        if (_cameraTransform == null)
        {
            return;
        }

        Vector3 position = _cameraTransform.position;
        foreach (ActivityObject activityObject in activityObjects)
        {
            GameObject target = activityObject.GameObject;
            if (target == null)
            {
                continue;
            }

            bool isInRange = position.x >= activityObject.StartXRangeValue && position.x <= activityObject.EndXRangeValue
                && position.y >= activityObject.EndYRangeValue && position.y <= activityObject.StartYRangeValue;
            if (target.activeSelf != isInRange)
            {
                target.SetActive(isInRange);
            }
        }
    }
}