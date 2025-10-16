using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float BullSpeed;
    public float BulletDamage;
    public float BulletLifeTime;
    public Vector2 Direction;
    public bool CollisionDestroy;
    public LayerMask CollisionLayer;
    void Update()
    {
        transform.Translate(Direction * BullSpeed * Time.deltaTime);

        BulletLifeTime -= 0.1f;

        if (BulletLifeTime <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (CollisionLayer == (CollisionLayer | (1 << collider.gameObject.layer)))
        {
            if(collider.GetComponent<PlayerHp>() != null)
            {
                collider.GetComponent<PlayerHp>().TakeDamagePlayer(BulletDamage);
            }
            if (collider.GetComponent<EnemyHp>() != null)
            {
                collider.GetComponent<EnemyHp>().TakeDamageEnemy(BulletDamage);
            }
            if (collider.GetComponent<HouseDestroy>() != null)
            {
                collider.GetComponent<HouseDestroy>().TakeDamageHouse(BulletDamage);
            }
        }
        if(CollisionDestroy){
            Destroy(gameObject);
        }
    }
}
