using UnityEngine;

[CreateAssetMenu(fileName = "ColeteEffect",
                 menuName = "Effects/ColeteEffect")]
public class Colete : CollectibleEffect
{
    public override bool Collect(GameObject outro, int effect){
        Player player = outro.GetComponent<Player>();

        if (Player.ARMMAX <= player.getArmadura()) return false;
        player.setArmadura(effect);
        return true;
    }
}