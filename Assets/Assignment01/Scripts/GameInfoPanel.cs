using TMPro;
using UnityEngine;

public class GameInfoPanel : MonoBehaviour
{
    [SerializeField] private TMP_Text infoText;

    private void Start()
    {
        UpdateInfo();
    }

    private void UpdateInfo()
    {
        if (CharacterSelectSingleton.Instance == null || infoText == null)
            return;

        CharacterSO character = CharacterSelectSingleton.Instance.GetCharacter();
        int skinIndex = CharacterSelectSingleton.Instance.GetSkin();

        string characterName = character != null ? character.characterName : "None";
        string skinName = "Skin " + (char)('A' + skinIndex);

        infoText.text =
            "Character: " + characterName + "\n" +
            "Skin: " + skinName;
    }
}
