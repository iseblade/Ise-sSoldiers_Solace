using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HolyFlameSpellDTO : Spell
{
    [SerializeField]
    private float holyFlameDuration = 5f;
    [SerializeField]
    private int damageTicks = 5;
    [SerializeField]
    private float damageTickInterval = 1f;
    [SerializeField]
    private float particleTrigerRadius = 2f;
    
    // Start is called before the first frame update
    override public void Cast()
    {
        Debug.Log("Holy Flame Cast");
        transform.parent = GameObject.Find("Player/Body/ArmBase/CastArm/CastPoint").transform;
    }

    public float GetHolyFlameDuration()
    {
        return holyFlameDuration;
    }

    public int GetDamageTicks()
    {
        return damageTicks;
    }

    public float GetDamageTickInterval()
    {
        return damageTickInterval;
    }

    public float GetParticleTrigerRadius()
    {
        return particleTrigerRadius;
    }
}
