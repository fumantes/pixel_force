using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAimAndShoot : MonoBehaviour
{
    private PlayerWeaponInventory weapon;
    [SerializeField] private GameObject gun; //sprite
    private PlayerMovement mv;
    private TouchingDirections touchingDirections;


    private Vector2 worldPosition;
    private Vector2 direction;
    private float angle;
    private void Update()
    {
        HandleGunRotation();
        HandleGunShooting();
        // HandleAim();
    }

    private void Awake()
    {
        weapon = GetComponent<PlayerWeaponInventory>();
        mv = GetComponent<PlayerMovement>();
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

}
