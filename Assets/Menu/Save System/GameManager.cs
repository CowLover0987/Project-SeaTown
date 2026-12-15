using NUnit.Framework.Interfaces;
using System.Collections.Generic;
using UnityEngine;

// Add this using statement if ItemDatabase is in a namespace
// using YourNamespace; 

public class GameManager : MonoBehaviour
{
    public PlayerMovement player;
    public ObjectiveMenu objectiveMenu;

    private void Start()
    {
    }

    public void SavePlayer()
    {
        print("Saveing...");
        SaveSystem.SavePlayer(player);
        print("Saved");
    }

    public void LoadPlayer()
    {
        PlayerData data = SaveSystem.LoadPlayer();
        print("Loading...");

        // --- PLAYER STATS ---
        player.chapterNum = data.chapterNum;
        objectiveMenu.SelectChapter(data.chapterNum);
        if (player.isBabyOctoActive == false)
        {
            player.ActivateBabyOcto();
        }
        print("Player Stats Loaded");
    }
}