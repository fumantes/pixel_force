using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletBehavior : NetworkBehaviour
{
    [Header("Genral bullet stats")]
    [SerializeField] private float normalBulletSpeed = 15f;
    [SerializeField] private float destroyTime = 3f;
    [SerializeField] private LayerMask whatDestroysBullet;
    [SerializeField] private float physicsBulletSpeed = 17.5f;
    [SerializeField] private float physicsBulletGravity = 3f;

    private Rigidbody2D rb;
    private int damage;

    public enum BulletType
    {
        Normal,
        Physics,
    }

    public BulletType bulletType;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        SetDestroyTime();

        SetRBStats();

        //InitializeBulletStats();
    }
    private void FixedUpdate()
    {
        if (bulletType == BulletType.Physics)
        {
            transform.right = rb.linearVelocity;
        }
    }

    public void InitializeBulletStats(int dmg)
    {
        if (bulletType == BulletType.Normal)
        {
            SetStraightVelocity();
            //damage = normalBulletDamage;
        }
        else if (bulletType == BulletType.Physics)
        {
            SetPhysicsVelocity();
            //damage = physicsBulletDamage;

        }
        damage = dmg;

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        NetworkIdentity quem = collision.GetComponent<NetworkIdentity>();
        if (quem != null && quem.isLocalPlayer) return;
        if (quem != null && quem.isLocalPlayer) return;
        if ((whatDestroysBullet.value & (1 << collision.gameObject.layer)) > 0)
        {
            IDamageable iDamageable = collision.gameObject.GetComponent<IDamageable>();
            if (iDamageable != null)
            {
                iDamageable.Damage(damage);
                CursorManager.Instance.SetActiveCursorType(CursorManager.CursorType.Hit);
            }

            NetworkServer.Destroy(gameObject);
        }
    }

    private void SetStraightVelocity()
    {
        rb.linearVelocity = transform.right * normalBulletSpeed;
    }

    private void SetPhysicsVelocity()
    {
        rb.linearVelocity = transform.right * physicsBulletSpeed;
    }

    private void SetDestroyTime()
    {
        NetworkServer.Destroy(gameObject);
    }

    private void SetRBStats()
    {
        if (bulletType == BulletType.Normal)
        {
            rb.gravityScale = 0f;
        }
        else if (bulletType == BulletType.Physics)
        {
            rb.gravityScale = physicsBulletGravity;
        }
    }
}
