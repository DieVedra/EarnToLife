#if UNITY_EDITOR
using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public partial class Game
{
    partial void StartBarrelTrace()
    {
        if (BarrelPhysicsTrace.Enabled)
        {
            _carInLevel.gameObject.AddComponent<BarrelPhysicsTrace>().Init(_explodeSignal);
        }
    }
}

public sealed class BarrelPhysicsTrace : MonoBehaviour
{
    private const string MenuPath = "Tools/Diagnostics/Barrel Physics Trace";
    private const string Preference = "EarnToLife.BarrelPhysicsTrace";
    private const float DetailSeconds = 3f;
    private readonly ContactPoint2D[] _contacts = new ContactPoint2D[32];
    private const float SearchRadius = 6f;
    private readonly List<Collider2D> _nearbyColliders = new List<Collider2D>();
    private readonly HashSet<Rigidbody2D> _nearbyBodies = new HashSet<Rigidbody2D>();
    private readonly List<AnchoredJoint2D> _joints = new List<AnchoredJoint2D>();
    private Rigidbody2D _body;
    private WheelJoint2D[] _wheels;
    private Camera _camera;
    private ExplodeSignal _signal;
    private StreamWriter _writer;
    private int _explosion;
    private float _detailUntil = -1f;
    private bool _wasSlowed;
    internal static bool Enabled => EditorPrefs.GetBool(Preference, false);

    [MenuItem(MenuPath)]
    private static void Toggle() => EditorPrefs.SetBool(Preference, !Enabled);

    [MenuItem(MenuPath, true)]
    private static bool UpdateMenu()
    {
        Menu.SetChecked(MenuPath, Enabled);
        return true;
    }

    internal void Init(ExplodeSignal signal)
    {
        _body = GetComponent<Rigidbody2D>();
        _wheels = GetComponents<WheelJoint2D>();
        _camera = Camera.main;
        string folder = Path.Combine(Application.dataPath, "../Logs/BarrelPhysics");
        Directory.CreateDirectory(folder);
        string path = Path.GetFullPath(Path.Combine(folder, DateTime.Now.ToString("yyyyMMdd-HHmmss-fff") + ".log"));
        _writer = new StreamWriter(path);
        _signal = signal;
        _signal.OnExplosion += Explosion;
        Debug.Log("[BarrelPhysics] " + path);
    }

    private void Explosion(Vector2 position)
    {
        _explosion++;
        _detailUntil = Time.fixedTime + DetailSeconds;
        _writer.WriteLine($"EXPLOSION {_explosion} frame={Time.frameCount} fixed={Time.fixedTime:F3} origin={position.ToString("F3")} car={_body.position.ToString("F3")} velocity={_body.linearVelocity.ToString("F3")}");
        _writer.Flush();
    }

    private void FixedUpdate()
    {
        if (_writer == null) return;
        bool slowed = Time.timeScale < 1f;
        if (slowed && !_wasSlowed)
        {
            _detailUntil = Time.fixedTime + DetailSeconds;
            _writer.WriteLine($"SLOWDOWN frame={Time.frameCount} fixed={Time.fixedTime:F3} scale={Time.timeScale:F3}");
        }
        _wasSlowed = slowed;
        _writer.Write($"tick={Time.fixedTime:F3} frame={Time.frameCount} explosion={_explosion} scale={Time.timeScale:F2}");
        if (_camera != null)
        {
            _writer.Write($" camera={_camera.transform.position.ToString("F3")}");
        }
        WriteBody(_body);
        foreach (WheelJoint2D joint in _wheels)
        {
            if (joint.connectedBody != null)
            {
                WriteBody(joint.connectedBody);
            }
        }
        if (Time.fixedTime <= _detailUntil)
        {
            WriteNearbyJoints();
        }
        _writer.WriteLine();
    }

    private void WriteNearbyJoints()
    {
        _nearbyBodies.Clear();
        Physics2D.OverlapCircle(_body.position, SearchRadius, ContactFilter2D.noFilter, _nearbyColliders);
        _nearbyBodies.Add(_body);
        foreach (Collider2D collider in _nearbyColliders)
        {
            if (collider.attachedRigidbody != null)
            {
                _nearbyBodies.Add(collider.attachedRigidbody);
            }
        }

        foreach (Rigidbody2D body in _nearbyBodies)
        {
            body.GetComponents(_joints);
            foreach (AnchoredJoint2D joint in _joints)
            {
                if (!joint.isActiveAndEnabled) continue;
                Rigidbody2D connected = joint.connectedBody;
                Vector2 anchor = body.GetPoint(joint.anchor);
                Vector2 other = connected != null ? connected.GetPoint(joint.connectedAnchor) : joint.connectedAnchor;
                _writer.Write($" joint=[{joint.name}/{joint.GetType().Name}->{(connected != null ? connected.name : "world")} anchors={anchor.ToString("F2")}/{other.ToString("F2")} reaction={joint.reactionForce.ToString("F2")}]");
            }
        }
        _writer.Write($" nearbyBodies={_nearbyBodies.Count}");
    }

    private void WriteBody(Rigidbody2D body)
    {
        _writer.Write($" | {body.name} pos={body.position.ToString("F3")} v={body.linearVelocity.ToString("F3")} angular={body.angularVelocity:F2}");
        if (Time.fixedTime > _detailUntil) return;
        _writer.Write($" mass={body.mass:F3} inertia={body.inertia:F3} center={body.worldCenterOfMass.ToString("F2")} transform={body.transform.position.ToString("F2")}");
        int count = body.GetContacts(_contacts);
        for (int i = 0; i < count; i++)
        {
            ContactPoint2D contact = _contacts[i];
            if (contact.normalImpulse <= 0f) continue;
            _writer.Write($" contact=[{contact.collider.name}/{contact.otherCollider.name} at={contact.point.ToString("F2")} normal={contact.normal.ToString("F2")} impulse={contact.normalImpulse:F3} separation={contact.separation:F4} relativeV={contact.relativeVelocity.ToString("F2")} colliderPos={contact.collider.transform.position.ToString("F2")}/{contact.otherCollider.transform.position.ToString("F2")}]");
        }
    }

    private void OnDestroy()
    {
        if (_signal != null) _signal.OnExplosion -= Explosion;
        _writer?.Dispose();
    }
}
#endif