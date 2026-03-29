using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public int enemiesToKill;
    public int enemiesAliveInArena;
    public int amountOfEnemiesToToBeAlive;

    public List<GameObject> enemiesAlive;
    public List<GameObject> enemiesToSpawnGround;
    public List<GameObject> enemiesToSpawnAir;

    public List<GameObject> spawnPointsGround;
    public List<GameObject> spawnPointsAir;

    // Start is called before the first frame update
    void Start()
    {
        enemiesAliveInArena = enemiesAlive.Count; 
    }

    // Update is called once per frame
    void Update()
    {
        bool arenaActive = GameObject.Find("Entrance").GetComponent<ArenaEntrance>().arenaActive;

        int countDeadEnemies = 0;
        if (enemiesToKill <= 0)
        {
            arenaActive = false;
            if (enemiesAliveInArena == 0)
            {
                GameObject.Find("Entrance").GetComponent<ArenaEntrance>().arenaActive = false;
            }  
        }
        else
        {
            foreach (var item in enemiesAlive)
            {
                if (item == null)
                {
                    countDeadEnemies++;
                }
            }
        }
        

        enemiesToKill = enemiesToKill - countDeadEnemies;

        enemiesAlive = enemiesAlive.Where(item => item != null).ToList();

        enemiesAliveInArena = enemiesAlive.Count;     

        if (arenaActive && enemiesToKill != 0)
        {
           
            if (enemiesAliveInArena < amountOfEnemiesToToBeAlive)
            {

                int enemyType = Random.Range(1, 3);

                if (enemyType == 1)
                {
                    SpawnEnemy(spawnPointsGround, enemiesToSpawnGround);
                }
                else if (enemyType == 2)
                {
                    SpawnEnemy(spawnPointsAir, enemiesToSpawnAir);
                }
            }


        }
    }

    private void SpawnEnemy(List<GameObject> spawnPoints, List<GameObject> enemies)
    {
       

        List<GameObject> validSpawnPoints = new List<GameObject>();

        foreach (var item in spawnPoints)
        {
            float dist = item.transform.position.x - GameObject.FindGameObjectWithTag("Player").transform.position.x;

            if (dist > 13.5 || dist < -13.5)
            {
                validSpawnPoints.Add(item);

            }
        }


        int randEnemie = Random.Range(0, enemies.Count);
        
        
        GameObject enemieToSpawn = enemies[randEnemie];

        int rand = Random.Range(0, validSpawnPoints.Count);
        GameObject spawnPointToSpawn = validSpawnPoints[rand];

        GameObject enemie = (GameObject)Instantiate(enemieToSpawn, spawnPointToSpawn.transform.position, Quaternion.identity);

        enemiesAlive.Add(enemie);

    }

   

}
