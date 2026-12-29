using System;
using UnityEngine;

public class BackCarHandler
{
    private readonly WheelCarValues _invisibleWheel;
    private readonly Transform _backCar;
    private readonly int _debrisLayer;
    public event Action<WheelJoint2D, WheelCarValues> OnCarBrokenIntoTwoParts; 
    public BackCarHandler(BottomRef bottomRef, int debrisLayer)
    {
        _backCar = bottomRef.BackCar;
        _debrisLayer = debrisLayer;
        _invisibleWheel = bottomRef.InvisibleWheel;
        _invisibleWheel.gameObject.SetActive(false);
    }

    public void DestructNow()
    {
        Rigidbody2D frontBody = _backCar.GetComponentInParent<Rigidbody2D>();
        WheelJoint2D rearJoint = _backCar.gameObject.AddComponent<WheelJoint2D>();
        foreach (HingeJoint2D hinge in _backCar.GetComponentsInChildren<HingeJoint2D>(true))
        {
            if (hinge.connectedBody == frontBody)
            {
                hinge.connectedBody = rearJoint.attachedRigidbody;
            }
        }
        foreach (Collider2D collider in _backCar.GetComponentsInChildren<Collider2D>(true))
        {
            if (collider.gameObject.layer == frontBody.gameObject.layer)
            {
                collider.gameObject.layer = _debrisLayer;
            }
        }
        _backCar.gameObject.layer = _debrisLayer;
        OnCarBrokenIntoTwoParts?.Invoke(rearJoint, _invisibleWheel);
    }
}