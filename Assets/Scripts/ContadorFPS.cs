using UnityEngine;
using UnityEngine.InputSystem;

public sealed class ContadorFPS : MonoBehaviour
{
    [SerializeField] Key teclaAlternar = Key.F1;
    [SerializeField] float intervalo = 0.5f;

    bool mostrar;
    float acumulado;
    int quadros;
    int fps;

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard != null && keyboard[teclaAlternar].wasPressedThisFrame) mostrar = !mostrar;

        acumulado += Time.unscaledDeltaTime;
        quadros++;
        if (acumulado >= intervalo)
        {
            fps = Mathf.RoundToInt(quadros / acumulado);
            acumulado = 0f;
            quadros = 0;
        }
    }

    void OnGUI()
    {
        if (!mostrar) return;
        var style = new GUIStyle(GUI.skin.label)
        {
            fontSize = 20,
            fontStyle = FontStyle.Bold,
            normal = { textColor = Color.white }
        };
        GUI.Label(new Rect(16, 84, 220, 30), $"FPS: {fps}", style);
    }
}
