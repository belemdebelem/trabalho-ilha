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

    Cristal[] cristais;
    PlayerController jogador;
    int pontos;
    float tempo;
    bool venceu;

    bool mostrarFps;
    float intervaloFps;
    int quadrosNoIntervalo;
    int fps;

    void Start()
    {
        cristais = FindObjectsOfType<Cristal>();
        foreach (var cristal in cristais) cristal.Coletado += OnCristalColetado;

        jogador = FindObjectOfType<PlayerController>();

        if (painelVitoria) painelVitoria.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        AtualizarPlacar();
        AtualizarTempo();
    }

    void Update()
    {
        if (!venceu) tempo += Time.deltaTime;

        intervaloFps += Time.unscaledDeltaTime;
        quadrosNoIntervalo++;
        if (intervaloFps >= 0.5f)
        {
            fps = Mathf.RoundToInt(quadrosNoIntervalo / intervaloFps);
            intervaloFps = 0f;
            quadrosNoIntervalo = 0;
        }

        var keyboard = Keyboard.current;
        var mouse = Mouse.current;

        if (keyboard != null)
        {
            if (keyboard.f1Key.wasPressedThisFrame) mostrarFps = !mostrarFps;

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

            if (venceu && keyboard.rKey.wasPressedThisFrame)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }

        if (mouse != null && Cursor.lockState != CursorLockMode.Locked && mouse.leftButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (!venceu) AtualizarTempo();
    }

    void OnCristalColetado(Cristal _)
    {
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
        if (textoTempo) textoTempo.text = Formatar(tempo);
    }

    void Vitoria()
    {
        venceu = true;
        if (jogador) jogador.CanMove = false;
        if (painelVitoria) painelVitoria.SetActive(true);
        if (textoVitoria)
        {
            textoVitoria.text = $"Voce venceu!\nTempo final: {Formatar(tempo)}\nPressione R para jogar novamente";
        }
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    static string Formatar(float segundos)
    {
        int total = Mathf.FloorToInt(segundos);
        return $"{total / 60:00}:{total % 60:00}";
    }

    void OnGUI()
    {
        if (!mostrarFps) return;
        var style = new GUIStyle(GUI.skin.label)
        {
            fontSize = 20,
            fontStyle = FontStyle.Bold,
            normal = { textColor = Color.white }
        };
        GUI.Label(new Rect(16, 84, 220, 30), $"FPS: {fps}", style);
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
