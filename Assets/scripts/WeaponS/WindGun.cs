using UnityEngine;

public class WindGun : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.GetComponent<Rigidbody2D>() != null)
        {
            other.GetComponent<Rigidbody2D>().AddForce((other.transform.position - transform.position) * 1000);
        }
    }
}
