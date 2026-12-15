using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class ObjectiveMenu : MonoBehaviour
{
    public PlayerMovement player;
    public GameObject objectiveMenuUI;
    public GameObject objectiveBeginingBt;
    public GameObject settingsMenu;
    public Reset reset;

    public NextChap nextChapPopUp;

    [Header("Delivery Numbers")]
    public TMP_Text Star1;
    public TMP_Text Star2;
    public TMP_Text Star3;

    [Header("Description Text Boxes")]
    public TMP_Text Title;
    public TMP_Text DeliveryInstructions;
    public TMP_Text IsCompleted;

    [Header("Chapters")]
    public ChapterData Chapter1;
    public ChapterData Chapter2;
    public ChapterData Chapter3;

    public ChapterData currentChapter;
    public int currentChapterNumber = 0;
    private List<DeliveryObject> deliveryObjectives = new List<DeliveryObject>();

    void Start()
    {
        objectiveMenuUI.SetActive(false);

        SelectChapter(1); // Load Chapter 1 by default
    }

    public void SelectChapter(int chapterNumber)
    {
        switch (chapterNumber)
        {
            case 1: currentChapter = Chapter1; currentChapterNumber = 1; break;
            case 2: currentChapter = Chapter2; currentChapterNumber = 2; break;
            case 3: currentChapter = Chapter3; currentChapterNumber = 3; break;
        }

        LoadCurrentChapter();
    }


    private void LoadCurrentChapter()
    {
        deliveryObjectives = currentChapter.deliveries;
    }


    public void OpenMenu()
    {
        objectiveMenuUI.SetActive(!objectiveMenuUI.activeSelf);
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(objectiveBeginingBt);
    }

    public void ShowDelivery(int index)
    {
        if (index < 0 || index >= deliveryObjectives.Count)
            return;

        DeliveryObject d = deliveryObjectives[index];

        if (index == 0)
        {
            Star1.color = Color.white;
            Star2.color = Color.black;
            Star3.color = Color.black;
        }
        else if (index == 1)
        {
            Star1.color = Color.black;
            Star2.color = Color.white;
            Star3.color = Color.black;
        }
        else if (index == 2)
        {
            Star1.color = Color.black;
            Star2.color = Color.black;
            Star3.color = Color.white;
        }

        if (player.isBabyOctoActive)
        {
            Title.text = d.title;
            DeliveryInstructions.text = d.description;
            IsCompleted.text = d.completed ? "Completed" : "Not Completed";
        }
    }

    public void DeSelectDeliveries()
    {
        Star1.color = Color.black;
        Star2.color = Color.black;
        Star3.color = Color.black;
    }

    public void CheckDeliveries()
    {
        if(deliveryObjectives.All(d => d.completed))
        {
            if (player.chapterNum == 3)
            {
                reset.ResetGame();
            }
            else
            {
                SelectChapter(player.chapterNum + 1);
                player.chapterNum = (player.chapterNum + 1);
                nextChapPopUp.ShowNextChapterUI();
                nextChapPopUp.StartCoroutine(nextChapPopUp.nextChapterWait());
            }
            
        }
    }

}
