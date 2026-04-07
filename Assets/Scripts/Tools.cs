using UnityEngine;

public class AbilitySystem : MonoBehaviour
{
    public static AbilitySystem Instance;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void UseCross()
    {
        Debug.Log("Cross used: High & Critical damage to demons and cultists");
    }

    public void UseBible()
    {
        Debug.Log("Bible used: AOE + Knockback");
    }

    public void UseHolyWater()
    {
        if (holyWaterUses <= 0) return;
        if (holyWaterOnCooldown) return;

        holyWaterUses--;
        StartCoroutine(HolyWaterCooldown());

        Debug.Log("Holy Water used: Kill all enemies in radius");
    }

    public int holyWaterUses = 2;
    public float holyWaterCooldown = 60f;

    bool holyWaterOnCooldown = false;

    System.Collections.IEnumerator HolyWaterCooldown()
    {
        holyWaterOnCooldown = true;
        yield return new WaitForSeconds(holyWaterCooldown);
        holyWaterOnCooldown = false;
    }

    public void ResetHolyWater()
    {
        holyWaterUses = 2;
    }
}