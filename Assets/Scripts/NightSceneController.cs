using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NightSceneController : MonoBehaviour
{
    public Image[] tabImages;
    public GameObject[] pages;
    public void OnExitClick()
    {
        SceneManager.LoadScene("TitleScreen");
    }
    void Start()
    {
        Activatetab(0);     
    }

    public void Activatetab(int tabNo)
    {
        for(int i = 0; i < pages.Length; i++)
        {
            pages[i].SetActive(false); 
            tabImages[i].color = Color.grey;
        }
        pages[tabNo].SetActive(true);
        tabImages[tabNo].color = Color.white;
    }

}
