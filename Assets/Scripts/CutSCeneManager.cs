using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CutSceneManager : MonoBehaviour
{
    public float changeTime;
    public string titleName;

    private void Update()
    {
        changeTime -= Time.deltaTime;

        if (changeTime <= 0)
        {
            SceneManager.LoadScene(titleName);
            MusicManagerNight.Instance.PlayMusic("Town");
        }

    }
}
