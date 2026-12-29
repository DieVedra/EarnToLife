using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;

public class FrontWingRef : MonoBehaviour
{
    [SerializeField, BoxGroup("Wings")] private Transform _wingNormal;
    [SerializeField, BoxGroup("Wings")] private Transform _wingDamaged1;
    [SerializeField, BoxGroup("Wings")] private Transform _wingDamaged2;
    [SerializeField, BoxGroup("Wings")] private Collider2D _damagedBody;
    [SerializeField, BoxGroup("FrontBottom")] private Transform _bottomNormal;
    [SerializeField, BoxGroup("FrontBottom")] private Transform _bottomDamaged;
    [SerializeField, BoxGroup("Content")] private Transform _lighterWingNormal;
    [SerializeField, BoxGroup("Content")] private Transform _wingFrontDamaged2TrunkCover;
    [SerializeField, BoxGroup("Cab")] private bool _engineOutsideFront;
    [SerializeField, BoxGroup("Cab"), ShowIf(nameof(_engineOutsideFront))] private Transform[] _cabParts = System.Array.Empty<Transform>();
    [SerializeField, BoxGroup("Cab"), ShowIf(nameof(_engineOutsideFront))] private GameObject[] _exposedCabParts = System.Array.Empty<GameObject>();
    [SerializeField, BoxGroup("Settings"), Range(1,1000), HorizontalLine(color:EColor.Blue)] private int _strengthWing;
    public Transform WingNormal => _wingNormal;
    public Transform WingDamaged1 => _wingDamaged1;
    public Transform WingDamaged2 => _wingDamaged2;
    public Collider2D DamagedBody => _damagedBody;
    public Transform BottomNormal => _bottomNormal;
    public Transform BottomDamaged => _bottomDamaged;
    public Transform LighterWingNormal => _lighterWingNormal;
    public Transform WingFrontDamaged2TrunkCover => _wingFrontDamaged2TrunkCover;
    public bool EngineOutsideFront => _engineOutsideFront;
    public IReadOnlyList<Transform> CabParts => _cabParts;
    public IReadOnlyList<GameObject> ExposedCabParts => _exposedCabParts;
    public int StrengthWing => _strengthWing;
}
