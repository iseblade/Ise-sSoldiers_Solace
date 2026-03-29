using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float enemyHealth = 100f;
    public GameObject effect;

    public float blinkTime;
    public int blinks;
    private Renderer enemyRender;

    private void Start()
    {
        enemyRender = GetComponent<SpriteRenderer>();
    }

    public void TakeDamage(float damage)
    {
        BroadcastMessage("OnTakenDamage " + damage);
        enemyHealth -= damage;
        //BlinkEnemy(blinks, blinkTime);
        if (enemyHealth <= 0)
        {
            //GameObject objecteffect = Instantiate(effect, transform.position, Quaternion.identity);
            Destroy(transform.gameObject);
           // Destroy(objecteffect, 3f);
        }
    }


    //public void BlinkEnemy(int numBlinks, float seconds)
    //{
    //    StartCoroutine(DoBlinks(numBlinks, seconds));
    //}

    //IEnumerator DoBlinks(int numBlinks, float seconds)
    //{
    //    for (int i = 0; i < numBlinks * 2; i++)
    //    {
    //        enemyRender.enabled = !enemyRender.enabled;
    //        yield return new WaitForSeconds(seconds);
    //    }
    //    enemyRender.enabled = true;
    //}

}
