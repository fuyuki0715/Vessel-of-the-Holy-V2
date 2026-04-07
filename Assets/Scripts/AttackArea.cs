using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackArea : MonoBehaviour
{
    public float damage = 1;

    private void OnTriggerEnter2D(Collider2D collider)
    {
       if(collider.GetComponent<EnemyAI>() != null)
        {
            EnemyAI health = collider.GetComponent<EnemyAI>();
            health.TakeDamage(damage);
        }
    }
}
