using UnityEngine;
using UnityEngine.UI;

public class FaithMeter100 : MonoBehaviour
{
    [Range(0, 100)]
    public float faith = 100f; // starts full at 100

    public Image FIMG; // the circular UI image

    void Start()
    {
        UpdateFaith();
    }

    // Call this to change faith (+ or -)
    public void ChangeFaith(float amount)
    {
        faith += amount;
        faith = Mathf.Clamp(faith, 0f, 100f);
        UpdateFaith();
    }

    void UpdateFaith()
    {
        // Convert 0–100 to 0–1 for fillAmount
        FIMG.fillAmount = faith / 100f;
    }
}