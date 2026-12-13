using Mirror;
using UnityEngine;

public class JogadorLocal : NetworkBehaviour
{
    [SerializeField] Behaviour[] somenteDoDono;
    Rigidbody2D corpo;

    void Awake()
    {
        corpo = GetComponent<Rigidbody2D>();
        if (corpo != null) corpo.bodyType = RigidbodyType2D.Kinematic;
        foreach (var item in somenteDoDono) item.enabled = false;
    }

    public override void OnStartLocalPlayer()
    {
        if (corpo != null) corpo.bodyType = RigidbodyType2D.Dynamic;
        foreach (var item in somenteDoDono) item.enabled = true;
    }
}