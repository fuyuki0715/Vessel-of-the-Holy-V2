using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InteractableTable : MonoBehaviour, IInteractable
{
    public bool isInteracted { get; private set; }
    public Sprite interactedSprite;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public bool CanInteract()
    {
        return !isInteracted;
    }

    public void Interact()
    {
        if (!CanInteract()) return;
        SceneManager.LoadScene("NightScene");
        MusicManagerNight.Instance.PlayMusic("Night");
    }

    public void SetInteract(bool interacted)
    {
        
    }
}
