using UnityEngine;
using UnityEngine.UI;

public class GlobalUIView : MonoBehaviour
{
    [SerializeField] private Image _curtainImage;
    [SerializeField] private Image _loadImage;

    public Image CurtainImage => _curtainImage;
    public Image LoadImage => _loadImage;
}