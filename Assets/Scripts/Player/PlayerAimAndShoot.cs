using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
using UnityEngine.InputSystem;

public class PlayerAimAndShoot : NetworkBehaviour
{
    [SyncVar(hook = nameof(AoMudarMira))]
    private float mira;
    private float ultimaMiraEnviada;
    private PlayerWeaponInventory weapon;
    [SerializeField] private GameObject gun; //sprite
    private PlayerMovement mv;
    private Player player;
    private TouchingDirections touchingDirections;

    private Vector2 worldPosition;
    private Vector2 direction;
    private float angle;

    // granadas
    private float tempoInicio;
    private bool grenadePress = false;
    public Granadas granadaPrefab;
    private Granadas granadaIns;

    private void Update()
    {
        if (!isLocalPlayer) return;
        HandleGunRotation();
        HandleGunShooting();
        // HandleAim();
    }

    private void FixedUpdate()
    {

    }

    private void Awake()
    {
        weapon = GetComponent<PlayerWeaponInventory>();
        mv = GetComponent<PlayerMovement>();
        player = GetComponent<Player>();
        touchingDirections = GetComponent<TouchingDirections>();
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        if (!isLocalPlayer) AplicarMira(mira);
    }

    private void HandleGunRotation()
    {
        //rotate the gun towards the mouse position
        worldPosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        direction = (worldPosition - (Vector2)gun.transform.position).normalized;
        gun.transform.right = direction;

        //flip the gun when it reaches a 90 degree threshold
        angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        Vector3 localScale = new Vector3(1f, 1f, 1f);
        if (angle > 90 || angle < -90)
        {
            localScale.y = -1f;

        }
        else
        {
            localScale.y = 1f;
        }

        gun.transform.localScale = localScale;

        // envia a mira para o servidor só quando mudou mais de 1 grau
        if (Mathf.Abs(Mathf.DeltaAngle(ultimaMiraEnviada, angle)) > 1f)
        {
            ultimaMiraEnviada = angle;
            CmdMira(angle);
        }

        // movimento do player
        if (touchingDirections != null && touchingDirections.IsOnWall && !touchingDirections.IsGrounded)
        {
            bool wallOnRight = touchingDirections.WallOppositeDirection < 0;
            mv.setFacingDirection(wallOnRight);
        }
        else
        {
            if (angle > 90 || angle < -90)
                mv.setFacingDirection(true);
            else
                mv.setFacingDirection(false);
        }
    }

    [Command]
    private void CmdMira(float novoAngulo)
    {
        mira = novoAngulo;
    }

    private void AoMudarMira(float antes, float agora)
    {
        if (isLocalPlayer) return;
        AplicarMira(agora);
    }

    private void AplicarMira(float a)
    {
        gun.transform.rotation = Quaternion.Euler(0f, 0f, a);
        gun.transform.localScale = new Vector3(1f, (a > 90 || a < -90) ? -1f : 1f, 1f);
    }

    private void HandleGunShooting()
    {
        if (weapon.WeaponOnHand != null)
        {

            if (Mouse.current.leftButton.isPressed)
            {
                CmdShoot(direction);
            }
            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                CmdReload();
            }
        }
    }

    [Command]
    private void CmdShoot(Vector2 dir)
    {
        if (weapon.WeaponOnHand == null) return;
        direction = dir.normalized; // o servidor usa a mira enviada pelo cliente
        gun.transform.right = direction;
        weapon.WeaponOnHand.Shoot(player);
    }

    [Command]
    private void CmdReload()
    {
        if (weapon.WeaponOnHand == null) return;
        weapon.WeaponOnHand.Reload();
    }

    private void OnGrenade(InputValue value)
    {
        if (value.isPressed && player.qtdArremessaveis > 0)
        {
            tempoInicio = Time.time;
            grenadePress = true;
        }
        else if (!value.isPressed && grenadePress)
        {
            float tempoPress = Time.time - tempoInicio;
            grenadePress = false;

            float lado = gun.transform.localScale.y;
            float offsetX = (mv.sprite.bounds.extents.x + 0.1f) * lado;
            Vector2 spawn = (Vector2)transform.position + new Vector2(offsetX, 0.2f);

            CmdLancarGranada(spawn, direction.normalized, tempoPress, lado);
        }
    }

    [Command]
    private void CmdLancarGranada(Vector2 spawn, Vector2 dir, float tempoPress, float lado)
    {
        if (player.qtdArremessaveis <= 0) return;

        player.qtdArremessaveis--;

        Granadas granadaIns = Instantiate(granadaPrefab, spawn, Quaternion.identity);
        NetworkServer.Spawn(granadaIns.gameObject);
        Rigidbody2D rbg = granadaIns.GetComponent<Rigidbody2D>();

        float forcaFinal = 5f + (2.5f * tempoPress);
        rbg.AddForce(dir.normalized * forcaFinal, ForceMode2D.Impulse);
        rbg.AddTorque(-1f * lado, ForceMode2D.Impulse);
    }

}