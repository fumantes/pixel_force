using UnityEngine;

[CreateAssetMenu(fileName = "MedKitEffect",
                 menuName = "Effects/MedKitEffect")]
public class MedKit : CollectibleEffect
{
    public override bool Collect(GameObject outro, int effect){
        Player player = outro.GetComponent<Player>();
        if (Player.VIDAMAX <= player.getVida()) return false;

        player.curaVida(effect);
        return true;
    }
}
