using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

// colocar parametros de velocidade dentro de moviment?

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public class Player : MonoBehaviour
{
    public int vida, armadura, qtdArremessaveis;
    private bool adrenalina, noChao, agachado, moving;
    private float speed;
    private Sprite sprite;

    public const int ARMMAX = 50;
    public const int VIDAMAX = 100;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.tag = "Player";
        // vida = 10;
        // armadura = 5;
        qtdArremessaveis = 2;
    }

    // Update is called once per frame
    void Update()
    {
    }

    public int getVida()
    {
        return vida;
    }

    public int getArmadura()
    {
        return armadura;
    }

    public void colectGranada(int num)
    {
        qtdArremessaveis += num;
    }
    public void tomaDano(int dano)
    {
        armadura -= dano;
        if (armadura < 0)
        {
            vida += armadura;
            armadura = 0;
        }
        if (vida < 1)
        {
            //death
        }
    }

    public void curaVida(int cura)
    {

        vida += cura;
        if (vida > VIDAMAX)
        {
            vida = VIDAMAX;
        }
    }

    public void setArmadura(int colete)
    {
        armadura += colete;
        if (armadura > ARMMAX)
            armadura = ARMMAX;

    }

    public void pickupWepon() { }
    public void pickupBoost(string id)
    {

    }

}
