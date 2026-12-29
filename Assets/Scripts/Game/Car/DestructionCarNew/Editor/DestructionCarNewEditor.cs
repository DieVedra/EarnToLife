using System.Linq;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(DestructionCarNew))]
public sealed class DestructionCarNewEditor : Editor
{
    private DestructionPreviewNew _preview;
    private readonly DetachedHighlightNew _playHighlight = new DetachedHighlightNew();
    private ArmoredBackFrameRef _rearFrame;
    private CustomizeCar _customizeCar;
    private DestructionCarNew Car => (DestructionCarNew)target;

    private void OnEnable()
    {
        _rearFrame = Car.GetComponentInChildren<ArmoredBackFrameRef>(true);
        _customizeCar = Car.GetComponent<CustomizeCar>();
        EditorApplication.playModeStateChanged += StopOnPlayModeChange;
        Undo.undoRedoPerformed += StopPreview;
    }

    private void OnDisable()
    {
        EditorApplication.playModeStateChanged -= StopOnPlayModeChange;
        Undo.undoRedoPerformed -= StopPreview;
        StopPreview();
    }

    public override void OnInspectorGUI()
    {
        if (_preview != null && !_preview.Active)
        {
            StopPreview();
        }

        DrawDefaultInspector();
        if (EditorUtility.IsPersistent(Car))
        {
            EditorGUILayout.HelpBox("Откройте префаб двойным щелчком для настройки и просмотра.", MessageType.Info);
            return;
        }

        bool playing = Application.IsPlaying(Car);
        DestructionHandlerContentNew damage = playing ? Car.Damage : _preview?.Damage;
        DestructionHandlerNew[] parts = damage?.Parts ?? Car.GetComponentsInChildren<DestructionHandlerNew>(true);

        if (!playing && parts.Length == 0)
        {
            EditorGUILayout.HelpBox("Добавьте DestructionHandlerNew на каждую деталь или заполните настройки из старых ссылок.", MessageType.Info);
            if (Car.TryGetComponent(out DestructionCar legacy) && GUILayout.Button("Заполнить из старых Ref"))
            {
                DestructionImporterNew.Import(Car, legacy);
            }
            return;
        }

        if (parts.Length == 0 || (playing && (!Car.isActiveAndEnabled || damage == null)))
        {
            return;
        }
        if (!playing && _preview == null && AnimationMode.InAnimationMode())
        {
            EditorGUILayout.HelpBox("Завершите другой предпросмотр анимации.", MessageType.Info);
            return;
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField(playing ? "Повреждения в игре" : "Просмотр повреждений", EditorStyles.boldLabel);
        int last = parts.Max(part => part.Modes.Length) - 1;
        int current = damage == null ? parts.Max(part => part.FindMode(0f)) : parts.Max(damage.GetMode);
        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Следующая стадия"))
            {
                ShowDamage(parts, current >= last ? 0 : current + 1);
            }
            if (GUILayout.Button("Максимум"))
            {
                ShowDamage(parts, last);
            }
            if (GUILayout.Button("Сбросить"))
            {
                if (playing)
                {
                    _playHighlight.Restore();
                    damage.ResetDamage();
                }
                else
                {
                    StopPreview();
                }
                return;
            }
        }

        if (!playing && _customizeCar != null)
        {
            DrawArmor(parts);
        }
        if (!playing && _rearFrame != null)
        {
            GameObject frame = _rearFrame.gameObject;
            bool visible = EditorGUILayout.ToggleLeft("Показать заднюю броню в просмотре", frame.activeSelf);
            if (visible != frame.activeSelf)
            {
                DestructionPreviewNew preview = GetPreview(parts);
                preview.SetActive(frame, visible);
                preview.Damage.RefreshArmor();
            }
        }

        foreach (DestructionHandlerNew part in parts)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                string label = part.name;
                if (part.transform.parent != null && parts.Any(other => other != part && other.name == part.name))
                {
                    label = $"{part.transform.parent.name} / {label}";
                }
                if (!part.gameObject.activeInHierarchy)
                {
                    label += " (выкл.)";
                }
                if (GUILayout.Button(label, EditorStyles.linkLabel, GUILayout.Width(EditorGUIUtility.labelWidth)))
                {
                    Selection.activeGameObject = part.gameObject;
                }
                if (part.Modes.Length == 0)
                {
                    EditorGUILayout.LabelField("Нет стадий");
                    continue;
                }

                int mode = damage?.GetMode(part) ?? part.FindMode(0f);
                float multiplier = damage?.GetMultiplier(part) ?? part.Armor.GetMultiplier();
                string[] options = part.Modes.Select((item, index) =>
                    $"{index}   {item.Name}  ({item.Threshold * multiplier:g})").ToArray();
                int selected = EditorGUILayout.Popup(mode, options);
                if (selected != mode)
                {
                    ShowDamage(parts, selected, part);
                }
            }
        }
        if (playing || _preview != null)
        {
            EditorGUILayout.HelpBox(playing
                ? "Ярко-розовым отмечены детали, оторванные кнопками проверки."
                : "Ярко-розовым отмечены оторванные детали. Сброс или закрытие инспектора восстановит машину.", MessageType.Info);
        }
        else
        {
            DrawRuntimeSwitch();
        }
    }

    public override bool RequiresConstantRepaint()
    {
        return Application.isPlaying;
    }

    private void ShowDamage(DestructionHandlerNew[] parts, int mode, DestructionHandlerNew part = null)
    {
        bool playing = Application.IsPlaying(Car);
        DestructionHandlerContentNew damage = playing ? Car.Damage : GetPreview(parts).Damage;
        if (playing)
        {
            if (part == null && mode == 0)
            {
                _playHighlight.Restore();
            }
            Car.DebrisCreated += _playHighlight.Show;
        }
        try
        {
            if (part == null)
            {
                damage.ShowAll(mode);
            }
            else
            {
                damage.Show(part, mode);
            }
        }
        finally
        {
            if (playing)
            {
                Car.DebrisCreated -= _playHighlight.Show;
            }
        }
    }

    private DestructionPreviewNew GetPreview(DestructionHandlerNew[] parts)
    {
        return _preview ??= new DestructionPreviewNew(Car.transform, parts);
    }

    private void DrawArmor(DestructionHandlerNew[] parts)
    {
        int last = _customizeCar.CorpusUpgradeCount - 1;
        if (last < 0)
        {
            return;
        }

        EditorGUILayout.LabelField("Броня в просмотре", EditorStyles.boldLabel);
        using (new EditorGUILayout.HorizontalScope())
        {
            for (int level = 0; level <= last; level++)
            {
                string label = level == 0 ? "Без брони" : level == last ? "Вся броня" : level.ToString();
                if (GUILayout.Button(label))
                {
                    using SerializedObject settings = new SerializedObject(_customizeCar);
                    GetPreview(parts).ShowArmor(settings, level);
                }
            }
        }
    }

    private void DrawRuntimeSwitch()
    {
        if (!Car.TryGetComponent(out CarInLevel level))
        {
            return;
        }
        using SerializedObject settings = new SerializedObject(level);
        SerializedProperty legacy = settings.FindProperty("_destructionActive");
        if (legacy.boolValue && Car.enabled)
        {
            EditorGUILayout.HelpBox("Обе системы включены и могут переключать одни и те же объекты.", MessageType.Warning);
        }
        bool useNew = !Car.enabled || legacy.boolValue;
        EditorGUILayout.HelpBox("Новая система переключает группы объектов. При переходе на неё старая физика разрушений и её эффекты будут отключены.", MessageType.Info);
        if (GUILayout.Button(useNew ? "Использовать в игре новую систему" : "Вернуть старую систему"))
        {
            Undo.RecordObject(Car, "Сменить систему повреждений");
            Car.enabled = useNew;
            PrefabUtility.RecordPrefabInstancePropertyModifications(Car);
            legacy.boolValue = !useNew;
            settings.ApplyModifiedProperties();
        }
    }

    private void StopOnPlayModeChange(PlayModeStateChange state)
    {
        StopPreview();
    }

    private void StopPreview()
    {
        _playHighlight.Dispose();
        _preview?.Dispose();
        _preview = null;
    }
}
