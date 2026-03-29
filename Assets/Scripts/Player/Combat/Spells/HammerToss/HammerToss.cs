using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class HammerToss : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D rb;
    [SerializeField]
    private GameObject hammer;
    [SerializeField]
    private float rotation = 10f;
    [SerializeField]
    private ParticleSystem particleSystem;
    [SerializeField]
    private GameObject trailParticles;
    [SerializeField]
    private Animator animator;
    [SerializeField]
    private float explosionRadius = 1f;
    [SerializeField]
    private GameObject explosionPrefab;

    private float explosionStartTimer = 0f;
    private float curentRotation = 0f;
    private float damage;
    private bool isExploding = false;

    // Start is called before the first frame update
    void Start()
    {
        particleSystem.Stop();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void FixedUpdate()
    {
        switch(isExploding)
        {
            case true:
                if(Time.time - explosionStartTimer >= 1f)
                {
                    Destroy(gameObject);
                }
                break;
            case false:
                transform.right = rb.velocity;
                break;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Do something to the "owning" component
        //rb.velocity = Vector2.zero;
        //rb.isKinematic = true;
        //hammer.SetActive(false);
        //trailParticles.SetActive(false);
        //Debug.Log("Hit " + other.gameObject.name);
        //particleSystem.Play();
        //isExploding = true;
        //explosionStartTimer = Time.time;
        //DamageEnemy();

        GameObject explodingObject = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        explodingObject.GetComponent<Explosion>().DamageEnemy(explosionRadius, GetComponent<Spell>().GetDamage());
        Destroy(gameObject);
    }

    private void DamageEnemy()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, explosionRadius/transform.localScale.x);
        Debug.Log("Hit " + colliders.Length + " enemies");
        foreach (Collider2D collider in colliders)
        {
            Debug.Log("Hit " + collider.gameObject.name);
            if (collider.gameObject.CompareTag("Enemy"))
            {
                collider.gameObject.GetComponent<EnemyHealth>().TakeDamage(GetComponent<Spell>().GetDamage());
            }
        }
    }

    public void SetRotation(bool right)
    {
        switch (right)
        {
            case true:
                animator.SetBool("SpinRight", true);
                transform.rotation = Quaternion.Euler(0, 0, 0);
                break;
            case false:
                animator.SetBool("SpinLeft", true);
                transform.rotation = Quaternion.Euler(0, 180, 0);
                break;
        }
    }
}
