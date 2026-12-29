using System.Collections.Generic;
using R3;
using R3.Triggers;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class DestructionCarNew : MonoBehaviour
{
    [SerializeField, InspectorName("Слои препятствий")] private LayerMask _canCollisionsLayerMasks = Physics2D.AllLayers;
    [SerializeField, NaughtyAttributes.Layer, InspectorName("Слой обломков")] private int _debrisLayer = 20;

    private readonly CompositeDisposable _subscriptions = new CompositeDisposable();
    private readonly Dictionary<GameObject, GameObject> _debris = new Dictionary<GameObject, GameObject>();
    private readonly List<GameObject> _reattached = new List<GameObject>();

    public DestructionHandlerContentNew Damage { get; private set; }

#if UNITY_EDITOR
    public event System.Action<GameObject> DebrisCreated;
#endif

    private void OnEnable()
    {
        if (Damage == null)
        {
            Damage = new DestructionHandlerContentNew(GetComponentsInChildren<DestructionHandlerNew>(true), SetActive, UpdateDebris);
            Damage.ResetDamage();
        }

        HashSet<Collider2D> registered = new HashSet<Collider2D>();
        foreach (DestructionHandlerNew part in Damage.Parts)
        {
            registered.Clear();
            Subscribe(part, part.Armor.Colliders, registered, true);
            Subscribe(part, part.Colliders, registered, false);
        }
    }

    private void Subscribe(DestructionHandlerNew part, Collider2D[] colliders, HashSet<Collider2D> registered, bool armor)
    {
        foreach (Collider2D collider in colliders)
        {
            if (collider != null && !collider.isTrigger && registered.Add(collider))
            {
                collider.OnCollisionEnter2DAsObservable()
                    .Where(collision => collision.otherCollider == collider && part.isActiveAndEnabled
                        && (!armor || part.Armor.Equipped))
                    .Subscribe(collision => HandleCollision(part, collision))
                    .AddTo(_subscriptions);
            }
        }
    }

    private void Start()
    {
        // CustomizeCar applies the player's upgrades after the prefab's OnEnable.
        Damage.RefreshArmor();
    }

    private void OnDisable()
    {
        _subscriptions.Clear();
    }

    private void OnDestroy()
    {
        foreach (GameObject debris in _debris.Values)
        {
            if (debris != null)
            {
                Destroy(debris);
            }
        }
    }

    private void UpdateDebris(HashSet<GameObject> detached)
    {
        foreach (GameObject source in detached)
        {
            if (!source.activeInHierarchy || _debris.ContainsKey(source) || source == gameObject
                || !source.transform.IsChildOf(transform) || !source.TryGetComponent(out Collider2D collider)
                || collider.isTrigger || collider.attachedRigidbody == null
                || source.GetComponentInChildren<DestructionHandlerNew>(true) != null)
            {
                continue;
            }

            Rigidbody2D car = collider.attachedRigidbody;
            GameObject debris = Instantiate(source, source.transform.parent);
            debris.transform.SetParent(null, true);
            foreach (Transform child in debris.GetComponentsInChildren<Transform>(true))
            {
                child.gameObject.layer = _debrisLayer;
            }
            if (!debris.TryGetComponent(out Rigidbody2D body))
            {
                body = debris.AddComponent<Rigidbody2D>();
            }
            body.simulated = true;
            body.linearVelocity = car.GetPointVelocity(body.worldCenterOfMass);
            body.angularVelocity = car.angularVelocity;
            _debris.Add(source, debris);
#if UNITY_EDITOR
            DebrisCreated?.Invoke(debris);
#endif
        }

        _reattached.Clear();
        foreach (var item in _debris)
        {
            if (detached.Contains(item.Key))
            {
                continue;
            }
            _reattached.Add(item.Key);
            if (item.Value != null)
            {
                item.Value.SetActive(false);
                Destroy(item.Value);
            }
        }
        foreach (GameObject source in _reattached)
        {
            _debris.Remove(source);
        }
    }

    private void SetActive(GameObject item, bool active)
    {
        if (item != gameObject && item.transform.IsChildOf(transform))
        {
            item.SetActive(active);
        }
    }

    private void HandleCollision(DestructionHandlerNew part, Collision2D collision)
    {
        if ((_canCollisionsLayerMasks.value & (1 << collision.collider.gameObject.layer)) == 0)
        {
            return;
        }

        float impulse = 0f;
        for (int i = 0; i < collision.contactCount; i++)
        {
            impulse = Mathf.Max(impulse, collision.GetContact(i).normalImpulse);
        }
        Damage.Hit(part, impulse);
    }

#if UNITY_EDITOR
    private void Reset()
    {
        if (TryGetComponent<CarInLevel>(out _))
        {
            enabled = false;
        }
    }
#endif
}
