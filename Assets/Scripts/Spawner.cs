using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject[] obstacles;
    public float respawnTime = 3f;

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(ObstacleSpawner());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    IEnumerator ObstacleSpawner()
    {
        while(true)
        {
            yield return new WaitForSeconds(respawnTime);
            SpawnObstacles();
        }
    }

    void SpawnObstacles()
    {
        int randomValue = Random.Range(0, obstacles.Length);
        int randomPos = Random.Range(100, 800);
        Instantiate(obstacles[randomValue], new Vector2(randomPos, transform.position.y), Quaternion.identity);
    }
}
