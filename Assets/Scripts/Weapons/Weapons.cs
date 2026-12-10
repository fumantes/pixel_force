using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class Weapons : MonoBehaviour
{
    [Header("Prefab Presets")]
    [SerializeField] private GameObject gun;
    [SerializeField] private Transform bulletSpawnPoint;// serializar a distancia do eixo da arma

    [Header("Weapon Stats")]
    [SerializeField] private int maxAmmo;
    [SerializeField] private int magazineAmmo;
    [SerializeField] private int fireRate;
    [SerializeField] private float damage;
    [SerializeField] private float reloadTime;
    [SerializeField] private float bulletSpread;
    [SerializeField] private float zoom;

    private BulletBehavior bulletInst;
    public BulletBehavior bullet;
    private int currentAmmo;
    private bool isReloading;

    private void Start()
    {
        currentAmmo = maxAmmo;
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
      if(collision.tag == "Player")
      {
        PlayerWeaponInventory inventario = collision.GetComponent<PlayerWeaponInventory>();
        if (inventario != null)
            inventario.SetNearbyWeapon(this);
      }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            PlayerWeaponInventory inventario = collision.GetComponent<PlayerWeaponInventory>();
            if (inventario != null)
                inventario.ClearNearbyWeapon(this);
        }
    }

    public void Shoot()
    {
        if(currentAmmo > 0)
        {
            bulletInst = Instantiate(bullet, bulletSpawnPoint.position, gun.transform.rotation);
            bulletInst.InitializeBulletStats(damage);
            HandleGunAmmo();
        } 
    }

    private void HandleGunAmmo()
    {
        currentAmmo -= 1;
    }
}

