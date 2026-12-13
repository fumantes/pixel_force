using System.Collections;
using UnityEngine;
using UnityEngine.Assemblies;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public SpriteRenderer sprite;
    private Vector2 moveInput;
    private Rigidbody2D body;
    private Animator animator;
    private TouchingDirections touchingDirections;

    //intensidade dos movimentos
    [Header("move Stats")]
    [SerializeField] private float jumpForce = 6f;
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float runSpeed = 6f;
    [SerializeField] private float wallSlideSpeed = 0.7f;
    [SerializeField] private float currentSpeed;

    public bool isMoving = false;
    public bool isRunning = false;
<<<<<<< HEAD
    public bool isFacingRight = true;
    private bool isJumping = false;
=======
>>>>>>> 7c5295628004f0243a8a44f904fcbb1bcdaeee53
    public bool isBoosted = false;
    private const int BOOST_TIME = 8;

    void Start()
    {
        currentSpeed = walkSpeed;
    }
    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        touchingDirections = GetComponent<TouchingDirections>();
    }
    void Update()
    {
        float velocidadeY = body.linearVelocity.y;

        if (touchingDirections.IsOnWall && !touchingDirections.IsGrounded && velocidadeY < -wallSlideSpeed)
        {
            velocidadeY = -wallSlideSpeed;
        }
        body.linearVelocity = new Vector2(moveInput.x * currentSpeed, velocidadeY);

        animator.SetFloat("yVelocity", body.linearVelocity.y);
    }

    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();

        isMoving = moveInput != Vector2.zero;

        animator.SetBool("isMoving", isMoving);


        //setFacingDirection(moveInput);
    }

    void OnSprint(InputValue value)
    {
        if (value.isPressed && !touchingDirections.IsOnWall && touchingDirections.IsGrounded)
        {
            isRunning = true;
            currentSpeed = runSpeed;
        }
        else if (!value.isPressed && !touchingDirections.IsOnWall && touchingDirections.IsGrounded)
        {
            isRunning = false;
            currentSpeed = walkSpeed;
        }
        animator.SetBool("isRunning", isRunning);
    }

    void OnJump(InputValue value) { 
        if (value.isPressed && touchingDirections.IsGrounded)
        {
            animator.SetTrigger("jump");
            body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);
        }
    
<<<<<<< HEAD
    // Boost
=======
    }
    public void setFacingDirection(bool facingLeft)
    {
        sprite.flipX = facingLeft;
    }

>>>>>>> 7c5295628004f0243a8a44f904fcbb1bcdaeee53
    private void GiveBoost(int effect){
        walkSpeed = (walkSpeed*effect)/100;
        runSpeed = (runSpeed*effect)/100;
        jumpForce = (jumpForce*effect)/100;
        if(isRunning) currentSpeed = runSpeed;
        else currentSpeed = walkSpeed;
    }

    private void RemoveBoost(int effect){
        walkSpeed = (walkSpeed*100)/effect;
        runSpeed = (runSpeed*100)/effect;
        jumpForce = (jumpForce*100)/effect;
        if(isRunning) currentSpeed = runSpeed;
        else currentSpeed = walkSpeed;
    }

    private IEnumerator CountBoost(int effect){
        isBoosted = true;
        Debug.Log(isBoosted);
        GiveBoost(effect);
        yield return new WaitForSeconds(BOOST_TIME);
        RemoveBoost(effect);
        isBoosted = false;
        Debug.Log(isBoosted);
    }

    public void pickMoveBoost(int effect){
        StartCoroutine(CountBoost(effect));
    }
}
