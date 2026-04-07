using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 5f;
    //[SerializeField] private InputActionReference pointerPosition;
    private Animator animator;
    public Rigidbody2D rb;
    public Vector2 moveInput;
    //private Vector2 pointerInput;
    private bool playingFootsteps = false;
    public float footstepSpeed = 0.5f;

    public Transform PlayerAim;
    bool isWalking = false;
    public AAttackScript attack;

    //private Weapon playerAim;

    //private void Awake()
    //{
    //    playerAim = GetComponentInChildren<Weapon>();
    //}

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }
    void Update()
    {
        if (PauseController.isGamePaused)
        {
            rb.velocity = Vector2.zero;
            animator.SetBool("isWalking", false);
            StopFootsteps();
            return;
        }

        rb.velocity = moveInput * movementSpeed;
        animator.SetBool("isWalking", rb.velocity.magnitude > 0);

        if (rb.velocity.magnitude > 0 && !playingFootsteps)
        {
            StartFootsteps();
        }
        else if (rb.velocity.magnitude == 0)
        {
            StopFootsteps();
        }
    }

    public void FixedUpdate()
    {
        if(isWalking)
        {
            Vector3 vector3 = Vector3.left * moveInput.x + Vector3.down * moveInput.y;
            PlayerAim.rotation = Quaternion.LookRotation(Vector3.forward, vector3);
        }
    }

    public void Move(InputAction.CallbackContext context)
    {

        if (context.canceled)
        {
            animator.SetBool("isWalking", false);
            animator.SetFloat("LastInputX", moveInput.x);
            animator.SetFloat("LastInputY", moveInput.y);
        }

        moveInput = context.ReadValue<Vector2>();
        animator.SetFloat("InputX", moveInput.x);
        animator.SetFloat("InputY", moveInput.y);
    }
    void StartFootsteps()
    {
        Debug.Log("startfootstep");
        playingFootsteps = true;
        InvokeRepeating(nameof(PlayFootstep), 0f, footstepSpeed);
    }

    void StopFootsteps()
    {
        Debug.Log("footstepstop");
        playingFootsteps = false;
        CancelInvoke(nameof(PlayFootstep));
    }

    void PlayFootstep()
    {
        Debug.Log("footstepCalled" + Time.time);
        SoundEffectManager.Play("FootStep");
    }

}

