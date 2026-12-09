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

    // [Header("Pick Up Stuff")]
    // [SerializeField] private Text pickUpText;

    // private bool pickUpAllowed;

    private BulletBehavior bulletInst;
    public BulletBehavior bullet;

    private int currentAmmo;
    private bool isReloading;

    private void Start()
    {
        // pickUpText.GameObject.SetActive(false);
        currentAmmo = maxAmmo;
    }
    // private void Update()
    // {
    //   if(pickUpAllowed && Input.GetKeyDown(KeyCode.E))
    //     PickUp();
    // }
    
    // private void OnTriggerEnter2D(Collider2D collision)
    // {
    //   if(collision.GameObject.name.Equals("Player"))
    //   {
    //     pickUpText.GameObject.SetActive(true);
    //     pickUpAllowed = true;
    //   }
    // }
    // private void OnTriggerExit2D(Collider2D collision)
    // {
    //     if (collision.GameObject.name.Equals("Player"))
    //     {
    //         pickUpText.GameObject.SetActive(false);
    //         pickUpAllowed = false;
    //     }
    // }
    // private void PickUp()
    // {
    //   Destroy(GameObject);
    // }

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
