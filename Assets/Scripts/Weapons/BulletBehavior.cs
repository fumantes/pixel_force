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
    private int damage;      // só usado no servidor
    private Player atirador; // só existe no servidor: quem atirou
    private bool destruida;

    public enum BulletType
    {
        Normal,
        Physics,
    }

    public BulletType bulletType;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        SetRBStats();
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        // o servidor controla o tempo de vida; NetworkServer.Destroy avisa todos os clientes
        Invoke(nameof(SetDestroyTime), destroyTime);
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        // no host a velocidade já foi definida em InitializeBulletStats.
        // nos clientes a bala chega com a posição/rotação do disparo e voa sozinha (não tem NetworkTransform)
        if (!isServer) SetVelocity();
    }

    private void FixedUpdate()
    {
        if (bulletType == BulletType.Physics)
        {
            transform.right = rb.linearVelocity;
        }
    }

    // chamado no servidor, antes do NetworkServer.Spawn
    public void InitializeBulletStats(int dmg, Player dono)
    {
        damage = dmg;
        atirador = dono;
        SetVelocity();
    }

    private void SetVelocity()
    {
        if (bulletType == BulletType.Normal)
        {
            SetStraightVelocity();
        }
        else if (bulletType == BulletType.Physics)
        {
            SetPhysicsVelocity();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // colisão e dano só no servidor; os clientes só recebem a destruição pela rede
        if (!isServer || destruida) return;

        // não acerta quem atirou
        if (atirador != null && collision.transform.IsChildOf(atirador.transform)) return;

        if ((whatDestroysBullet.value & (1 << collision.gameObject.layer)) > 0)
        {
            bool acertou = false;
            Player alvo = collision.GetComponent<Player>();
            if (alvo != null)
            {
                alvo.ReceberDano(damage, atirador); // o abate vai pra quem atirou
                acertou = true;
            }
            else
            {
                IDamageable iDamageable = collision.gameObject.GetComponent<IDamageable>();
                if (iDamageable != null)
                {
                    iDamageable.Damage(damage);
                    acertou = true;
                }
            }

            // cursor de acerto só na tela de quem atirou
            if (acertou && atirador != null && atirador.connectionToClient != null)
            {
                TargetAcertou(atirador.connectionToClient);
            }

            SetDestroyTime();
        }
    }

    [TargetRpc]
    private void TargetAcertou(NetworkConnectionToClient conn)
    {
        CursorManager.Instance.SetActiveCursorType(CursorManager.CursorType.Hit);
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
        if (destruida) return;
        destruida = true;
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
