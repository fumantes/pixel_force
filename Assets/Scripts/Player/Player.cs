using UnityEngine;
 using UnityEngine.Audio;
 using System.Collections;
 using Mirror;
 using UnityEngine.InputSystem;
 using UnityEngine.Rendering;
// colocar parametros de velocidade dentro de moviment?

[RequireComponent(typeof(SpriteRenderer))]
 public class Player : NetworkBehaviour, IDamageable
 {
    private CameraFollow cameraFollow;

    [SyncVar] public int vida;
 [SyncVar] public int armadura;
 [SyncVar] public int abates;
 [SyncVar] public int qtdArremessaveis;
 [SyncVar(hook = nameof(AoMudarMorto))] public bool morto;
 bool invulneravel;
 private bool adrenalina, noChao, agachado, moving;
 private float speed;
 private Sprite sprite;

 public const int ARMMAX = 50;
 public const int VIDAMAX = 100;

 // Start is called once before the first execution of Update after the MonoBehaviour is created
 void Start()
 {
 gameObject.tag = "Player";
    }

    public override void OnStartLocalPlayer()
    {
        base.OnStartLocalPlayer();
        cameraFollow = Camera.main.GetComponent<CameraFollow>();
        if (cameraFollow != null)
        {
            cameraFollow.setPlayerFollow(transform, true);
        }
    }
    // Iniciando as variaveis com o servidor
    public override void OnStartServer()
 {
 base.OnStartServer();
 vida = 100;
 armadura = 0;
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
 CmdGranada(num);
 }

 [Command]
 void CmdGranada(int num)
 {
 qtdArremessaveis += num;
 }

 [TargetRpc]
 void TargetIrPara(Vector3 destino)
 {
 GetComponent<NetworkTransformBase>().CmdTeleport(destino);
 }

 [Server]
 IEnumerator Renascer()
 {
 yield return new WaitForSeconds(3);
 Transform ponto = NetworkManager.singleton.GetStartPosition();
 TargetIrPara(ponto != null ? ponto.position : Vector3.zero);
        // a câmera é tratada no AoMudarMorto, na máquina do dono.
        // aqui é o servidor: o cameraFollow só existe no jogador local e dava NullReference,
        // interrompendo o renascimento antes da vida voltar pra 100
        yield return new WaitForSeconds(0.2f);
 vida = 100;
 invulneravel = true;
 morto = false;
 yield return new WaitForSeconds(2);
 invulneravel = false;
 }

 public void Damage(int dano)
 {
 if (NetworkClient.localPlayer == null) return;
 Player eu = NetworkClient.localPlayer.GetComponent<Player>();
 eu.CmdDano(this, dano);
 }

 [Command]
 void CmdDano(Player alvo, int dano)
 {
 if (alvo!= null && dano > 0)
 alvo.ReceberDano(dano,this);
 }

 [Server]
 public void ReceberDano(int quantidade, Player atirador)
 {
    if (morto || invulneravel) return;

    armadura = armadura - quantidade;
    if(armadura >= 0) return;

    vida = Mathf.Max(vida + armadura, 0);
    armadura = 0;
    if (vida > 0) return;
        morto = true; // o hook AoMudarMorto solta a câmera na máquina do dono
    if (atirador != null && atirador != this) atirador.abates++;
    StartCoroutine(Renascer());
 }

 public void curaVida(int cura)
 {
 CmdRecuperarVida(cura); 
 }

 void OnGUI()
    {
        float linha = 10 + 20 * (netId % 16);
        GUI.Label(new Rect(Screen.width - 260, linha, 250, 20), $"Jogador {netId}: vida {vida} | abates {abates}");
    }

 [Command]
 void CmdRecuperarVida(int cura)
 {
 vida += cura;
 if (vida > VIDAMAX)
 {
 vida = VIDAMAX;
 }
 }

 void AoMudarMorto(bool antes, bool agora)
 {
 foreach (var desenho in GetComponentsInChildren<SpriteRenderer>()) desenho.enabled = !agora;
 foreach (var colisor in GetComponentsInChildren<Collider2D>()) colisor.enabled = !agora;
 var corpo = GetComponent<Rigidbody2D>();
 if (corpo != null) { corpo.linearVelocity = Vector2.zero; corpo.simulated = !agora; }

        if (isLocalPlayer && cameraFollow != null)
        {
            cameraFollow.setPlayerFollow(agora ? null : transform, !agora);
        }
    }
 public void setArmadura(int colete)
 {
 CmdAddArmadura(colete);
 }

 [Command]
 void CmdAddArmadura(int colete)
 {
 armadura += colete;
 if (armadura > ARMMAX)
 armadura = ARMMAX;

 }

}