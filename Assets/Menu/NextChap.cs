using System.Collections;
using UnityEngine;

public class NextChap : MonoBehaviour
{
    public GameObject settingsMenu;
    public GameObject objectiveMenuUI;

    void Start()
    {
        gameObject.SetActive(false);
    }

    public IEnumerator nextChapterWait()
    {
        if (settingsMenu.activeSelf)
        {
            settingsMenu.SetActive(false);
        }
        if (objectiveMenuUI.activeSelf)
        {
            objectiveMenuUI.SetActive(false);
        }
        yield return new WaitForSeconds(4);
        HideNextChapterUI();
    }


    public void ShowNextChapterUI()
    {
        gameObject.SetActive(true);
    }

    public void HideNextChapterUI()
    {
        gameObject.SetActive(false);
    }
}
