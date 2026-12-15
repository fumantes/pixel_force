using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    private Transform alvo;
    private bool isFollowing;
    private Camera cam;
    [SerializeField] private float suavidadeMovimento = 0.25f;
    [SerializeField] private Vector3 offset = new Vector3(0f, 1.2f, -10f);

    [SerializeField] private float zoomJogando = 3.8f;     
    [SerializeField] private float velocidadeZoom = 3f;    

    private float zoomInicial;

    private Vector3 velocidadeAtual = Vector3.zero;

    private Vector3 cameraInitPos;

    public void setPlayerFollow(Transform player, bool isActive)
    {
        alvo = player;
        isFollowing = isActive;
        velocidadeAtual = Vector3.zero;
    }
    void Start()
    {
        cam = GetComponent<Camera>();
        cameraInitPos = transform.position;
        zoomInicial = cam.orthographicSize;
    }
    void LateUpdate()
    {
        if (!isFollowing || alvo == null)
        {
            transform.position = Vector3.Lerp(transform.position, cameraInitPos, Time.deltaTime * velocidadeZoom);
            cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, zoomInicial, Time.deltaTime * velocidadeZoom);
            return;
        }

        Vector3 posicaoDesejada = alvo.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, posicaoDesejada, ref velocidadeAtual, suavidadeMovimento);
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, zoomJogando, Time.deltaTime * velocidadeZoom);
    }
}
