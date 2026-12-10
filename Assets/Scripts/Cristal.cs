using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public sealed class Cristal : MonoBehaviour
{
    public event Action<Cristal> Coletado;
    public float velocidadeGiro = 90f, alturaFlutuar = .25f, velocidadeFlutuar = 2f;
    public AudioClip somColeta;
    Vector3 origem;
    bool coletado;

    void Start() { origem = transform.position; }
    void Update() { transform.Rotate(Vector3.up, velocidadeGiro * Time.deltaTime, Space.World); var p = origem; p.y += Mathf.Sin(Time.time * velocidadeFlutuar) * alturaFlutuar; transform.position = p; }
    void OnTriggerEnter(Collider other)
    {
        if (coletado || !other.GetComponentInParent<PlayerController>()) return;
        coletado = true;
        if (somColeta) AudioSource.PlayClipAtPoint(somColeta, transform.position);
        Coletado?.Invoke(this);
        Destroy(gameObject);
    }
}
