using UnityEngine;
using UnityEngine.InputSystem;
using Mirror;

public class PlayerWeaponInventory : NetworkBehaviour
{
    //cada arma vai ter um weapon holder
    [SerializeField] private Transform weaponHolder;

    // ---------- estado sincronizado ----------
    // O servidor decide e guarda aqui; todo mundo aplica, inclusive quem entra depois.
    // (Antes ia por ClientRpc, que só chega pra quem já estava conectado na hora do pickup.)
    [SyncVar(hook = nameof(AoMudarArma))] private NetworkIdentity arma0;
    [SyncVar(hook = nameof(AoMudarArma))] private NetworkIdentity arma1;
    [SyncVar(hook = nameof(AoMudarSlot))] private int currentSlot = 0;

    private const int QTD_SLOTS = 2;
    private Weapons nearbyWeapon;

    public Weapons WeaponOnHand
    {
        get
        {
            return Slot(currentSlot);
        }
    }

    private Weapons Slot(int i)
    {
        NetworkIdentity id = (i == 0) ? arma0 : arma1;
        return id != null ? id.GetComponent<Weapons>() : null;
    }

    [Server]
    private void SetSlot(int i, Weapons weapon)
    {
        NetworkIdentity id = weapon != null ? weapon.netIdentity : null;
        if (i == 0) arma0 = id;
        else arma1 = id;
    }

    public void SetNearbyWeapon(Weapons weapon)
    {
        if (!isLocalPlayer) return;
        nearbyWeapon = weapon;
    }

    public void ClearNearbyWeapon(Weapons weapon)
    {
        if (!isLocalPlayer) return;
        if (nearbyWeapon == weapon)
        {
            nearbyWeapon = null;
        }
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        if (!isServer) AplicarEstado();
    }

    // quando o jogador sai, as armas são filhas dele e seriam destruídas junto: solta antes
    public override void OnStopServer()
    {
        SoltarTodas();
    }

    public override void OnStopClient()
    {
        SoltarTodas();
    }

    void Update()
    {
        // quem entra depois pode receber o estado antes da arma existir na tela dele:
        // assim que ela aparecer, prende na mão
        if (isClient && !isServer && ArmaForaDaMao()) AplicarEstado();

        if (!isLocalPlayer) return;
        HandleInput();
    }

    private void HandleInput()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (nearbyWeapon == null)
            {
                return;
            }
            PedirPickUp(nearbyWeapon);
        }
        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            CmdDrop();
        }
    }

    private void OnPrevious()
    {
        if (!isLocalPlayer) return;
        CmdSelectSlot((currentSlot + 1) % QTD_SLOTS);
    }

    // ---------- rede: o jogador pede, o servidor valida e muda o estado ----------

    private void PedirPickUp(Weapons weapon)
    {
        NetworkIdentity id = weapon.GetComponent<NetworkIdentity>();
        if (id == null) return;
        CmdPickUp(id);
    }

    [Command]
    private void CmdPickUp(NetworkIdentity armaId)
    {
        if (armaId == null) return;
        Weapons weapon = armaId.GetComponent<Weapons>();
        if (weapon == null) return;
        if (weapon.transform.parent != null) return; // já está na mão de alguém

        int slotVazio = -1;
        for (int i = 0; i < QTD_SLOTS; i++)
        {
            if (Slot(i) == null)
            {
                slotVazio = i;
                break;
            }
        }

        if (slotVazio == -1) // mão cheia: solta a arma atual
        {
            Weapons atual = Slot(currentSlot);
            SetSlot(currentSlot, null);
            SoltarArma(atual);
            slotVazio = currentSlot;
        }

        SetSlot(slotVazio, weapon); // adiciona arma no slot
        currentSlot = slotVazio;
        AplicarEstado();

        Debug.Log("Pegou " + weapon.name + " no slot " + slotVazio);
    }

    [Command]
    private void CmdDrop()
    {
        Weapons atual = Slot(currentSlot);
        if (atual == null) return;

        SetSlot(currentSlot, null);
        SoltarArma(atual);
        AplicarEstado();
    }

    [Command]
    private void CmdSelectSlot(int index)
    {
        if (index < 0 || index >= QTD_SLOTS) return;
        currentSlot = index;
        AplicarEstado();
    }

    // ---------- hooks: rodam nos clientes quando o estado chega ----------

    private void AoMudarArma(NetworkIdentity antiga, NetworkIdentity nova)
    {
        if (isServer) return; // no servidor/host já foi aplicado no Command

        // a arma que saiu do slot volta pro chão
        if (antiga != null && antiga != arma0 && antiga != arma1)
        {
            SoltarArma(antiga.GetComponent<Weapons>());
        }
        AplicarEstado();
    }

    private void AoMudarSlot(int antigo, int novo)
    {
        if (isServer) return;
        AplicarEstado();
    }

    // ---------- aplica o estado (roda em todas as janelas) ----------

    // prende as armas dos slots na mão; só a do slot atual fica visível
    private void AplicarEstado()
    {
        for (int i = 0; i < QTD_SLOTS; i++)
        {
            Weapons weapon = Slot(i);
            if (weapon == null) continue;

            if (weapon.transform.parent != weaponHolder)
            {
                if (weapon.TryGetComponent<Rigidbody2D>(out Rigidbody2D rb))
                {
                    rb.simulated = false;   // sem gravidade, sem colisão sólida e sem o trigger da PickupArea
                }

                weapon.transform.SetParent(weaponHolder, false); // false = mantém os valores locais
                weapon.transform.localPosition = Vector3.zero;
                weapon.transform.localRotation = Quaternion.identity;
            }

            MostrarArma(weapon, i == currentSlot);

            if (nearbyWeapon == weapon) nearbyWeapon = null;
        }
    }

    private void SoltarArma(Weapons weapon)
    {
        // só solta se ainda estiver na mão deste jogador (pode já ter sido pega por outro)
        if (weapon == null || weapon.transform.parent != weaponHolder) return;

        weapon.transform.SetParent(null);
        if (weapon.TryGetComponent<Rigidbody2D>(out Rigidbody2D rb))
        {
            rb.simulated = true;
        }
        MostrarArma(weapon, true);
    }

    private void SoltarTodas()
    {
        if (weaponHolder == null) return;
        foreach (Weapons weapon in weaponHolder.GetComponentsInChildren<Weapons>(true))
        {
            SoltarArma(weapon);
        }
    }

    private bool ArmaForaDaMao()
    {
        for (int i = 0; i < QTD_SLOTS; i++)
        {
            Weapons weapon = Slot(i);
            if (weapon != null && weapon.transform.parent != weaponHolder) return true;
        }
        return false;
    }

    // esconde/mostra só o desenho da arma.
    // (desativar o GameObject faria quem entra depois nunca receber essa arma, e travaria a recarga no meio)
    private void MostrarArma(Weapons weapon, bool visivel)
    {
        foreach (Renderer r in weapon.GetComponentsInChildren<Renderer>(true))
        {
            r.enabled = visivel;
        }
    }

    public void pickAmmo()
    {
        Weapons atWeapon = WeaponOnHand;
        if (atWeapon != null) atWeapon.fillMagazineAmmo();
    }
}
