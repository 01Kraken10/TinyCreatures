using UnityEngine;

public class Shield : MonoBehaviour
{
    public WeaponSwitch CheckWeapon;
    public int WeaponID;
    public GameObject ShieldActivate;

    void Update()
    {
        if (CheckWeapon.SearchedWeapon == WeaponID)
        {
            ShieldActivate.SetActive(true);
        }else{
            ShieldActivate.SetActive(false);
        }
    }
}
