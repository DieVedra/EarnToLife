using UnityEngine;

public class ViewEntryScene : MonoBehaviour
{
    [SerializeField] private StartMenuPanel _startMenuPanel;
    [SerializeField] private MapPanel mapPanel;
    [SerializeField] private GaragePanel _garagePanel;

    public StartMenuPanel PanelStartMenu => _startMenuPanel;
    public MapPanel PanelMap => mapPanel;
    public GaragePanel PanelGarage => _garagePanel;
}
