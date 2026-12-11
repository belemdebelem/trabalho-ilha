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
    public InputActionAsset acoes;

    float yaw;
    float pitch;
    InputAction olhar;

    void Awake()
    {
        pitch = giroVerticalInicial;

        var mapa = acoes ? acoes.FindActionMap("Player", false) : null;
        if (mapa == null && InputSystem.actions) mapa = InputSystem.actions.FindActionMap("Player", false);
        if (mapa != null) olhar = mapa.FindAction("Look", false);
    }

    void OnEnable()
    {
        olhar?.Enable();
    }

    void OnDisable()
    {
        olhar?.Disable();
    }

    void LateUpdate()
    {
        if (!alvo) return;

        Vector2 delta = Vector2.zero;
        if (olhar != null)
        {
            delta = olhar.ReadValue<Vector2>();
        }
        else
        {
            var mouse = Mouse.current;
            if (mouse != null) delta = mouse.delta.ReadValue();
        }

        if (Cursor.lockState == CursorLockMode.Locked)
        {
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
