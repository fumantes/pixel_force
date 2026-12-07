using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAimAndShoot : MonoBehaviour
{
    [SerializeField] private GameObject gun;
    [SerializeField] private GameObject bullet;
    [SerializeField] private Transform bulletSpawnPoint;
    [SerializeField] private int maxAmmo = 30;
    // serializar a distancia do eixo da arma
    // rate of fire
    // dano por disparo
    // quantidade de municao
    // recarga
    // espalhamento

    // private enum WeaponType
    // {
    //     fuzil,
    //     pistol,
    // }

    // public WeaponType weapon;


    private GameObject bulletInst;

    private Vector2 worldPosition;
    private Vector2 direction;
    private float angle;

    private int currentAmmo;
    private void Start()
    {
        // SetWeaponType();
        currentAmmo = maxAmmo;
    }

    // private void SetWeaponType()
    // {
    //     if(weapon == WeaponType.pistol)
    //     {
            
    //     }
    //     else if(weapon == WeaponType.fuzil)
    //     {

    //     }
    // }
    
    private void Update()
    {
        HandleGunRotation();
        HandleGunShooting();
    }
    private void HandleGunAmmo()
    {
        currentAmmo = currentAmmo -1;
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
    }

    private void HandleGunShooting()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if(currentAmmo > 0)
            {
                bulletInst = Instantiate(bullet, bulletSpawnPoint.position, gun.transform.rotation);
                HandleGunAmmo();
            }
            
        }
    }

}