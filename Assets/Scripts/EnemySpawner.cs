using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject cultistPrefab;
    [SerializeField]
    private GameObject demonPrefab;

    [SerializeField]
    private float cultistInterval = 10f;
    [SerializeField]
    private float demonInterval = 3.5f;

    public int currentSpawn = 0;
    public int spawnAmnt = 15;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(spawnEnemy(cultistInterval, cultistPrefab));
        StartCoroutine(spawnEnemy(demonInterval, demonPrefab));
    }

    private IEnumerator spawnEnemy(float interval, GameObject enemy)
    {

        yield return new WaitForSeconds(interval);

        //if (currentSpawn >= spawnAmnt)
        //{
        //    yield break;
        //}

        GameObject newEnemy = Instantiate(enemy, new Vector3(Random.Range(3f, 10f), Random.Range(55f, 67f), 0), Quaternion.identity);

        /*currentSpawn++*/;
        StartCoroutine(spawnEnemy(interval, enemy));

    }
}
