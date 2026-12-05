using NaughtyAttributes;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelBackgroundSpriteProvider", menuName = "Providers/LevelBackgroundSpriteProvider", order = 51)]
public class LevelBackgroundSpriteProvider : ScriptableObject
{
    [SerializeField, HorizontalLine(color: EColor.White)] private Sprite _skyGradient;

    public Sprite SkyGradient => _skyGradient;
}
