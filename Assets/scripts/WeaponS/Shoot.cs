using UnityEngine;

public class Shoot : MonoBehaviour
{
    public GameObject bullet;
    public bool isAttack;
    public float delay;
    private float attackTimer;
    public Transform shootPos;
    public WeaponSwitch CheckWeapon;
    public int WeaponID;
    public SpriteRenderer ReloadIndicator;
    public Color RedColor, GreenColor;
    void Start()
    {
        
    }

    void Update()
    {
        attackTimer += Time.deltaTime;
        if (CheckWeapon.SearchedWeapon == WeaponID)
        {            
            if (Input.GetButton("Fire1") && !isAttack)
            {
                ShootBullet();
            }
        }
        if (attackTimer >= delay)
        {
            isAttack = false;
        }

        if(isAttack){
            ReloadIndicator.GetComponent<SpriteRenderer>().color = RedColor;
        }else{
            ReloadIndicator.GetComponent<SpriteRenderer>().color = GreenColor;
        }
    }

    void ShootBullet()
    {
        attackTimer = 0f;
        isAttack = true;

        Instantiate(bullet, shootPos.position, shootPos.rotation);
    }
}
