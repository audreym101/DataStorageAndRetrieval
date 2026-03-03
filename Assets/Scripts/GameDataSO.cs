using UnityEngine;

[CreateAssetMenu(fileName = "NewGameData", menuName = "Data/Game Data")]
public class GameDataSO : ScriptableObject
{
    public string playerName;
    public int playerLevel;
    public float playerHealth;
}