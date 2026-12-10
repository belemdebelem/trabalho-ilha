using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>Creates a playable procedural fallback scene when the authored scene is empty.</summary>
public static class IlhaBootstrap
{
    const int Resolution = 257;
    const float TerrainSize = 400f;
    const float TerrainHeight = 50f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void CreateGame()
    {
        if (Object.FindObjectOfType<GameManager>()) return;
        var root = new GameObject("Ilha dos Cristais");
        Build(root.transform);
    }

    static void Build(Transform root)
    {
        RenderSettings.ambientLight = new Color(.55f, .64f, .72f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(.68f, .78f, .86f);
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = .0016f;
        QualitySettings.shadowDistance = 60f;
        QualitySettings.shadowCascades = 2;

        var sun = new GameObject("Sol").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.transform.rotation = Quaternion.Euler(32, -35, 0);
        sun.intensity = 1.6f;
        sun.shadows = LightShadows.Soft;
        RenderSettings.sun = sun;
        ConfigureSkyAndPostProcessing(root);

        var terrain = CreateTerrain(root);
        var sea = Make("Mar", PrimitiveType.Plane, new Vector3(0, 0, 0), new Vector3(300, 1, 300), new Color(.04f, .28f, .34f), root, false);
        sea.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        CreateVegetation(root, terrain);

        var spawn = new Vector3(0, terrain.SampleHeight(Vector3.zero) + 1.1f, 0);
        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Jogador";
        player.tag = "Player";
        player.transform.position = spawn;
        player.transform.localScale = new Vector3(.65f, .9f, .65f);
        player.GetComponent<Renderer>().material.color = new Color(.85f, .3f, .18f);
        Object.Destroy(player.GetComponent<CapsuleCollider>());
        player.AddComponent<CharacterController>();
        player.AddComponent<PlayerController>();
        player.AddComponent<ProceduralAvatar>();

        var cam = new GameObject("Main Camera").AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.fieldOfView = 65;
        cam.allowHDR = true;
        cam.gameObject.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;
        cam.gameObject.AddComponent<AudioListener>();
        var follow = cam.gameObject.AddComponent<CameraSeguir>();
        follow.alvo = player.transform;

        for (int i = 0; i < 10; i++)
        {
            float a = i * Mathf.PI * 2 / 10;
            var position = new Vector3(Mathf.Cos(a) * 95, 0, Mathf.Sin(a) * 95);
            position.y = terrain.SampleHeight(position) + 1.4f;
            var crystal = GameObject.CreatePrimitive(PrimitiveType.Cube);
            crystal.name = $"Cristal_{i + 1:00}";
            crystal.transform.position = position;
            crystal.transform.localScale = new Vector3(.8f, 1.4f, .8f);
            crystal.transform.rotation = Quaternion.Euler(45, 0, 45);
            var crystalMaterial = crystal.GetComponent<Renderer>().material;
            crystalMaterial.color = new Color(.05f, .72f, 1f);
            crystalMaterial.EnableKeyword("_EMISSION");
            crystalMaterial.SetColor("_EmissionColor", new Color(.04f, .65f, 1f) * .8f);
            crystal.GetComponent<Collider>().isTrigger = true;
            crystal.AddComponent<Cristal>();
            var glow = new GameObject("Brilho").AddComponent<Light>();
            glow.transform.SetParent(crystal.transform, false);
            glow.color = new Color(.3f, .85f, 1);
            glow.range = 4;
            glow.intensity = 2;
            glow.shadows = LightShadows.None;
        }
        new GameObject("GameManager").AddComponent<GameManager>();
    }

    static void ConfigureSkyAndPostProcessing(Transform root)
    {
        var skyShader = Shader.Find("Skybox/Procedural");
        if (skyShader)
        {
            var sky = new Material(skyShader) { name = "Ceu Procedural" };
            sky.SetFloat("_SunSize", .035f);
            sky.SetFloat("_AtmosphereThickness", .85f);
            sky.SetColor("_SkyTint", new Color(.45f, .55f, .7f));
            sky.SetColor("_GroundColor", new Color(.2f, .35f, .4f));
            sky.SetFloat("_Exposure", 1.2f);
            RenderSettings.skybox = sky;
        }

        var volumeObject = new GameObject("Pos Processamento");
        volumeObject.transform.SetParent(root, false);
        var volume = volumeObject.AddComponent<Volume>();
        volume.isGlobal = true;
        volume.priority = 1;
        volume.profile = ScriptableObject.CreateInstance<VolumeProfile>();
        var tone = volume.profile.Add<Tonemapping>(true);
        tone.mode.Override(TonemappingMode.ACES);
        var bloom = volume.profile.Add<Bloom>(true);
        bloom.threshold.Override(1f);
        bloom.intensity.Override(.45f);
        var color = volume.profile.Add<ColorAdjustments>(true);
        color.postExposure.Override(.1f);
        color.contrast.Override(10f);
        color.saturation.Override(8f);
        var vignette = volume.profile.Add<Vignette>(true);
        vignette.intensity.Override(.18f);
    }

    static Terrain CreateTerrain(Transform root)
    {
        var data = new TerrainData { heightmapResolution = Resolution, size = new Vector3(TerrainSize, TerrainHeight, TerrainSize) };
        var heights = new float[Resolution, Resolution];
        for (int z = 0; z < Resolution; z++)
        for (int x = 0; x < Resolution; x++)
        {
            float nx = x / (float)(Resolution - 1) * 2 - 1;
            float nz = z / (float)(Resolution - 1) * 2 - 1;
            float radius = Mathf.Sqrt(nx * nx + nz * nz);
            float island = 1 - Mathf.SmoothStep(.48f, .88f, radius);
            float centralHill = island * (.20f + .14f * Mathf.PerlinNoise(nx * 3.5f + 8, nz * 3.5f + 4));
            float mountain = Mathf.Exp(-((nx - .24f) * (nx - .24f) + (nz - .20f) * (nz - .20f)) * 15f) * .55f;
            heights[z, x] = Mathf.Clamp01(centralHill + mountain * island);
        }
        data.SetHeights(0, 0, heights);
        data.terrainLayers = new[]
        {
            CreateLayer("Grama", new Color(.20f, .43f, .22f), 18),
            CreateLayer("Areia", new Color(.72f, .62f, .39f), 12),
            CreateLayer("Rocha", new Color(.39f, .40f, .39f), 16),
            CreateLayer("Terra", new Color(.36f, .27f, .16f), 14)
        };

        var splats = new float[Resolution, Resolution, data.terrainLayers.Length];
        for (int z = 0; z < Resolution; z++)
        for (int x = 0; x < Resolution; x++)
        {
            float h = heights[z, x];
            float steepness = data.GetSteepness(x / (float)(Resolution - 1), z / (float)(Resolution - 1));
            if (steepness > 32f) splats[z, x, 2] = 1;
            else if (h < .11f) splats[z, x, 1] = 1;
            else if (h > .32f) splats[z, x, 3] = .35f;
            splats[z, x, 0] = 1f - splats[z, x, 1] - splats[z, x, 2] - splats[z, x, 3];
        }
        data.SetAlphamaps(0, 0, splats);
        var go = Terrain.CreateTerrainGameObject(data);
        go.name = "Terreno";
        go.transform.SetParent(root, false);
        go.transform.position = new Vector3(-TerrainSize / 2, -3, -TerrainSize / 2);
        go.GetComponent<Terrain>().drawInstanced = true;
        return go.GetComponent<Terrain>();
    }

    static TerrainLayer CreateLayer(string layerName, Color color, float tileSize)
    {
        var texture = new Texture2D(2, 2, TextureFormat.RGB24, true) { name = layerName + "_BaseColor", wrapMode = TextureWrapMode.Repeat };
        texture.SetPixels(new[] { color, color * .94f, color * 1.04f, color });
        texture.Apply(true, true);
        var layer = new TerrainLayer { diffuseTexture = texture, tileSize = new Vector2(tileSize, tileSize) };
        return layer;
    }

    static void CreateVegetation(Transform root, Terrain terrain)
    {
        var random = new System.Random(613);
        for (int i = 0; i < 65; i++)
        {
            float angle = (float)random.NextDouble() * Mathf.PI * 2;
            float radius = Mathf.Lerp(48, 145, (float)random.NextDouble());
            var position = new Vector3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius);
            position.y = terrain.SampleHeight(position);
            if (position.y < .5f) continue;
            var tree = new GameObject("Pinheiro");
            tree.transform.SetParent(root, true);
            tree.transform.position = position;
            float scale = Mathf.Lerp(.8f, 1.5f, (float)random.NextDouble());
            var trunk = Make("Tronco", PrimitiveType.Cylinder, position + Vector3.up * scale, new Vector3(.22f, scale, .22f), new Color(.31f, .19f, .1f), tree.transform, false);
            trunk.transform.localPosition = Vector3.up * scale;
            var leaves = Make("Copa", PrimitiveType.Sphere, position + Vector3.up * scale * 2.2f, new Vector3(1.2f, 2f, 1.2f) * scale, new Color(.12f, .34f, .19f), tree.transform, false);
            leaves.transform.localPosition = Vector3.up * scale * 2.2f;
        }
    }

    static GameObject Make(string name, PrimitiveType type, Vector3 position, Vector3 scale, Color color, Transform parent, bool collider)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, true);
        go.transform.position = position;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().material.color = color;
        if (!collider) Object.Destroy(go.GetComponent<Collider>());
        return go;
    }
}
