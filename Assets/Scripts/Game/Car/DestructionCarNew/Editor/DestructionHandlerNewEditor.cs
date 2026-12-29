using System.Linq;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(DestructionHandlerNew))]
public sealed class DestructionHandlerNewEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DestructionHandlerNew part = (DestructionHandlerNew)target;
        DestructionCarNew car = part.GetComponentInParent<DestructionCarNew>(true);
        if (car == null)
        {
            EditorGUILayout.HelpBox("Добавьте DestructionCarNew на корень машины.", MessageType.Warning);
        }
        else if (GUILayout.Button("К просмотру всей машины"))
        {
            Selection.activeGameObject = car.gameObject;
        }

        EditorGUILayout.HelpBox("Порог 0 задаёт целое состояние. В «Включить» укажите всю видимую группу для каждой стадии. Остальные группы скроются автоматически. Комбинация меняет только перечисленные в ней объекты.", MessageType.Info);
        DrawDefaultInspector();
        DestructionArmorNew armor = part.Armor;
        if (armor.Root != null)
        {
            string thresholds = string.Join(" / ", part.Modes.Select(mode => (mode.Threshold * armor.Multiplier).ToString("g")));
            EditorGUILayout.HelpBox($"Пороги с бронёй ×{armor.Multiplier:g} — {thresholds}. При отрыве последней пластины действуют обычные пороги.", MessageType.Info);
            if (armor.Root.GetComponentInParent<DestructionCarNew>(true) != car ||
                armor.Colliders.Any(item => item == null || item.isTrigger || !item.transform.IsChildOf(armor.Root.transform)))
            {
                EditorGUILayout.HelpBox("Укажите группу улучшения этой машины и её коллайдеры без триггеров.", MessageType.Warning);
            }
        }
        else if (armor.Colliders.Length > 0 || part.Modes.Any(mode => mode.Armor.Enable.Length > 0 ||
            mode.Armor.Disable.Length > 0 || mode.Armor.Detach.Length > 0 || mode.Armor.Combinations.Length > 0))
        {
            EditorGUILayout.HelpBox("Для включения настроек брони укажите объект улучшения из Customize Car.", MessageType.Warning);
        }
        if (!part.Colliders.Concat(armor.Colliders).Any(collider => collider != null && !collider.isTrigger))
        {
            EditorGUILayout.HelpBox("Для ударов назначьте коллайдеры, включая коллайдеры повреждённых вариантов.", MessageType.Warning);
        }
        for (int i = 0; i < part.Modes.Length; i++)
        {
            DestructionModeNew mode = part.Modes[i];
            if (mode.Enable.Concat(mode.Disable).Concat(mode.Armor.Enable).Concat(mode.Armor.Disable)
                .Any(item => item != null && (part.transform.IsChildOf(item.transform) || item == armor.Root)))
            {
                EditorGUILayout.HelpBox($"Стадия {i} переключает обработчик или группу улучшения. Управляйте их дочерними деталями.", MessageType.Warning);
            }
            if (i > 0 && mode.Threshold <= part.Modes[i - 1].Threshold)
            {
                EditorGUILayout.HelpBox($"Стадия {i} должна иметь порог выше предыдущего.", MessageType.Warning);
            }
            foreach (GameObject item in mode.Detach.Concat(mode.Armor.Detach))
            {
                if (item == null || item == armor.Root || item.GetComponentInParent<DestructionCarNew>(true) != car ||
                    item.GetComponentInChildren<DestructionHandlerNew>(true) != null ||
                    !item.TryGetComponent(out Collider2D collider) || collider.isTrigger ||
                    item.GetComponentInParent<Rigidbody2D>(true) == null)
                {
                    EditorGUILayout.HelpBox($"На стадии {i} в «Оторвать» укажите варианты детали этой машины с коллайдером без триггера. Сам обработчик должен остаться на машине.", MessageType.Warning);
                    break;
                }
            }
            foreach (DestructionCombinationNew combination in mode.Combinations.Concat(mode.Armor.Combinations))
            {
                if (combination.Source == null || combination.Source == part ||
                    combination.Source.GetComponentInParent<DestructionCarNew>(true) != car ||
                    combination.MinimumMode >= combination.Source.Modes.Length)
                {
                    EditorGUILayout.HelpBox($"Проверьте другую деталь и номер её стадии в комбинации для стадии {i}.", MessageType.Warning);
                }
            }
        }
    }
}
