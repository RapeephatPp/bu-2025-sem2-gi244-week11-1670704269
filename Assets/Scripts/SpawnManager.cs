using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public Transform[] spawnPoints;
    public GameObject enemyPrefab;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
        /*InvokeRepeating(nameof (RandomSpawn), 0, 5f);

        /*StartCoroutine(Goodbye());#1#*/
    }

    IEnumerator SpawnRoutine()
    {   
        yield return new WaitForSeconds(5f);
        while (true)
        {
            RandomSpawn();
            yield return new WaitForSeconds(3f);
        }
    }

    void RandomSpawn()
    {
        var index = Random.Range(0, spawnPoints.Length);
        var spawnPoint = spawnPoints[index];
        Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
    }

    /*IEnumerator Goodbye()
    {
        while (true)
        {
            yield return new WaitForSeconds(1);
            Debug.Log("Bye " + Time.frameCount + " " + Time.time);
        }
    }
    IEnumerator Hello()
    {
        Debug.Log("Hello" + Time.frameCount);
        Debug.Log("Hello" + Time.frameCount);
        Debug.Log("Hello" + Time.frameCount);
        yield return null;
        Debug.Log("Hello" + Time.frameCount);
        yield return null;
        Debug.Log("Hello" + Time.frameCount);
    }*/

}
