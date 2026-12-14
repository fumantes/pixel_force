using UnityEngine;

[CreateAssetMenu(fileName = "AmmoEffect",
                 menuName = "Effects/AmmoEffect")]
public class Ammo : CollectibleEffect
{
    public override bool Collect(GameObject outro, int effect){
        PlayerWeaponInventory holder = outro.GetComponent<PlayerWeaponInventory>();
        holder.pickAmmo();
        return true;
    }
}
