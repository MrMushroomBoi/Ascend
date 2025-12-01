using UnityEngine;

public class SpawnEnemy : MonoBehaviour
{
    [SerializeField]
    private GameObject Enemy;

    //Spawner timers
    [SerializeField]
    private float spawnTimeMax;
    [SerializeField]
    private float spawnTimeMin;

    [SerializeField]private float spawnTime;

    private float timer;

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;


        if (timer >= spawnTime){
            spawnTime = Random.Range(spawnTimeMin, spawnTimeMax);

            SpawnEnemys();
            timer = 0;
        }
        
        
    }

    private void SpawnEnemys()
    {
        Instantiate(Enemy, gameObject.transform.position, Quaternion.identity);
    }
}
