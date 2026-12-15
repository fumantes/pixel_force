using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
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
    [SerializeField] private int currentMagazineAmmo;
    [SerializeField] private float fireRate; //bullets per second
    [SerializeField] private int damage;
    [SerializeField] private float reloadTime;
    [SerializeField] private float bulletSpread;
    [SerializeField] private float zoom;
    [SerializeField] private int currentAmmo;

    private BulletBehavior bulletInst;
    public BulletBehavior bullet;


    private bool isReloading;
    private float timeToShoot;
    private bool canShoot;

    private void Start()
    {
        currentAmmo = maxAmmo;
        currentMagazineAmmo = magazineAmmo;
        timeToShoot = 1/fireRate;
        canShoot = true;
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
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
        if(currentAmmo > 0 && !isReloading && canShoot)
        {
            bulletInst = Instantiate(bullet, bulletSpawnPoint.position, gun.transform.rotation);
            bulletInst.InitializeBulletStats(damage);
            HandleGunAmmo();
            StartCoroutine(ShootCooldown());

            NetworkServer.Spawn(bulletInst.gameObject);
        } 
    }
    public void Reload()
    {
        int reloadNeeded = maxAmmo-currentAmmo;
        if(!isReloading && currentMagazineAmmo > 0 && currentAmmo < maxAmmo)
        {
            StartCoroutine(ReloadingWait());
            int reloadAmount = Mathf.Min(reloadNeeded,currentMagazineAmmo); 
            currentAmmo += reloadAmount;            
            currentMagazineAmmo -= reloadAmount;
        }     
    }

    //search how to do that shi using deltatime
    private IEnumerator ShootCooldown() 
    {
        canShoot = false;
        yield return new WaitForSeconds(timeToShoot);
        canShoot = true;
}
    private IEnumerator ReloadingWait()
    {
        isReloading = true;
        yield return new WaitForSeconds(reloadTime);
        isReloading = false;
    }

    private void HandleGunAmmo()
    {
        currentAmmo -= 1;
    }

    public void fillMagazineAmmo(){
        currentMagazineAmmo = magazineAmmo;
    }
}

