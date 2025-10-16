using UnityEngine;

public class DeleteParticles : MonoBehaviour
{
    public float DieTime;
    void Start()
    {
        DieTime = Time.time + DieTime;
    }
    void Update()
    {
        if(Time.time >= DieTime)
        {
            Destroy(gameObject);
        }
    }
}
