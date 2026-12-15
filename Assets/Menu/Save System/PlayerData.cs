using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PlayerData
{
    public int chapterNum;
    public bool isBabyOctoActive;

    public PlayerData(PlayerMovement player)
    {
        chapterNum = player.chapterNum;
        isBabyOctoActive = player.isBabyOctoActive;
    }
}

