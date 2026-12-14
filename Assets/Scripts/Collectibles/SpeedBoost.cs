using UnityEngine;

[CreateAssetMenu(fileName = "SpeedEffect",
                 menuName = "Effects/SpeedEffect")]
public class SpeedBoost : CollectibleEffect
{
    public override bool Collect(GameObject outro, int effect){
        PlayerMovement moves = outro.gameObject.GetComponent<PlayerMovement>();
        if (moves.isBoosted) return false;
        moves.pickMoveBoost(effect);
        return true;

    }
}