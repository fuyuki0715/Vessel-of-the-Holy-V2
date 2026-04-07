using UnityEngine;
using System.Collections;

public class Skills : MonoBehaviour
{
    public static Skills Instance;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public GameObject holyWaterPrefab;
    public Transform throwPoint;
    public float throwForce = 10f;

    public int holyWaterUses = 2;
    public float holyWaterCooldown = 60f;

    bool holyWaterOnCooldown = false;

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

        GameObject bottle = Instantiate(holyWaterPrefab, throwPoint.position, Quaternion.identity);
        Rigidbody2D rb = bottle.GetComponent<Rigidbody2D>();

        Vector2 direction = Camera.main.ScreenToWorldPoint(Input.mousePosition) - throwPoint.position;
        rb.AddForce(direction.normalized * throwForce, ForceMode2D.Impulse);

        Debug.Log("Holy Water thrown");
    }

    IEnumerator HolyWaterCooldown()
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