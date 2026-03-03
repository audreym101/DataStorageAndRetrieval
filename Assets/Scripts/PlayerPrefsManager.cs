using UnityEngine;
using TMPro;

public class PlayerPrefsManager : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text volumeText;
    public TMP_Text usernameText;

    void Start()
    {
        // --------- STORE DATA ----------
        PlayerPrefs.SetInt("Score", 100);         // integer
        PlayerPrefs.SetFloat("Volume", 0.75f);   // float
        PlayerPrefs.SetString("Username", "Audrey"); // string
        PlayerPrefs.Save(); // Make sure the data is saved

        // --------- RETRIEVE DATA ----------
        int score = PlayerPrefs.GetInt("Score");
        float volume = PlayerPrefs.GetFloat("Volume");
        string username = PlayerPrefs.GetString("Username");

        // --------- DISPLAY DATA ----------
        scoreText.text = "Score: " + score;
        volumeText.text = "Volume: " + volume;
        usernameText.text = "Username: " + username;
    }
}