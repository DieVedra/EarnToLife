using System.Linq;
using NaughtyAttributes.Editor;
using UnityEditor;
using UnityEngine;

[CanEditMultipleObjects]
[CustomEditor(typeof(CustomizeCar), true)]
public sealed class CustomizeCarEditor : NaughtyInspector
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        int count = targets.Min(item => ((CustomizeCar)item).CorpusUpgradeCount);
        for (int level = 0; level < count; level++)
        {
            string label = $"Corpus {level}";
            if (GUILayout.Button(label))
            {
                foreach (CustomizeCar car in targets)
                {
                    Undo.RegisterFullObjectHierarchyUndo(car.gameObject, label);
                    car.SelectCorpus(level);
                    EditorUtility.SetDirty(car);
                }
            }
        }
    }
}
