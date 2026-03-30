using UnityEngine;
using System.Collections;
using System.Collections.Generic;


[System.Serializable]
public class WaveData 
{
    public int totalSpawnEnemies;
    public int numberOfRandomSpawnPoint;
    public float delayStart;
    public float spawnInterval;
    public int numberOfPowerUp;
}

public class Wave : MonoBehaviour
{
    public List<WaveData> waves; 
    public GameObject enemyPrefab;
    public GameObject powerUpPrefab;
    public Transform[] allSpawnPoints;

    void Start()
    {
        StartCoroutine(WaveRoutine());
    }

    IEnumerator WaveRoutine()
    {
        foreach (WaveData wave in waves)
        {
            List<Transform> selectedPoints = new List<Transform>();
            List<Transform> pool = new List<Transform>(allSpawnPoints);
            for (int i = 0; i < wave.numberOfRandomSpawnPoint; i++)
            {
                int rnd = Random.Range(0, pool.Count);
                selectedPoints.Add(pool[rnd]);
                pool.RemoveAt(rnd);
            }

            for (int i = 0; i < wave.numberOfPowerUp; i++)
            {
                Vector3 randomPos = new Vector3(Random.Range(-9, 9), 0.5f, Random.Range(-9, 9));
                Instantiate(powerUpPrefab, randomPos, Quaternion.identity);
            }

            yield return new WaitForSeconds(wave.delayStart);
            
            for (int i = 0; i < wave.totalSpawnEnemies; i++)
            {
                Transform sp = selectedPoints[Random.Range(0, selectedPoints.Count)];
                Instantiate(enemyPrefab, sp.position, Quaternion.identity);
                yield return new WaitForSeconds(wave.spawnInterval);
            }
        }
    }
}