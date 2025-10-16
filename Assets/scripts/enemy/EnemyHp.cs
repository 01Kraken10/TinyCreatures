using UnityEngine;

public class EnemyHp : MonoBehaviour
{
    public float CurrentHp;
    public float MaxHp;
    public GameObject DieParticle, BloodParticles, BloodOfFloor;
    Animator anim;
    public Points pointManager;
    void Start()
    {
        anim = GetComponent<Animator>();
        pointManager = GameObject.Find("PointsManager").GetComponent<Points>();
    }
    public void TakeDamageEnemy(float damage)
    {
        anim.SetTrigger("Auch");
        pointManager.PointsCounter += MaxHp;
        CurrentHp -= damage;
        if(CurrentHp <= 0){
            Instantiate(DieParticle, transform.position, Quaternion.identity);
            Instantiate(BloodParticles, transform.position, Quaternion.identity);
            Instantiate(BloodOfFloor, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
