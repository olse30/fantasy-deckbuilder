using UnityEditor;
using UnityEngine;
using WildcardForest.Cards;
using WildcardForest.Events;

namespace WildcardForest.Editor
{
    /// <summary>
    /// Editor utility to create sample ScriptableObject assets for testing.
    /// Run via menu: Wildcard Forest > Create Test Assets.
    /// </summary>
    public static class TestAssetCreator
    {
        [MenuItem("Wildcard Forest/Create Test Assets")]
        public static void CreateAllTestAssets()
        {
            CreateTestFireball();
            CreateOnTestEvent();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[TestAssetCreator] All test assets created successfully.");
        }

        private static void CreateTestFireball()
        {
            const string path = "Assets/_Project/Cards/Assets/TestFireball.asset";

            // Ensure directory exists
            if (!AssetDatabase.IsValidFolder("Assets/_Project/Cards/Assets"))
            {
                AssetDatabase.CreateFolder("Assets/_Project/Cards", "Assets");
            }

            var card = ScriptableObject.CreateInstance<CardData>();

            // Use SerializedObject to set private backing fields
            var so = new SerializedObject(card);
            so.FindProperty("_cardName").stringValue = "Fireball";
            so.FindProperty("_description").stringValue = "Deals fire damage to a single tree";
            so.FindProperty("_cardType").enumValueIndex = (int)CardType.Attack;
            so.FindProperty("_targetType").enumValueIndex = (int)TargetType.SingleTree;
            so.FindProperty("_rarity").enumValueIndex = (int)CardRarity.Common;
            so.FindProperty("_goldCost").intValue = 3;
            so.FindProperty("_damage").intValue = 10;
            so.FindProperty("_duration").floatValue = 0f;
            so.FindProperty("_radius").floatValue = 0f;
            so.FindProperty("_targetCount").intValue = 1;
            so.FindProperty("_buffMultiplier").floatValue = 1f;
            so.FindProperty("_tintColor").colorValue = new Color(1f, 0.3f, 0f, 1f);
            so.ApplyModifiedPropertiesWithoutUndo();

            AssetDatabase.CreateAsset(card, path);
            Debug.Log($"[TestAssetCreator] Created {path}");
        }

        private static void CreateOnTestEvent()
        {
            const string path = "Assets/_Project/Events/Assets/OnTestEvent.asset";

            // Ensure directory exists
            if (!AssetDatabase.IsValidFolder("Assets/_Project/Events/Assets"))
            {
                AssetDatabase.CreateFolder("Assets/_Project/Events", "Assets");
            }

            var evt = ScriptableObject.CreateInstance<VoidEvent>();

            // Enable debug logging
            var so = new SerializedObject(evt);
            so.FindProperty("_debugLog").boolValue = true;
            so.ApplyModifiedPropertiesWithoutUndo();

            AssetDatabase.CreateAsset(evt, path);
            Debug.Log($"[TestAssetCreator] Created {path}");
        }
    }
}
