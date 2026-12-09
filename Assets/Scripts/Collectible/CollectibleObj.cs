using UnityEngine;

[CreateAssetMenu(fileName = "CollectibleObj", menuName = "BaseObj/CollectibleObj")]
public class CollectibleObj : ScriptableObject
{
    public string id;
    public bool autopick;
    public Sprite icon;
    public int effect; //funciona como parametro principal de cada coisa

    // tag
    public string itemTag = "Collectible";

    // colisões
    public bool isTrigger;
    // public Vector2 colliderSize = Vector2.one;
    // public Vector2 colliderOffset = Vector2.zero;
    
}
