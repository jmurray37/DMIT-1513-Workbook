using UnityEngine;

public class CharacterSelectSingleton : MonoBehaviour
{
    public static CharacterSelectSingleton Instance;

    public CharacterSO selectedCharacter;
    public string gamertag;
    public int skin = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetCharacter(CharacterSO character_) { selectedCharacter = character_; }
    public CharacterSO GetCharacter() { return selectedCharacter; }

    public void SetGamertag(string s) { gamertag = s; }
    public string GetGamertag() { return gamertag; }

    public void SetSkin(int index) { skin = index; }
    public int GetSkin() { return skin; }
}
