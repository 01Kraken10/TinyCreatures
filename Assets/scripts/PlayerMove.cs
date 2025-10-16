
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float speed;
    float speedX, speedY;
    public Rigidbody2D rb;
    public AudioSource MoveSound;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        speedX = Input.GetAxisRaw("Horizontal");
        speedY = Input.GetAxisRaw("Vertical");

        rb.velocity = new Vector2(speedX, speedY) * speed;

        if(rb.velocity != Vector2.zero)
        {
            MoveSound.volume = 1;
        }else{
            Invoke("StopSound", 0.1f);
        }
    }
    void StopSound(){
            MoveSound.volume = 0;
    }
}
