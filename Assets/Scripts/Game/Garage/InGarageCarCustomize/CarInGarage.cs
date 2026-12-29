using UnityEngine;

public class CarInGarage : Car
{
    private const float _half = 0.5f;

    public void Cunstruct(CarConfiguration carConfiguration, BoxCollider2D floor)
    {
        if (CustomizeCar == null)
        {
            CustomizeCar = GetComponent<CustomizeCar>();
            CustomizeCar.OnSetWheels += InitWheelsAndSuspension;
        }

        WheelCarValues previousWheels = FrontWheelCarValues;
        CustomizeCar.Construct(carConfiguration);
        if (previousWheels != FrontWheelCarValues)
        {
            PlaceOnFloor(floor);
        }
    }

    private void PlaceOnFloor(BoxCollider2D floor)
    {
        CircleCollider2D front = FrontWheelCarValues.WheelRigidbody2D.GetComponent<CircleCollider2D>();
        CircleCollider2D back = BackWheelCarValues.WheelRigidbody2D.GetComponent<CircleCollider2D>();

        // The lot is still inactive at spawn, so Collider2D.bounds is empty.
        Vector2 top = floor.offset + Vector2.up * (floor.size.y * _half);
        float floorY = floor.transform.TransformPoint(top).y;
        Vector2 contactLine = GetTireBottom(front) - GetTireBottom(back);
        transform.Rotate(Vector3.forward, Vector2.SignedAngle(contactLine, Vector2.right));
        transform.position += Vector3.up * (floorY - GetTireBottom(back).y);
    }

    private Vector2 GetTireBottom(CircleCollider2D tire)
    {
        Vector2 center = tire.transform.TransformPoint(tire.offset);
        float radius = tire.radius * Mathf.Abs(tire.transform.lossyScale.y);
        return center - Vector2.up * radius;
    }

    private void FixedUpdate()
    {
        FrontSuspension?.Calculate();
        BackSuspension?.Calculate();
    }

    private void OnDestroy()
    {
        if (CustomizeCar != null)
        {
            CustomizeCar.OnSetWheels -= InitWheelsAndSuspension;
        }
    }
}
