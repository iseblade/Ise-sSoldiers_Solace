using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SpellCooldown : MonoBehaviour
{
    public Image imageCooldown;
    //public GameObject spelCooldown;

    public Animation anim;

    private bool isCooldown = false;
    public float cooldownTime = 10.0f;
    private float cooldownTimer = 0.0f;


    // Start is called before the first frame update
    void Start()
    {
        imageCooldown.fillAmount = 0.0f;
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isCooldown)
        {
            ApplyCooldown();
        }
    }


    void ApplyCooldown()
    {
        cooldownTimer -= Time.deltaTime;

        if (cooldownTimer < 0.0f)
        {
            isCooldown = false;
            imageCooldown.fillAmount = 0.0f;
        }
        else
        {
            imageCooldown.fillAmount = cooldownTimer / cooldownTime;
        }
    }

    public void UseSpell()
    {
        if (isCooldown)
        {
            //Maybe Flash red or something

            //Debug.Log(this.gameObject.transform.GetChild(1).gameObject.GetComponent<Image>().color);
            //this.gameObject.transform.GetChild(1).gameObject.GetComponent<Image>().color = Color.red; 

            StartCoroutine(ColorBlinkMore(this.gameObject.transform.GetChild(1).gameObject, 0.1f)); //this is going to make the park[2] blink and change color for 15 times
                                                                                                     //this.gameObject.GetComponentInChildren<Image>().color = Color.red;

            anim.Play();
        
        }
        else
        {
            isCooldown = true;
            cooldownTimer = cooldownTime;
        }
    }

    IEnumerator ColorBlinkMore(GameObject park, float TimeToBlink)
    {
        
            park.GetComponent<Image>().color = new Color32(255, 41, 41, 215);
            yield return new WaitForSeconds(TimeToBlink);
            park.GetComponent<Image>().color = new Color32(41, 41, 41, 215); //or any default
         //it is going to blink for timeBlinked times
    }
}
