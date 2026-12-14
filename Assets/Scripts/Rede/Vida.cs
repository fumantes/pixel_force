using System.Collections;
using Mirror;
using UnityEngine;
using UnityEngine.InputSystem;

public class Vida : NetworkBehaviour
{
    [SyncVar] public int vida = 100;
    [SyncVar] public int abates;
    [SyncVar(hook = nameof(AoMudarMorto))] public bool morto;
    bool invulneravel;

    [Server]
    public void ReceberDano(int quantidade, Vida atirador)
    {
        if (morto || invulneravel) return;
        vida = Mathf.Max(vida - quantidade, 0);
        if (vida > 0) return;

        morto = true;
        if (atirador != null && atirador != this) atirador.abates++;
        StartCoroutine(Renascer());
    }

    [Server]
    IEnumerator Renascer()
    {
        yield return new WaitForSeconds(3);
        Transform ponto = NetworkManager.singleton.GetStartPosition();
        TargetIrPara(ponto != null ? ponto.position : Vector3.zero);
        yield return new WaitForSeconds(0.2f);
        vida = 100;
        invulneravel = true;
        morto = false;
        yield return new WaitForSeconds(2);
        invulneravel = false;
    }

    [TargetRpc]
    void TargetIrPara(Vector3 destino)
    {
        GetComponent<NetworkTransformBase>().CmdTeleport(destino);
    }

    void AoMudarMorto(bool antes, bool agora)
    {
        foreach (var desenho in GetComponentsInChildren<SpriteRenderer>()) desenho.enabled = !agora;
        foreach (var colisor in GetComponentsInChildren<Collider2D>()) colisor.enabled = !agora;
        var corpo = GetComponent<Rigidbody2D>();
        if (corpo != null) { corpo.linearVelocity = Vector2.zero; corpo.simulated = !agora; }
    }

    // ----- teste:
    // tecla K tira 25 de vida -----
    void Update()
    {
        if (isLocalPlayer && Keyboard.current.kKey.wasPressedThisFrame) CmdTesteDano();
    }

    [Command]
    void CmdTesteDano() => ReceberDano(25, null);

    // ----- placar provisório na tela -----
    void OnGUI()
    {
        float linha = 10 + 20 * (netId % 16);
        GUI.Label(new Rect(Screen.width - 260, linha, 250, 20), $"Jogador {netId}: vida {vida} | abates {abates}");
    }
    [Command]
    public void CmdAcertei(Vida alvo, int dano)
    {
        if (alvo != null && dano > 0) alvo.ReceberDano(dano, this);
    }
}