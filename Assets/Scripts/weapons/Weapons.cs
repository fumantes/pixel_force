using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public class Weapons : MonoBehaviour
{

    private GameObject bulletInst;
    [SerializeField] private GameObject gun;
    [SerializeField] private Transform bulletSpawnPoint;// serializar a distancia do eixo da arma

    [Header("Weapon Stats")]
    [SerializeField] private int maxAmmo;
    [SerializeField] private int fireRate;
    [SerializeField] private float damage;
    [SerializeField] private float reloadTime;
    [SerializeField] private float apread;

    public BulletBehavior bullet;
    private WeaponType weapon;

    private int currentAmmo;
    private bool isReloading;

    private void Start()
    {
        currentAmmo = maxAmmo;
    }

    private void SetWeaponType()
    {
        if(weapon == WeaponType.pistol)
        {
            bulletInst.InitializeBulletStats(1);  
        }
        else if(weapon == WeaponType.fuzil)
        {
            bulletInst.InitializeBulletStats(10);
        }
    }

    public void Shoot()
    {
        if(currentAmmo > 0)
        {
            bulletInst = Instantiate(bullet, bulletSpawnPoint.position, gun.transform.rotation);
            HandleGunAmmo();
        }
        
    }

    private void HandleGunAmmo()
    {
        currentAmmo = currentAmmo -1;
    }
}
