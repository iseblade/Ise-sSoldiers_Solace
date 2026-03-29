using System.Collections;
using System.Collections.Generic;
using System.Net.Http.Headers;
using UnityEngine;
//using static UnityEditor.Searcher.SearcherWindow.Alignment;

public class PlayerMovement : MonoBehaviour
{
    public AudioClip footstepsAudioClip;
    public AudioClip jumpAudioClip;
    public AudioSource audioSource;

    [SerializeField]
    private Rigidbody2D rb;
    [SerializeField] 
    private Transform groundCheck;
    [SerializeField] 
    private LayerMask groundLayer;
    [SerializeField]
    private Animator anim;
    [SerializeField]
    private Transform playerBody;
    [SerializeField]
    private float speed = 1.0f;
    [SerializeField]
    private float maxSpeedMod = 0.5f;
    [SerializeField]
    private float airSpeedMod = 1.0f;
    [SerializeField]
    private float crouchSpeedMod = 0.5f;
    [SerializeField]
    private float jumpForce = 1.0f;
    [SerializeField]
    private float jumpForceMod = 1.0f;
    [SerializeField]
    private float maxJumpHoldTime = 1.0f;


    private float horizontal;
    private float vertical;
    private bool isCrouching;
    private bool isJumping;
    private bool isStillHoldingJump;
    private float jumpButtonHold;

    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        isCrouching = false;
        isJumping = false;
        isStillHoldingJump = false;
    }


    // Update is called once per frame
    void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");
        vertical = Input.GetAxisRaw("Jump");
        isCrouching = Input.GetAxis("Crouch") == 1 ? true : false;

        switch (horizontal)
        {
            case 0:
                anim.SetBool("Move", false);
                break;
            default:
                anim.SetBool("Move", true);
                audioSource.clip = footstepsAudioClip;
                if (!audioSource.isPlaying && IsGrounded())
                {
                    audioSource.Play();
                }
                break;
        }
        
        switch (isCrouching)
        {            
            case true:
                anim.SetBool("Crouch", true);
                break;
            case false:
                anim.SetBool("Crouch", false);
                break;
        }

        if (IsGrounded())
        {
            anim.SetBool("Fall", false);
        }

        CharacterSide();
        //VerticleMove();

        if(horizontal == 0 && IsGrounded() && !isJumping)
        {
            rb.velocity = new Vector2(0, rb.velocity.y);
            audioSource.Stop();
        }
    }

    private void FixedUpdate()
    {
        HorizontalMove();
        VerticleMove();
    }


    private void HorizontalMove()
    {
        float newSpeed;
        switch (IsGrounded() , isCrouching)
        {
            case (true, false):
                rb.velocity = new Vector2(horizontal * speed, rb.velocity.y);
                break;
            case (false, false):
                newSpeed = rb.velocity.x + horizontal * (speed * airSpeedMod);
                if (Mathf.Abs(newSpeed) < speed + maxSpeedMod)
                {
                    rb.velocity = new Vector2(rb.velocity.x + horizontal * (speed * airSpeedMod), rb.velocity.y);
                }
                else
                {
                    rb.velocity = new Vector2(horizontal * speed, rb.velocity.y);
                }
                break;
            case (true, true):
                rb.velocity = new Vector2(horizontal * speed * crouchSpeedMod, rb.velocity.y);
                break;
            case (false, true):
                newSpeed = rb.velocity.x + horizontal * (speed * airSpeedMod);
                if (Mathf.Abs(newSpeed) < speed + maxSpeedMod)
                {
                    rb.velocity = new Vector2(rb.velocity.x + horizontal * (speed * airSpeedMod), rb.velocity.y);
                }
                else
                {
                    rb.velocity = new Vector2(horizontal * speed, rb.velocity.y);
                }
                break;
        }

    }
    
    private void VerticleMove()
    {
        
        if (vertical == 1 && IsGrounded() && !isJumping)
        {
            isJumping = true;
            isStillHoldingJump = true;
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            jumpButtonHold = Time.time;
            anim.SetBool("Jump", true);
            anim.SetBool("Fall", false);
            audioSource.Stop();
            audioSource.PlayOneShot(jumpAudioClip);
        }
        else if (vertical == 1 && isJumping && isStillHoldingJump && Time.time - jumpButtonHold < maxJumpHoldTime)
        {
            // rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y + (jumpForce * jumpForceMod) * Time.deltaTime);
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }
        else if (vertical == 0 && isStillHoldingJump && rb.velocity.y > 0)
        {
            isStillHoldingJump = false;
        }
        else if (!IsGrounded() && isJumping && rb.velocity.y <= 0)
        {
            anim.SetBool("Jump", false);
            anim.SetBool("Fall", true);
            isJumping = false;
            isStillHoldingJump = false;
        }
        else if (IsGrounded())
        {
            anim.SetBool("Jump", false);
            anim.SetBool("Fall", false);
            isJumping = false;
            isStillHoldingJump = false;
        }

    }

    private void CharacterSide()
    {
        if (Camera.main.ScreenToWorldPoint(Input.mousePosition).x < transform.position.x)
        {
            transform.rotation = Quaternion.Euler(0, 180, 0);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
    }
}
