using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rocket : MonoBehaviour
{
    public float attackRange = 1.0f; // Range of the slash attack
    public LayerMask enemyLayer; // Layer to detect enemies
    public Transform ColliderPosition;
    public float Damage;
    private Collider2D[] hitTargets;
    public GameObject BoomEffect;
    public ShakeCamera shake;
    void Start()
    {
        shake = GameObject.Find("Virtual Camera").GetComponent<ShakeCamera>();
    }
    void Update()
    {
        hitTargets = Physics2D.OverlapCircleAll(ColliderPosition.position, attackRange, enemyLayer);
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(ColliderPosition.position, attackRange);
    }
    void OnDestroy()
    {

        foreach (Collider2D target in hitTargets)
        {
            shake.Shaking(1.5f, 0.5f);
            Instantiate(BoomEffect, transform.position, Quaternion.identity);
            if (target.GetComponent<EnemyHp>() != null)
            {
                target.GetComponent<EnemyHp>().TakeDamageEnemy(Damage);
            }
            if (target.GetComponent<HouseDestroy>() != null)
            {
                target.GetComponent<HouseDestroy>().TakeDamageHouse(Damage);
            }
            if(target.GetComponent<PlayerHp>() != null)
            {
                target.GetComponent<PlayerHp>().TakeDamagePlayer(Damage);
            }
        }
    }
}
