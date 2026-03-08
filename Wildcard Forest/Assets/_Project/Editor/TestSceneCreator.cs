using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace WildcardForest.Editor
{
    /// <summary>
    /// Editor utility to create and set up the TestScene with top-down Cinemachine camera.
    /// Run via menu: Wildcard Forest > Create Test Scene.
    /// Requires the Cinemachine package to be installed.
    /// </summary>
    public static class TestSceneCreator
    {
        [MenuItem("Wildcard Forest/Create Test Scene")]
        public static void CreateTestScene()
        {
            // Create a new scene
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // Find or create Main Camera
            var mainCamera = Camera.main;
            if (mainCamera == null)
            {
                var camGo = new GameObject("Main Camera");
                mainCamera = camGo.AddComponent<Camera>();
                camGo.tag = "MainCamera";
            }

            // Add CinemachineBrain to Main Camera
            var brainType = System.Type.GetType("Unity.Cinemachine.CinemachineBrain, Unity.Cinemachine");
            if (brainType != null)
            {
                if (mainCamera.GetComponent(brainType) == null)
                {
                    mainCamera.gameObject.AddComponent(brainType);
                    Debug.Log("[TestSceneCreator] Added CinemachineBrain to Main Camera");
                }
            }
            else
            {
                Debug.LogWarning("[TestSceneCreator] CinemachineBrain type not found. Is Cinemachine installed?");
            }

            // Create TopDownCamera with CinemachineCamera
            var topDownGo = new GameObject("TopDownCamera");
            topDownGo.transform.position = new Vector3(0f, 15f, 0f);
            topDownGo.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

            var vcamType = System.Type.GetType("Unity.Cinemachine.CinemachineCamera, Unity.Cinemachine");
            if (vcamType != null)
            {
                topDownGo.AddComponent(vcamType);
                Debug.Log("[TestSceneCreator] Added CinemachineCamera to TopDownCamera");
            }
            else
            {
                Debug.LogWarning("[TestSceneCreator] CinemachineCamera type not found. Is Cinemachine installed?");
            }

            // Create WorldUpOverride for top-down orientation
            var worldUpGo = new GameObject("WorldUpOverride");
            worldUpGo.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

            // Set CinemachineBrain World Up Override via SerializedObject
            if (brainType != null)
            {
                var brain = mainCamera.GetComponent(brainType);
                if (brain != null)
                {
                    var so = new SerializedObject(brain);
                    var worldUpProp = so.FindProperty("m_WorldUpOverride");
                    if (worldUpProp != null)
                    {
                        worldUpProp.objectReferenceValue = worldUpGo.transform;
                        so.ApplyModifiedPropertiesWithoutUndo();
                        Debug.Log("[TestSceneCreator] Set WorldUpOverride on CinemachineBrain");
                    }
                }
            }

            // Create ground plane
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.position = Vector3.zero;
            ground.transform.localScale = new Vector3(5f, 1f, 5f);

            // Create EventTester GameObject with GameEventListener
            var eventTesterGo = new GameObject("EventTester");
            var listenerType = typeof(WildcardForest.Events.GameEventListener);
            var listener = eventTesterGo.AddComponent(listenerType);

            // Try to wire the OnTestEvent asset if it exists
            var eventAsset = AssetDatabase.LoadAssetAtPath<WildcardForest.Events.GameEvent>(
                "Assets/_Project/Events/Assets/OnTestEvent.asset");
            if (eventAsset != null)
            {
                var so = new SerializedObject(listener);
                var eventProp = so.FindProperty("_event");
                if (eventProp != null)
                {
                    eventProp.objectReferenceValue = eventAsset;
                    so.ApplyModifiedPropertiesWithoutUndo();
                    Debug.Log("[TestSceneCreator] Wired OnTestEvent to EventTester.GameEventListener");
                }
            }
            else
            {
                Debug.LogWarning("[TestSceneCreator] OnTestEvent asset not found. Run 'Create Test Assets' first, then re-run this.");
            }

            // Save the scene
            const string scenePath = "Assets/_Project/Scenes/TestScene.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            Debug.Log($"[TestSceneCreator] TestScene saved to {scenePath}");

            AssetDatabase.Refresh();
        }
    }
}
