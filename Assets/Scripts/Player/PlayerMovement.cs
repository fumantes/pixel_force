using UnityEngine;
using UnityEngine.Assemblies;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Vector2 moveInput;
    private Rigidbody2D body;
    private Animator animator;

    //intensidade dos movimentos
    private float jumpForce = 6f;
    private float walkSpeed = 3f;
    private float runSpeed = 6f;
    private float currentSpeed;


    public bool isMoving = false;
    public bool isRunning = false;
    private bool isFacingRight = true;
    private bool isJumping = false;
    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        currentSpeed = walkSpeed;
    }

    void Update()
    {
        body.linearVelocity = new Vector2(moveInput.x * currentSpeed, body.linearVelocity.y);
    }

    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();

        isMoving = moveInput != Vector2.zero;

        animator.SetBool("isMoving", isMoving);

        setFacingDirection(moveInput);
    }

    void OnSprint(InputValue value)
    {
        if (value.isPressed)
        {
            isRunning = true;
            currentSpeed = runSpeed;
        }
        else{ 
            isRunning = false;
            currentSpeed = walkSpeed;
        }
        animator.SetBool("isRunning", isRunning);
    }

    void setFacingDirection(Vector2 moveInput)
    {

        if (moveInput.x > 0 && !isFacingRight)
        {
            transform.localScale *= new Vector2(-1, 1);
            isFacingRight = true;
        }
        else if (moveInput.x < 0 && isFacingRight) {
            transform.localScale *= new Vector2(-1, 1);
            isFacingRight = false;
        }
    }

}
