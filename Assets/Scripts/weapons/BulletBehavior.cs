using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletBehavior : MonoBehaviour
{   
    [Header("Genral bullet stats")]
    [SerializeField] private float normalBulletSpeed = 15f;
    [SerializeField] private float destroyTime = 3f;
    [SerializeField] private LayerMask whatDestroysBullet;
    [SerializeField] private float physicsBulletSpeed = 17.5f;
    [SerializeField] private float physicsBulletGravity = 3f;

    [SerializeField] public float normalBulletDamage = 1f;
    [SerializeField] public float physicsBulletDamage = 10f;
    private Rigidbody2D rb;

    private float damage;

    public enum BulletType
    {
        Normal,
        Physics,
    }

    public BulletType bulletType;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        SetDestroyTime();

        SetRBStats();

        //InitializeBulletStats();
    }
    private void FixedUpdate()
    {
        if(bulletType == BulletType.Physics)
        {
            transform.right = rb.linearVelocity;
        }
    }

    public void InitializeBulletStats(float dmg)
    {
        if(bulletType == BulletType.Normal)
        {
            SetStraightVelocity();
            //damage = normalBulletDamage;
        }
        else if(bulletType == BulletType.Physics)
        {
            SetPhysicsVelocity();
            //damage = physicsBulletDamage;

        }
        damage = dmg

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if((whatDestroysBullet.value & (1<< collision.gameObject.layer)) > 0)
        {
            IDamageable iDamageable = collision.gameObject.GetComponent<IDamageable>();
            if(iDamageable != null)
            {
                iDamageable.Damage(damage);
            }

            Destroy(gameObject);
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
        Destroy(gameObject, destroyTime);
    }

    private void SetRBStats()
    {
        if(bulletType == BulletType.Normal)
        {
            rb.gravityScale = 0f;
        }
        else if(bulletType == BulletType.Physics)
        {
            rb.gravityScale = physicsBulletGravity;
        }
    }
}
