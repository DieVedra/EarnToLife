using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GlobalUIView : MonoBehaviour
{
    [SerializeField] private Image _curtainImage;
    [SerializeField] private Image _loadImage;

    [SerializeField] private TextMeshProUGUI _notification;

    public TextMeshProUGUI Notification => _notification;
    public Image CurtainImage => _curtainImage;
    public Image LoadImage => _loadImage;
}