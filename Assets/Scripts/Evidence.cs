using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Evidence : MonoBehaviour, IInteractable
{
    public bool IsClaimed { get; private set; }
    public string EvidenceID { get; private set; }
    public GameObject ItemPrefab;
    public Sprite ItemClaimed;
    // Start is called before the first frame update
    void Start()
    {
        EvidenceID ??= GlobalHelper.GenerateUniqueID(gameObject);
    }

    public bool CanInteract()
    {
        return !IsClaimed;
    }

    public void Interact()
    {
        if (!CanInteract()) return;
        ClaimEvidence();
    }

    private void ClaimEvidence()
    {
        SetClaimed(true);

        if (ItemPrefab)
        {

        }
    }

    public void SetClaimed(bool claimed)
    {
        IsClaimed = claimed;
        Destroy(gameObject);
        //if (claimed)
        //{
        //    GetComponent<SpriteRenderer>().sprite = openedSprite;
        //}
    }
}

