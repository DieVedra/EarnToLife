using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AppStartupView : MonoBehaviour
{
    [SerializeField] private Image _loadIndicator;
    [SerializeField] private Image _loadIcon;
    [SerializeField] private TextMeshProUGUI _loadInfo;

    public Image LoadIndicator => _loadIndicator;
    public Image LoadIcon => _loadIcon;
    public TextMeshProUGUI LoadInfo => _loadInfo;
}