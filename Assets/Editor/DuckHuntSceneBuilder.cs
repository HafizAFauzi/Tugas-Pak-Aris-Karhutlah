#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class DuckHuntSceneBuilder
{
    private const float V_W = 1024f;
    private const float V_H = 600f;
    private const float PPM = 64f; // Pixels per unit in Unity world

    [MenuItem("DuckHunt/Rebuild Complete Scene (Background, Curtains, Ducks, Player)")]
    public static void BuildCompleteDuckHuntScene()
    {
        // 1. Configure all textures to Sprite 2D
        string[] spritePaths = new string[]
        {
            "Assets/HUD/crosshair_outline_large.png",
            "Assets/HUD/muzzle_flash.png",
            "Assets/Objects/rifle.png",
            "Assets/Objects/stick_metal.png",
            "Assets/Objects/duck_outline_target_brown.png",
            "Assets/Objects/stick_wood.png",
            "Assets/Stall/bg_wood.png",
            "Assets/Stall/tree_oak.png",
            "Assets/Stall/tree_pine.png",
            "Assets/Stall/grass1.png",
            "Assets/Stall/grass2.png",
            "Assets/Stall/water2.png",
            "Assets/Stall/cloud1.png",
            "Assets/Stall/cloud2.png",
            "Assets/Stall/curtain_top.png",
            "Assets/Stall/curtain_straight.png",
            "Assets/Stall/curtain.png",
            "Assets/Stall/curtain_rope.png"
        };

        foreach (string path in spritePaths)
        {
            ConfigureTextureImporter(path);
        }

        AssetDatabase.Refresh();

        // 2. Create new Scene
        string scenePath = "Assets/Scenes/DuckHunt.unity";
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // Setup 2D Camera
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.orthographic = true;
            cam.orthographicSize = (V_H / PPM) / 2f; // exactly 4.6875 units high
            cam.transform.position = new Vector3(0f, 0f, -10f);
            cam.backgroundColor = new Color(0.2f, 0.15f, 0.1f);
            cam.clearFlags = CameraClearFlags.SolidColor;
        }

        // Parent environment container
        GameObject envObj = new GameObject("Environment");

        // Background Wood Wall (Sorting Order -50)
        GameObject bgWood = CreateSpriteChild(envObj.transform, "bg_wood", "Assets/Stall/bg_wood.png", Vector3.zero, -50);
        bgWood.transform.localScale = new Vector3(8f, 5f, 1f); // Cover background thoroughly

        // Clouds (Sorting Order -40)
        GameObject cloudsGroup = new GameObject("Clouds");
        cloudsGroup.transform.SetParent(envObj.transform);
        CreateSpriteChild(cloudsGroup.transform, "cloud1", "Assets/Stall/cloud1.png", ToWorld(697f - 374f, 122f), -40);
        CreateSpriteChild(cloudsGroup.transform, "cloud2", "Assets/Stall/cloud2.png", ToWorld(697f - 37f, 122f), -40);

        // Trees (Sorting Order -30)
        GameObject treesGroup = new GameObject("Trees");
        treesGroup.transform.SetParent(envObj.transform);
        GameObject oak = CreateSpriteChild(treesGroup.transform, "tree_oak", "Assets/Stall/tree_oak.png", ToWorld(797f, 277f), -30);
        oak.transform.localRotation = Quaternion.Euler(0, 0, 7.2f);
        CreateSpriteChild(treesGroup.transform, "tree_pine", "Assets/Stall/tree_pine.png", ToWorld(200f, 264f), -30);

        // Ducks / Targets (Sorting Order 0)
        GameObject targetsGroup = new GameObject("Targets");
        CreateDuckTarget(targetsGroup.transform, "Target1", ToWorld(350f, 320f), 3.2f, 1);
        CreateDuckTarget(targetsGroup.transform, "Target2", ToWorld(756f, 360f), 4.0f, -1);
        CreateDuckTarget(targetsGroup.transform, "Target3", ToWorld(960f, 370f), 2.8f, 1);

        // Grass (Sorting Order 10)
        GameObject grassGroup = new GameObject("Grass");
        grassGroup.transform.SetParent(envObj.transform);
        float[] grassX = new float[] { 0, 132, 264, 396, 528, 660, 792, 924 };
        for (int i = 0; i < grassX.Length; i++)
        {
            string grassSprite = (i % 2 == 0) ? "Assets/Stall/grass2.png" : "Assets/Stall/grass1.png";
            CreateSpriteChild(grassGroup.transform, "grass_" + i, grassSprite, ToWorld(grassX[i] + 66f, 440f), 10);
        }

        // Water Waves (Sorting Order 20)
        GameObject waterGroup = new GameObject("Water");
        waterGroup.transform.SetParent(envObj.transform);
        for (int x = -100; x < 1200; x += 132)
        {
            CreateSpriteChild(waterGroup.transform, "water_back", "Assets/Stall/water2.png", ToWorld(x, 480f), 20);
            CreateSpriteChild(waterGroup.transform, "water_front", "Assets/Stall/water2.png", ToWorld(x - 40, 520f), 25);
        }

        // Curtains Stage Border (Sorting Order 30)
        GameObject curtainGroup = new GameObject("Curtains");
        curtainGroup.transform.SetParent(envObj.transform);

        // Left Curtain & Rope
        GameObject leftCurtain = CreateSpriteChild(curtainGroup.transform, "curtain_left", "Assets/Stall/curtain.png", ToWorld(80f, 300f), 30);
        leftCurtain.transform.localScale = new Vector3(1.5f, 1.5f, 1f);
        CreateSpriteChild(leftCurtain.transform, "rope_left", "Assets/Stall/curtain_rope.png", new Vector3(0.12f, -0.2f, 0f), 31);

        // Right Curtain & Rope
        GameObject rightCurtain = CreateSpriteChild(curtainGroup.transform, "curtain_right", "Assets/Stall/curtain.png", ToWorld(944f, 300f), 30);
        rightCurtain.transform.localScale = new Vector3(-1.5f, 1.5f, 1f); // Flipped horizontally
        CreateSpriteChild(rightCurtain.transform, "rope_right", "Assets/Stall/curtain_rope.png", new Vector3(-0.12f, -0.2f, 0f), 31);

        // Top Curtains (valances)
        float[] curtainTopX = new float[] { 240, 422, 610, 800 };
        for (int i = 0; i < curtainTopX.Length; i++)
        {
            CreateSpriteChild(curtainGroup.transform, "curtain_top_" + i, "Assets/Stall/curtain_top.png", ToWorld(curtainTopX[i], 60f), 32);
        }
        CreateSpriteChild(curtainGroup.transform, "curtain_straight", "Assets/Stall/curtain_straight.png", ToWorld(512f, 15f), 33).transform.localScale = new Vector3(4f, 1f, 1f);

        // 3. Player, Rifle & Crosshair Setup (Sorting Order 50 - 100)
        GameObject playerObj = new GameObject("Player");
        Player playerComp = playerObj.AddComponent<Player>();
        AudioSource audioSource = playerObj.AddComponent<AudioSource>();
        playerComp.audioSource = audioSource;

        AudioClip shootClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sound/shoot.wav");
        if (shootClip != null)
            playerComp.shootSound = shootClip;

        // Crosshair (Follows mouse accurately)
        GameObject crosshairObj = new GameObject("Crosshair");
        crosshairObj.transform.SetParent(playerObj.transform);
        SpriteRenderer crosshairSr = crosshairObj.AddComponent<SpriteRenderer>();
        crosshairSr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/HUD/crosshair_outline_large.png");
        crosshairSr.sortingOrder = 100;
        playerComp.crosshair = crosshairObj.transform;

        // Rifle Pivot placed bottom right as in Godot (829, 546)
        GameObject riflePivotObj = new GameObject("RiflePivot");
        riflePivotObj.transform.SetParent(playerObj.transform);
        riflePivotObj.transform.position = ToWorld(830f, 550f);

        GameObject rifleObj = new GameObject("rifle");
        rifleObj.transform.SetParent(riflePivotObj.transform);
        rifleObj.transform.localPosition = Vector3.zero;
        SpriteRenderer rifleSr = rifleObj.AddComponent<SpriteRenderer>();
        rifleSr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Objects/stick_metal.png");
        rifleSr.sortingOrder = 50;
        playerComp.rifle = rifleObj.transform;
        playerComp.rifleSwayRange = new Vector2(1.2f, 0.8f);

        // Muzzle Flash
        GameObject flashObj = new GameObject("muzzle_flash");
        flashObj.transform.SetParent(rifleObj.transform);
        flashObj.transform.localPosition = new Vector3(0f, 1f, 0f); // Barrel position offset for stick_metal placeholder
        flashObj.transform.localScale = new Vector3(2f, 2f, 1f);
        SpriteRenderer flashSr = flashObj.AddComponent<SpriteRenderer>();
        flashSr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/HUD/muzzle_flash.png");
        flashSr.sortingOrder = 55;
        flashObj.SetActive(false);
        playerComp.muzzleFlash = flashObj;

        // 4. AudioManager Setup
        GameObject audioManagerObj = new GameObject("AudioManager");
        AudioManager audioManager = audioManagerObj.AddComponent<AudioManager>();
        SerializedObject audioSO = new SerializedObject(audioManager);
        AssignAudioClipProperty(audioSO, "bgmClip", "Assets/Sound/BGM/bgm_circus_chase.mp3");
        AssignAudioClipProperty(audioSO, "fireLoopClip", "Assets/Sound/SFX/sfx_fire_loop.mp3");
        AssignAudioClipProperty(audioSO, "waterBurstClip", "Assets/Sound/SFX/sfx_water_burst.mp3");
        AssignAudioClipProperty(audioSO, "waterSplashClip", "Assets/Sound/SFX/sfx_water_splash.mp3");
        AssignAudioClipProperty(audioSO, "fireExtinguishedClip", "Assets/Sound/SFX/sfx_fire_extinguished.mp3");
        AssignAudioClipProperty(audioSO, "victoryDingClip", "Assets/Sound/SFX/sfx_victory_ding.mp3");
        audioSO.ApplyModifiedPropertiesWithoutUndo();

        // 5. Save Scene
        EditorSceneManager.SaveScene(scene, scenePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("<color=green>[DuckHunt] Full scene with background, props, ducks, and player successfully built at " + scenePath + "!</color>");
        EditorUtility.DisplayDialog("Duck Hunt Setup", "Duck Hunt complete scene has been successfully assembled with curtains, grass, water, trees, ducks, and rifle!\n\nOpen Assets/Scenes/DuckHunt.unity and press Play.", "OK");
    }

    private static Vector3 ToWorld(float godotX, float godotY)
    {
        // Godot coordinates: (0,0) Top-Left, (1024, 600) Bottom-Right
        // Unity coordinates: (0,0) Center of screen
        float worldX = (godotX - (V_W * 0.5f)) / PPM;
        float worldY = ((V_H * 0.5f) - godotY) / PPM;
        return new Vector3(worldX, worldY, 0f);
    }

    private static GameObject CreateSpriteChild(Transform parent, string name, string spritePath, Vector3 localPos, int sortingOrder)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.localPosition = localPos;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        sr.sortingOrder = sortingOrder;
        return go;
    }

    private static void CreateDuckTarget(Transform parent, string name, Vector3 pos, float speed, int direction)
    {
        GameObject targetObj = new GameObject(name);
        targetObj.transform.SetParent(parent);
        targetObj.transform.position = pos;

        Target targetComp = targetObj.AddComponent<Target>();
        targetComp.speed = speed;
        targetComp.direction = direction;

        // Visual root
        GameObject visualRoot = new GameObject("duck_visual");
        visualRoot.transform.SetParent(targetObj.transform);
        visualRoot.transform.localPosition = Vector3.zero;

        // Stick below duck
        GameObject stick = CreateSpriteChild(visualRoot.transform, "stick", "Assets/Objects/stick_wood.png", new Vector3(0f, -0.6f, 0f), -1);
        stick.transform.localScale = new Vector3(1f, 1.2f, 1f);

        // Duck sprite
        GameObject duckSprite = CreateSpriteChild(visualRoot.transform, "duck_body", "Assets/Objects/duck_outline_target_brown.png", Vector3.zero, 0);

        // Collider on targetObj
        PolygonCollider2D col = targetObj.AddComponent<PolygonCollider2D>();

        targetComp.visualRoot = visualRoot.transform;
        targetComp.targetCollider = col;
    }

    private static void ConfigureTextureImporter(string path)
    {
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = PPM;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Point;
            importer.SaveAndReimport();
        }
    }

    private static void AssignAudioClipProperty(SerializedObject serializedObject, string propertyName, string clipPath)
    {
        SerializedProperty prop = serializedObject.FindProperty(propertyName);
        if (prop != null)
        {
            prop.objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(clipPath);
        }
    }
}
#endif
