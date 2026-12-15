using TMPro;
using UnityEngine;

public class SettingsMenu : MonoBehaviour
{
    [Header("Menus")]
    public GameObject settingsMenuUI;
    public TMP_Dropdown qualityDropdown;
    public GameObject saveMenu;
    public GameObject loadMenu;

    [Header("Music and Sound")]
    public AudioSource BgAmbiance;

    void Start()
    {
        settingsMenuUI.SetActive(false);
        saveMenu.SetActive(false);
        loadMenu.SetActive(false);

        //for (int i = 0; i < QualitySettings.names.Length; i++)
        //{
        //    Debug.Log($"{i}: {QualitySettings.names[i]}");
        //}

        if (Application.isMobilePlatform)
        {
            QualitySettings.SetQualityLevel(3);
            print("Quality set to mobile");
        }
    }

    public void BgAmbianceToggle()
    {
        BgAmbiance.mute = !BgAmbiance.mute;
    }

    // Index: 0 - high, 1 - medium, 2 - low, 3 - mobile
    public void SwitchQualityLevel()
    {
        
        int index = qualityDropdown.value;

        switch (index)
        {
            case 0:
                QualitySettings.SetQualityLevel(0);
                print("Quality set to high");
                break;

            case 1:
                QualitySettings.SetQualityLevel(1);
                print("Quality set to medium");
                break;

            case 2:
                QualitySettings.SetQualityLevel(2);
                print("Quality set to low");
                break;

            case 3:
                QualitySettings.SetQualityLevel(3);
                print("Quality set to mobile");
                break;
        }
        print(QualitySettings.GetQualityLevel());
        print(QualitySettings.names[QualitySettings.GetQualityLevel()]);
    }

    public void ExitSettings()
    {
        settingsMenuUI.SetActive(false);
    }

    public void OpenSaveMenu()
    {
        saveMenu.SetActive(true);
    }
    public void CloseSaveMenu()
    {
        saveMenu.SetActive(false);
    }
    public void OpenLoadMenu()
    {
        loadMenu.SetActive(true);
    }
    public void CloseLoadMenu()
    {
        loadMenu.SetActive(false);
    }

    public void ReturnToMainMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
}
