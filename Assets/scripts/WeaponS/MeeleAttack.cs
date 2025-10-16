using UnityEngine;

public class MeeleAttack : MonoBehaviour
{
    public Animator anim;
    public WeaponSwitch CheckWeapon;
    public int WeaponID;
    public Vector2 attackRange;
    public LayerMask enemyLayer;
    public Transform ColliderPosition;
    public int Damage;
    private Collider2D[] hitEnemies;
    public AudioSource AttackSound;

    void Update()
    {
        if (CheckWeapon.SearchedWeapon == WeaponID)
        {
            if (Input.GetButtonDown("Fire1"))
            {
                anim.SetBool("Slash", true);
            }
        }
        hitEnemies = Physics2D.OverlapBoxAll(ColliderPosition.position, attackRange, enemyLayer);
    }
    public void Slash()
    {
        AttackSound.pitch = Random.Range(0.5f, 1.2f);
        AttackSound.Play();
        anim.SetBool("Slash", false);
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
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(ColliderPosition.position, attackRange);
    }
}
