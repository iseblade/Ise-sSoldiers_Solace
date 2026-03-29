using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovementSoldier : MonoBehaviour
{
    public float moveSpeed;
    public Transform groundCheckPos;
    public LayerMask groundLayer;

    private bool mustTurn;

    float distToPlayer = Mathf.Infinity;
    public float agroRange;
    public float attackRange;
    private bool isProvoked = false;

    public Transform player;
    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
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
        if (distToPlayer >= attackRange)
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
       /// GetComponent<Animator>().SetTrigger("chase");
        rb.velocity = new Vector2(moveSpeed * Time.fixedDeltaTime, rb.velocity.y);
    }

    void AttackPlayer()
    {
        //code 
        rb.velocity = Vector2.zero;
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
