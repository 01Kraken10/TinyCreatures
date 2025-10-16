using UnityEngine;

public class EnemyShoot : MonoBehaviour
{
    public float ShootTime;
    private float ShootTimer;
    public GameObject Bullet;
    public Transform ShootPos;
    public ParticleSystem ShootFire;
    public Transform Player;
    public float MinDistance;
    void Start()
    {
        Player = GameObject.Find("Player").transform;
    }
    void Update()
    {
        if (Vector2.Distance(Player.position, transform.position) <= MinDistance){
            if(Time.time >= ShootTimer + Random.Range(0, 1.5f)){
                Shoot();
                ShootTimer = Time.time + ShootTime;
            }
        }
    }
    void Shoot(){
        ShootFire.Play();
        Instantiate(Bullet, ShootPos.position, ShootPos.rotation);
    }
}
