using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System;

public class GameController : MonoBehaviour
{
    public GameObject gameOverScreen;
    public TMP_Text survivedText;
    //private int survivedLevelsCount = 0;

    public static event Action OnReset;
    // Start is called before the first frame update
    void Start()
    {
        PlayerHealth.OnPlayerDied += GameOverScreen;
        gameOverScreen.SetActive(false);
    }

    void GameOverScreen()
    {
        if (gameOverScreen == null) return;
        gameOverScreen.SetActive(true);
        //survivedText.text = "You lasted " + survivedLevelsCount + "Day";
        //if (survivedLevelsCount != 1) survivedText.text += "s";
        Time.timeScale = 0;
    }

    public void ResetGame()
    {
        gameOverScreen.SetActive(false);
        //survivedLevelsCount = 0;
        ResetScene();
        Time.timeScale = 1;
        OnReset.Invoke();
    }

    void ResetScene()
    {
        SceneManager.LoadScene("NightScene");
    }
}
