using System.Collections;
using System.Collections.Generic;
using Unity.Burst.Intrinsics;
using UnityEngine;

public class HammerTossSpellDTO : Spell
{
    override public void Cast()
    {
        GetComponent<HammerToss>().SetRotation(Camera.main.ScreenToWorldPoint(Input.mousePosition).x > transform.position.x);
        GetComponent<Rigidbody2D>().velocity = GameObject.Find("Player/Body/ArmBase").transform.right * speed;
    }
}
