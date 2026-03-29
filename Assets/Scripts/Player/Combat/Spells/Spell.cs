using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spell : MonoBehaviour
{
    [SerializeField]
    protected float speed = 10f;
    [SerializeField]
    protected float damage = 10f;
    [SerializeField]
    protected float cooldown = 10f;

    public float LastCast { get; set; }

    // Start is called before the first frame update
    void Start()
    {
        LastCast = -cooldown;
    }

    virtual public void Cast()
    {
        Debug.Log("Spell Cast");
    }

    public float GetSpeed()
    {
        return speed;
    }

    public float GetCooldown()
    {
        return cooldown;
    }

    public float GetDamage()
    {
        return damage;
    }

}
