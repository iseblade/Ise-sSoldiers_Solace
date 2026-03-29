using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class HolyFlameV2 : MonoBehaviour
{

    [SerializeField]
    private float range = 5f;
    [SerializeField]
    private float damagePerTick = 5f;
    [SerializeField]
    private float duration = 5f;
    [SerializeField]
    private LayerMask groundLayerMask;
    [SerializeField]
    private GameObject parantObject;

    private CapsuleCollider2D capsuleCollider2D;
    private Ray2D ray;
    private float spellStartTime;
    // Start is called before the first frame update
    void Start()
    {
        spellStartTime = Time.time;
        capsuleCollider2D = GetComponent<CapsuleCollider2D>();
        ray = new Ray2D(transform.position, transform.right);
        CheckRange();
        
    }

    // Update is called once per frame
    void Update()
    {
        CheckRange();
        if (Time.time - spellStartTime >= duration)
        {
            Destroy(parantObject);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("Enemy"))
        {
            Debug.Log("Damage that is done: " + damagePerTick * Time.deltaTime);
            collision.gameObject.GetComponent<EnemyHealth>().TakeDamage(damagePerTick * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("Enemy"))
        {
            Debug.Log("Damage that is done: " + damagePerTick * Time.deltaTime);
            collision.gameObject.GetComponent<EnemyHealth>().TakeDamage(damagePerTick * Time.deltaTime);
        }
    }

    private void OnParticleCollision(GameObject other)
    {
        
    }

    private void CheckRange()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, transform.right, range, groundLayerMask);
        if (hit.collider != null)
        {
            capsuleCollider2D.size = new Vector2(hit.distance, capsuleCollider2D.size.y);
            capsuleCollider2D.offset = new Vector2(hit.distance / 2, capsuleCollider2D.offset.y);
        }
        else
        {
            capsuleCollider2D.size = new Vector2(range, capsuleCollider2D.size.y);
            capsuleCollider2D.offset = new Vector2(range / 2, capsuleCollider2D.offset.y);
        }
    }
}
