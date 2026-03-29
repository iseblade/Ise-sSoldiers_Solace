using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField]
    private Animator animator;

    private bool isNotAttacking = true;

    public bool IsNotAttacking { get; set; }

    // Start is called before the first frame update
    void Start()
    {
        IsNotAttacking = true;
    }

    // Update is called once per frame
    void Update()
    {

        if (IsNotAttacking)
        {
            Attack();
        }
        
    }

    private void Attack()
    {
        switch (true)
        {
            case var test when test == Input.GetMouseButtonDown(0):
                animator.SetTrigger("HammerSwing 0");
                IsNotAttacking = false;
                break;
            case var test when test == Input.GetMouseButtonDown(1):
                break;
        }
    }

    public void EnableAttack()
    {
        isNotAttacking = true;
    }
}
