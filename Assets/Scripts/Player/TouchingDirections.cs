using UnityEngine;
using System.Collections.Generic;
using Mirror;

public class TouchingDirections : NetworkBehaviour
{
    public ContactFilter2D groundFilter, wallFilter;
    CapsuleCollider2D touchingCol;
    Animator animator;

    private List<RaycastHit2D> groundHits = new List<RaycastHit2D>();
    private List<RaycastHit2D> leftWallHits = new List<RaycastHit2D>();
    private List<RaycastHit2D> rightWallHits = new List<RaycastHit2D>();

    public float groundDistance = 0.05f;
    public float wallDistance = 0.05f;

    public bool _isGrounded = false;
    public bool _isOnWall = false;

    public int WallOppositeDirection { get; private set; } = 0;

    public bool IsGrounded
    {
        get => _isGrounded;
        private set
        {
            _isGrounded = value;
            animator.SetBool("isGrounded", value);
        }
    }

    public bool IsOnWall
    {
        get => _isOnWall;
        private set
        {
            _isOnWall = value;
            animator.SetBool("isOnWall", value);
        }
    }

    void Start()
    {
        touchingCol = GetComponent<CapsuleCollider2D>();
        animator = GetComponent<Animator>();

        groundFilter.SetLayerMask(LayerMask.GetMask("Ground"));
        wallFilter.SetLayerMask(LayerMask.GetMask("Wall"));
    }

    void FixedUpdate()
    {
        if (!isLocalPlayer) return;

        IsGrounded = touchingCol.Cast(Vector2.down, groundFilter, groundHits, groundDistance) > 0;

        bool hitLeft = touchingCol.Cast(Vector2.left, wallFilter, leftWallHits, wallDistance) > 0;
        bool hitRight = touchingCol.Cast(Vector2.right, wallFilter, rightWallHits, wallDistance) > 0;

        IsOnWall = hitLeft || hitRight;

        if (hitLeft)
            WallOppositeDirection = 1;
        else if (hitRight)
            WallOppositeDirection = -1;
        else
            WallOppositeDirection = 0;
    }
}