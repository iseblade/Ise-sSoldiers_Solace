using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArenaEntrance : MonoBehaviour
{
    public bool arenaActive;
    public List<GameObject> fogWalls;
    // Start is called before the first frame update
    void Start()
    {
        arenaActive = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (!arenaActive)
        {
            foreach (var item in fogWalls)
            {
                item.GetComponent<BoxCollider2D>().enabled = false;
                item.GetComponentInChildren<ParticleSystem>().Stop();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "Player")
        {
            arenaActive = true;

            foreach (var item in fogWalls)
            {
                item.SetActive(true);
                item.GetComponent<BoxCollider2D>().enabled = true;

            }
            this.gameObject.GetComponent<BoxCollider2D>().enabled = false;
        }

        
    }
}
