using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Experimental.AssetDatabaseExperimental.AssetDatabaseCounters;

public class EnemyDamageOverTime : MonoBehaviour
{
    [SerializeField]
    private float burnTickInterval = 1f;

    private EnemyHealth enemyHealth;

    private List<EnemyDoTData> enemyBurnDoTData = new List<EnemyDoTData>();

    // Start is called before the first frame update
    void Start()
    {
        enemyHealth = GetComponent<EnemyHealth>();
    }

    public void AddDoTData(EnemyDoTData data)
    {
        if(enemyBurnDoTData.Count == 0)
        {
            enemyBurnDoTData.Add(data);
            StartCoroutine(HolyBurn(0));
        }
        else
        {
            enemyBurnDoTData.Add(data);
            enemyBurnDoTData.Sort((x, y) => x.TickDamage.CompareTo(y.TickDamage));
        }
        
    }

    IEnumerator HolyBurn(int i)
    {
        while(enemyBurnDoTData.Count > 0)
        {
            Debug.Log("Holy Burn: " + enemyBurnDoTData[0].TickDamage);
            enemyHealth.TakeDamage(enemyBurnDoTData[0].TickDamage);
            for (i = 0; i < enemyBurnDoTData.Count; i++)
            {
                enemyBurnDoTData[i].TickTimer--;
                if (enemyBurnDoTData[i].TickTimer <= 0)
                {
                    enemyBurnDoTData.RemoveAt(i);
                    i--;
                }
            }
            //foreach (EnemyDoTData data in enemyBurnDoTData)
            //{
                
            //}

            if (enemyBurnDoTData.Count > 0)
            {
                yield return new WaitForSeconds(enemyBurnDoTData[0].TickDamageInterval);
            }
            else
            {
                yield return new WaitForSeconds(1f);
            }
            
        }
    }
}
