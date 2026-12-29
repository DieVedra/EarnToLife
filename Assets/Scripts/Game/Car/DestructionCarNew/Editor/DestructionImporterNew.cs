using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

internal static class DestructionImporterNew
{
    private const float _firstHit = 0.2f;
    private const float _secondHit = 0.7f;
    private const string _menuPath = "CONTEXT/DestructionCar/Добавить DestructionCarNew из Ref";

    [MenuItem(_menuPath, true)]
    private static bool CanAdd(MenuCommand command)
    {
        return command.context is DestructionCar legacy && !EditorUtility.IsPersistent(legacy)
            && !Application.IsPlaying(legacy) && !legacy.TryGetComponent<DestructionCarNew>(out _);
    }

    [MenuItem(_menuPath)]
    private static void AddToCar(MenuCommand command)
    {
        DestructionCar legacy = (DestructionCar)command.context;
        int group = Undo.GetCurrentGroup();
        DestructionCarNew car = Undo.AddComponent<DestructionCarNew>(legacy.gameObject);
        Import(car, legacy);
        Undo.CollapseUndoOperations(group);
    }

    public static void Import(DestructionCarNew car, DestructionCar legacy)
    {
        if (car.GetComponentInChildren<DestructionHandlerNew>(true) != null)
        {
            return;
        }

        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Перенести варианты повреждений");
        using SerializedObject source = new SerializedObject(legacy);
        using SerializedObject destination = new SerializedObject(car);
        destination.CopyFromSerializedProperty(source.FindProperty("_canCollisionsLayerMasks"));
        destination.ApplyModifiedProperties();

        FrontWingRef front = car.GetComponentInChildren<FrontWingRef>(true);
        BackWingRef back = car.GetComponentInChildren<BackWingRef>(true);
        ArmoredBackFrameRef rearFrame = car.GetComponentInChildren<ArmoredBackFrameRef>(true);
        RoofRef roof = car.GetComponentInChildren<RoofRef>(true);
        DestructionHandlerNew rear = null;

        if (front != null)
        {
            ArmoredFrontFrameRef frame = car.GetComponentInChildren<ArmoredFrontFrameRef>(true);
            DestructionHandlerNew wing = AddWing(front, front.StrengthWing, front.WingNormal, front.WingDamaged1,
                front.WingDamaged2, front.BottomNormal, front.BottomDamaged, front.DamagedBody);
            if (frame != null)
            {
                AddArmor(wing, frame, front.StrengthWing, frame.StrengthArmoredFront,
                    frame.ArmoredFrontNormal, frame.ArmoredFrontDamaged);
            }
        }
        if (back != null)
        {
            // Some bodies hide the intact rear wing. The bumper then takes the first hit.
            BumperRef standard = source.FindProperty("_standartBumperRefBack").objectReferenceValue as BumperRef;
            BumperRef armored = source.FindProperty("_armoredBumperRefBack").objectReferenceValue as BumperRef;
            bool useBumpers = back.WingNormal == null || !back.WingNormal.gameObject.activeSelf;
            rear = AddWing(back, back.StrengthWing, back.WingNormal, back.WingDamaged1, back.WingDamaged2,
                back.BottomNormal, back.BottomDamaged, back.DamagedBody,
                useBumpers ? standard?.transform : null, useBumpers ? armored?.transform : null);
        }
        DestructionHandlerNew roofHandler = null;
        if (roof != null)
        {
            roofHandler = AddRoof(roof, car.GetComponentsInChildren<DoorRef>(true));
            ArmoredRoofFrameRef frame = car.GetComponentInChildren<ArmoredRoofFrameRef>(true);
            if (frame != null)
            {
                AddArmor(roofHandler, frame, roof.StrengthRoof, frame.StrengthArmoredRoof, frame.FrameNormal, frame.FrameDamaged);
            }
        }
        if (rear != null && rearFrame != null)
        {
            AddArmor(rear, rearFrame, back.StrengthWing, rearFrame.StrengthArmoredBack,
                rearFrame.ArmoredBackNormal, rearFrame.ArmoredBackDamagedRoofNotDamaged, roofHandler,
                rearFrame.ArmoredBackNormalRoofDamaged, rearFrame.ArmoredBackDamagedRoofDamaged);
        }
        foreach (BumperRef bumper in car.GetComponentsInChildren<BumperRef>(true))
        {
            if (bumper.BumperNormal != null && bumper.BumperDamaged != null)
            {
                Add(bumper, Colliders(bumper.BumperNormal, bumper.BumperDamaged),
                    new DestructionModeNew("Целый", 0f, Objects(bumper.BumperNormal)),
                    new DestructionModeNew("Повреждён", bumper.StrengthBumper * _firstHit, Objects(bumper.BumperDamaged)));
            }
        }
        foreach (GlassRef glass in car.GetComponentsInChildren<GlassRef>(true))
        {
            if (glass.Glasses is { Length: > 1 })
            {
                Add(glass, Colliders(glass.Glasses),
                    new DestructionModeNew("Целое", 0f, Objects(glass.Glasses[0])),
                    new DestructionModeNew("Разбито", glass.StrengthGlass, Objects(glass.Glasses[1])));
            }
        }
        Undo.CollapseUndoOperations(group);
    }

    private static DestructionHandlerNew AddWing(Component wing, float strength, Transform normal, Transform first,
        Transform second, Transform bottom, Transform damagedBottom, Collider2D body,
        params Transform[] additionalHitboxes)
    {
        List<DestructionModeNew> modes = new List<DestructionModeNew>
        {
            new DestructionModeNew("Целое", 0f, Objects(normal, bottom).Where(item => item.activeSelf).ToArray()),
            new DestructionModeNew("Смято", strength * _firstHit, Objects(first, bottom)),
            new DestructionModeNew("Разбито", strength * _secondHit, Objects(second, damagedBottom))
        };

        if (body != null)
        {
            modes.Add(new DestructionModeNew("Без крыла", strength, Objects(body.transform, damagedBottom)));
        }
        Transform[] hitboxes = { normal, first, second, body?.transform };
        return Add(wing, Colliders(hitboxes.Concat(additionalHitboxes).ToArray()), modes.ToArray());
    }

    private static void AddArmor(DestructionHandlerNew part, Component frame, float strength, float bonus,
        Transform normal, Transform damaged, DestructionHandlerNew roof = null,
        Transform normalWithRoofDamage = null, Transform damagedWithRoofDamage = null)
    {
        DestructionEffectsNew Plate(Transform plate, Transform alternative)
        {
            if (roof == null || alternative == null)
            {
                return new DestructionEffectsNew(Objects(plate));
            }
            DestructionCombinationNew combination = new DestructionCombinationNew(roof, 1, Objects(alternative), Objects(plate));
            return new DestructionEffectsNew(Objects(plate), null, null, combination);
        }

        part.Armor.Configure(frame.gameObject, 1f + bonus / Mathf.Max(1f, strength), Colliders(frame.transform));
        part.Modes[0].ConfigureArmor(Plate(normal, normalWithRoofDamage));
        part.Modes[1].ConfigureArmor(Plate(damaged, damagedWithRoofDamage));
        part.Modes[2].ConfigureArmor(new DestructionEffectsNew(
            detach: Objects(normal, damaged, normalWithRoofDamage, damagedWithRoofDamage)));
        EditorUtility.SetDirty(part);
        PrefabUtility.RecordPrefabInstancePropertyModifications(part);
    }

    private static DestructionHandlerNew AddRoof(RoofRef roof, DoorRef[] doors)
    {
        Transform[] roofs = { roof.RoofNormal, roof.RoofDamaged1, roof.RoofDamaged2, roof.RoofDamaged3 };
        float[] thresholds = { 0f, roof.StrengthRoof * _firstHit, roof.StrengthRoof * _secondHit, roof.StrengthRoof };
        List<DestructionModeNew> modes = new List<DestructionModeNew>();
        for (int i = 0; i < roofs.Length; i++)
        {
            List<Transform> visible = new List<Transform> { roofs[i] };
            if (i < 3)
            {
                if (roof.SupportRoof != null && roof.SupportRoof.gameObject.activeSelf)
                {
                    visible.Add(roof.SupportRoof);
                }
                foreach (DoorRef door in doors)
                {
                    visible.Add(i == 0 ? door.DoorNormal : i == 1 ? door.DoorDamaged1 : door.DoorDamaged2);
                }
            }
            modes.Add(new DestructionModeNew(i == 0 ? "Целая" : $"Вмятина {i}", thresholds[i], Objects(visible.ToArray())));
        }
        return Add(roof, Colliders(roofs), modes.ToArray());
    }

    private static DestructionHandlerNew Add(Component owner, Collider2D[] colliders, params DestructionModeNew[] modes)
    {
        DestructionHandlerNew handler = Undo.AddComponent<DestructionHandlerNew>(owner.gameObject);
        handler.Configure(colliders, modes);
        EditorUtility.SetDirty(handler);
        PrefabUtility.RecordPrefabInstancePropertyModifications(handler);
        return handler;
    }

    private static GameObject[] Objects(params Transform[] items)
    {
        return items.Where(item => item != null).Select(item => item.gameObject).Distinct().ToArray();
    }

    private static Collider2D[] Colliders(params Transform[] items)
    {
        return items.Where(item => item != null).SelectMany(item => item.GetComponentsInChildren<Collider2D>(true))
            .Where(collider => !collider.isTrigger).Distinct().ToArray();
    }
}
