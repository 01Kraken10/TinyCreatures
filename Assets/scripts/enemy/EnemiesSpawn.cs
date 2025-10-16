using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class EnemiesSpawn : MonoBehaviour
{
    [SerializeField] float timer;
    [SerializeField] float SpawnRadius;

    [Serializable]
    class Wave
    {
        public float WaveCooldown;
        public GameObject EnemiesType;
        public int MaxEnemies, MinEnemies;
    }

    [SerializeField] private Wave[] Waves;

    private int CurrentWaveIndex;
    private Wave CurrentWave => Waves[CurrentWaveIndex];

    void Update()
    {
        timer += Time.deltaTime;
        if (CurrentWaveIndex < Waves.Length && timer >= CurrentWave.WaveCooldown)
        {
            Spawn();
            CurrentWaveIndex += 1;
            timer = 0;
        }
    }

    void Spawn()
    {
        int a = UnityEngine.Random.Range(CurrentWave.MinEnemies, CurrentWave.MaxEnemies + 1);
        for (int i = 0; i < a; i++)
        {
            Vector3 spawnPos = SpawnPoint();
            Instantiate(CurrentWave.EnemiesType, spawnPos, Quaternion.identity);
        }
    }

    private Vector2 SpawnPoint()
    {
        float randomAngle = UnityEngine.Random.Range(0f, Mathf.PI * 2);

        float spawnX = transform.position.x + SpawnRadius * Mathf.Cos(randomAngle);
        float spawnZ = transform.position.z + SpawnRadius * Mathf.Sin(randomAngle);

        Vector2 point = new Vector2(spawnX, spawnZ);

        return point;
    }
}
