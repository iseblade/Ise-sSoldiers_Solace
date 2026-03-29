using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyingEnemyAI : MonoBehaviour
{
    private bool mustTurn;
    public float walkspeed;
    public Transform player;

    private bool isProvoked;
    public float agroRange;
    public float attackRange;

    public Animator anim;

    float distToPlayer = Mathf.Infinity;

    private Rigidbody2D rb;

    [SerializeField] private Transform[] TurnPosition;
    public int index;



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
            if (Vector2.Distance(transform.position, TurnPosition[index].position) <= 0.05f)
            {
                index++;
                mustTurn = true;
                if (index > TurnPosition.Length - 1)
                {
                    index = 0;
                }

            }
            if (distToPlayer <= agroRange)
            {
                isProvoked = true;
            }
            anim.SetBool("isAttacking", false);
        }

    }

    public void OnTakenDamage()
    {
        isProvoked = true;
    }
    void Patrol()
    {
        if (mustTurn)
        {
            Flip();
        }
        transform.position = Vector2.MoveTowards(transform.position, TurnPosition[index].position, walkspeed * Time.deltaTime);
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
        if(distToPlayer >= attackRange)
        {
            ChasePlayer();
        }
        //attack player
        if(distToPlayer >= attackRange)
        {
            AttackPlayer();
        }
    }

    private void AttackPlayer()
    {
        //stand still
        rb.velocity = Vector2.zero;

        //play animation
        anim.SetBool("isAttacking", true);

        //retreat
    }

    void ChasePlayer()
    {
        transform.position = Vector2.MoveTowards(transform.position, player.position, walkspeed * Time.deltaTime);
    }



    void Flip()
    {
        transform.localScale = new Vector2(transform.localScale.x * -1, transform.localScale.y);
        mustTurn = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, agroRange);

    }

}
