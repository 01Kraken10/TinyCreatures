using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArmagedonBuff : MonoBehaviour
{

    public Vector2 attackRange;
    public LayerMask enemyLayer;
    public Transform ColliderPosition;
    public int Damage;
    private Collider2D[] hitEnemies;
    public GameObject BigBoomEffect;
    public ShakeCamera shake;
    public Points pointManager;
    public float price;
    void Update()
    {
        hitEnemies = Physics2D.OverlapBoxAll(ColliderPosition.position, attackRange, enemyLayer);
    }
    public void BigBoom(){
        if (pointManager.PointsCounter >= price)
        {
            pointManager.PointsCounter-=price;
            Instantiate(BigBoomEffect, ColliderPosition.position, Quaternion.identity);
            foreach (Collider2D enemy in hitEnemies)
            {
                if (enemy.GetComponent<EnemyHp>() != null)
                {
                    enemy.GetComponent<EnemyHp>().TakeDamageEnemy(Damage);
                }
                if (enemy.GetComponent<HouseDestroy>() != null)
                {
                    enemy.GetComponent<HouseDestroy>().TakeDamageHouse(Damage);
                }
            }
            shake.Shaking(3f, 5f);
        }
    }
}
