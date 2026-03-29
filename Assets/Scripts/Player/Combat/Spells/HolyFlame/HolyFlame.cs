using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class HolyFlame : MonoBehaviour
{
    [SerializeField]
    private ParticleSystem _particleSystem;
    //[SerializeField]
    //private GameObject gameObject;
    [SerializeField]
    private string tag = "Enemy";
    [SerializeField]
    private LayerMask layerMask;
    //[SerializeField]
    //private int damageTicks = 5;
    //[SerializeField]
    //private float damage = 1f;
    //[SerializeField]
    //private float particleTrigerRadius = 2f;

    private float holyFlameStartTimer = 0f;
    private float holyFlameDuration = 5f;

    // Start is called before the first frame update
    void Start()
    {
        var allColliderGameObjects = GameObject.FindGameObjectsWithTag(tag);

        int index = 0;

        foreach (var colliderGameObject in allColliderGameObjects)
        {
            var col = colliderGameObject.GetComponent<Collider2D>();
            if (col == null)
            {
                Debug.LogWarning("No Collider2D found on " + colliderGameObject.name + ". Skipping.");
            }
            else
            {
                _particleSystem.trigger.SetCollider(index, col);
                index++;
           
            }
        }

        holyFlameStartTimer = Time.time;
        holyFlameDuration = GetComponent<ParticleSystem>().main.duration;

    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time - holyFlameStartTimer >= holyFlameDuration)
        {
            Destroy(gameObject);
        }
        //Debug.Log(_particleSystem.SetTriggerParticles(ParticleSystemTriggerEventType, ));
    }

    private void OnParticleCollision(GameObject other)
    {
        Debug.Log("Particle Collision");
    }

    private void OnParticleTrigger()
    {
        //List<ParticleSystem.Particle> enter = new List<ParticleSystem.Particle>();

        //int numEnter = _particleSystem.GetTriggerParticles(ParticleSystemTriggerEventType.Enter, enter);

        //if (collision.GetComponent<EnemyDamageOverTime>() != null)
        //{
        //    Debug.Log("Particle Trigger");
        //    collision.GetComponent<EnemyDamageOverTime>().AddDoTData(new EnemyDoTData(damageTicks, damage));
        //}

        List<ParticleSystem.Particle> enteredParticles = new List<ParticleSystem.Particle>();
        int enterCount = _particleSystem.GetTriggerParticles(ParticleSystemTriggerEventType.Enter, enteredParticles);
        
        

        foreach (ParticleSystem.Particle particle in enteredParticles)
        {
            //Debug.Log("Velosity is: " + particle.velocity);
            //Debug.Log("Position is: " + particle.position);



            //GameObject[] enemys = GameObject.FindGameObjectsWithTag("Enemy");
            Physics2D.OverlapCircleAll(new Vector2(particle.position.x, particle.position.y), 5f);
            Collider2D[] collider = Physics2D.OverlapCircleAll(new Vector2(particle.position.x, particle.position.y), 5f, layerMask);


            for (int i = 0; i < collider.Length; i++)
            {
                //Collider2D collider = enemys[i].GetComponent<Collider2D>();
                //collider.bounds.Expand(particleTrigerRadius);
                //collider.bounds.size;

                float particleTrigerRadius = GetComponentInParent<HolyFlameSpellDTO>().GetParticleTrigerRadius();
                
                //Bounds bounds = new Bounds(collider.bounds.center, new Vector3(collider.bounds.size.x + particleTrigerRadius, collider.bounds.size.y + particleTrigerRadius, collider.bounds.size.z + particleTrigerRadius));
                Bounds bounds = new Bounds(collider[i].bounds.center, new Vector3(collider[i].bounds.size.x + particleTrigerRadius, collider[i].bounds.size.y + particleTrigerRadius, collider[i].bounds.size.z + particleTrigerRadius));
                //Debug.Log(bounds);
                //Debug.Log(bounds.Contains(particle.position));
                if (bounds.Contains(particle.position))
                {
                    Debug.Log("Particle Trigger " + collider[i].name);
                    collider[i].GetComponent<EnemyDamageOverTime>().AddDoTData(new EnemyDoTData(GetComponentInParent<HolyFlameSpellDTO>().GetDamageTicks(), GetComponentInParent<HolyFlameSpellDTO>().GetDamage(), GetComponentInParent<HolyFlameSpellDTO>().GetDamageTickInterval()));
                }
            }
        }
        _particleSystem.SetTriggerParticles(ParticleSystemTriggerEventType.Enter, enteredParticles);
    }
}
