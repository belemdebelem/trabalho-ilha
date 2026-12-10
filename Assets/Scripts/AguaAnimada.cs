using UnityEngine;

public sealed class AguaAnimada : MonoBehaviour
{
    public Vector2 velocidade = new Vector2(0.01f, 0.005f);

    Material material;

    void Start()
    {
        var renderer = GetComponent<Renderer>();
        if (renderer) material = renderer.material;
    }

    void Update()
    {
        if (!material) return;
        Vector2 offset = material.GetTextureOffset("_BumpMap");
        offset += velocidade * Time.deltaTime;
        material.SetTextureOffset("_BumpMap", offset);
    }
}
