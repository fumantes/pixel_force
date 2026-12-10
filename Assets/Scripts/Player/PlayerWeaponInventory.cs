using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class PlayerWeaponInventory : MonoBehaviour
{
     [SerializeField] private Transform weaponHolder;

     private Weapons[] slots = new Weapons[2];
     private int currentSlot = 0;
     private Weapons nearbyWeapon; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void SetNearbyWeapon(Weapons weapon)
    {
        nearbyWeapon = weapon;
    }

    public void ClearNearbyWeapon(Weapons weapon)
    {
        if (nearbyWeapon == weapon)
        {
            nearbyWeapon = null;
        }
    }

    void OnInteract(InputValue value)
    {
        if (nearbyWeapon == null)
        {
            return;
        }
        PickUp(nearbyWeapon);
    }

    private void PickUp(Weapons weapon)
    {
        int slotVazio = -1;

        for (int i = 0; i < slots.Length; i++)
        {
            if(slots[i] == null)
            {
                slotVazio = i;
                break;
            }
        }

        if(slotVazio == -1) // mão cheia
        {
            return;
        }

        slots[slotVazio] = weapon; // adiciona arma no slot

        weapon.transform.SetParent(weaponHolder, false);
        weapon.transform.localPosition = Vector3.zero;
        weapon.transform.localRotation = Quaternion.identity;
        weapon.transform.localScale = Vector3.one;

        weapon.GetComponent<Collider2D>().enabled = false;

        nearbyWeapon = null;

        Debug.Log("Pegou " + weapon.name + " no slot " + slotVazio);
        SelectSlot(slotVazio);
    }

    private void SelectSlot(int index)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if(slots[i] != null)
            {
                slots[i].gameObject.SetActive(i == index);
            }
        }

        currentSlot = index;
    }
}