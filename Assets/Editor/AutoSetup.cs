#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.IO;
using SigmaRunner.Core;
using SigmaRunner.Input;
using SigmaRunner.Gameplay.Player;
using SigmaRunner.Gameplay.Systems;
using SigmaRunner.Level;

[InitializeOnLoad]
public static class AutoSetup
{
    static AutoSetup()
    {
        EditorApplication.update += TrySetup;
    }

    private static bool _done;
    private static void TrySetup()
    {
        if (_done) return;
        _done = true;

        // Создать GameConfig если нет
        var config = AssetDatabase.LoadAssetAtPath<GameConfig>("Assets/ScriptableObjects/GameConfig.asset");
        if (config == null)
        {
            Directory.CreateDirectory("Assets/ScriptableObjects");
            config = ScriptableObject.CreateInstance<GameConfig>();
            AssetDatabase.CreateAsset(config, "Assets/ScriptableObjects/GameConfig.asset");
        }

        // Создать сцены если их нет
        EnsureScene("Assets/Scenes/Bootstrap.unity", (root) =>
        {
            var go = new GameObject("Bootstrap");
            // Просто заглушка
            go.transform.position = Vector3.zero;
        });

        EnsureScene("Assets/Scenes/MainMenu.unity", (root) =>
        {
            var go = new GameObject("MainMenuRoot");
        });

        EnsureScene("Assets/Scenes/Game.unity", (root) =>
        {
            // Player
            var playerGO = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            playerGO.name = "PlayerHead";
            playerGO.transform.position = new Vector3(0, 1.2f, 0);
            var sc = playerGO.GetComponent<SphereCollider>();
            if (sc == null) sc = playerGO.AddComponent<SphereCollider>();
            sc.isTrigger = false;
            var rb = playerGO.GetComponent<Rigidbody>();
            if (rb == null) rb = playerGO.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            var pc = playerGO.AddComponent<PlayerController>();
            var inputGO = new GameObject("Input");
            var ir = inputGO.AddComponent<DesktopInputReader>();
            pc.GetType().GetField("inputReaderComponent", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(pc, ir);

            // Systems
            var gmGO = new GameObject("Systems");
            var sigma = gmGO.AddComponent<SigmaBar>();
            var combo = gmGO.AddComponent<ComboSystem>();
            var gm = gmGO.AddComponent<GameManager>();

            // Wire references via SerializedObject (simplified)
            SerializedObject soPC = new SerializedObject(pc);
            soPC.FindProperty("config").objectReferenceValue = config;
            soPC.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject soSigma = new SerializedObject(sigma);
            soSigma.FindProperty("config").objectReferenceValue = config;
            soSigma.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject soCombo = new SerializedObject(combo);
            soCombo.FindProperty("config").objectReferenceValue = config;
            soCombo.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject soGM = new SerializedObject(gm);
            soGM.FindProperty("config").objectReferenceValue = config;
            soGM.FindProperty("sigma").objectReferenceValue = sigma;
            soGM.FindProperty("combo").objectReferenceValue = combo;
            soGM.FindProperty("player").objectReferenceValue = pc;
            soGM.ApplyModifiedPropertiesWithoutUndo();

            // Level
            var levelGO = new GameObject("Level");
            var gen = levelGO.AddComponent<LevelGenerator>();
            // Prefabs как примитивы на лету
            gen.playerHeadPrefab = playerGO;
            gen.likePrefab = CreatePrimitivePrefab("Like", PrimitiveType.Capsule, new Color(0.7f,1f,0.7f));
            gen.ultraPrefab = CreatePrimitivePrefab("Ultra", PrimitiveType.Capsule, new Color(1f,0.95f,0.5f));
            gen.barrierPrefab = CreatePrimitivePrefab("Barrier", PrimitiveType.Cube, new Color(1f,0.5f,0.5f));
            gen.pendulumPrefab = CreatePrimitivePrefab("Pendulum", PrimitiveType.Cube, new Color(0.7f,0.8f,1f));
            var cringe = CreatePrimitivePrefab("CringeZone", PrimitiveType.Cube, new Color(0.6f,0.6f,0.9f,0.6f));
            gen.cringeZonePrefab = cringe;

            gen.Generate();

            // Добавить плоскость трассы
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.transform.localScale = new Vector3(1.5f, 1f, 8f);
            ground.transform.position = new Vector3(0, 0, 60f);
        });

        EnsureScene("Assets/Scenes/Results.unity", (root) =>
        {
            var go = new GameObject("ResultsRoot");
        });

        // Добавить сцены в Build Settings
        string[] scenePaths = new string[] {
            "Assets/Scenes/Bootstrap.unity",
            "Assets/Scenes/MainMenu.unity",
            "Assets/Scenes/Game.unity",
            "Assets/Scenes/Results.unity",
        };
        var list = new EditorBuildSettingsScene[scenePaths.Length];
        for (int i = 0; i < scenePaths.Length; i++)
            list[i] = new EditorBuildSettingsScene(scenePaths[i], true);
        EditorBuildSettings.scenes = list;

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorApplication.update -= TrySetup;
        Debug.Log("SigmaRunner: Auto setup complete.");
    }

    private static void EnsureScene(string path, System.Action<Scene> onCreate)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        if (!File.Exists(path))
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            onCreate(scene);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), path);
        }
    }

    private static GameObject CreatePrimitivePrefab(string name, PrimitiveType type, Color color)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        var mat = new Material(Shader.Find("Standard"));
        mat.color = color;
        var mr = go.GetComponent<MeshRenderer>();
        if (mr != null) mr.sharedMaterial = mat;
        var col = go.GetComponent<Collider>(); if (col != null) col.isTrigger = true;
        var path = $"Assets/Prefabs/{name}.prefab";
        Directory.CreateDirectory("Assets/Prefabs");
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        GameObject.DestroyImmediate(go);
        return prefab;
    }
}
#endif