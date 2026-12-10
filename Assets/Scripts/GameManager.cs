using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class GameManager : MonoBehaviour
{
    Cristal[] cristais;
    int pontos;
    float tempo;
    bool venceu;
    PlayerController jogador;
    bool mostrarFps;
    float intervaloFps;
    int quadrosNoIntervalo;
    int fps;

    void Start()
    {
        cristais = FindObjectsOfType<Cristal>();
        foreach (var cristal in cristais) cristal.Coletado += OnCristalColetado;
        jogador = FindObjectOfType<PlayerController>();
        Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false;
    }
    void Update()
    {
        if (!venceu) tempo += Time.deltaTime;
        intervaloFps += Time.unscaledDeltaTime;
        quadrosNoIntervalo++;
        if (intervaloFps >= .5f)
        {
            fps = Mathf.RoundToInt(quadrosNoIntervalo / intervaloFps);
            intervaloFps = 0;
            quadrosNoIntervalo = 0;
        }
        if (Input.GetKeyDown(KeyCode.F1)) mostrarFps = !mostrarFps;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (Cursor.lockState == CursorLockMode.Locked) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
            else Sair();
        }
        if (Cursor.lockState != CursorLockMode.Locked && Input.GetMouseButtonDown(0)) { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
        if (venceu && Input.GetKeyDown(KeyCode.R)) SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    void OnCristalColetado(Cristal _) { pontos++; if (pontos >= cristais.Length) { venceu = true; if (jogador) jogador.CanMove = false; Cursor.lockState = CursorLockMode.None; Cursor.visible = true; } }
    void OnGUI()
    {
        var previousColor = GUI.color;
        GUI.color = new Color(0, 0, 0, .48f);
        GUI.Box(new Rect(12, 10, 250, 54), GUIContent.none);
        GUI.Box(new Rect(Screen.width - 152, 10, 140, 54), GUIContent.none);
        GUI.color = previousColor;
        var style = new GUIStyle(GUI.skin.label) { fontSize = 25, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
        GUI.Label(new Rect(25, 17, 235, 40), $"Cristais: {pontos}/{cristais?.Length ?? 0}", style);
        int seconds = Mathf.FloorToInt(tempo);
        GUI.Label(new Rect(Screen.width - 143, 17, 125, 40), $"{seconds / 60:00}:{seconds % 60:00}", style);
        if (mostrarFps) GUI.Label(new Rect(20, 70, 180, 30), $"FPS: {fps}", style);
        var controlsStyle = new GUIStyle(GUI.skin.label) { fontSize = 16, normal = { textColor = Color.white } };
        GUI.color = new Color(0, 0, 0, .48f);
        GUI.Box(new Rect(12, Screen.height - 91, 320, 78), GUIContent.none);
        GUI.color = previousColor;
        GUI.Label(new Rect(24, Screen.height - 84, 310, 68), "WASD mover   Shift correr   Espaço pular\nMouse olhar   Esc soltar cursor   F1 FPS", controlsStyle);
        if (venceu)
        {
            GUI.Box(new Rect(0, 0, Screen.width, Screen.height), GUIContent.none);
            var centered = new GUIStyle(style) { fontSize = 42, alignment = TextAnchor.MiddleCenter };
            GUI.Label(new Rect(0, 0, Screen.width, Screen.height), $"Você venceu!\nTempo: {seconds / 60:00}:{seconds % 60:00}\nPressione R para jogar novamente", centered);
        }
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
