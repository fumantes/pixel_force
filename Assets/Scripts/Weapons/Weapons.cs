using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class Weapons : NetworkBehaviour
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
    private CameraShaking cameraShake;

    private bool isReloading;
    private float timeToShoot;
    private bool canShoot;

    private void Start()
    {
        currentAmmo = maxAmmo;
        currentMagazineAmmo = magazineAmmo;
        timeToShoot = 1 / fireRate;
        canShoot = true;
        cameraShake = Camera.main.GetComponent<CameraShaking>();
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


    // roda no servidor (chamado pelo CmdShoot do jogador que atirou)
    public void Shoot(Player atirador)
    {
        if (currentAmmo > 0 && !isReloading && canShoot)
        {
            float spreadAngle = UnityEngine.Random.Range(-bulletSpread, bulletSpread);
            Quaternion desvio = Quaternion.Euler(0f, 0f, spreadAngle);
            Quaternion bulletAngle = gun.transform.rotation * desvio;
            bulletInst = Instantiate(bullet, bulletSpawnPoint.position, bulletAngle);

            bulletInst.InitializeBulletStats(damage, atirador);
            if (cameraShake != null)
            {
                cameraShake.Shake();
            }
            CursorManager.Instance.SetActiveCursorType(CursorManager.CursorType.Shooting);
            NetworkServer.Spawn(bulletInst.gameObject);
            HandleGunAmmo();
            StartCoroutine(ShootCooldown());
        }
    }
    public void Reload()
    {
        int reloadNeeded = maxAmmo - currentAmmo;
        if (!isReloading && currentMagazineAmmo > 0 && currentAmmo < maxAmmo)
        {
            StartCoroutine(ReloadingWait());
            int reloadAmount = Mathf.Min(reloadNeeded, currentMagazineAmmo);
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

    public void fillMagazineAmmo()
    {
        currentMagazineAmmo = magazineAmmo;
    }
}

