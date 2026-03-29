using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HiddenRoomBtn : MonoBehaviour
{
    public float moveSpeed;
    public bool isTriggered;

    public float xvalue;
    public float xvalue2;


    private void Update()
    {
        if (isTriggered)
        {
            transform.position = Vector2.MoveTowards(transform.position, new Vector2(xvalue2, transform.position.y), moveSpeed * Time.deltaTime);
        }
        else
        {
            
            transform.position = Vector2.MoveTowards(transform.position, new Vector2(xvalue, transform.position.y), moveSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isTriggered = true;
        }
    }

}
