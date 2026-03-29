using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField]
    private float projectileSpeed = 5f;
    [SerializeField]
    private float destroyTime = 5f;
    [SerializeField]
    private float damageAmount = 25f;

    [SerializeField]
    private bool canBeStuck;

    private Rigidbody2D rb;
    private bool hasCollided;

    // Start is called before the first frame update
    void Start()
    {
        hasCollided = false;

        rb = GetComponent<Rigidbody2D>();
        rb.velocity = transform.right * projectileSpeed * -1;
    }

    private void Update()
    {
        if(hasCollided && canBeStuck)
        {
            StartCoroutine(DestroyAfterGivenTime());
        }
    }

    IEnumerator DestroyAfterGivenTime()
    {
        yield return new WaitForSeconds(destroyTime);
        Destroy(this.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!hasCollided && canBeStuck)
        {
            Debug.Log("Hit");
            rb.velocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;

            transform.parent = collision.transform;

            //Turn off collision
            transform.GetComponent<BoxCollider2D>().enabled = false;    

            hasCollided = true;
        }
        else if(!hasCollided && !canBeStuck)
        {
            Destroy(this.gameObject);
        }

        if(collision.gameObject.tag == "Player")
        {
            collision.gameObject.GetComponent<PlayerHealth>().DamagePlayer(damageAmount);
        }
    }
}
