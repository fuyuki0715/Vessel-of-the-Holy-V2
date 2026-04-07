using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemInteractions : MonoBehaviour, IInteractable
{
    public bool IsOpened { get; private set; }
    public string EVID { get; private set; }
    public GameObject itemPrefab;
    public Sprite claimedSprite;
    public bool CanInteract()
    {
        return !IsOpened;
    }

    public void Interact()
    {
        if (!CanInteract()) return;
    }

    /* private void ClaimedItem()
     {
         SetOpened(true);

         if (itemPrefab)
         {
             //GameObject.droppedItem = Instantiate(itemPrefab, transform.position + Vector3.down, Quaternion.identity);
         }
     }

     public void SetOpened(bool opened)
     {
         IsOpened = opened;
         if (IsOpened = opened)
         {
             GetComponent<SpriteRenderer>().sprite = claimedSprite;
         }
     }

     /*--------------------------------------------------------LINE BREAK-----------------------------------------------------*/

    // Start is called before the first frame update
    void Start()
    {
        EVID ??= GlobalHelper.GenerateUniqueID(gameObject);   
    }


}
