using UnityEngine;
using System.Collections;
using Mirror;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(CircleCollider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class Granadas : NetworkBehaviour
{
    private float tempoExplodir = 5f;   
    private const float raio = 5f;
    private const float danoBase = 50;

    public Color originalColor;
    private Color flashColor = Color.red;

    private SpriteRenderer spriteRenderer;
    private CircleCollider2D circleCollider;
    private Rigidbody2D rigidBody;
    private Animator animator;
    private NetworkAnimator m_animator;

    void Awake(){
        spriteRenderer = GetComponent<SpriteRenderer>();
        circleCollider = GetComponent<CircleCollider2D>();
        rigidBody = GetComponent<Rigidbody2D>();

        if (spriteRenderer.sprite != null)
        {
           float raio = (spriteRenderer.sprite.bounds.max.x - spriteRenderer.sprite.bounds.min.x)/2;
           float centroy =  spriteRenderer.sprite.bounds.max.x - spriteRenderer.sprite.bounds.max.y;
            circleCollider.radius = raio;
            circleCollider.offset = new Vector2(spriteRenderer.sprite.bounds.center.x,centroy);
        }
    }

    void Start(){
        animator = GetComponent<Animator>();
        m_animator = GetComponent<NetworkAnimator>();
        originalColor = spriteRenderer.material.color;
        if(isServer)StartCoroutine(ContagemRegressiva());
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

        spriteRenderer.color = originalColor;
    }

    private IEnumerator ContagemRegressiva()
    {
        yield return new WaitForSeconds(tempoExplodir);
        Explodir();
    }

    private void Explodir(){

        if(!isServer)return;

        m_animator.SetTrigger("Explodir");
        float diametro = 2f*raio;

        Collider2D[] atingidos = Physics2D.OverlapCircleAll(transform.position, raio);

        int dano;
        float distancia;
        Vector2 direcao;
        Rigidbody2D alvoRb;

        transform.localScale = new Vector3(diametro, diametro, 1f);
        transform.rotation = Quaternion.identity;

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

            IDamageable interface_dano =  alvo.GetComponent<IDamageable>();
            if (interface_dano != null)
            {   
                interface_dano.Damage(dano);
            }
        }

        StartCoroutine(DestruirGranada());
        
    }

    private IEnumerator DestruirGranada(){
        yield return new WaitForSeconds(0.25f);
        NetworkServer.Destroy(gameObject);
    }
}

