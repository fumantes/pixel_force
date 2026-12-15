using UnityEngine;

[CreateAssetMenu(fileName = "GranadaCollectEffect",
                 menuName = "Effects/GranadaCollectEffect")]
public class GranadaCollect : CollectibleEffect
{
    public override bool Collect(GameObject outro, int effect){
        outro.gameObject.GetComponent<Player>().colectGranada(effect);
        return true;
    }
}
