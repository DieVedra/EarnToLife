using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

internal static class BackgroundArrangement
{
    private const string MenuPath = "Tools/Фон/Расставить выделенные по X";
    private const string UndoName = "Расставить фон по X";

    [MenuItem(MenuPath, true)]
    private static bool CanArrange()
    {
        return !Application.isPlaying && Selection.transforms.Length >= 2;
    }

    [MenuItem(MenuPath)]
    private static void Arrange()
    {
        Transform[] roots = Selection.GetTransforms(SelectionMode.TopLevel | SelectionMode.Editable);
        if (roots.Length < 2)
        {
            Debug.LogWarning("Выберите как минимум два отдельных объекта сцены.");
            return;
        }

        // Traverse the hierarchy because Unity does not guarantee selection order.
        var scene = roots[0].gameObject.scene;
        if (!scene.IsValid() || roots.Any(root => root.gameObject.scene != scene))
        {
            Debug.LogWarning("Выберите объекты фона в одной сцене.");
            return;
        }

        var selected = new HashSet<Transform>(roots);
        var sections = new List<(Transform root, Bounds bounds)>();
        foreach (GameObject sceneRoot in scene.GetRootGameObjects().OrderBy(obj => obj.transform.GetSiblingIndex()))
        {
            foreach (Transform item in sceneRoot.GetComponentsInChildren<Transform>(true))
            {
                if (!selected.Contains(item))
                {
                    continue;
                }

                SpriteRenderer[] sprites = item.GetComponentsInChildren<SpriteRenderer>(true);
                Bounds bounds = default;
                bool found = false;
                foreach (SpriteRenderer sprite in sprites)
                {
                    if (!sprite.enabled || sprite.sprite == null)
                    {
                        continue;
                    }

                    if (found)
                    {
                        bounds.Encapsulate(sprite.bounds);
                    }
                    else
                    {
                        bounds = sprite.bounds;
                        found = true;
                    }
                }

                if (!found || bounds.size.x <= 0f)
                {
                    Debug.LogWarning($"У объекта «{item.name}» нет спрайтов с измеримой шириной. Расстановка отменена.", item);
                    return;
                }
                sections.Add((item, bounds));
            }
        }

        if (sections.Count != roots.Length)
        {
            return;
        }

        float right = sections[0].bounds.max.x;
        Undo.RecordObjects(sections.Skip(1).Select(section => section.root).ToArray(), UndoName);
        for (int i = 1; i < sections.Count; i++)
        {
            var (root, bounds) = sections[i];
            Vector3 position = root.position;
            position.x += right - bounds.min.x;
            root.position = position;
            PrefabUtility.RecordPrefabInstancePropertyModifications(root);
            right += bounds.size.x;
        }
    }
}
