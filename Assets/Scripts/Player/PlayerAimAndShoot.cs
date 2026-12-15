using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Mirror;

public class PlayerAimAndShoot : NetworkBehaviour
{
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
        HandleGunRotation();
        HandleGunShooting();
        // HandleAim();
    }

    private void FixedUpdate(){

    }

    private void Awake()
    {
        weapon = GetComponent<PlayerWeaponInventory>();
        mv = GetComponent<PlayerMovement>();
        player = GetComponent<Player>();
        touchingDirections = GetComponent<TouchingDirections>();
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

    private void HandleGunShooting()
    {
        if (weapon.WeaponOnHand != null)
        {

            if (Mouse.current.leftButton.isPressed)
            {
                weapon.WeaponOnHand.Shoot();
            }
            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                weapon.WeaponOnHand.Reload();
            }
        }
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

            player.qtdArremessaveis--;

            float lado = gun.transform.localScale.y;
            float offsetX = (mv.sprite.bounds.extents.x + 0.1f) * lado;
            Vector2 spawn = (Vector2)transform.position + new Vector2(offsetX, 0.2f);
            Vector2 forcaFinal = (5f + (2.5f * tempoPress))*direction.normalized;
            float torque = -1f * gun.transform.localScale.y;

            CmdLancGran(spawn, forcaFinal, torque);

        }
    }

    [Command]
    private void CmdLancGran(Vector2 spawn, Vector2 forcaFinal, float torque){

        Granadas granadaIns = Instantiate(granadaPrefab, spawn, Quaternion.identity);
        Rigidbody2D rbg = granadaIns.GetComponent<Rigidbody2D>();

        rbg.AddForce(forcaFinal, ForceMode2D.Impulse);
        rbg.AddTorque(torque, ForceMode2D.Impulse);
        NetworkServer.Spawn(granadaIns.gameObject);
    }
}
