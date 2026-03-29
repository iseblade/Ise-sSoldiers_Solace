using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HammerAttackConector : MonoBehaviour
{
    [SerializeField]
    private HammerSwing hammerSwing;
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
        hammerSwing.StartHammerAttack();
    }

    public void DisableHitbox()
    {
        hammerSwing.DisableHitbox();
    }

    public void StopHammerAttack()
    {
        hammerSwing.StopHammerAttack();
    }
}
