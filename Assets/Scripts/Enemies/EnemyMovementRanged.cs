using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovementRanged : MonoBehaviour
{
    public float moveSpeed;
    public Transform groundCheckPos;
    public LayerMask groundLayer;

    private bool mustTurn;

    float distToPlayer = Mathf.Infinity;
    public float agroRange;
    public float attackRange;
    private bool isProvoked = false;

    private Transform player;
    private Rigidbody2D rb;

    [Header("Attack System")]
    public GameObject projectilePrefeb;
    public float TimeBetweenShots = 2f;
    public Transform projectileSpawnPoint;

    private bool isShooting;



    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        rb = GetComponent<Rigidbody2D>();

        isShooting = false;
    }

    void Update()
    {
        distToPlayer = Vector2.Distance(transform.position, player.position);
        if (isProvoked)
        {
            EngagePlayer();
        }
        else
        {
            Patrol();
            if (distToPlayer <= agroRange)
            {
                isProvoked = true;
            }
        }

    }

    void FixedUpdate()
    {
        mustTurn = !Physics2D.OverlapCircle(groundCheckPos.position, 0.2f, groundLayer);

    }

    void Patrol()
    {
        if (mustTurn)
        {
            Flip();
        }
        rb.velocity = new Vector2(moveSpeed * Time.fixedDeltaTime, rb.velocity.y);
    }

    void EngagePlayer()
    {

        //facing player
        if (player.position.x > transform.position.x && transform.localScale.x < 0
       || player.position.x < transform.position.x && transform.localScale.x > 0)
        {
            Flip();
        }
        //chasing player
        if (distToPlayer > attackRange)
        {
            ChasePlayer();
        }
        //attacking player
        if (distToPlayer <= attackRange)
        {
            AttackPlayer();
        }

    }

    void ChasePlayer()
    {
        //GetComponent<Animator>().SetTrigger("chase");
        rb.velocity = new Vector2(moveSpeed * Time.deltaTime, rb.velocity.y);
        //Debug.Log(rb.velocity);
    }

    void AttackPlayer()
    {
        rb.velocity = Vector2.zero;

        //Attack Player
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

    void Flip()
    {
        transform.localScale = new Vector2(transform.localScale.x * -1, transform.localScale.y);
        moveSpeed *= -1;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, agroRange);

    }
}
