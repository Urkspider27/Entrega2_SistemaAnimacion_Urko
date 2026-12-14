using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform objetivo;
    [SerializeField] private Vector3 offset = new Vector3(0f, 2.2f, -4.5f);
    [SerializeField] private float suavizadoPosicion = 10f;
    [SerializeField] private float sensibilidadRaton = 3f;
    [SerializeField] private float pitchMin = -20f;
    [SerializeField] private float pitchMax = 60f;

    private float yaw;
    private float pitch = 15f;

    void Start()
    {
        Vector3 angulos = transform.eulerAngles;
        yaw = angulos.y;
        pitch = angulos.x;
    }

    void LateUpdate()
    {
        if (objetivo == null)
        {
            return;
        }

        yaw += Input.GetAxis("Mouse X") * sensibilidadRaton;
        pitch -= Input.GetAxis("Mouse Y") * sensibilidadRaton;
        pitch = Mathf.Clamp(pitch, pitchMin, pitchMax);

        Quaternion rotacion = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 posicionDeseada = objetivo.position + rotacion * offset;

        transform.position = Vector3.Lerp(transform.position, posicionDeseada, suavizadoPosicion * Time.deltaTime);
        transform.LookAt(objetivo.position + Vector3.up * 1.4f);
    }
}