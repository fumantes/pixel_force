using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class PlayerWeaponInventory : MonoBehaviour
{
    //cada arma vai ter um weapon holder
    [SerializeField] private Transform weaponHolder;

    private Weapons[] slots = new Weapons[2];
    private int currentSlot = 0;
    private Weapons nearbyWeapon;

    public Weapons WeaponOnHand
    {
        get
        {
            return slots[currentSlot];
        }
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

    void Update()
    {
        HandleInput();
    }

    private void HandleInput()
    {
        if (Keyboard.current.eKey.isPressed)
        {
            if (nearbyWeapon == null)
            {
                return;
            }
            PickUp(nearbyWeapon);
        }
        if (Keyboard.current.tKey.isPressed)
        {
            DropItem(slots[currentSlot]);
        }

    }

    private void OnPrevious()
    {
        //ajeitar isso aqui que a variavel ta sendo atribuida duas vezes
        currentSlot++;
        currentSlot = currentSlot % slots.Length;
        SelectSlot(currentSlot);
    }

    private void DropItem(Weapons weapon)
    {
        if (slots[currentSlot] != null)
        {
            weapon.transform.SetParent(null);

            weapon.transform.SetParent(null);
            if (weapon.TryGetComponent<Rigidbody2D>(out Rigidbody2D rb))
            {
                rb.simulated = true;

            }

            slots[currentSlot] = null;
        }
    }

    private void PickUp(Weapons weapon)
    {

        int slotVazio = -1;

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null)
            {
                slotVazio = i;
                break;
            }
        }

        if (slotVazio == -1) // mão cheia
        {
            //return;
            DropItem(slots[currentSlot]);
            slotVazio = currentSlot;

        }


        slots[slotVazio] = weapon; // adiciona arma no slot

        if (weapon.TryGetComponent<Rigidbody2D>(out Rigidbody2D rb))
        {
            rb.simulated = false;   // sem gravidade, sem colisão sólida e sem o trigger da PickupArea
        }

        weapon.transform.SetParent(weaponHolder, false); //o que eh esse false?
        weapon.transform.localPosition = Vector3.zero;
        weapon.transform.localRotation = Quaternion.identity;
        // weapon.transform.localScale = Vector3.one;

        // weapon.GetComponent<Collider2D>().enabled = false;

        nearbyWeapon = null;

        Debug.Log("Pegou " + weapon.name + " no slot " + slotVazio);
        SelectSlot(slotVazio);
    }

    private void SelectSlot(int index)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null)
            {
                slots[i].gameObject.SetActive(i == index);
            }
        }

        currentSlot = index;
    }

    public void pickAmmo(){
        Weapons atWeapon = slots[currentSlot];
        atWeapon.fillMagazineAmmo();
    }
}
