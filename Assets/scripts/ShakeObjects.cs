using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShakeObjects : MonoBehaviour
{
    public Vector2 startingPos;
    public float speed = 1.0f; // How fast it shakes
    public float amount = 1.0f;
    public Transform Parent;

    void Awake()
    {
        startingPos = new Vector2(transform.position.x, transform.position.y);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float xShake = startingPos.x + Mathf.Sin(Time.time * speed) * amount;
        float yShake = startingPos.y + Mathf.Sin(Time.time * speed) * amount;

        // Update position
        transform.position = new Vector3(xShake, yShake, transform.position.z);
    }
}
