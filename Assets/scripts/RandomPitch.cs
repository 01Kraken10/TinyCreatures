using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomPitch : MonoBehaviour
{
    public AudioSource BoomSound;
    void Awake()
    {
        BoomSound.pitch = Random.Range(0.3f, 1);
    }
}
