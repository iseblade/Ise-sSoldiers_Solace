using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDoTData
{
    public int TickTimer { get; set; }
    public float TickDamage { get; set; }
    public float TickDamageInterval { get; set; }

    public EnemyDoTData(int tickTimer, float tickDamage, float tickDamageInterval)
    {
        TickTimer = tickTimer;
        TickDamage = tickDamage;
        TickDamageInterval = tickDamageInterval;
    }
}
