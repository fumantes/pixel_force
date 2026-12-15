using UnityEngine;

public class CameraShaking : MonoBehaviour
{
    private Vector3 originalPos;
    private float shakingTime;
    private float intensity;

    private void Start()
    {
        originalPos = transform.localPosition;
    }

    public void Shake()
    {
        shakingTime = 0.2f;
        intensity = 0.1f;
    }

    private void LateUpdate()
    {
        if (shakingTime > 0f)
        {
            Vector2 deslocamento = Random.insideUnitCircle * intensity;
            transform.localPosition = originalPos + (Vector3)deslocamento;
            shakingTime -= Time.deltaTime;
        }
        else
        {
            transform.localPosition = originalPos;
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
