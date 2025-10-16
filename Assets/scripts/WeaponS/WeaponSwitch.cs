using UnityEngine;

public class WeaponSwitch : MonoBehaviour
{
    public int SearchedWeapon;
    public Transform Parent;
    public float RotateSpeed;

    void Update()
    {
        if (Input.GetAxis("Mouse ScrollWheel") > 0f)
        {
            if (SearchedWeapon >= 3)
            {
                SearchedWeapon = 0;
             }
            else
            {
                SearchedWeapon++;
            }
        }
        if (Input.GetAxis("Mouse ScrollWheel") < 0f)
        {
            if (SearchedWeapon <= 0)
            {
                SearchedWeapon = 3;
            }
            else
            {
                SearchedWeapon--;
            }
        }

        Quaternion targetRotation = Quaternion.Euler(0, 0, 90 * SearchedWeapon);

        Quaternion combinedRotation = Parent.rotation * targetRotation;

        transform.rotation = Quaternion.RotateTowards(transform.rotation, combinedRotation, RotateSpeed * Time.deltaTime);
    }
}

