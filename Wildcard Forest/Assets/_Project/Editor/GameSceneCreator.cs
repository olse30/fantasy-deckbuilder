using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;
using WildcardForest.Economy;
using WildcardForest.Events;
using WildcardForest.Grid;
using WildcardForest.Hero;
using WildcardForest.Runtime;
using WildcardForest.UI;

namespace WildcardForest.Editor
{
    /// <summary>
    /// Editor utility that programmatically builds the complete game scene with all
    /// GameObjects, components, ScriptableObject assets, prefabs, and cross-references wired.
    /// Auto-creates scene on recompile if missing. Use Validate to fix broken references.
    /// </summary>
    public static class GameSceneCreator
    {
        private const string ScenePath = "Assets/_Project/Scenes/GameScene.unity";
        private const string TreeDataPath = "Assets/_Project/Grid/Data/Trees";
        private const string LootDataPath = "Assets/_Project/Grid/Data/Loot";
        private const string PrefabPath = "Assets/_Project/Grid/Prefabs";
        private const string HeroDataPath = "Assets/_Project/Hero/Data";
        private const string EventChannelsPath = "Assets/_Project/Events/Channels";

        /// <summary>
        /// Auto-creates scene on domain reload if it doesn't exist.
        /// </summary>
        [InitializeOnLoadMethod]
        private static void AutoCreateIfMissing()
        {
            if (!System.IO.File.Exists(
                    System.IO.Path.Combine(Application.dataPath, "../", ScenePath)))
            {
                // Delay to avoid running during import
                EditorApplication.delayCall += () =>
                {
                    Debug.Log("[GameSceneCreator] GameScene.unity not found — creating...");
                    CreateGameScene();
                };
            }
        }

        [MenuItem("Wildcard Forest/Create Game Scene")]
        public static void CreateGameScene()
        {
            // Ensure directories exist
            EnsureDirectoryExists(TreeDataPath);
            EnsureDirectoryExists(LootDataPath);
            EnsureDirectoryExists(PrefabPath);
            EnsureDirectoryExists(HeroDataPath);
            EnsureDirectoryExists("Assets/_Project/Scenes");

            // Load or create all SO assets
            var assets = LoadOrCreateAllAssets();

            // Create new scene
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // Build scene hierarchy
            BuildScene(assets);

            // Save scene
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuildSettings();
            AssetDatabase.Refresh();

            Debug.Log($"[GameSceneCreator] Game scene created at {ScenePath}");
        }

        /// <summary>
        /// Validates and repairs all SerializeField references in the current scene.
        /// Does NOT recreate the scene — only fixes broken/null references.
        /// </summary>
        [MenuItem("Wildcard Forest/Validate Scene References")]
        public static void ValidateSceneReferences()
        {
            var assets = LoadOrCreateAllAssets();
            int fixes = 0;

            // --- GridManager ---
            var gridManager = Object.FindFirstObjectByType<GridManager>();
            if (gridManager != null)
            {
                var so = new SerializedObject(gridManager);
                fixes += FixRef(so, "_gridConfig", assets.gridConfig);
                fixes += FixArrayRef(so, "_treeTypes", new Object[] { assets.saplingData, assets.oakData, assets.ancientData });
                fixes += FixArrayRef(so, "_lootTypes", new Object[] { assets.goldChestData });
                fixes += FixRef(so, "_groundTilePrefab", assets.groundPrefab);
                fixes += FixArrayRef(so, "_treePrefabs", new Object[] { assets.saplingPrefab, assets.oakPrefab, assets.ancientPrefab });
                fixes += FixRef(so, "_lootPrefab", assets.chestPrefab);
                fixes += FixRef(so, "_treeFelledEvent", assets.onTreeFelled);
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(gridManager);
            }
            else
            {
                Debug.LogWarning("[Validate] GridManager not found in scene.");
            }

            // --- HeroController ---
            var heroController = Object.FindFirstObjectByType<HeroController>();
            if (heroController != null)
            {
                var so = new SerializedObject(heroController);
                fixes += FixRef(so, "_config", assets.heroConfig);
                fixes += FixRef(so, "_gridConfig", assets.gridConfig);
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(heroController);
            }
            else
            {
                Debug.LogWarning("[Validate] HeroController not found in scene.");
            }

            // --- HeroCombat ---
            var heroCombat = Object.FindFirstObjectByType<HeroCombat>();
            if (heroCombat != null)
            {
                var so = new SerializedObject(heroCombat);
                fixes += FixRef(so, "_config", assets.heroConfig);
                fixes += FixRef(so, "_treeFelledEvent", assets.onTreeFelled);
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(heroCombat);
            }
            else
            {
                Debug.LogWarning("[Validate] HeroCombat not found in scene.");
            }

            // --- GoldManager ---
            var goldManager = Object.FindFirstObjectByType<GoldManager>();
            if (goldManager != null)
            {
                var so = new SerializedObject(goldManager);
                fixes += FixRef(so, "_treeFelledEvent", assets.onTreeFelled);
                fixes += FixRef(so, "_onGoldChanged", assets.onGoldChanged);
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(goldManager);
            }
            else
            {
                Debug.LogWarning("[Validate] GoldManager not found in scene.");
            }

            // --- UIDocument ---
            var uiDoc = Object.FindFirstObjectByType<UIDocument>();
            if (uiDoc != null)
            {
                var so = new SerializedObject(uiDoc);
                fixes += FixRef(so, "m_PanelSettings", assets.panelSettings);
                var uxmlAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/_Project/UI/GoldCounter.uxml");
                if (uxmlAsset != null)
                    fixes += FixRef(so, "m_VisualTreeAsset", uxmlAsset);
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(uiDoc);
            }

            // --- GoldCounterUI ---
            var goldCounterUI = Object.FindFirstObjectByType<GoldCounterUI>();
            if (goldCounterUI != null && uiDoc != null)
            {
                var so = new SerializedObject(goldCounterUI);
                fixes += FixRef(so, "_uiDocument", uiDoc);
                fixes += FixRef(so, "_onGoldChanged", assets.onGoldChanged);
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(goldCounterUI);
            }

            // --- GameBootstrap ---
            var bootstrap = Object.FindFirstObjectByType<GameBootstrap>();
            if (bootstrap != null)
            {
                var so = new SerializedObject(bootstrap);
                if (gridManager != null) fixes += FixRef(so, "_gridManager", gridManager);
                if (heroController != null) fixes += FixRef(so, "_heroController", heroController);
                fixes += FixRef(so, "_heroPrefab", assets.heroPrefab);
                fixes += FixRef(so, "_heroConfig", assets.heroConfig);
                fixes += FixRef(so, "_gridConfig", assets.gridConfig);
                fixes += FixRef(so, "_treeFelledEvent", assets.onTreeFelled);
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(bootstrap);
            }
            else
            {
                Debug.LogWarning("[Validate] GameBootstrap not found in scene.");
            }

            // --- CinemachineCamera follow target ---
            var cmCamType = System.Type.GetType("Unity.Cinemachine.CinemachineCamera, Unity.Cinemachine");
            if (cmCamType != null && heroController != null)
            {
                var cmCam = Object.FindFirstObjectByType(cmCamType) as Component;
                if (cmCam != null)
                {
                    var cmSo = new SerializedObject(cmCam);
                    var followProp = cmSo.FindProperty("m_Follow");
                    if (followProp != null && followProp.objectReferenceValue == null)
                    {
                        followProp.objectReferenceValue = heroController.transform;
                        cmSo.ApplyModifiedPropertiesWithoutUndo();
                        fixes++;
                    }
                }
            }

            if (fixes > 0)
            {
                EditorSceneManager.MarkSceneDirty(
                    UnityEngine.SceneManagement.SceneManager.GetActiveScene());
                Debug.Log($"[Validate] Fixed {fixes} broken reference(s). Save the scene.");
            }
            else
            {
                Debug.Log("[Validate] All scene references are valid.");
            }
        }

        private struct SceneAssets
        {
            public GridConfig gridConfig;
            public TreeData saplingData, oakData, ancientData;
            public LootData goldChestData;
            public HeroConfig heroConfig;
            public TreeFelledEvent onTreeFelled;
            public IntEvent onGoldChanged;
            public PanelSettings panelSettings;
            public GameObject saplingPrefab, oakPrefab, ancientPrefab;
            public GameObject chestPrefab, groundPrefab, heroPrefab;
        }

        private static SceneAssets LoadOrCreateAllAssets()
        {
            var a = new SceneAssets();

            a.gridConfig = CreateOrLoadAsset<GridConfig>(
                "Assets/_Project/Grid/Data/GridConfig.asset",
                so =>
                {
                    SetField(so, "_columnCount", 5);
                    SetField(so, "_cellSize", 2f);
                    SetField(so, "_rowsAhead", 10);
                    SetField(so, "_rowsBehind", 3);
                    SetField(so, "_lootFrequency", 0.06f);
                });

            a.saplingPrefab = CreateTreePrefab("Sapling", new Color(0.4f, 0.9f, 0.3f), 0.6f);
            a.oakPrefab = CreateTreePrefab("Oak", new Color(0.55f, 0.35f, 0.15f), 1.0f);
            a.ancientPrefab = CreateTreePrefab("Ancient", new Color(0.1f, 0.5f, 0.1f), 1.4f);

            a.saplingData = CreateOrLoadAsset<TreeData>($"{TreeDataPath}/Sapling.asset", so =>
            {
                SetField(so, "_treeName", "Sapling");
                SetField(so, "_treeType", (int)TreeType.Sapling);
                SetField(so, "_maxHp", 2); SetField(so, "_goldValue", 1);
                SetField(so, "_spawnWeight", 5f);
                SetFieldObject(so, "_prefab", a.saplingPrefab);
            });
            a.oakData = CreateOrLoadAsset<TreeData>($"{TreeDataPath}/Oak.asset", so =>
            {
                SetField(so, "_treeName", "Oak");
                SetField(so, "_treeType", (int)TreeType.Oak);
                SetField(so, "_maxHp", 4); SetField(so, "_goldValue", 3);
                SetField(so, "_spawnWeight", 3f);
                SetFieldObject(so, "_prefab", a.oakPrefab);
            });
            a.ancientData = CreateOrLoadAsset<TreeData>($"{TreeDataPath}/Ancient.asset", so =>
            {
                SetField(so, "_treeName", "Ancient");
                SetField(so, "_treeType", (int)TreeType.Ancient);
                SetField(so, "_maxHp", 8); SetField(so, "_goldValue", 8);
                SetField(so, "_spawnWeight", 1f);
                SetFieldObject(so, "_prefab", a.ancientPrefab);
            });

            a.chestPrefab = CreateChestPrefab();
            a.goldChestData = CreateOrLoadAsset<LootData>($"{LootDataPath}/GoldChest.asset", so =>
            {
                SetField(so, "_lootName", "Gold Chest");
                SetField(so, "_goldMin", 5); SetField(so, "_goldMax", 15);
                SetField(so, "_spawnWeight", 1f);
                SetFieldObject(so, "_prefab", a.chestPrefab);
            });

            a.groundPrefab = CreateGroundPrefab(a.gridConfig.CellSize);
            a.heroPrefab = LoadHeroPrefab();

            a.heroConfig = CreateOrLoadAsset<HeroConfig>($"{HeroDataPath}/HeroConfig.asset", so =>
            {
                SetField(so, "_baseDamage", 1);
                SetField(so, "_walkSpeed", 5f);
                SetField(so, "_attackInterval", 0.5f);
            });

            a.onTreeFelled = CreateOrLoadAsset<TreeFelledEvent>(
                $"{EventChannelsPath}/OnTreeFelled.asset", _ => { });
            a.onGoldChanged = CreateOrLoadAsset<IntEvent>(
                $"{EventChannelsPath}/OnGoldChanged.asset", _ => { });

            EnsureDirectoryExists("Assets/_Project/UI");
            a.panelSettings = CreateOrLoadAsset<PanelSettings>(
                "Assets/_Project/UI/PanelSettings.asset", so =>
                {
                    var scaleModeProp = so.FindProperty("m_ScaleMode");
                    if (scaleModeProp != null) scaleModeProp.intValue = 1;
                    var refResProp = so.FindProperty("m_ReferenceResolution");
                    if (refResProp != null) refResProp.vector2IntValue = new Vector2Int(1920, 1080);
                });

            return a;
        }

        private static void BuildScene(SceneAssets a)
        {
            // --- 1. Directional Light ---
            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1f;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            // --- 2. Main Camera ---
            var mainCamera = Camera.main;
            if (mainCamera == null)
            {
                var camGo = new GameObject("Main Camera");
                mainCamera = camGo.AddComponent<Camera>();
                camGo.tag = "MainCamera";
            }
            float camX = a.gridConfig.CellSize * a.gridConfig.ColumnCount / 2f;
            mainCamera.transform.position = new Vector3(camX, 15f, -5f);
            mainCamera.transform.rotation = Quaternion.Euler(55f, 0f, 0f);
            mainCamera.gameObject.AddComponent<AudioListener>();

            // Add CinemachineBrain
            var brainType = System.Type.GetType("Unity.Cinemachine.CinemachineBrain, Unity.Cinemachine");
            if (brainType != null && mainCamera.GetComponent(brainType) == null)
                mainCamera.gameObject.AddComponent(brainType);

            // --- 3. CinemachineCamera ---
            GameObject cmGo = null;
            var cmCamType = System.Type.GetType("Unity.Cinemachine.CinemachineCamera, Unity.Cinemachine");
            if (cmCamType != null)
            {
                cmGo = new GameObject("CinemachineCamera");
                cmGo.transform.position = new Vector3(camX, 15f, -8f);
                cmGo.transform.rotation = Quaternion.Euler(55f, 0f, 0f);
                var cmCam = cmGo.AddComponent(cmCamType);

                var followType = System.Type.GetType("Unity.Cinemachine.CinemachineFollow, Unity.Cinemachine");
                if (followType != null)
                {
                    var follow = cmGo.AddComponent(followType);
                    var followSo = new SerializedObject(follow);
                    var offsetProp = followSo.FindProperty("m_FollowOffset");
                    if (offsetProp != null) offsetProp.vector3Value = new Vector3(0f, 15f, -8f);
                    followSo.ApplyModifiedPropertiesWithoutUndo();
                }
            }

            // --- 4. GridManager ---
            var gridGo = new GameObject("GridManager");
            var gridManager = gridGo.AddComponent<GridManager>();
            {
                var so = new SerializedObject(gridManager);
                so.FindProperty("_gridConfig").objectReferenceValue = a.gridConfig;

                var treeTypesProp = so.FindProperty("_treeTypes");
                treeTypesProp.arraySize = 3;
                treeTypesProp.GetArrayElementAtIndex(0).objectReferenceValue = a.saplingData;
                treeTypesProp.GetArrayElementAtIndex(1).objectReferenceValue = a.oakData;
                treeTypesProp.GetArrayElementAtIndex(2).objectReferenceValue = a.ancientData;

                var lootTypesProp = so.FindProperty("_lootTypes");
                lootTypesProp.arraySize = 1;
                lootTypesProp.GetArrayElementAtIndex(0).objectReferenceValue = a.goldChestData;

                so.FindProperty("_groundTilePrefab").objectReferenceValue = a.groundPrefab;

                var treePrefabsProp = so.FindProperty("_treePrefabs");
                treePrefabsProp.arraySize = 3;
                treePrefabsProp.GetArrayElementAtIndex(0).objectReferenceValue = a.saplingPrefab;
                treePrefabsProp.GetArrayElementAtIndex(1).objectReferenceValue = a.oakPrefab;
                treePrefabsProp.GetArrayElementAtIndex(2).objectReferenceValue = a.ancientPrefab;

                so.FindProperty("_lootPrefab").objectReferenceValue = a.chestPrefab;
                so.FindProperty("_treeFelledEvent").objectReferenceValue = a.onTreeFelled;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            // --- 5. Hero (prefab instance with overrides) ---
            GameObject heroGo;
            if (a.heroPrefab != null)
            {
                heroGo = (GameObject)PrefabUtility.InstantiatePrefab(a.heroPrefab);
            }
            else
            {
                heroGo = new GameObject("Hero");
                heroGo.AddComponent<HeroController>();
                heroGo.AddComponent<HeroCombat>();
            }
            heroGo.transform.position = new Vector3(0f, 0.5f, 0f);

            var heroController = heroGo.GetComponent<HeroController>();
            var heroCombat = heroGo.GetComponent<HeroCombat>();
            {
                var so = new SerializedObject(heroController);
                so.FindProperty("_config").objectReferenceValue = a.heroConfig;
                so.FindProperty("_gridConfig").objectReferenceValue = a.gridConfig;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            {
                var so = new SerializedObject(heroCombat);
                so.FindProperty("_config").objectReferenceValue = a.heroConfig;
                so.FindProperty("_treeFelledEvent").objectReferenceValue = a.onTreeFelled;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            // Set CinemachineCamera follow target
            if (cmGo != null && cmCamType != null)
            {
                var cmCam = cmGo.GetComponent(cmCamType);
                if (cmCam != null)
                {
                    var cmSo = new SerializedObject(cmCam);
                    var followTargetProp = cmSo.FindProperty("m_Follow");
                    if (followTargetProp != null)
                    {
                        followTargetProp.objectReferenceValue = heroGo.transform;
                        cmSo.ApplyModifiedPropertiesWithoutUndo();
                    }
                }
            }

            // --- 6. GoldManager ---
            var goldGo = new GameObject("GoldManager");
            var goldManager = goldGo.AddComponent<GoldManager>();
            {
                var so = new SerializedObject(goldManager);
                so.FindProperty("_treeFelledEvent").objectReferenceValue = a.onTreeFelled;
                so.FindProperty("_onGoldChanged").objectReferenceValue = a.onGoldChanged;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            // --- 7. UIDocument (Gold Counter) ---
            var uiGo = new GameObject("GoldCounterUI");
            var uiDoc = uiGo.AddComponent<UIDocument>();
            var goldCounterUI = uiGo.AddComponent<GoldCounterUI>();

            var uxmlAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/_Project/UI/GoldCounter.uxml");
            {
                var so = new SerializedObject(uiDoc);
                so.FindProperty("m_PanelSettings").objectReferenceValue = a.panelSettings;
                if (uxmlAsset != null)
                    so.FindProperty("m_VisualTreeAsset").objectReferenceValue = uxmlAsset;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            {
                var so = new SerializedObject(goldCounterUI);
                so.FindProperty("_uiDocument").objectReferenceValue = uiDoc;
                so.FindProperty("_onGoldChanged").objectReferenceValue = a.onGoldChanged;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            // --- 8. GameBootstrap ---
            var bootstrapGo = new GameObject("GameBootstrap");
            var bootstrap = bootstrapGo.AddComponent<GameBootstrap>();
            {
                var so = new SerializedObject(bootstrap);
                so.FindProperty("_gridManager").objectReferenceValue = gridManager;
                so.FindProperty("_heroController").objectReferenceValue = heroController;
                so.FindProperty("_heroPrefab").objectReferenceValue = a.heroPrefab;
                so.FindProperty("_heroConfig").objectReferenceValue = a.heroConfig;
                so.FindProperty("_gridConfig").objectReferenceValue = a.gridConfig;
                so.FindProperty("_treeFelledEvent").objectReferenceValue = a.onTreeFelled;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            // Remove duplicate directional lights from NewScene template
            var lights = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
            foreach (var l in lights)
            {
                if (l.gameObject != lightGo && l.type == LightType.Directional)
                    Object.DestroyImmediate(l.gameObject);
            }
        }

        /// <summary>
        /// Loads the Hero prefab from disk. Returns null if not found (BuildScene handles this).
        /// </summary>
        private static GameObject LoadHeroPrefab()
        {
            return AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabPath}/Hero.prefab");
        }

        private static int FixRef(SerializedObject so, string propName, Object target)
        {
            var prop = so.FindProperty(propName);
            if (prop == null) return 0;
            if (prop.objectReferenceValue != null) return 0;
            prop.objectReferenceValue = target;
            return 1;
        }

        private static int FixArrayRef(SerializedObject so, string propName, Object[] targets)
        {
            var prop = so.FindProperty(propName);
            if (prop == null || !prop.isArray) return 0;

            int fixes = 0;
            if (prop.arraySize != targets.Length)
            {
                prop.arraySize = targets.Length;
                fixes++;
            }
            for (int i = 0; i < targets.Length; i++)
            {
                var elem = prop.GetArrayElementAtIndex(i);
                if (elem.objectReferenceValue == null || elem.objectReferenceValue != targets[i])
                {
                    elem.objectReferenceValue = targets[i];
                    fixes++;
                }
            }
            return fixes;
        }

        private static GameObject CreateTreePrefab(string name, Color color, float height)
        {
            string path = $"{PrefabPath}/{name}Tree.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing;

            var root = new GameObject(name + "Tree");
            var trunk = GameObject.CreatePrimitive(PrimitiveType.Cube);
            trunk.name = "Trunk";
            trunk.transform.SetParent(root.transform);
            trunk.transform.localPosition = new Vector3(0f, height * 0.5f, 0f);
            trunk.transform.localScale = new Vector3(0.3f, height, 0.3f);
            var trunkMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            trunkMat.color = new Color(0.45f, 0.3f, 0.15f);
            trunk.GetComponent<MeshRenderer>().sharedMaterial = trunkMat;

            var foliage = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            foliage.name = "Foliage";
            foliage.transform.SetParent(root.transform);
            foliage.transform.localPosition = new Vector3(0f, height + 0.3f, 0f);
            float foliageSize = 0.5f + height * 0.3f;
            foliage.transform.localScale = new Vector3(foliageSize, foliageSize, foliageSize);
            var foliageMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            foliageMat.color = color;
            foliage.GetComponent<MeshRenderer>().sharedMaterial = foliageMat;

            root.AddComponent<Grid.TreeView>();
            Object.DestroyImmediate(trunk.GetComponent<Collider>());
            Object.DestroyImmediate(foliage.GetComponent<Collider>());

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject CreateChestPrefab()
        {
            string path = $"{PrefabPath}/GoldChest.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing;

            var root = GameObject.CreatePrimitive(PrimitiveType.Cube);
            root.name = "GoldChest";
            root.transform.localScale = new Vector3(0.6f, 0.5f, 0.4f);
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.color = new Color(1f, 0.85f, 0.1f);
            root.GetComponent<MeshRenderer>().sharedMaterial = mat;
            root.AddComponent<LootView>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject CreateGroundPrefab(float cellSize)
        {
            string path = $"{PrefabPath}/GroundTile.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing;

            var root = GameObject.CreatePrimitive(PrimitiveType.Cube);
            root.name = "GroundTile";
            root.transform.localScale = new Vector3(cellSize * 0.95f, 0.1f, cellSize * 0.95f);
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.color = new Color(0.5f, 0.75f, 0.3f);
            root.GetComponent<MeshRenderer>().sharedMaterial = mat;
            root.AddComponent<GroundTile>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static T CreateOrLoadAsset<T>(string path, System.Action<SerializedObject> configure)
            where T : ScriptableObject
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;

            var instance = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(instance, path);

            var so = new SerializedObject(instance);
            configure(so);
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorUtility.SetDirty(instance);
            AssetDatabase.SaveAssets();
            return instance;
        }

        private static void AddToBuildSettings()
        {
            var buildScenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(
                EditorBuildSettings.scenes);
            foreach (var bs in buildScenes)
            {
                if (bs.path == ScenePath) return;
            }
            buildScenes.Add(new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = buildScenes.ToArray();
        }

        private static void SetField(SerializedObject so, string fieldName, int value)
        {
            var prop = so.FindProperty(fieldName);
            if (prop != null) prop.intValue = value;
        }

        private static void SetField(SerializedObject so, string fieldName, float value)
        {
            var prop = so.FindProperty(fieldName);
            if (prop != null) prop.floatValue = value;
        }

        private static void SetField(SerializedObject so, string fieldName, string value)
        {
            var prop = so.FindProperty(fieldName);
            if (prop != null) prop.stringValue = value;
        }

        private static void SetFieldObject(SerializedObject so, string fieldName, Object value)
        {
            var prop = so.FindProperty(fieldName);
            if (prop != null) prop.objectReferenceValue = value;
        }

        private static void EnsureDirectoryExists(string path)
        {
            if (!AssetDatabase.IsValidFolder(path))
            {
                var parts = path.Split('/');
                string current = parts[0];
                for (int i = 1; i < parts.Length; i++)
                {
                    string next = current + "/" + parts[i];
                    if (!AssetDatabase.IsValidFolder(next))
                        AssetDatabase.CreateFolder(current, parts[i]);
                    current = next;
                }
            }
        }
    }
}
