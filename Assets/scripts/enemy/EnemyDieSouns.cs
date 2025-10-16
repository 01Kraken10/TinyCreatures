using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDieSouns : MonoBehaviour
{
    public AudioSource[] Sources;
    void Start()
    {
        int SourceIndex = Random.Range(0, 3);
        Sources[SourceIndex].Play();
    }
}
