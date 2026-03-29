using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestParticle : MonoBehaviour
{
    [SerializeField]
    private ParticleSystem _particleSystem;
    //[SerializeField]
    //private GameObject gameObject;
    [SerializeField]
    private string tag = "Enemy";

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

        _particleSystem.trigger.SetCollider(0, gameObject.GetComponent<BoxCollider2D>());
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log(_particleSystem.SetTriggerParticles(ParticleSystemTriggerEventType, ));
    }

    private void OnParticleCollision(GameObject other)
    {
        Debug.Log("Particle Collision");
    }

    private void OnParticleTrigger()
    {
        Debug.Log("Particle Trigger");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Trigger Enter");
    }
}
