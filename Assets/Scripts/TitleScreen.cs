using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScreen : MonoBehaviour
{
    private AudioSource audioSource;
    public float changeTime;
    public string titleName;
    private void Start()
    {
        MusicManagerNight.Instance.PlayMusic("MainMenu");
    }
    public void OnStartClick()
    {
        SceneManager.LoadScene("CutScene1");
        MusicManagerNight.Instance.PlayMusic("Nothing");
    }

    public void Update()
    {
        if (SceneManager.GetActiveScene().name == "CutScene1")
        {
            MusicManagerNight.Instance.GetComponent<AudioSource>().Pause();
        }

        if (titleName == "DayScene")
        {
            MusicManagerNight.Instance.PlayMusic("Town");
        }
    }

    public void OnExitClick()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }
}
