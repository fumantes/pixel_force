using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public class Collectible : MonoBehaviour
{
    public CollectibleObj collectibleConfig;
    private string id; // ID 1xx arma, 2xx boost
    private bool autopick; 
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
        autopick = collectibleConfig.autopick;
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
            if(autopick){
                Player player = outro.gameObject.GetComponent<Player>();
            // switch (id[0])
            // {
            //     case '2':
                    switch(id.Substring(1)){
                        //medKit
                        case "00": 
                        // não usa se tiver no max
                            if (Player.VIDAMAX == player.getVida()) break;
                            player.curaVida(effect);
                            Destroy(gameObject);
                            Debug.Log(player.getVida());
                            break;
                            
                        // colete
                        case "01":
                            // não usa se tiver no max
                            if (Player.ARMMAX == player.getArmadura()) break;
                            player.setArmadura(effect);
                            Destroy(gameObject);
                            break;

                        case "02":
                            // ammo
                            PlayerWeaponInventory holder = outro.gameObject.GetComponent<PlayerWeaponInventory>();
                            holder.pickAmmo();
                            Destroy(gameObject);
                            break;

                        case "03":
                            // speed bonus
                            PlayerMovement moves = outro.gameObject.GetComponent<PlayerMovement>();
                            if (moves.isBoosted) break;
                            moves.pickMoveBoost(effect);
                            Destroy(gameObject);
                            break;

                        case "04":
                            player.colectGranada(effect);
                            Destroy(gameObject);
                            break;

                        default:
                            Debug.Log("Collectible não encontrado: " + id);
                            break;
                //     }
                //     break;

                // default:
                //     Debug.Log("Collectible não encontrado(id do grupo): " + id);
                //     break;
            }
            } 
        }
    }
}
