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
    /// Run via menu: Wildcard Forest > Create Game Scene.
    /// </summary>
    public static class GameSceneCreator
    {
        private const string ScenePath = "Assets/_Project/Scenes/GameScene.unity";
        private const string TreeDataPath = "Assets/_Project/Grid/Data/Trees";
        private const string LootDataPath = "Assets/_Project/Grid/Data/Loot";
        private const string PrefabPath = "Assets/_Project/Grid/Prefabs";
        private const string HeroDataPath = "Assets/_Project/Hero/Data";
        private const string EventChannelsPath = "Assets/_Project/Events/Channels";

        [MenuItem("Wildcard Forest/Create Game Scene")]
        public static void CreateGameScene()
        {
            // Ensure directories exist
            EnsureDirectoryExists(TreeDataPath);
            EnsureDirectoryExists(LootDataPath);
            EnsureDirectoryExists(PrefabPath);
            EnsureDirectoryExists(HeroDataPath);
            EnsureDirectoryExists("Assets/_Project/Scenes");

            // Create SO assets
            var gridConfig = CreateOrLoadAsset<GridConfig>(
                "Assets/_Project/Grid/Data/GridConfig.asset",
                so =>
                {
                    SetField(so, "_columnCount", 5);
                    SetField(so, "_cellSize", 2f);
                    SetField(so, "_rowsAhead", 10);
                    SetField(so, "_rowsBehind", 3);
                    SetField(so, "_lootFrequency", 0.06f);
                });

            // Create tree data assets
            var saplingPrefab = CreateTreePrefab("Sapling", new Color(0.4f, 0.9f, 0.3f), 0.6f);
            var oakPrefab = CreateTreePrefab("Oak", new Color(0.55f, 0.35f, 0.15f), 1.0f);
            var ancientPrefab = CreateTreePrefab("Ancient", new Color(0.1f, 0.5f, 0.1f), 1.4f);

            var saplingData = CreateOrLoadAsset<TreeData>(
                $"{TreeDataPath}/Sapling.asset",
                so =>
                {
                    SetField(so, "_treeName", "Sapling");
                    SetField(so, "_treeType", (int)TreeType.Sapling);
                    SetField(so, "_maxHp", 2);
                    SetField(so, "_goldValue", 1);
                    SetField(so, "_spawnWeight", 5f);
                    SetFieldObject(so, "_prefab", saplingPrefab);
                });

            var oakData = CreateOrLoadAsset<TreeData>(
                $"{TreeDataPath}/Oak.asset",
                so =>
                {
                    SetField(so, "_treeName", "Oak");
                    SetField(so, "_treeType", (int)TreeType.Oak);
                    SetField(so, "_maxHp", 4);
                    SetField(so, "_goldValue", 3);
                    SetField(so, "_spawnWeight", 3f);
                    SetFieldObject(so, "_prefab", oakPrefab);
                });

            var ancientData = CreateOrLoadAsset<TreeData>(
                $"{TreeDataPath}/Ancient.asset",
                so =>
                {
                    SetField(so, "_treeName", "Ancient");
                    SetField(so, "_treeType", (int)TreeType.Ancient);
                    SetField(so, "_maxHp", 8);
                    SetField(so, "_goldValue", 8);
                    SetField(so, "_spawnWeight", 1f);
                    SetFieldObject(so, "_prefab", ancientPrefab);
                });

            // Create loot data
            var chestPrefab = CreateChestPrefab();
            var goldChestData = CreateOrLoadAsset<LootData>(
                $"{LootDataPath}/GoldChest.asset",
                so =>
                {
                    SetField(so, "_lootName", "Gold Chest");
                    SetField(so, "_goldMin", 5);
                    SetField(so, "_goldMax", 15);
                    SetField(so, "_spawnWeight", 1f);
                    SetFieldObject(so, "_prefab", chestPrefab);
                });

            // Create ground tile prefab
            var groundPrefab = CreateGroundPrefab(gridConfig.CellSize);

            // Create hero config
            var heroConfig = CreateOrLoadAsset<HeroConfig>(
                $"{HeroDataPath}/HeroConfig.asset",
                so =>
                {
                    SetField(so, "_baseDamage", 1);
                    SetField(so, "_walkSpeed", 5f);
                    SetField(so, "_attackInterval", 0.5f);
                });

            // Create event channel assets
            var onTreeFelled = CreateOrLoadAsset<TreeFelledEvent>(
                $"{EventChannelsPath}/OnTreeFelled.asset", _ => { });
            var onGoldChanged = CreateOrLoadAsset<IntEvent>(
                $"{EventChannelsPath}/OnGoldChanged.asset", _ => { });

            // Create new scene
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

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
            float camX = gridConfig.CellSize * gridConfig.ColumnCount / 2f;
            mainCamera.transform.position = new Vector3(camX, 15f, -5f);
            mainCamera.transform.rotation = Quaternion.Euler(55f, 0f, 0f);

            // Add CinemachineBrain to Main Camera
            var brainType = System.Type.GetType("Unity.Cinemachine.CinemachineBrain, Unity.Cinemachine");
            if (brainType != null)
            {
                if (mainCamera.GetComponent(brainType) == null)
                    mainCamera.gameObject.AddComponent(brainType);
                Debug.Log("[GameSceneCreator] Added CinemachineBrain to Main Camera");
            }
            else
            {
                Debug.LogWarning("[GameSceneCreator] CinemachineBrain not found. Is Cinemachine installed?");
            }

            // --- 3. CinemachineCamera ---
            var cmGo = new GameObject("CinemachineCamera");
            cmGo.transform.position = new Vector3(camX, 15f, -8f);
            cmGo.transform.rotation = Quaternion.Euler(55f, 0f, 0f);

            var cmCamType = System.Type.GetType("Unity.Cinemachine.CinemachineCamera, Unity.Cinemachine");
            if (cmCamType != null)
            {
                var cmCam = cmGo.AddComponent(cmCamType);
                Debug.Log("[GameSceneCreator] Added CinemachineCamera");

                // Try to add CinemachineFollow for body tracking
                var followType = System.Type.GetType("Unity.Cinemachine.CinemachineFollow, Unity.Cinemachine");
                if (followType != null)
                {
                    var follow = cmGo.AddComponent(followType);
                    // Set follow offset via SerializedObject
                    var followSo = new SerializedObject(follow);
                    var offsetProp = followSo.FindProperty("m_FollowOffset");
                    if (offsetProp != null)
                    {
                        offsetProp.vector3Value = new Vector3(0f, 15f, -8f);
                        followSo.ApplyModifiedPropertiesWithoutUndo();
                    }
                    var dampingProp = followSo.FindProperty("m_TrackerSettings");
                    if (dampingProp != null)
                    {
                        var positionDamping = dampingProp.FindPropertyRelative("PositionDamping");
                        if (positionDamping != null)
                        {
                            positionDamping.vector3Value = new Vector3(0f, 0.5f, 0f);
                            followSo.ApplyModifiedPropertiesWithoutUndo();
                        }
                    }
                    Debug.Log("[GameSceneCreator] Added CinemachineFollow with offset and damping");
                }
                else
                {
                    Debug.LogWarning("[GameSceneCreator] CinemachineFollow not found. Manual CM3 setup needed.");
                }
            }
            else
            {
                Debug.LogWarning("[GameSceneCreator] CinemachineCamera not found. Manual CM3 setup needed.");
            }

            // --- 4. GridManager ---
            var gridGo = new GameObject("GridManager");
            var gridManager = gridGo.AddComponent<GridManager>();
            {
                var so = new SerializedObject(gridManager);
                so.FindProperty("_gridConfig").objectReferenceValue = gridConfig;

                // Set tree types array
                var treeTypesProp = so.FindProperty("_treeTypes");
                treeTypesProp.arraySize = 3;
                treeTypesProp.GetArrayElementAtIndex(0).objectReferenceValue = saplingData;
                treeTypesProp.GetArrayElementAtIndex(1).objectReferenceValue = oakData;
                treeTypesProp.GetArrayElementAtIndex(2).objectReferenceValue = ancientData;

                // Set loot types array
                var lootTypesProp = so.FindProperty("_lootTypes");
                lootTypesProp.arraySize = 1;
                lootTypesProp.GetArrayElementAtIndex(0).objectReferenceValue = goldChestData;

                // Set prefabs
                so.FindProperty("_groundTilePrefab").objectReferenceValue = groundPrefab;

                var treePrefabsProp = so.FindProperty("_treePrefabs");
                treePrefabsProp.arraySize = 3;
                treePrefabsProp.GetArrayElementAtIndex(0).objectReferenceValue = saplingPrefab;
                treePrefabsProp.GetArrayElementAtIndex(1).objectReferenceValue = oakPrefab;
                treePrefabsProp.GetArrayElementAtIndex(2).objectReferenceValue = ancientPrefab;

                so.FindProperty("_lootPrefab").objectReferenceValue = chestPrefab;
                so.FindProperty("_treeFelledEvent").objectReferenceValue = onTreeFelled;

                so.ApplyModifiedPropertiesWithoutUndo();
            }

            // --- 5. Hero ---
            var heroPrefab = CreateHeroPrefab();
            var heroGo = (GameObject)PrefabUtility.InstantiatePrefab(heroPrefab);
            heroGo.transform.position = new Vector3(0f, 0.5f, 0f);

            var heroController = heroGo.GetComponent<HeroController>();
            var heroCombat = heroGo.GetComponent<HeroCombat>();
            {
                var so = new SerializedObject(heroController);
                so.FindProperty("_config").objectReferenceValue = heroConfig;
                so.FindProperty("_gridConfig").objectReferenceValue = gridConfig;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            {
                var so = new SerializedObject(heroCombat);
                so.FindProperty("_config").objectReferenceValue = heroConfig;
                so.FindProperty("_treeFelledEvent").objectReferenceValue = onTreeFelled;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            // Set CinemachineCamera follow target to hero
            if (cmCamType != null)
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
                so.FindProperty("_treeFelledEvent").objectReferenceValue = onTreeFelled;
                so.FindProperty("_onGoldChanged").objectReferenceValue = onGoldChanged;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            // --- 7. UIDocument (Gold Counter) ---
            // Create PanelSettings asset (required for UIDocument to render)
            EnsureDirectoryExists("Assets/_Project/UI");
            var panelSettings = CreateOrLoadAsset<PanelSettings>(
                "Assets/_Project/UI/PanelSettings.asset",
                so =>
                {
                    var scaleModeProp = so.FindProperty("m_ScaleMode");
                    if (scaleModeProp != null)
                        scaleModeProp.intValue = 1; // ScaleWithScreenSize
                    var refResProp = so.FindProperty("m_ReferenceResolution");
                    if (refResProp != null)
                        refResProp.vector2IntValue = new Vector2Int(1920, 1080);
                });

            var uiGo = new GameObject("GoldCounterUI");
            var uiDoc = uiGo.AddComponent<UIDocument>();
            var goldCounterUI = uiGo.AddComponent<GoldCounterUI>();

            // Load UXML asset and wire PanelSettings
            var uxmlAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
                "Assets/_Project/UI/GoldCounter.uxml");
            {
                var so = new SerializedObject(uiDoc);
                so.FindProperty("m_PanelSettings").objectReferenceValue = panelSettings;
                if (uxmlAsset != null)
                    so.FindProperty("m_VisualTreeAsset").objectReferenceValue = uxmlAsset;
                else
                    Debug.LogWarning("[GameSceneCreator] GoldCounter.uxml not found.");
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            {
                var so = new SerializedObject(goldCounterUI);
                so.FindProperty("_uiDocument").objectReferenceValue = uiDoc;
                so.FindProperty("_onGoldChanged").objectReferenceValue = onGoldChanged;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            // --- 8. GameBootstrap (wires GridManager <-> HeroController) ---
            var bootstrapGo = new GameObject("GameBootstrap");
            var bootstrap = bootstrapGo.AddComponent<GameBootstrap>();
            {
                var so = new SerializedObject(bootstrap);
                so.FindProperty("_gridManager").objectReferenceValue = gridManager;
                so.FindProperty("_heroController").objectReferenceValue = heroController;
                so.FindProperty("_heroPrefab").objectReferenceValue = heroPrefab;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            // --- 9. EventSystem ---
            var eventSystemType = System.Type.GetType(
                "UnityEngine.EventSystems.EventSystem, UnityEngine.UI");
            if (eventSystemType != null)
            {
                var esGo = new GameObject("EventSystem");
                esGo.AddComponent(eventSystemType);

                var standaloneType = System.Type.GetType(
                    "UnityEngine.EventSystems.StandaloneInputModule, UnityEngine.UI");
                if (standaloneType != null)
                    esGo.AddComponent(standaloneType);
            }

            // Check for Synty packs
            if (AssetDatabase.IsValidFolder("Assets/PolygonNature"))
                Debug.Log("[GameSceneCreator] Synty PolygonNature detected. Swap placeholder prefabs with Synty assets manually.");

            // Remove the default directional light created by NewScene if there is a duplicate
            var defaultLights = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
            foreach (var l in defaultLights)
            {
                if (l.gameObject != lightGo && l.type == LightType.Directional)
                    Object.DestroyImmediate(l.gameObject);
            }

            // Save scene
            EditorSceneManager.SaveScene(scene, ScenePath);

            // Add to build settings
            var buildScenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(
                EditorBuildSettings.scenes);
            bool alreadyInBuild = false;
            foreach (var bs in buildScenes)
            {
                if (bs.path == ScenePath)
                {
                    alreadyInBuild = true;
                    break;
                }
            }
            if (!alreadyInBuild)
            {
                buildScenes.Add(new EditorBuildSettingsScene(ScenePath, true));
                EditorBuildSettings.scenes = buildScenes.ToArray();
            }

            AssetDatabase.Refresh();

            Debug.Log($"[GameSceneCreator] Game scene created at {ScenePath}");
            Debug.Log("[GameSceneCreator] Created: GridConfig, 3 TreeData, 1 LootData, HeroConfig, 2 Event channels");
            Debug.Log("[GameSceneCreator] Created: 3 tree prefabs, 1 chest prefab, 1 ground prefab");
            Debug.Log("[GameSceneCreator] Scene contains: GridManager, Hero, GoldManager, CinemachineCamera, GoldCounterUI, GameBootstrap");
        }

        private static GameObject CreateHeroPrefab()
        {
            string path = $"{PrefabPath}/Hero.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing;

            var root = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            root.name = "Hero";
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.color = new Color(0.2f, 0.3f, 0.9f);
            root.GetComponent<MeshRenderer>().sharedMaterial = mat;
            root.AddComponent<HeroController>();
            root.AddComponent<HeroCombat>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject CreateTreePrefab(string name, Color color, float height)
        {
            string path = $"{PrefabPath}/{name}Tree.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing;

            // Create trunk
            var root = new GameObject(name + "Tree");
            var trunk = GameObject.CreatePrimitive(PrimitiveType.Cube);
            trunk.name = "Trunk";
            trunk.transform.SetParent(root.transform);
            trunk.transform.localPosition = new Vector3(0f, height * 0.5f, 0f);
            trunk.transform.localScale = new Vector3(0.3f, height, 0.3f);
            var trunkMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            trunkMat.color = new Color(0.45f, 0.3f, 0.15f);
            trunk.GetComponent<MeshRenderer>().sharedMaterial = trunkMat;

            // Create foliage
            var foliage = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            foliage.name = "Foliage";
            foliage.transform.SetParent(root.transform);
            foliage.transform.localPosition = new Vector3(0f, height + 0.3f, 0f);
            float foliageSize = 0.5f + height * 0.3f;
            foliage.transform.localScale = new Vector3(foliageSize, foliageSize, foliageSize);
            var foliageMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            foliageMat.color = color;
            foliage.GetComponent<MeshRenderer>().sharedMaterial = foliageMat;

            // Add TreeView component
            root.AddComponent<Grid.TreeView>();

            // Remove colliders from children (they are visual only)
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
