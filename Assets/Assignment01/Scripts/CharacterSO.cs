using UnityEngine;

[CreateAssetMenu(fileName = "CharacterSO", menuName = "Character/CharacterSO")]
public class CharacterSO : ScriptableObject
{
    public string characterName;
    public Sprite characterSprite;
    public GameObject prefab;

    [Header("Character Select Camera")]
    public int cameraIndex = 0;
}

public enum Skin
{
    RED,
    BLUE,
    GREE,
    PINK
}
