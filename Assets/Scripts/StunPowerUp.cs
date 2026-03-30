using UnityEngine;
using System.Collections;
public class StunPowerUp : MonoBehaviour
{   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(StunEnnemies());
            {
                GetComponent<MeshRenderer>().enabled = false;
                GetComponent<Collider>().enabled = false;
            }
        }
    }

    IEnumerator StunEnnemies()
    {   
        Enemy[] enemies = Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        
        foreach (Enemy e in enemies)
        {
            e.isStunned = true;
        }
        
        yield return new WaitForSeconds(5f);
        
        foreach (Enemy e in enemies)
        {
            if (e != null) e.isStunned = false;
        }

        Destroy(gameObject);
        
    }
}
