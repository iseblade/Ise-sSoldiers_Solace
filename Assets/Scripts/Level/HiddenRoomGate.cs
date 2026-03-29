using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class HiddenRoomGate : MonoBehaviour
{
    public HiddenRoomBtn TriggerBtn;

    public float moveSpeed;

    public float yvalue;
    public float yvalue2;

    private void Update()
    {
        if (TriggerBtn.isTriggered)
        {        
            transform.position = Vector2.MoveTowards(transform.position, new Vector2(transform.position.x, yvalue2), moveSpeed * Time.deltaTime);
        }
        else
        {
            transform.position = Vector2.MoveTowards(transform.position, new Vector2(transform.position.x, yvalue), moveSpeed * Time.deltaTime);
        }
        
    }


}
