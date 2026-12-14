using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public class Collectible : MonoBehaviour
{
    public CollectibleObj collectibleConfig;
    private string id; // ID 1xx arma, 2xx boost
    private int effect;

    private SpriteRenderer spriteRenderer; 
    private BoxCollider2D boxCollider;

    void Awake(){
        spriteRenderer = GetComponent<SpriteRenderer>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        id = collectibleConfig.id;
        spriteRenderer.sprite = collectibleConfig.icon;
        effect = collectibleConfig.effect;

        if (!string.IsNullOrEmpty(collectibleConfig.itemTag))
        {
            gameObject.tag = collectibleConfig.itemTag;
        }

        boxCollider.isTrigger = collectibleConfig.isTrigger;
        if (spriteRenderer.sprite != null)
        {
            boxCollider.size = spriteRenderer.sprite.bounds.size;
            boxCollider.offset = spriteRenderer.sprite.bounds.center;
        }
    }


    private void OnTriggerEnter2D(Collider2D outro){
        
        if (outro.gameObject.CompareTag("Player")){
            if(collectibleConfig.autopick){
                    if (collectibleConfig.effect_func.Collect(
                        outro.gameObject,
                        collectibleConfig.effect))
                    {
                        Destroy(gameObject);
                    }
            } 
        }
    }
}
