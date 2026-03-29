using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Explosion : MonoBehaviour
{
    [SerializeField]
    private float explosionDuration = 1f;
    [SerializeField]
    private float fadeDuration = 0.5f;
    [SerializeField]
    private Light2D light2D;

    private float explosionStartTimer = 0f;
    private float fadeStartTimer = 0f;
    // Start is called before the first frame update
    void Start()
    {
        explosionStartTimer = Time.time;
        fadeStartTimer = Time.time + explosionDuration - fadeDuration;
    }

    // Update is called once per frame
    void Update()
    {
        if(Time.time - explosionStartTimer >= explosionDuration)
        {
            Destroy(gameObject);
        }
    }

    private void FixedUpdate()
    {
        
        if(Time.time - fadeStartTimer >= 0f)
        {
            float alpha = 1f - (Time.time - fadeStartTimer) / fadeDuration ;
            //float alpha = fadeDuration / (Time.time + fadeStartTimer);
            Debug.Log(alpha);
            GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, alpha);
            light2D.intensity = alpha;
        }
    }
    
    public void DamageEnemy(float explosionRadius, float damage)
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, explosionRadius / transform.localScale.x);
        Debug.Log("Hit " + colliders.Length + " enemies");
        foreach (Collider2D collider in colliders)
        {
            Debug.Log("Hit " + collider.gameObject.name);
            if (collider.gameObject.CompareTag("Enemy"))
            {
                collider.gameObject.GetComponent<EnemyHealth>().TakeDamage(damage);
            }
        }
    }
}
