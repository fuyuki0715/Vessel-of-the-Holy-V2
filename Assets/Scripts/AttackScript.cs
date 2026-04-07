using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class AAttackScript : MonoBehaviour
{
 
    private bool isAttacking = false;
    bool holyWaterOnCooldown = false;

    float attkDuration = 0.3f;
    float attkTimer = 0f;
    public int fireForce = 10;
    public int shootNumber = 2;
    public float throwForce = 10f;
    private float timeAttack = 0.25f;
    private float timer = 0f;

    private GameObject attackArea = default;
    public Transform Aim;
    public Transform AttackPoint;
    public Animator animator;
    public static Skills Instance;
    public Vector2 moveInput;

    void Start()
    {
        animator = GetComponent<Animator>();
        attackArea = transform.GetChild(0).gameObject;
    }

    void Update()
    {

        AimAtMouse();

        if (Input.GetMouseButtonDown(0))
        {
            StartCoroutine(Attack());
        }

        if (isAttacking)
        {
            timer += Time.deltaTime;

            if(timer >= timeAttack)
            {
                timer = 0;
                isAttacking = false;
                attackArea.SetActive(isAttacking);
            }
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(HWater());
        }

        if ((Input.GetKeyDown(KeyCode.Q)))
        {
            StartCoroutine(Cross());
            UseCross();
        }

        if ((Input.GetKeyDown(KeyCode.R)))
        {
            StartCoroutine(Script());
        }
    }

    public void OnAttack()
    {
        isAttacking = true;
        attackArea.SetActive(isAttacking);
    }

    public void Move(InputAction.CallbackContext context)
    {

        if (context.canceled)
        {
            animator.SetBool("isWalking", false);
            animator.SetBool("isAttacking", false);
            animator.SetBool("isThrowing", false);
            animator.SetBool("isCross", false);
            animator.SetFloat("LastInputX", moveInput.x);
            animator.SetFloat("LastInputY", moveInput.y);
        }

        moveInput = context.ReadValue<Vector2>();
        animator.SetFloat("InputX", moveInput.x);
        animator.SetFloat("InputY", moveInput.y);
    }

    void AimAtMouse()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 dir = mousePos - AttackPoint.position;

        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            if (dir.x > 0)
                AttackPoint.localPosition = new Vector3(0.1f, 0f, 0f);   // RIGHT
            else
                AttackPoint.localPosition = new Vector3(-0.1f, 0f, 0f);  // LEFT
        }
        else
        {
            if (dir.y > 0)
                AttackPoint.localPosition = new Vector3(0f, 0.1f, 0f);   // UP
            else
                AttackPoint.localPosition = new Vector3(0f, -0.1f, 0f);  // DOWN
        }
    }

    [Range(0, 100)]
    public int faith = 100;

    public float playerSpeed = 5f;
    public bool defenseActive = false;
    public int defenseHits = 0;
    public bool speedActive = false;
    public bool attackBuffActive = false;

    bool bibleOnCooldown = false;

    public void UseBible()
    {
        if (bibleOnCooldown) return;

        float duration = 0f;
        float cooldown = 0f;

        if (faith >= 100)
        {
            duration = 8f;
            cooldown = 12f;
        }
        else if (faith >= 75)
        {
            duration = 4.5f;
            cooldown = 15f;
        }
        else if (faith >= 50)
        {
            duration = 3f;
            cooldown = 20f;
        }
        else if (faith >= 25)
        {
            duration = 2f;
            cooldown = 25f;
        }
        else return;

        StartCoroutine(BibleBuff(duration, cooldown));
    }


    public float crossDuration = 0.8f;
    public float crossCooldown = 15f;
    bool crossActive = false;
    bool crossOnCooldown = false;

    public void UseCross()
    {
        if (crossOnCooldown) return;
        StartCoroutine(CrossWindow());
    }

    IEnumerator CrossWindow()
    {
        crossActive = true;
        yield return new WaitForSeconds(crossDuration);
        crossActive = false;
        crossOnCooldown = true;
        yield return new WaitForSeconds(crossCooldown);
        crossOnCooldown = false;
    }

    public bool TryParry(GameObject enemy)
    {
        if (!crossActive) return false;

        Rigidbody2D rb = enemy.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            Vector2 dir = (enemy.transform.position - transform.position).normalized;
            rb.AddForce(dir * 8f, ForceMode2D.Impulse);
        }

        Debug.Log("Parry successful");
        return true;
    }


    public int holyWaterUses = 2;
    public float holyWaterCooldown = 45f;
    public float holyWaterDamage = 4f;

    public GameObject holyWaterPrefab;
    public Transform throwPoint;

    public void UseHolyWater()
    {
        if (holyWaterUses <= 0) 
        {
            animator.SetBool("isThrowing", false);
            return;
        }

        if (holyWaterOnCooldown)
        {
            animator.SetBool("isThrowing", false);
            return;
        }

        holyWaterUses--;
        StartCoroutine(HolyWaterCooldown());

        GameObject bottle = Instantiate(holyWaterPrefab, throwPoint.position, Quaternion.identity);
        Rigidbody2D rb = bottle.GetComponent<Rigidbody2D>();

        Vector2 direction = Camera.main.ScreenToWorldPoint(Input.mousePosition) - throwPoint.position;
        rb.AddForce(direction.normalized * throwForce, ForceMode2D.Impulse);

        Debug.Log("Holy Water thrown");
    }
    IEnumerator Attack()
    {
        animator.SetBool("isAttacking", true);
        OnAttack();

        yield return new WaitForSeconds(0.5f);
        animator.SetBool("isAttacking", false);
    }

    IEnumerator HWater()
    {
        animator.SetBool("isThrowing", true);
        UseHolyWater();

        yield return new WaitForSeconds(0.5f);
        animator.SetBool("isThrowing", false);

    }
    IEnumerator Cross()
    {
        animator.SetBool("isCross", true);
        UseHolyWater();

        yield return new WaitForSeconds(0.5f);
        animator.SetBool("isCross", false);

    }

    IEnumerator Script()
    {
        animator.SetBool("isScript", true);
        UseHolyWater();

        yield return new WaitForSeconds(0.5f);
        animator.SetBool("isScript", false);

    }

    IEnumerator HolyWaterCooldown()
    {
        holyWaterOnCooldown = true;
        yield return new WaitForSeconds(holyWaterCooldown);
        holyWaterOnCooldown = false;
    }

    IEnumerator BibleBuff(float duration, float cooldown)
    {
        bibleOnCooldown = true;

        if (faith >= 30)
        {
            defenseActive = true;
            defenseHits = 3;
        }

        if (faith >= 50)
        {
            speedActive = true;
            playerSpeed *= 2;
        }

        if (faith >= 75)
        {
            attackBuffActive = true;
        }

        yield return new WaitForSeconds(duration);

        defenseActive = false;
        speedActive = false;
        attackBuffActive = false;
        playerSpeed = 5f;

        yield return new WaitForSeconds(cooldown);
        bibleOnCooldown = false;
    }


    public void ResetHolyWater()
    {
        holyWaterUses = 2;
    }

    //public void HolyDamage(float damage)
    //{
    //    enemyHealth -= damage;
    //}
}
