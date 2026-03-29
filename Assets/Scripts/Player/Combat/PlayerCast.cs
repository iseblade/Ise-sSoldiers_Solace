using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCast : MonoBehaviour
{
    [SerializeField]
    private GameObject arm;
    [SerializeField]
    private Transform castPoint;
    [SerializeField]
    private List<GameObject> spells;

    // Start is called before the first frame update
    void Start()
    {
        spells[0].GetComponent<Spell>().LastCast = Time.time - spells[0].GetComponent<Spell>().GetCooldown();
        spells[1].GetComponent<Spell>().LastCast = Time.time - spells[1].GetComponent<Spell>().GetCooldown();
        //    spells[2].GetComponent<Spell>().LastCast = Time.time - spells[2].GetComponent<Spell>().GetCooldown();
        //    spells[3].GetComponent<Spell>().LastCast = Time.time - spells[3].GetComponent<Spell>().GetCooldown();
    }

    // Update is called once per frame
    void Update()
    {

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        arm.transform.right = mousePos - (Vector2)arm.transform.position;
        if (arm.transform.right.x < 0)
        {
            arm.transform.rotation = Quaternion.Euler(arm.transform.rotation.eulerAngles.x - 180, 0, arm.transform.rotation.eulerAngles.z * -1);
        }

        if (GetComponent<PlayerAttack>().IsNotAttacking)
        {
            castSpell();
        }
        
    }

    private void castSpell()
    {
        
        if (Input.GetAxis("Spell1") == 1 && Time.time - spells[0].GetComponent<Spell>().LastCast > spells[0].GetComponent<Spell>().GetCooldown())
        {
            Debug.Log("Spell 1");
            GameObject newProjectile = Instantiate(spells[0], castPoint.position, castPoint.rotation);
            //newProjectile.GetComponent<HammerToss>().SetRotation(Camera.main.ScreenToWorldPoint(Input.mousePosition).x > transform.position.x);
            //newProjectile.GetComponent<Rigidbody2D>().velocity = arm.transform.right * spells[0].GetComponent<Spell>().GetSpeed();
            spells[0].GetComponent<Spell>().LastCast = Time.time;
            newProjectile.GetComponent<Spell>().Cast();
        }
        else if (Input.GetAxis("Spell2") == 1 && Time.time - spells[1].GetComponent<Spell>().LastCast > spells[1].GetComponent<Spell>().GetCooldown())
        {
            GameObject newProjectile = Instantiate(spells[1], castPoint.position, castPoint.rotation);
            //newProjectile.transform.parent = castPoint;
            //newProjectile.GetComponent<Rigidbody2D>().velocity = arm.transform.right * spells[1].GetComponent<Spell>().GetSpeed();
            spells[1].GetComponent<Spell>().LastCast = Time.time;
            newProjectile.GetComponent<Spell>().Cast();
            Debug.Log("Spell 2 cooldown " + spells[1].GetComponent<Spell>().GetCooldown());
        }
        //else if (Input.GetAxis("Spell3") == 1 && Time.time - spells[2].GetComponent<Spell>().LastCast > spells[2].GetComponent<Spell>().GetCooldown())
        //{
        //    GameObject newProjectile = Instantiate(spells[2], castPoint.position, castPoint.rotation);
        //    newProjectile.GetComponent<Rigidbody2D>().velocity = arm.transform.right * spells[2].GetComponent<Spell>().GetSpeed();
        //    spells[2].GetComponent<Spell>().LastCast = Time.time;
        //}
        //else if (Input.GetAxis("Spell4") == 1 && Time.time - spells[0].GetComponent<Spell>().LastCast > spells[3].GetComponent<Spell>().GetCooldown())
        //{
        //    GameObject newProjectile = Instantiate(spells[3], castPoint.position, castPoint.rotation);
        //    newProjectile.GetComponent<HammerToss>().SetRotation(Camera.main.ScreenToWorldPoint(Input.mousePosition).x > transform.position.x);
        //    newProjectile.GetComponent<Rigidbody2D>().velocity = arm.transform.right * spells[3].GetComponent<Spell>().GetSpeed();
        //    spells[3].GetComponent<Spell>().LastCast = Time.time;
        //}
    }
}
