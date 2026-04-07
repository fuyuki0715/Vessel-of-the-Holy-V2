using UnityEngine;
using UnityEngine.UI;

public class ReputationMeter : MonoBehaviour
{
    [Range(0, 100)]
    public float reputation = 50f;

    public Image RepImg;

    void Start()
    {
        UpdateReputation();
    }

    public void ChangeReputation(float amount)
    {
        reputation += amount;
        reputation = Mathf.Clamp(reputation, 0f, 100f);
        UpdateReputation();
    }

    void UpdateReputation()
    {
        RepImg.fillAmount = reputation / 100f;
    }
}