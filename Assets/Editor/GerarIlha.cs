using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Ilha.EditorTools
{
    /// <summary>
    /// Gera a cena autorada "Ilha.unity" completa. Usa os pacotes da Asset Store quando
    /// presentes e cai para placeholders procedurais quando nao estao importados.
    /// Pode ser executado pelo menu ou via batchmode: -executeMethod Ilha.EditorTools.GerarIlha.Gerar
    /// </summary>
    public static class GerarIlha
    {
        const string ScenePath = "Assets/Scenes/Ilha.unity";
        const string IlhaDir = "Assets/Ilha";
        const string MatDir = IlhaDir + "/Materials";
        const string PrefabDir = IlhaDir + "/Prefabs";
        const string TexDir = IlhaDir + "/Textures";
        const string SettingsDir = "Assets/Settings/URP";

        static readonly System.Random Rng = new System.Random(2026);
        static Shader litShader;

        [MenuItem("Ilha/Gerar Cena Autorada")]
        public static void Gerar()
        {
            try
            {
                EditorUtility.DisplayProgressBar("Ilha dos Cristais", "Preparando pastas e URP...", 0.05f);
                EnsureFolders();
                EnsureURP();
                ConfigureProjectSettings();
                litShader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

                EditorUtility.DisplayProgressBar("Ilha dos Cristais", "Criando cena...", 0.15f);
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

                SetupLighting();

                EditorUtility.DisplayProgressBar("Ilha dos Cristais", "Moldando terreno...", 0.3f);
                var data = BuildTerrainData(out Terrain terrain);

                EditorUtility.DisplayProgressBar("Ilha dos Cristais", "Plantando vegetacao...", 0.5f);
                PopulateTrees(data);
                CreateLightGrassPrefabs();
                TryPopulateDetails(data);

                CreateWater();
                CreateWind();

                EditorUtility.DisplayProgressBar("Ilha dos Cristais", "Criando jogador e camera...", 0.65f);
                var player = CreatePlayer(terrain);
                CreateCamera(player);

                EditorUtility.DisplayProgressBar("Ilha dos Cristais", "Distribuindo cristais...", 0.75f);
                CreateCrystals(terrain);

                EditorUtility.DisplayProgressBar("Ilha dos Cristais", "Montando interface...", 0.85f);
                CreateInterfaceAndManager();

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene, ScenePath);
                AddSceneToBuild();

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                Debug.Log("[Ilha] Cena gerada com sucesso em " + ScenePath);
            }
            catch (Exception e)
            {
                Debug.LogError("[Ilha] Falha ao gerar a cena: " + e);
                throw;
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }

        // ---------------------------------------------------------------- folders / URP

        [MenuItem("Ilha/Validar Cena")]
        public static void Validar()
        {
            Debug.Log($"[Ilha][Validar] SerializacaoAntes={EditorSettings.serializationMode} ({(int)EditorSettings.serializationMode})");
            EditorSettings.serializationMode = SerializationMode.ForceText;
            AssetDatabase.SaveAssets();
            Debug.Log($"[Ilha][Validar] SerializacaoDepois={EditorSettings.serializationMode} ({(int)EditorSettings.serializationMode})");

            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);

            var terrenos = UnityEngine.Object.FindObjectsByType<Terrain>(FindObjectsSortMode.None);
            var cristais = UnityEngine.Object.FindObjectsByType<Cristal>(FindObjectsSortMode.None);
            var jogadores = UnityEngine.Object.FindObjectsByType<PlayerController>(FindObjectsSortMode.None);
            var cameras = UnityEngine.Object.FindObjectsByType<CameraSeguir>(FindObjectsSortMode.None);
            var managers = UnityEngine.Object.FindObjectsByType<GameManager>(FindObjectsSortMode.None);
            var textos = UnityEngine.Object.FindObjectsByType<TextMeshProUGUI>(FindObjectsSortMode.None);
            var volumes = UnityEngine.Object.FindObjectsByType<Volume>(FindObjectsSortMode.None);
            var contadores = UnityEngine.Object.FindObjectsByType<ContadorFPS>(FindObjectsSortMode.None);
            var aguas = UnityEngine.Object.FindObjectsByType<AguaAnimada>(FindObjectsSortMode.None);

            Debug.Log($"[Ilha][Validar] Cena={scene.name} Terrenos={terrenos.Length} Cristais={cristais.Length} " +
                      $"Jogadores={jogadores.Length} Cameras={cameras.Length} GameManagers={managers.Length} " +
                      $"TextosTMP={textos.Length} Volumes={volumes.Length} ContadoresFPS={contadores.Length}");

            var rp = GraphicsSettings.defaultRenderPipeline;
            Debug.Log($"[Ilha][Validar] Pipeline={rp?.GetType().Name} ({rp?.name})");

            if (jogadores.Length > 0)
            {
                var player = jogadores[0].gameObject;
                var animator = player.GetComponentInChildren<Animator>();
                int starter = 0;
                foreach (var mb in player.GetComponentsInChildren<MonoBehaviour>(true))
                {
                    if (!mb) continue;
                    string n = mb.GetType().Name;
                    if (n == "ThirdPersonController" || n == "StarterAssetsInputs" || n == "BasicRigidBodyPush") starter++;
                }
                Debug.Log($"[Ilha][Validar] Jogador='{player.name}' pos={player.transform.position} " +
                          $"Animator={(animator ? "sim" : "nao")} Avatar={(animator && animator.avatar ? "sim" : "nao")} " +
                          $"Controller={(animator && animator.runtimeAnimatorController ? animator.runtimeAnimatorController.name : "nenhum")} " +
                          $"ComponentesStarter={starter}");

                var serialized = new SerializedObject(jogadores[0]);
                var passos = serialized.FindProperty("sonsPasso");
                var aterrissagem = serialized.FindProperty("somAterrissagem");
                var acoesJogador = serialized.FindProperty("acoes");
                Debug.Log($"[Ilha][Validar] SonsPasso={(passos != null ? passos.arraySize : -1)} " +
                          $"SomAterrissagem={(aterrissagem != null && aterrissagem.objectReferenceValue ? aterrissagem.objectReferenceValue.name : "nenhum")} " +
                          $"InputActionsJogador={(acoesJogador != null && acoesJogador.objectReferenceValue ? acoesJogador.objectReferenceValue.name : "nenhum")}");
            }

            if (cameras.Length > 0)
            {
                var cam = cameras[0];
                var serialized = new SerializedObject(cam);
                var acoesCamera = serialized.FindProperty("acoes");
                Debug.Log($"[Ilha][Validar] CameraInputActions={(acoesCamera != null && acoesCamera.objectReferenceValue ? acoesCamera.objectReferenceValue.name : "nenhum")} " +
                          $"GiroVertical={cam.giroVerticalInicial}");
            }

            foreach (var texto in textos)
            {
                bool outline = texto.fontSharedMaterial != null && texto.fontSharedMaterial.IsKeywordEnabled("OUTLINE_ON");
                Debug.Log($"[Ilha][Validar] Texto={texto.name} Outline={(outline ? "sim" : "nao")} " +
                          $"Fonte={(texto.font ? texto.font.name : "nenhuma")}");
            }

            if (aguas.Length > 0)
            {
                var renderer = aguas[0].GetComponent<Renderer>();
                var material = renderer ? renderer.sharedMaterial : null;
                var normal = material ? material.GetTexture("_BumpMap") : null;
                var escala = material ? material.GetTextureScale("_BumpMap") : Vector2.zero;
                Debug.Log($"[Ilha][Validar] Agua normal={(normal ? normal.name : "nenhum")} tiling={escala}");
            }

            if (terrenos.Length > 0)
            {
                var t = terrenos[0];
                int leves = 0;
                var nomes = new List<string>();
                foreach (var proto in t.terrainData.detailPrototypes)
                {
                    if (!proto.prototype) continue;
                    nomes.Add(proto.prototype.name);
                    if (proto.prototype.name.EndsWith("_Leve", StringComparison.OrdinalIgnoreCase)) leves++;
                }
                Debug.Log($"[Ilha][Validar] Terreno layers={t.terrainData.terrainLayers.Length} " +
                          $"treeProtos={t.terrainData.treePrototypes.Length} detailProtos={t.terrainData.detailPrototypes.Length} " +
                          $"detailLeve={leves} size={t.terrainData.size} heightmap={t.terrainData.heightmapResolution} " +
                          $"pos={t.transform.position} nomesDetalhe={string.Join(",", nomes)}");
            }
        }

        // ---------------------------------------------------------------- folders / URP

        static void EnsureFolders()
        {
            EnsureFolder("Assets/Settings");
            EnsureFolder(SettingsDir);
            EnsureFolder(IlhaDir);
            EnsureFolder(MatDir);
            EnsureFolder(PrefabDir);
            EnsureFolder(TexDir);
            EnsureFolder("Assets/Scenes");
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            string leaf = Path.GetFileName(path);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, leaf);
        }

        static void EnsureURP()
        {
            string rendererPath = SettingsDir + "/PC_Renderer.asset";
            string rpPath = SettingsDir + "/PC_RPAsset.asset";

            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath);
            if (!renderer)
            {
                renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(renderer, rendererPath);
            }

            var rp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(rpPath);
            if (!rp)
            {
                rp = UniversalRenderPipelineAsset.Create(renderer);
                AssetDatabase.CreateAsset(rp, rpPath);
            }

            rp.shadowDistance = 60f;
            rp.shadowCascadeCount = 2;
            rp.supportsHDR = true;

            GraphicsSettings.defaultRenderPipeline = rp;
            int previous = QualitySettings.GetQualityLevel();
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = rp;
            }
            QualitySettings.SetQualityLevel(previous, false);

            EditorUtility.SetDirty(rp);
            EditorUtility.SetDirty(renderer);
            AssetDatabase.SaveAssets();
            Debug.Log("[Ilha] URP ativo: " + rpPath);
        }

        static void ConfigureProjectSettings()
        {
            EditorSettings.serializationMode = SerializationMode.ForceText;
            PlayerSettings.companyName = "Ilha dos Cristais";
            PlayerSettings.productName = "Ilha dos Cristais";
            PlayerSettings.colorSpace = ColorSpace.Linear;
            try
            {
                PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64, false);
                PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, new[] { GraphicsDeviceType.Direct3D11 });
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Ilha] Nao foi possivel configurar D3D11: " + e.Message);
            }
            PlayerSettings.defaultScreenWidth = 1920;
            PlayerSettings.defaultScreenHeight = 1080;
        }

        // ---------------------------------------------------------------- lighting

        static void SetupLighting()
        {
            RenderSettings.ambientMode = AmbientMode.Skybox;
            RenderSettings.ambientIntensity = 1f;
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(179f / 255f, 201f / 255f, 219f / 255f);
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.0016f;

            QualitySettings.shadowDistance = 60f;
            QualitySettings.shadowCascades = 2;

            var sun = new GameObject("Sol").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.transform.rotation = Quaternion.Euler(32f, -35f, 0f);
            sun.color = new Color(255f / 255f, 237f / 255f, 209f / 255f);
            sun.intensity = 1.6f;
            sun.shadows = LightShadows.Soft;
            RenderSettings.sun = sun;

            var skyShader = Shader.Find("Skybox/Procedural");
            if (skyShader)
            {
                var sky = new Material(skyShader) { name = "Ceu" };
                sky.SetFloat("_SunSize", 0.035f);
                sky.SetFloat("_SunSizeConvergence", 6f);
                sky.SetFloat("_AtmosphereThickness", 0.85f);
                sky.SetColor("_SkyTint", new Color(115f / 255f, 140f / 255f, 179f / 255f));
                sky.SetColor("_GroundColor", new Color(51f / 255f, 89f / 255f, 102f / 255f));
                sky.SetFloat("_Exposure", 1.25f);
                SaveAsset(sky, MatDir + "/Ceu.mat");
                RenderSettings.skybox = sky;
            }

            CreatePostProcessing();
        }

        static void CreatePostProcessing()
        {
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            SaveAsset(profile, IlhaDir + "/PosProcessamento.asset");

            var tone = profile.Add<Tonemapping>(true);
            tone.mode.Override(TonemappingMode.ACES);

            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(1f);
            bloom.intensity.Override(0.6f);
            bloom.scatter.Override(0.65f);

            var color = profile.Add<ColorAdjustments>(true);
            color.postExposure.Override(0.15f);
            color.contrast.Override(12f);
            color.saturation.Override(12f);

            var vignette = profile.Add<Vignette>(true);
            vignette.intensity.Override(0.22f);

            EditorUtility.SetDirty(profile);

            var volumeObject = new GameObject("Pos Processamento");
            var volume = volumeObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 1f;
            volume.profile = profile;
        }

        // ---------------------------------------------------------------- terrain

        static TerrainData BuildTerrainData(out Terrain terrain)
        {
            int res = 513;
            var data = new TerrainData
            {
                heightmapResolution = res,
                size = new Vector3(400f, 50f, 400f)
            };

            var heights = new float[res, res];
            for (int z = 0; z < res; z++)
            {
                for (int x = 0; x < res; x++)
                {
                    float nx = x / (float)(res - 1) * 2f - 1f;
                    float nz = z / (float)(res - 1) * 2f - 1f;
                    float radius = Mathf.Sqrt(nx * nx + nz * nz);
                    float island = 1f - Mathf.SmoothStep(0.48f, 0.9f, radius);
                    float hills = island * (0.18f + 0.16f * Mathf.PerlinNoise(nx * 3.5f + 8f, nz * 3.5f + 4f));
                    float mountain = Mathf.Exp(-((nx - 0.24f) * (nx - 0.24f) + (nz - 0.2f) * (nz - 0.2f)) * 15f) * 0.55f;
                    heights[z, x] = Mathf.Clamp01(hills + mountain * island);
                }
            }
            data.SetHeights(0, 0, heights);

            data.terrainLayers = new[]
            {
                FindOrCreateLayer("Grass_A_TerrainLayer", "Grama", new Color(0.30f, 0.45f, 0.24f), 2.5f),
                FindOrCreateLayer("Sand_TerrainLayer", "Areia", new Color(0.78f, 0.70f, 0.50f), 3f),
                FindOrCreateLayer("Rock_TerrainLayer", "Rocha", new Color(0.42f, 0.42f, 0.42f), 3.5f),
                FindOrCreateLayer("Grass_Soil_TerrainLayer", "Terra", new Color(0.42f, 0.33f, 0.20f), 3f)
            };

            PaintSplats(data);

            string dataPath = IlhaDir + "/TerrainData.asset";
            var existingData = AssetDatabase.LoadAssetAtPath<TerrainData>(dataPath);
            if (existingData && existingData != data) AssetDatabase.DeleteAsset(dataPath);
            AssetDatabase.CreateAsset(data, dataPath);

            var go = Terrain.CreateTerrainGameObject(data);
            go.name = "Terreno";
            go.transform.position = new Vector3(-200f, -3f, 0f - 200f);

            terrain = go.GetComponent<Terrain>();
            terrain.drawInstanced = true;
            terrain.treeDistance = 400f;
            terrain.treeBillboardDistance = 80f;
            terrain.detailObjectDistance = 30f;
            terrain.heightmapPixelError = 5f;

            return data;
        }

        static void PaintSplats(TerrainData data)
        {
            int res = data.alphamapResolution;
            int layers = data.terrainLayers.Length;
            var splats = new float[res, res, layers];

            for (int z = 0; z < res; z++)
            {
                for (int x = 0; x < res; x++)
                {
                    float u = x / (float)(res - 1);
                    float v = z / (float)(res - 1);
                    float h = data.GetInterpolatedHeight(u, v) / data.size.y;
                    float steep = data.GetSteepness(u, v);

                    if (steep > 32f)
                    {
                        splats[z, x, 2] = 1f;
                    }
                    else if (h < 0.12f)
                    {
                        splats[z, x, 1] = 1f;
                    }
                    else if (h > 0.34f)
                    {
                        splats[z, x, 3] = 0.35f;
                        splats[z, x, 0] = 0.65f;
                    }
                    else
                    {
                        splats[z, x, 0] = 1f;
                    }
                }
            }
            data.SetAlphamaps(0, 0, splats);
        }

        static TerrainLayer FindOrCreateLayer(string preferredName, string fallbackName, Color color, float tile)
        {
            var found = FindAsset<TerrainLayer>("t:TerrainLayer", preferredName);
            if (found) return found;

            string layerPath = MatDir + "/" + fallbackName + "_TerrainLayer.terrainlayer";
            var existing = AssetDatabase.LoadAssetAtPath<TerrainLayer>(layerPath);
            if (existing) return existing;

            var texture = MakeNoiseTexture(fallbackName + "_BaseColor", color);
            var layer = new TerrainLayer
            {
                diffuseTexture = texture,
                tileSize = new Vector2(tile, tile)
            };
            SaveAsset(layer, layerPath);
            return layer;
        }

        static Texture2D MakeNoiseTexture(string name, Color baseColor)
        {
            string path = TexDir + "/" + name + ".asset";
            var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (existing) return existing;

            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGB24, true)
            {
                name = name,
                wrapMode = TextureWrapMode.Repeat
            };
            var seed = new System.Random(name.GetHashCode());
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float n = (float)seed.NextDouble() * 0.24f - 0.12f;
                    var c = baseColor;
                    c.r = Mathf.Clamp01(c.r + n);
                    c.g = Mathf.Clamp01(c.g + n);
                    c.b = Mathf.Clamp01(c.b + n);
                    pixels[y * size + x] = c;
                }
            }
            tex.SetPixels(pixels);
            tex.Apply(true, true);
            AssetDatabase.CreateAsset(tex, path);
            return tex;
        }

        // ---------------------------------------------------------------- vegetation

        static void PopulateTrees(TerrainData data)
        {
            var prefabs = new List<GameObject>();
            AddPrefabs(prefabs, "Conifer Medium");
            AddPrefabs(prefabs, "Conifer Small");
            AddPrefabs(prefabs, "Conifer Tall");
            if (prefabs.Count == 0) prefabs.Add(CreateProceduralTreePrefab());

            var protos = new TreePrototype[prefabs.Count];
            for (int i = 0; i < prefabs.Count; i++)
            {
                protos[i] = new TreePrototype { prefab = prefabs[i], bendFactor = 0.1f };
            }
            data.treePrototypes = protos;
            data.RefreshPrototypes();

            var trees = new List<TreeInstance>();
            for (int attempt = 0; attempt < 8000 && trees.Count < 240; attempt++)
            {
                float nx = (float)Rng.NextDouble();
                float nz = (float)Rng.NextDouble();
                float h = data.GetInterpolatedHeight(nx, nz) / data.size.y;
                float steep = data.GetSteepness(nx, nz);
                if (h < 0.13f || h > 0.9f || steep > 30f) continue;
                if (Mathf.Abs(nx - 0.5f) < 0.08f && Mathf.Abs(nz - 0.5f) < 0.08f) continue;

                trees.Add(new TreeInstance
                {
                    position = new Vector3(nx, 0f, nz),
                    prototypeIndex = Rng.Next(prefabs.Count),
                    widthScale = Mathf.Lerp(0.8f, 1.4f, (float)Rng.NextDouble()),
                    heightScale = Mathf.Lerp(0.8f, 1.4f, (float)Rng.NextDouble()),
                    rotation = (float)Rng.NextDouble() * Mathf.PI * 2f,
                    color = Color.white,
                    lightmapColor = Color.white
                });
            }
            data.treeInstances = trees.ToArray();
            Debug.Log($"[Ilha] Arvores: {trees.Count} instancias, {prefabs.Count} prototipos.");
        }

        static void CreateLightGrassPrefabs()
        {
            string[] names = { "Grass_A", "Grass_B", "Fern_A", "Plant_B", "Bush_A" };
            string matFolder = MatDir + "/GramaLeve";
            string prefabFolder = PrefabDir + "/GramaLeve";
            EnsureFolder(matFolder);
            EnsureFolder(prefabFolder);

            var shader = Shader.Find("Universal Render Pipeline/Simple Lit");
            if (!shader) shader = Shader.Find("Universal Render Pipeline/Lit");
            if (!shader)
            {
                Debug.LogWarning("[Ilha] Shader URP para grama leve nao encontrado.");
                return;
            }

            int criados = 0;
            foreach (var name in names)
            {
                var src = FindAsset<GameObject>("t:Prefab", name);
                if (!src) continue;
                var srcFilter = src.GetComponentInChildren<MeshFilter>(true);
                if (!srcFilter || !srcFilter.sharedMesh) continue;
                var srcRenderer = srcFilter.GetComponent<MeshRenderer>();

                Texture textura = null;
                if (srcRenderer && srcRenderer.sharedMaterial)
                {
                    var origem = srcRenderer.sharedMaterial;
                    if (origem.HasProperty("Base_Map")) textura = origem.GetTexture("Base_Map");
                    if (!textura && origem.HasProperty("_BaseMap")) textura = origem.GetTexture("_BaseMap");
                    if (!textura) textura = origem.mainTexture;
                }

                string matPath = matFolder + "/" + name + "_Leve.mat";
                var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                if (!mat)
                {
                    mat = new Material(shader) { name = name + "_Leve" };
                    SaveAsset(mat, matPath);
                }

                if (textura) mat.SetTexture("_BaseMap", textura);
                mat.SetColor("_BaseColor", Color.white);
                mat.SetFloat("_Cutoff", 0.5f);
                mat.SetFloat("_AlphaClip", 1f);
                mat.SetFloat("_Surface", 0f);
                mat.SetFloat("_Cull", 0f);
                mat.SetFloat("_Smoothness", 0.2f);
                mat.EnableKeyword("_ALPHATEST_ON");
                mat.SetOverrideTag("RenderType", "TransparentCutout");
                mat.enableInstancing = true;
                mat.renderQueue = (int)RenderQueue.AlphaTest;
                EditorUtility.SetDirty(mat);

                string prefabPath = prefabFolder + "/" + name + "_Leve.prefab";
                if (!AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath))
                {
                    var go = new GameObject(name + "_Leve");
                    var meshFilter = go.AddComponent<MeshFilter>();
                    meshFilter.sharedMesh = srcFilter.sharedMesh;
                    var meshRenderer = go.AddComponent<MeshRenderer>();
                    meshRenderer.sharedMaterial = mat;
                    meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
                    meshRenderer.receiveShadows = false;
                    meshRenderer.lightProbeUsage = LightProbeUsage.Off;
                    meshRenderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
                    PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
                    UnityEngine.Object.DestroyImmediate(go);
                }
                criados++;
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"[Ilha] Grama leve: {criados} prefabs URP Simple Lit.");
        }

        static GameObject FindLevePrefab(string name)
        {
            return AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "/GramaLeve/" + name + "_Leve.prefab");
        }

        static void TryPopulateDetails(TerrainData data)
        {
            try
            {
                string[] names = { "Grass_A", "Grass_B", "Fern_A", "Plant_B", "Bush_A" };
                var protos = new List<DetailPrototype>();
                int leves = 0;
                foreach (var n in names)
                {
                    var prefab = FindLevePrefab(n);
                    if (prefab) leves++;
                    else prefab = FindAsset<GameObject>("t:Prefab", n);
                    if (!prefab) continue;

                    bool grama = n.StartsWith("Grass", StringComparison.OrdinalIgnoreCase);
                    float minSize = grama ? 1.6f : 2f;
                    float maxSize = grama ? 2.4f : 3f;

                    protos.Add(new DetailPrototype
                    {
                        prototype = prefab,
                        usePrototypeMesh = true,
                        renderMode = DetailRenderMode.VertexLit,
                        useInstancing = true,
                        minWidth = minSize,
                        maxWidth = maxSize,
                        minHeight = minSize,
                        maxHeight = maxSize,
                        noiseSpread = 0.1f,
                        healthyColor = new Color(0.5f, 0.7f, 0.3f),
                        dryColor = new Color(0.6f, 0.55f, 0.25f)
                    });
                }

                if (protos.Count == 0)
                {
                    Debug.LogWarning("[Ilha] Detalhes de vegetacao do Terrain Sample nao encontrados. Importe o pacote para ter grama/plantas.");
                    return;
                }

                data.SetDetailResolution(256, 16);
                data.detailPrototypes = protos.ToArray();
                int res = data.detailResolution;

                for (int layer = 0; layer < protos.Count; layer++)
                {
                    var map = new int[res, res];
                    for (int z = 0; z < res; z++)
                    {
                        for (int x = 0; x < res; x++)
                        {
                            float u = x / (float)(res - 1);
                            float v = z / (float)(res - 1);
                            float h = data.GetInterpolatedHeight(u, v) / data.size.y;
                            float steep = data.GetSteepness(u, v);
                            if (h > 0.13f && steep < 30f && Rng.NextDouble() < 0.22)
                            {
                                map[x, z] = 1 + Rng.Next(3);
                            }
                        }
                    }
                    data.SetDetailLayer(0, 0, layer, map);
                }
                Debug.Log($"[Ilha] Detalhes de vegetacao: {protos.Count} prototipos ({leves} leves).");
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Ilha] Nao foi possivel pintar detalhes de vegetacao: " + e.Message);
            }
        }

        static GameObject CreateProceduralTreePrefab()
        {
            string path = PrefabDir + "/Pinheiro.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing) return existing;

            var matTrunk = MakeMaterial("Tronco", new Color(0.31f, 0.20f, 0.11f), 0.1f, false, Color.black);
            var matLeaves = MakeMaterial("Copa", new Color(0.14f, 0.34f, 0.18f), 0.2f, false, Color.black);

            var root = new GameObject("Pinheiro");
            var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Tronco";
            trunk.transform.SetParent(root.transform, false);
            trunk.transform.localPosition = new Vector3(0f, 1.5f, 0f);
            trunk.transform.localScale = new Vector3(0.35f, 1.5f, 0.35f);
            UnityEngine.Object.DestroyImmediate(trunk.GetComponent<Collider>());
            trunk.GetComponent<MeshRenderer>().sharedMaterial = matTrunk;

            var leaves = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            leaves.name = "Copa";
            leaves.transform.SetParent(root.transform, false);
            leaves.transform.localPosition = new Vector3(0f, 3.6f, 0f);
            leaves.transform.localScale = new Vector3(2.2f, 3.6f, 2.2f);
            UnityEngine.Object.DestroyImmediate(leaves.GetComponent<Collider>());
            leaves.GetComponent<MeshRenderer>().sharedMaterial = matLeaves;

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        // ---------------------------------------------------------------- water / wind

        static void CreateWater()
        {
            var agua = MakeMaterial("Agua", new Color(26f / 255f, 82f / 255f, 92f / 255f, 210f / 255f), 0.93f, true, Color.black);

            var normal = EnsureWaterNormal();
            if (normal)
            {
                agua.SetTexture("_BumpMap", normal);
                agua.SetTextureScale("_BumpMap", new Vector2(40f, 40f));
                agua.SetFloat("_BumpScale", 0.6f);
                agua.EnableKeyword("_NORMALMAP");
                EditorUtility.SetDirty(agua);
            }

            var sea = GameObject.CreatePrimitive(PrimitiveType.Plane);
            sea.name = "Mar";
            sea.transform.position = Vector3.zero;
            sea.transform.localScale = new Vector3(300f, 1f, 300f);
            var collider = sea.GetComponent<Collider>();
            if (collider) UnityEngine.Object.DestroyImmediate(collider);
            var renderer = sea.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = agua;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            sea.AddComponent<AguaAnimada>();
        }

        static Texture2D EnsureWaterNormal()
        {
            string dest = TexDir + "/Ondas_Normal.tif";
            string srcPath = null;
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D Clouds_Heightmap"))
            {
                string candidate = AssetDatabase.GUIDToAssetPath(guid);
                if (candidate.StartsWith("Assets/Ilha")) continue;
                srcPath = candidate;
                break;
            }

            if (!string.IsNullOrEmpty(srcPath) && srcPath.EndsWith(".tif", StringComparison.OrdinalIgnoreCase))
            {
                if (!AssetDatabase.LoadAssetAtPath<Texture2D>(dest))
                {
                    AssetDatabase.CopyAsset(srcPath, dest);
                }
                var importer = AssetImporter.GetAtPath(dest) as TextureImporter;
                if (importer)
                {
                    var settings = new TextureImporterSettings();
                    importer.ReadTextureSettings(settings);
                    settings.textureType = TextureImporterType.NormalMap;
                    settings.convertToNormalMap = true;
                    settings.heightmapScale = 0.08f;
                    settings.wrapMode = TextureWrapMode.Repeat;
                    importer.SetTextureSettings(settings);
                    importer.SaveAndReimport();
                }
                var copied = AssetDatabase.LoadAssetAtPath<Texture2D>(dest);
                if (copied) return copied;
            }

            return CreateProceduralNormal("Ondas_Normal");
        }

        static Texture2D CreateProceduralNormal(string name)
        {
            string path = TexDir + "/" + name + ".asset";
            var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (existing) return existing;

            const int size = 128;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true)
            {
                name = name,
                wrapMode = TextureWrapMode.Repeat
            };
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float v = y / (float)size;
                    float l = Mathf.PerlinNoise((u - 1f / size) * 8f, v * 8f);
                    float r = Mathf.PerlinNoise((u + 1f / size) * 8f, v * 8f);
                    float d = Mathf.PerlinNoise(u * 8f, (v - 1f / size) * 8f);
                    float up = Mathf.PerlinNoise(u * 8f, (v + 1f / size) * 8f);
                    var n = new Vector3((l - r) * 2f, (d - up) * 2f, 1f).normalized;
                    pixels[y * size + x] = new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply(true, true);
            AssetDatabase.CreateAsset(tex, path);
            return tex;
        }

        static void CreateWind()
        {
            var wind = new GameObject("Wind Zone").AddComponent<WindZone>();
            wind.mode = WindZoneMode.Directional;
            wind.windMain = 0.6f;
            wind.windTurbulence = 0.4f;
        }

        // ---------------------------------------------------------------- player / camera

        static GameObject CreatePlayer(Terrain terrain)
        {
            GameObject player = null;

            var prefab = FindCharacterPrefab();
            if (prefab)
            {
                player = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                PrefabUtility.UnpackPrefabInstance(player, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
                player.name = "Jogador";
                RemoveStarterComponents(player);

                var animator = player.GetComponentInChildren<Animator>();
                if (animator)
                {
                    if (!animator.runtimeAnimatorController) animator.runtimeAnimatorController = FindThirdPersonController();
                    animator.applyRootMotion = false;
                }
            }
            else
            {
                var model = FindCharacterModel();
                if (model)
                {
                    player = UnityEngine.Object.Instantiate(model);
                    player.name = "Jogador";
                    var animator = player.GetComponentInChildren<Animator>();
                    if (animator)
                    {
                        animator.runtimeAnimatorController = FindThirdPersonController();
                        animator.applyRootMotion = false;
                    }
                }
                else
                {
                    player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                    player.name = "Jogador";
                    var capsule = player.GetComponent<Collider>();
                    if (capsule) UnityEngine.Object.DestroyImmediate(capsule);
                    player.AddComponent<ProceduralAvatar>();
                }
            }

            player.tag = "Player";

            var controller = player.GetComponent<CharacterController>();
            if (!controller) controller = player.AddComponent<CharacterController>();
            controller.center = new Vector3(0f, 0.93f, 0f);
            controller.radius = 0.28f;
            controller.height = 1.8f;
            controller.slopeLimit = 50f;
            controller.stepOffset = 0.3f;

            var playerController = player.GetComponent<PlayerController>();
            if (!playerController) playerController = player.AddComponent<PlayerController>();
            playerController.acoes = LoadInputActions();
            AssignFootstepSounds(playerController);

            Vector3 spawn = new Vector3(0f, 0f, 0f);
            spawn.y = GroundY(terrain, spawn.x, spawn.z) + 1.1f;
            player.transform.position = spawn;

            return player;
        }

        static void RemoveStarterComponents(GameObject player)
        {
            string[] toRemove = { "ThirdPersonController", "BasicRigidBodyPush", "StarterAssetsInputs", "PlayerInput" };
            foreach (var behaviour in player.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (!behaviour) continue;
                if (Array.IndexOf(toRemove, behaviour.GetType().Name) >= 0)
                {
                    UnityEngine.Object.DestroyImmediate(behaviour);
                }
            }
        }

        static void AssignFootstepSounds(PlayerController playerController)
        {
            var serialized = new SerializedObject(playerController);

            var footstepGuids = AssetDatabase.FindAssets("t:AudioClip Player_Footstep");
            Array.Sort(footstepGuids, (a, b) => string.Compare(AssetDatabase.GUIDToAssetPath(a), AssetDatabase.GUIDToAssetPath(b)));
            var footsteps = new List<AudioClip>();
            foreach (var guid in footstepGuids)
            {
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(guid));
                if (clip) footsteps.Add(clip);
            }

            var passos = serialized.FindProperty("sonsPasso");
            if (passos != null && footsteps.Count > 0)
            {
                passos.arraySize = footsteps.Count;
                for (int i = 0; i < footsteps.Count; i++)
                {
                    passos.GetArrayElementAtIndex(i).objectReferenceValue = footsteps[i];
                }
            }

            var landGuid = AssetDatabase.FindAssets("t:AudioClip Player_Land");
            if (landGuid.Length > 0)
            {
                var land = AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(landGuid[0]));
                var aterrissagem = serialized.FindProperty("somAterrissagem");
                if (aterrissagem != null && land) aterrissagem.objectReferenceValue = land;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        static void CreateCamera(GameObject player)
        {
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            var cam = go.AddComponent<Camera>();
            cam.fieldOfView = 65f;
            cam.allowHDR = true;
            cam.farClipPlane = 1500f;

            var data = go.AddComponent<UniversalAdditionalCameraData>();
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            data.antialiasingQuality = AntialiasingQuality.High;

            go.AddComponent<AudioListener>();

            var follow = go.AddComponent<CameraSeguir>();
            follow.alvo = player.transform;
            follow.distancia = 5f;
            follow.alturaDoFoco = 1.5f;
            follow.sensibilidade = 0.15f;
            follow.anguloMinimo = -20f;
            follow.anguloMaximo = 70f;
            follow.acoes = LoadInputActions();

            go.transform.position = player.transform.position + new Vector3(0f, 3f, -5f);
        }

        // ---------------------------------------------------------------- crystals

        static void CreateCrystals(Terrain terrain)
        {
            var prefab = EnsureCrystalPrefab();
            var parent = new GameObject("Cristais").transform;

            const int total = 10;
            for (int i = 0; i < total; i++)
            {
                float angle = i * Mathf.PI * 2f / total;
                float radius = i % 3 == 0 ? 55f : 95f;
                float x = Mathf.Cos(angle) * radius;
                float z = Mathf.Sin(angle) * radius;

                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                instance.name = $"Cristal_{i + 1:00}";
                instance.transform.SetParent(parent, false);
                instance.transform.position = new Vector3(x, GroundY(terrain, x, z) + 1.2f, z);
                instance.transform.rotation = Quaternion.Euler(45f, 0f, 45f);
            }
        }

        static GameObject EnsureCrystalPrefab()
        {
            string path = PrefabDir + "/Cristal.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing) return existing;

            var root = new GameObject("Cristal");
            var box = root.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(1.2f, 1.6f, 1.2f);
            root.AddComponent<Cristal>();

            var forma = GameObject.CreatePrimitive(PrimitiveType.Cube);
            forma.name = "Forma";
            forma.transform.SetParent(root.transform, false);
            forma.transform.localRotation = Quaternion.Euler(45f, 0f, 45f);
            forma.transform.localScale = new Vector3(0.45f, 0.7f, 0.45f);
            UnityEngine.Object.DestroyImmediate(forma.GetComponent<Collider>());
            forma.GetComponent<MeshRenderer>().sharedMaterial =
                MakeMaterial("Cristal", new Color(13f / 255f, 153f / 255f, 217f / 255f, 1f), 0.9f, false, new Color(26f / 255f, 179f / 255f, 1f) * 0.8f);

            var glow = new GameObject("Brilho").AddComponent<Light>();
            glow.transform.SetParent(root.transform, false);
            glow.type = LightType.Point;
            glow.color = new Color(77f / 255f, 217f / 255f, 1f);
            glow.range = 5f;
            glow.intensity = 3f;
            glow.shadows = LightShadows.None;

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        // ---------------------------------------------------------------- UI / manager

        static void CreateInterfaceAndManager()
        {
            var canvasObject = new GameObject("Interface", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            TMP_Text textoPontos = CreateText(canvasObject.transform, "TextoPontos",
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(24f, -20f), new Vector2(600f, 80f), 48f, TextAlignmentOptions.TopLeft, "Cristais: 0/0");

            TMP_Text textoTempo = CreateText(canvasObject.transform, "TextoTempo",
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-24f, -20f), new Vector2(400f, 80f), 48f, TextAlignmentOptions.TopRight, "00:00");

            var panelObject = new GameObject("PainelVitoria", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            panelObject.transform.SetParent(canvasObject.transform, false);
            var panelRect = panelObject.GetComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;
            panelObject.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.58f);

            TMP_Text textoVitoria = CreateText(panelObject.transform, "TextoVitoria",
                new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0.5f, 0.5f),
                Vector2.zero, Vector2.zero, 64f, TextAlignmentOptions.Center, "Voce venceu!");
            var vRect = textoVitoria.rectTransform;
            vRect.anchorMin = Vector2.zero;
            vRect.anchorMax = Vector2.one;
            vRect.offsetMin = new Vector2(80f, 80f);
            vRect.offsetMax = new Vector2(-80f, -80f);

            panelObject.SetActive(false);

            var managerObject = new GameObject("GameManager");
            var manager = managerObject.AddComponent<GameManager>();
            manager.textoPontos = textoPontos;
            manager.textoTempo = textoTempo;
            manager.painelVitoria = panelObject;
            manager.textoVitoria = textoVitoria;
            manager.tempoLimite = 120f;
            managerObject.AddComponent<ContadorFPS>();
        }

        static TextMeshProUGUI CreateText(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 pivot, Vector2 anchoredPos, Vector2 size, float fontSize, TextAlignmentOptions align, string text)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var tmp = go.AddComponent<TextMeshProUGUI>();
            var rect = tmp.rectTransform;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = size;
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = align;
            tmp.color = Color.white;

            var fonte = tmp.font ? tmp.font : TMP_Settings.defaultFontAsset;
            if (fonte) tmp.fontSharedMaterial = EnsureOutlineMaterial(fonte);
            return tmp;
        }

        static Material EnsureOutlineMaterial(TMP_FontAsset fonte)
        {
            if (!fonte || !fonte.material) return null;

            string path = MatDir + "/TMP_Outline.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!mat)
            {
                mat = new Material(fonte.material) { name = "TMP_Outline" };
                SaveAsset(mat, path);
            }

            mat.EnableKeyword("OUTLINE_ON");
            mat.SetFloat("_OutlineWidth", 0.2f);
            mat.SetColor("_OutlineColor", Color.black);
            mat.SetFloat("_OutlineSoftness", 0f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        // ---------------------------------------------------------------- helpers

        static Material MakeMaterial(string name, Color color, float smoothness, bool transparent, Color emission)
        {
            string path = MatDir + "/" + name + ".mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing) return existing;

            var material = new Material(litShader) { name = name };
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", smoothness);

            if (transparent)
            {
                material.SetFloat("_Surface", 1f);
                material.SetFloat("_Blend", 0f);
                material.SetOverrideTag("RenderType", "Transparent");
                material.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
                material.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
                material.SetInt("_ZWrite", 0);
                material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                material.renderQueue = (int)RenderQueue.Transparent;
            }

            if (emission.maxColorComponent > 0f)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", emission);
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }

            SaveAsset(material, path);
            return material;
        }

        static void AddPrefabs(List<GameObject> list, string nameContains)
        {
            var prefab = FindAsset<GameObject>("t:Prefab", nameContains);
            if (prefab && !list.Contains(prefab)) list.Add(prefab);
        }

        static T FindAsset<T>(string filter, string nameContains) where T : UnityEngine.Object
        {
            var guids = AssetDatabase.FindAssets(filter);
            foreach (var guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.StartsWith("Assets/Ilha")) continue;
                string name = Path.GetFileNameWithoutExtension(path);
                if (name.IndexOf(nameContains, StringComparison.OrdinalIgnoreCase) < 0) continue;
                var asset = AssetDatabase.LoadAssetAtPath<T>(path);
                if (asset) return asset;
            }
            return null;
        }

        static GameObject FindCharacterPrefab()
        {
            var prefab = FindAsset<GameObject>("t:Prefab", "PlayerArmature");
            if (prefab) return prefab;
            return FindAsset<GameObject>("t:Prefab", "PlayerCapsule");
        }

        static GameObject FindCharacterModel()
        {
            string[] hints = { "Armature", "ThirdPerson", "Character" };
            foreach (var hint in hints)
            {
                var model = FindAsset<GameObject>("t:Model", hint);
                if (model) return model;
            }
            return null;
        }

        static RuntimeAnimatorController FindThirdPersonController()
        {
            string[] hints = { "ThirdPerson", "StarterAssets", "Locomotion" };
            foreach (var hint in hints)
            {
                var controller = FindAsset<RuntimeAnimatorController>("t:AnimatorController", hint);
                if (controller) return controller;
            }
            return null;
        }

        static InputActionAsset LoadInputActions()
        {
            const string path = IlhaDir + "/Input/IlhaInputActions.inputactions";
            var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(path);
            if (asset) return asset;

            foreach (var guid in AssetDatabase.FindAssets("t:InputActionAsset"))
            {
                string candidate = AssetDatabase.GUIDToAssetPath(guid);
                if (candidate.StartsWith(IlhaDir)) return AssetDatabase.LoadAssetAtPath<InputActionAsset>(candidate);
            }
            return null;
        }

        static float GroundY(Terrain terrain, float x, float z)
        {
            Physics.SyncTransforms();
            Vector3 origin = new Vector3(x, terrain.transform.position.y + terrain.terrainData.size.y + 50f, z);
            if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 500f)) return hit.point.y;
            return terrain.SampleHeight(new Vector3(x, 0f, z)) + terrain.transform.position.y;
        }

        static void SaveAsset(UnityEngine.Object asset, string path)
        {
            var existing = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(path);
            if (existing && existing != asset) AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(asset, path);
        }

        static void AddSceneToBuild()
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (!scenes.Exists(s => s.path == ScenePath))
            {
                scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            }
            else
            {
                int i = scenes.FindIndex(s => s.path == ScenePath);
                scenes[i].enabled = true;
            }
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
