using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{

    public float damage = 1;
    public enum WeaponType {Melee, HWater, HCross, HScriptures}
    public WeaponType weaponType;

    public Vector2 Pointerposition { get; set; }

    private void Update()
    {
        transform.right = (Pointerposition - (Vector2)transform.position).normalized;   
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        EnemyAI enemy = collision.GetComponent<EnemyAI>();

        if(enemy != null)
        {
            enemy.TakeDamage(damage);
            if(weaponType == WeaponType.HWater)
            {
                Destroy(gameObject);
            }
        }
    }
    
}
