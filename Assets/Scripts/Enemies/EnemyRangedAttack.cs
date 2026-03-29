using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyRangedAttack : MonoBehaviour
{
    [SerializeField]
    private GameObject projectilePrefeb;

    [SerializeField]
    private float TimeBetweenShots = 2f;

    //Transforms
    private Transform player;
    [SerializeField]
    private Transform projectileSpawnPoint;

    private bool isShooting;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        isShooting = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(!isShooting)
            StartCoroutine(Shoot());
    }

    IEnumerator Shoot()
    {
        isShooting = true;

        //Calculate rotation from spawn to player point
        Vector2 direction = player.position - projectileSpawnPoint.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 180f;
        Quaternion rotation = Quaternion.Euler(new Vector3(0, 0, angle));

        Instantiate(projectilePrefeb, projectileSpawnPoint.position, rotation);
        yield return new WaitForSeconds(TimeBetweenShots);

        isShooting = false;
    }
}
