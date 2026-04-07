using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;
using UnityEngine.XR;

public class EnemyAI : MonoBehaviour
{
    private Rigidbody2D rb;
    Transform player;
    private Animator anim;
    private EnemyState enemyState;
    Vector2 moveDirection;

    private bool isMoving;
    public float speed;
    public float distanceBetween = 2;
    //private int facingDirection = -1;

    private float distance;
    public float health, maxHealth = 6f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Start()
    {
        player = GameObject.Find("Player").transform;
        health = maxHealth;
        anim = GetComponent<Animator>();
        //ChangeState(EnemyState.Idle);
    }

    void Update()
    {

        distance = Vector2.Distance(transform.position, player.transform.position);
        Vector2 direction = (player.transform.position - transform.position);
        direction.Normalize();
        rb.velocity = direction * speed;

        if (distance < 4)
        {
            transform.position = Vector2.MoveTowards(this.transform.position, player.transform.position, speed * Time.deltaTime);
        }

        if (isMoving == true)
        {

        }

        //ChangeState(EnemyState.Moving);
    }

    private void FixedUpdate()
    {
        if (player)
        {
            rb.velocity = new Vector2(moveDirection.x, moveDirection.y) * speed;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if (player is null)
            {
                player = collision.transform;
            }
            isMoving = true;
        } 
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            anim.SetBool("isHurt", true);
            rb.velocity = Vector2.zero;
            isMoving = false;
        }
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        if(health <= 0)
        {
            Destroy(gameObject);
        }
    }

    //void ChangeState(EnemyState newState)
    //{
    //    if (enemyState == EnemyState.Idle)
    //    {
    //        anim.SetBool("isIdle", false);
    //    }
    //    else if (enemyState == EnemyState.Moving)
    //    {
    //        anim.SetBool("isMoving", false);
    //    }
    //    else if (enemyState == EnemyState.Hurt)
    //    {
    //        anim.SetBool("isHurt", false);
    //    }

    //    enemyState = newState;

    //    if (enemyState == EnemyState.Idle)
    //    {
    //        anim.SetBool("isIdle", true);
    //    }
    //    else if (enemyState == EnemyState.Moving)
    //    {
    //        anim.SetBool("isMoving", true);
    //    }
    //    else if (enemyState == EnemyState.Hurt)
    //    {
    //        anim.SetBool("isHurt", true);
    //    }
    //}
}

public enum EnemyState
{
    Idle,
    Moving,
    Hurt,
}
