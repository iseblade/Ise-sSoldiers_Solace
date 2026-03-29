using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HammerSwing : MonoBehaviour
{
    [SerializeField]
    private float damage = 10f;
    [SerializeField]
    private GameObject player;
    [SerializeField]
    private BoxCollider2D boxCollider2D;
    [SerializeField]
    private GameObject armBais;
    
    private List<Collider2D> enemiesHit = new List<Collider2D>();
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartHammerAttack()
    {
        armBais.GetComponent<Animator>().applyRootMotion = false;
        //animator.applyRootMotion = false;
        enemiesHit = new List<Collider2D>();
        boxCollider2D.enabled = true;
    }

    public void DisableHitbox()
    {
        boxCollider2D.enabled = false;
    }

    public void StopHammerAttack()
    {
        armBais.GetComponent<Animator>().applyRootMotion = true;
        player.GetComponent<PlayerAttack>().IsNotAttacking = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && !enemiesHit.Contains(collision))
        {
            enemiesHit.Add(collision);
            collision.gameObject.GetComponent<EnemyHealth>().TakeDamage(damage);
        }
    }
}
