using UnityEngine;
using System.Collections;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class Granadas : MonoBehaviour
{
    private float tempoExplodir = 2f;   
    private const float raio = 5f;
    private const float danoBase = 100;

    public Color originalColor;
    private Color flashColor = Color.red;

    SpriteRenderer spriteRenderer;
    BoxCollider2D boxCollider;
    Rigidbody2D rigidBody;
    private Animator animator;

    void Awake(){
        spriteRenderer = GetComponent<SpriteRenderer>();
        boxCollider = GetComponent<BoxCollider2D>();
        rigidBody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        if (spriteRenderer.sprite != null)
        {
            boxCollider.size = spriteRenderer.sprite.bounds.size;
            boxCollider.offset = spriteRenderer.sprite.bounds.center;
        }
    }

    void Start(){
        originalColor = spriteRenderer.material.color;
        StartCoroutine(ContagemRegressiva());
        StartCoroutine(Piscar());
    }

   private IEnumerator Piscar()
{
    float tDecorrido = 0f;
    float tInicial = 0.4f;
    float tFinal = 0.05f;

    float t, tAtual;

    while (tDecorrido < tempoExplodir)
    {
        t = tDecorrido / tempoExplodir;
        tAtual = Mathf.Lerp(tInicial, tFinal, t * t);

        spriteRenderer.color = flashColor;
        yield return new WaitForSeconds(tAtual * 0.5f);
        tDecorrido += tAtual * 0.5f;

        spriteRenderer.color = originalColor;
        yield return new WaitForSeconds(tAtual * 0.5f);
        tDecorrido += tAtual * 0.5f;
    }

    spriteRenderer.color = flashColor;
}

    private IEnumerator ContagemRegressiva()
    {
        yield return new WaitForSeconds(tempoExplodir);
        animator.SetBool("isCounting", false);
        Explodir();
    }

    void Explodir(){

        Collider2D[] atingidos = Physics2D.OverlapCircleAll(transform.position, raio);

        int dano;
        float distancia;
        Vector2 direcao;
        Rigidbody2D alvoRb;

        Debug.Log(atingidos);

        foreach (Collider2D alvo in atingidos)
        {   
            if (alvo.gameObject == gameObject || alvo.tag == "Collectible") continue;
            // Calcular o dano
            distancia = Vector2.Distance(transform.position, alvo.transform.position)/raio;
            direcao = (alvo.transform.position - transform.position).normalized;

            // No centro toma 110% de dano, na  ponta 10%
            dano = Mathf.RoundToInt(danoBase * (1.1f - distancia));
            
            alvoRb = alvo.attachedRigidbody;
            Debug.Log(alvoRb);

            if(alvoRb){
                alvoRb.AddForce(direcao* dano, ForceMode2D.Impulse);
            }

            if (alvo.CompareTag("Player"))
            {   
                alvo.GetComponent<Player>()?.tomaDano(dano);
            }
        }

        Destroy(gameObject);
    }
}