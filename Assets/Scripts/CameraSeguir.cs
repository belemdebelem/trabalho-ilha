using UnityEngine;
using UnityEngine.InputSystem;

public sealed class CameraSeguir : MonoBehaviour
{
    public Transform alvo;
    public float distancia = 5f;
    public float alturaDoFoco = 1.5f;
    public float sensibilidade = 0.15f;
    public float anguloMinimo = -20f;
    public float anguloMaximo = 70f;
    public float giroVerticalInicial = 15f;

    float yaw;
    float pitch;

    void Awake()
    {
        pitch = giroVerticalInicial;
    }

    void LateUpdate()
    {
        if (!alvo) return;

        var mouse = Mouse.current;
        if (mouse != null && Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 delta = mouse.delta.ReadValue();
            yaw += delta.x * sensibilidade;
            pitch -= delta.y * sensibilidade;
            pitch = Mathf.Clamp(pitch, anguloMinimo, anguloMaximo);
        }

        Vector3 focus = alvo.position + Vector3.up * alturaDoFoco;
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 desired = focus - rotation * Vector3.forward * distancia;

        if (Physics.Linecast(focus, desired, out RaycastHit hit))
        {
            desired = hit.point + hit.normal * 0.2f;
        }

        transform.SetPositionAndRotation(desired, rotation);
    }
}
