using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [SerializeField] private Camera[] characterCameras;

    private void Awake()
    {
        SelectCamera();
    }

    private void SelectCamera()
    {
        if (CharacterSelectSingleton.Instance == null)
        {
            Debug.LogError("CameraManager: CharacterSelectSingleton.Instance is null.");
            return;
        }

        CharacterSO selected = CharacterSelectSingleton.Instance.GetCharacter();

        if (selected == null)
        {
            Debug.LogError("CameraManager: selectedCharacter is null. Character was not stored before scene load.");
            return;
        }

        Debug.Log("CameraManager selected: " + selected.characterName + " cameraIndex=" + selected.cameraIndex);

        for (int i = 0; i < characterCameras.Length; i++)
        {
            if (characterCameras[i] != null)
                characterCameras[i].gameObject.SetActive(false);
        }

        int index = selected.cameraIndex;

        if (index < 0 || index >= characterCameras.Length)
        {
            Debug.LogError("CameraManager: cameraIndex out of range: " + index);
            return;
        }

        characterCameras[index].gameObject.SetActive(true);
    }
}
