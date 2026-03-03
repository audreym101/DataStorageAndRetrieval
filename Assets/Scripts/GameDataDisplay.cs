using UnityEngine;
using TMPro;

public class GameDataDisplay : MonoBehaviour
{
    public GameDataSO gameData;

    public TMP_Text nameText;
    public TMP_Text levelText;
    public TMP_Text healthText;

    void Start()
    {
        nameText.text = "Name: " + gameData.playerName;
        levelText.text = "Level: " + gameData.playerLevel.ToString();
        healthText.text = "Health: " + gameData.playerHealth.ToString();
    }
}