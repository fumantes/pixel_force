using System.Collections;
using UnityEngine;
using Mirror;
using UnityEngine.InputSystem;

public class PlayerMovement : NetworkBehaviour
{
    public SpriteRenderer sprite;
    private Vector2 moveInput;
    private Rigidbody2D body;
    private Animator animator;
    private NetworkAnimator networkAnimator;
    private PlayerInput playerInput;
    private TouchingDirections touchingDirections;
    private CapsuleCollider2D collider;

    private Vector2 standingSize;
    private Vector2 standingOffset;

    private Vector2 crouchingSize = new Vector2(0.7f, 0.1f);
    private Vector2 crouchingOffset = new Vector2(0f, -0.04f);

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
    public bool isBoosted = false;

    [SyncVar(hook = nameof(AoMudarDirecao))]
    private bool facingLeft;

    private const int BOOST_TIME = 8;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        networkAnimator = GetComponent<NetworkAnimator>();
        sprite = GetComponent<SpriteRenderer>();
        touchingDirections = GetComponent<TouchingDirections>();
        collider = GetComponent<CapsuleCollider2D>();
        playerInput = GetComponent<PlayerInput>();

        standingSize = collider.size;
        standingOffset = collider.offset;
    }

    void Start()
    {
        currentSpeed = walkSpeed;
    }

    public override void OnStartLocalPlayer()
    {
        base.OnStartLocalPlayer();
        playerInput.enabled = true;
    }

    public override void OnStartClient()
    {
        base.OnStartClient();

        sprite.flipX = facingLeft;
        isFacingRight = !facingLeft;

        if (!isLocalPlayer)
        {
            playerInput.enabled = false;
            body.bodyType = RigidbodyType2D.Kinematic;
        }
    }

    void Update()
    {
        if (!isLocalPlayer) return;

        animator.SetFloat("yVelocity", body.linearVelocity.y);
    }

    void FixedUpdate()
    {
        if (!isLocalPlayer) return;

        float velocidadeY = body.linearVelocity.y;

        if (touchingDirections.IsOnWall &&
            !touchingDirections.IsGrounded &&
            velocidadeY < -wallSlideSpeed)
        {
            velocidadeY = -wallSlideSpeed;
        }

        body.linearVelocity = new Vector2(
            moveInput.x * currentSpeed,
            velocidadeY
        );
    }

    void OnMove(InputValue value)
    {
        if (!isLocalPlayer) return;

        moveInput = value.Get<Vector2>();

        isMoving = moveInput.x != 0;

        animator.SetBool("isMoving", isMoving);

        if (moveInput.x > 0)
            setFacingDirection(false);
        else if (moveInput.x < 0)
            setFacingDirection(true);
    }

    void OnSprint(InputValue value)
    {
        if (!isLocalPlayer) return;

        if (value.isPressed &&
            !touchingDirections.IsOnWall &&
            touchingDirections.IsGrounded &&
            !isCrouching)
        {
            isRunning = true;
            currentSpeed = runSpeed;
        }
        else if (!value.isPressed)
        {
            isRunning = false;
            currentSpeed = isCrouching ? crounchingSpeed : walkSpeed;
        }

        animator.SetBool("isRunning", isRunning);
    }

    void OnJump(InputValue value)
    {
        if (!isLocalPlayer) return;

        if (value.isPressed &&
            touchingDirections.IsGrounded &&
            !isCrouching)
        {
            networkAnimator.SetTrigger("jump");

            body.linearVelocity = new Vector2(
                body.linearVelocity.x,
                jumpForce
            );
        }
    }

    void OnCrouch(InputValue value)
    {
        if (!isLocalPlayer) return;

        if (value.isPressed &&
            touchingDirections.IsGrounded &&
            !isRunning)
        {
            currentSpeed = crounchingSpeed;
            isCrouching = true;

            collider.size = crouchingSize;
            collider.offset = crouchingOffset;
        }
        else if (!value.isPressed)
        {
            currentSpeed = isRunning ? runSpeed : walkSpeed;
            isCrouching = false;

            collider.size = standingSize;
            collider.offset = standingOffset;
        }

        animator.SetBool("isCrouching", isCrouching);
    }

    public void setFacingDirection(bool facingLeft)
    {
        sprite.flipX = facingLeft;
        isFacingRight = !facingLeft;

        if (isLocalPlayer)
            CmdMudarDirecao(facingLeft);
    }

    [Command]
    void CmdMudarDirecao(bool direcao)
    {
        facingLeft = direcao;
    }

    void AoMudarDirecao(bool anterior, bool atual)
    {
        sprite.flipX = atual;
        isFacingRight = !atual;
    }

    // Boost

    private void GiveBoost(int effect)
    {
        walkSpeed = (walkSpeed * effect) / 100f;
        runSpeed = (runSpeed * effect) / 100f;
        jumpForce = (jumpForce * effect) / 100f;

        AtualizarVelocidade();
    }

    private void RemoveBoost(int effect)
    {
        walkSpeed = (walkSpeed * 100f) / effect;
        runSpeed = (runSpeed * 100f) / effect;
        jumpForce = (jumpForce * 100f) / effect;

        AtualizarVelocidade();
    }

    private void AtualizarVelocidade()
    {
        if (isRunning)
            currentSpeed = runSpeed;
        else if (isCrouching)
            currentSpeed = crounchingSpeed;
        else
            currentSpeed = walkSpeed;
    }

    private IEnumerator CountBoost(int effect)
    {
        if (isBoosted || effect <= 0)
            yield break;

        isBoosted = true;

        GiveBoost(effect);

        yield return new WaitForSeconds(BOOST_TIME);

        RemoveBoost(effect);

        isBoosted = false;
    }

    public void pickMoveBoost(int effect)
    {
        if (!isLocalPlayer) return;

        StartCoroutine(CountBoost(effect));
    }
}