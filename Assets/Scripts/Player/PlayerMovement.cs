using System.Collections;
using UnityEngine;
using Mirror;
using UnityEngine.Assemblies;
using UnityEngine.InputSystem;

public class PlayerMovement : NetworkBehaviour
{

    public SpriteRenderer sprite;
    private Vector2 moveInput;
    private Rigidbody2D body;
    private Animator animator;
    private PlayerInput playerInput;
    private TouchingDirections touchingDirections;
    private CapsuleCollider2D collider;

    private Vector2 standingSize;
    private Vector2 standingOffset;

    private Vector2 crouchingSize = new Vector2(0.7f, 0.1f);
    private Vector2 crouchingOffset = new Vector2(0f, -0.04f);

    //intensidade dos movimentos
    [Header("move Stats")]
    [SerializeField] private float jumpForce = 6f;
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float crounchingSpeed = 2f;
    [SerializeField] private float runSpeed = 6f;
    [SerializeField] private float wallSlideSpeed = 0.7f;
    [SerializeField] private float currentSpeed;

    public bool isMoving = false;
    public bool isRunning = false;
    public bool isCrouching = false;
    public bool isFacingRight = true;
    private bool isJumping = false;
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
        collider = GetComponent<CapsuleCollider2D>();
        playerInput = GetComponent<PlayerInput>();

        standingSize = collider.size;
        standingOffset = collider.offset;
    }
    public override void OnStartLocalPlayer()
    {
        base.OnStartLocalPlayer();
        playerInput.enabled = true;
    }
    void Update()
    {
        if (!isLocalPlayer) return;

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
        if (!isLocalPlayer) return;

        moveInput = value.Get<Vector2>();

        isMoving = moveInput != Vector2.zero;

        animator.SetBool("isMoving", isMoving);

        //setFacingDirection(moveInput);
    }

    void OnSprint(InputValue value)
    {
        if (!isLocalPlayer) return;
        if (value.isPressed && !touchingDirections.IsOnWall && touchingDirections.IsGrounded && !isCrouching)
        {
            isRunning = true;
            currentSpeed = runSpeed;
        }
        else if (!value.isPressed && !touchingDirections.IsOnWall && touchingDirections.IsGrounded && !isCrouching)
        {
            isRunning = false;
            currentSpeed = walkSpeed;
        }
        animator.SetBool("isRunning", isRunning);
    }

    void OnJump(InputValue value) {
        if (!isLocalPlayer) return;
        if (value.isPressed && touchingDirections.IsGrounded && !isCrouching)
        {
            animator.SetTrigger("jump");
            body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);
        }
    }

    void OnCrouch(InputValue value)
    {
        if (!isLocalPlayer) return;
        if (value.isPressed && touchingDirections.IsGrounded && !isRunning)
        {
            currentSpeed = crounchingSpeed;
            isCrouching = true;

            collider.size = crouchingSize;
            collider.offset = crouchingOffset;
        }
        else if (!value.isPressed && touchingDirections.IsGrounded && !isRunning)
        {
            currentSpeed = walkSpeed;
            isCrouching = false;

            collider.size = standingSize; 
            collider.offset = standingOffset;
        }
        animator.SetBool("isCrouching", isCrouching);
    }
    public void setFacingDirection(bool facingLeft)
    {
        sprite.flipX = facingLeft;
    }

    // Boost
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
