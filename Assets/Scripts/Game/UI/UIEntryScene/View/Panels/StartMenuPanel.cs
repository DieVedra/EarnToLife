using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UIElements;
using Button = UnityEngine.UI.Button;

public class StartMenuPanel : MonoBehaviour
{
    [SerializeField] private Button _buttonPlay;
    [SerializeField] private Button _buttonSettings;
    [Space(20f)]
    [SerializeField] private SettingsPanel _settingsPanel;
    public SettingsPanel PanelSettings => _settingsPanel;

    public Button ButtonPlay => _buttonPlay;
    public Button ButtonSettings => _buttonSettings;
}
