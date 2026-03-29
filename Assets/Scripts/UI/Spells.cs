using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Spells : MonoBehaviour
{
    public SpellCooldown Spell1;
    public SpellCooldown Spell2;
    public SpellCooldown Spell3;
    public SpellCooldown Spell4;

    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            Spell1.UseSpell();
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            Spell2.UseSpell();
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            Spell3.UseSpell();
        }

        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            Spell4.UseSpell();
        }
    }
}

