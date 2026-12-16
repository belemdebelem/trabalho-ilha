using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public sealed class GameManager : MonoBehaviour
{
    [Header("Interface")]
    public TMP_Text textoPontos;
    public TMP_Text textoTempo;
    public GameObject painelVitoria;
    public TMP_Text textoVitoria;

    [Header("Regras")]
    public float tempoLimite = 120f;

    Cristal[] cristais;
    PlayerController jogador;
    int pontos;
    float tempo;
    bool encerrou;

    void Start()
    {
        cristais = FindObjectsByType<Cristal>(FindObjectsSortMode.None);
        foreach (var cristal in cristais) cristal.Coletado += OnCristalColetado;

        jogador = FindFirstObjectByType<PlayerController>();

        if (painelVitoria) painelVitoria.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        AtualizarPlacar();
        AtualizarTempo();
    }

    void Update()
    {
        if (!encerrou)
        {
            tempo += Time.deltaTime;
            if (tempo >= tempoLimite)
            {
                tempo = tempoLimite;
                AtualizarTempo();
                Derrota();
                return;
            }
            AtualizarTempo();
        }

        var keyboard = Keyboard.current;
        var mouse = Mouse.current;

        if (keyboard != null)
        {
            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                if (Cursor.lockState == CursorLockMode.Locked)
                {
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                }
                else
                {
                    Sair();
                }
            }

            if (encerrou && keyboard.rKey.wasPressedThisFrame)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }

        if (mouse != null && Cursor.lockState != CursorLockMode.Locked && mouse.leftButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void OnCristalColetado(Cristal _)
    {
        if (encerrou) return;
        pontos++;
        AtualizarPlacar();

        if (pontos >= cristais.Length) Vitoria();
    }

    void AtualizarPlacar()
    {
        if (textoPontos) textoPontos.text = $"Cristais: {pontos}/{cristais?.Length ?? 0}";
    }

    void AtualizarTempo()
    {
        if (!textoTempo) return;
        if (tempoLimite > 0f)
        {
            float restante = Mathf.Max(0f, tempoLimite - tempo);
            textoTempo.text = $"Tempo: {Formatar(restante)}";
        }
        else
        {
            textoTempo.text = $"Tempo: {Formatar(tempo)}";
        }
    }

    void Vitoria()
    {
        encerrou = true;
        if (jogador) jogador.CanMove = false;
        if (painelVitoria) painelVitoria.SetActive(true);
        if (textoVitoria)
        {
            textoVitoria.text = $"Voce venceu!\nTempo final: {Formatar(tempo)}\nPressione R para jogar novamente";
        }
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Derrota()
    {
        if (encerrou) return;
        encerrou = true;
        if (jogador) jogador.CanMove = false;
        if (painelVitoria) painelVitoria.SetActive(true);
        if (textoVitoria)
        {
            textoVitoria.text = "Tempo esgotado!\nPressione R para tentar novamente";
        }
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    static string Formatar(float segundos)
    {
        int total = Mathf.FloorToInt(segundos);
        return $"{total / 60:00}:{total % 60:00}";
    }

    static void Sair()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
