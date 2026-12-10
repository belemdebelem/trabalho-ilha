using UnityEngine;

public sealed class CameraSeguir : MonoBehaviour
{
    public Transform alvo;
    public float distancia = 5f, alturaDoFoco = 1.5f, sensibilidade = 3f;
    public float anguloMinimo = -20f, anguloMaximo = 70f;
    float yaw, pitch = 15f;

    void LateUpdate()
    {
        if (!alvo) return;
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            yaw += Input.GetAxis("Mouse X") * sensibilidade;
            pitch -= Input.GetAxis("Mouse Y") * sensibilidade;
            pitch = Mathf.Clamp(pitch, anguloMinimo, anguloMaximo);
        }
        var focus = alvo.position + Vector3.up * alturaDoFoco;
        var rotation = Quaternion.Euler(pitch, yaw, 0);
        var desired = focus - rotation * Vector3.forward * distancia;
        if (Physics.Linecast(focus, desired, out var hit)) desired = hit.point + hit.normal * 0.2f;
        transform.SetPositionAndRotation(desired, rotation);
    }
}
