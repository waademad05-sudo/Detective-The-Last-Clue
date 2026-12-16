#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using DetectiveLastClue;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class DetectiveProjectBuilder
{
    private const string SceneDir = "Assets/Scenes/";
    private const string PrefabDir = "Assets/Prefabs/";
    private const string SpritePath = "Assets/Sprites/Generated/NoirWhite.png";
    private const string UiMaterialPath = "Assets/Materials/NoirRuntimeUI.mat";
    private const string UiFramePath = "Assets/Sprites/UI/NoirGoldFrame-v1.png";

    private const string MenuCityPath = "Assets/Resources/NoirV2/UI/MenuBlackwoodCity.png";
    private const string MenuPortraitPath = "Assets/Resources/NoirV2/Characters/AlexMorganPortraitCutout.png";
    private const string AlexSidePath = "Assets/Resources/NoirV2/Characters/AlexMorganSideV2.png";

    private static readonly string[] SceneArtPaths =
    {
        "Assets/Resources/NoirV2/Scenes/Case01_SilentApartment.png",
        "Assets/Resources/NoirV2/Scenes/Case02_TrainStation.png",
        "Assets/Resources/NoirV2/Scenes/Case03_HarborPier9.png",
        "Assets/Resources/NoirV2/Scenes/Case04_Glasshouse.png",
        "Assets/Resources/NoirV2/Scenes/Case05_BlackwoodHall.png"
    };

    private static Sprite whiteSprite;
    private static Sprite uiFrameSprite;
    private static Material uiMaterial;

    [MenuItem("Detective/Build Playable Demo")]
    public static void BuildAll()
    {
        string[] generated =
        {
            "Assets/Scenes/Splash.unity", "Assets/Scenes/MainMenu.unity", "Assets/Scenes/CaseSelect.unity",
            "Assets/Scenes/Investigation.unity", "Assets/Scenes/CaseResult.unity", "Assets/Scenes/Finale.unity",
            "Assets/Prefabs/Characters/AlexMorgan.prefab", "Assets/Prefabs/Characters/Suspect.prefab",
            "Assets/Prefabs/Interactables/Evidence.prefab", "Assets/Prefabs/UI/NoirButton.prefab"
        };
        foreach (string assetPath in generated)
        {
            if (AssetDatabase.LoadMainAssetAtPath(assetPath) != null)
            {
                RebuildGeneratedDemo();
                return;
            }
        }

        EnsureFolders();
        ImportAllNoirV2Assets();
        CreateWhiteSprite();
        EnsureRuntimeUIMaterial();
        EnsureNoirFrameSprite();
        whiteSprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath);

        CreatePlayerPrefab();
        CreateSuspectPrefab();
        CreateEvidencePrefab();
        CreateButtonPrefab();

        CreateSplashScene();
        CreateMainMenu();
        CreateCaseSelect();
        CreateInvestigation();
        CreateCaseResultScene();
        CreateFinaleScene();
        ConfigureBuildScenes();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorSceneManager.OpenScene(SceneDir + "Splash.unity");
        Debug.Log("Detective 5-case NoirV2 scenes and prefabs built cleanly.");
    }

    public static void BuildAllBatch()
    {
        BuildAll();
    }

    public static void BuildAllAndWindowsBatch()
    {
        BuildAll();
        BuildWindows();
    }

    [MenuItem("Detective/Rebuild Generated Demo (Keep Backup)")]
    public static void RebuildGeneratedDemo()
    {
        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        string backupRoot = Path.Combine(projectRoot, "Builds/GeneratedBackup/" + System.DateTime.Now.ToString("yyyyMMdd-HHmmss"));
        string[] generated =
        {
            SpritePath,
            "Assets/Scenes/Splash.unity", "Assets/Scenes/MainMenu.unity", "Assets/Scenes/CaseSelect.unity",
            "Assets/Scenes/Investigation.unity", "Assets/Scenes/CaseResult.unity", "Assets/Scenes/Finale.unity",
            "Assets/Prefabs/Characters/AlexMorgan.prefab", "Assets/Prefabs/Characters/Suspect.prefab",
            "Assets/Prefabs/Interactables/Evidence.prefab", "Assets/Prefabs/UI/NoirButton.prefab"
        };
        foreach (string path in generated)
        {
            string absolute = Path.Combine(projectRoot, path);
            string backup = Path.Combine(backupRoot, path.Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(absolute))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(backup));
                File.Copy(absolute, backup, true);
            }
            if (File.Exists(absolute + ".meta"))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(backup));
                File.Copy(absolute + ".meta", backup + ".meta", true);
            }
            if (AssetDatabase.LoadMainAssetAtPath(path) != null)
                AssetDatabase.DeleteAsset(path);
        }
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        BuildAll();
    }

    [MenuItem("Detective/Build Windows x64")]
    public static void BuildWindows()
    {
        if (EditorBuildSettings.scenes.Length == 0)
            ConfigureBuildScenes();
        PlayerSettings.productName = "المحقق - الدليل الأخير";
        PlayerSettings.defaultScreenWidth = 3840;
        PlayerSettings.defaultScreenHeight = 2160;
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
        QualitySettings.antiAliasing = 4;
        QualitySettings.vSyncCount = 1;

        string output = System.Environment.GetEnvironmentVariable("DETECTIVE_BUILD_OUTPUT");
        if (string.IsNullOrWhiteSpace(output))
            output = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Builds/Windows-Playable/Detective-The-Last-Clue-NoirV2.exe");
        Directory.CreateDirectory(Path.GetDirectoryName(output));

        var options = new BuildPlayerOptions
        {
            scenes = System.Array.ConvertAll(EditorBuildSettings.scenes, scene => scene.path),
            locationPathName = output,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };
        var report = BuildPipeline.BuildPlayer(options);
        Debug.Log("Windows build " + report.summary.result + ": " + output);
    }

    [MenuItem("Detective/Build Windows x64 (Choose Location)")]
    public static void BuildWindowsChooseLocation()
    {
        string output = EditorUtility.SaveFilePanel("Save Detective: The Last Clue", "D:\\", "Detective-The-Last-Clue-NoirV2.exe", "exe");
        if (string.IsNullOrWhiteSpace(output)) return;
        string previous = System.Environment.GetEnvironmentVariable("DETECTIVE_BUILD_OUTPUT");
        try
        {
            System.Environment.SetEnvironmentVariable("DETECTIVE_BUILD_OUTPUT", output);
            BuildWindows();
        }
        finally { System.Environment.SetEnvironmentVariable("DETECTIVE_BUILD_OUTPUT", previous); }
    }

    private static void ImportAllNoirV2Assets()
    {
        string v2Abs = Path.Combine(Application.dataPath, "Resources", "NoirV2");
        if (!Directory.Exists(v2Abs)) return;
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

        foreach (string file in Directory.GetFiles(v2Abs, "*.png", SearchOption.AllDirectories))
        {
            string rel = "Assets" + file.Substring(Application.dataPath.Length).Replace('\\', '/');
            float ppu = 100f;
            if (rel.Contains("/AlexMorganSide")) ppu = 640f;
            else if (rel.Contains("/Suspects/Body_")) ppu = 640f;
            else if (rel.Contains("/Evidence/") || rel.Contains("/Suspects/Portrait_")) ppu = 256f;

            ImportSpriteAsset(rel, ppu);
        }
    }

    private static void ImportSpriteAsset(string path, float ppu)
    {
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = ppu;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.maxTextureSize = 4096;
        importer.filterMode = FilterMode.Bilinear;
        importer.textureCompression = TextureImporterCompression.Compressed;
        importer.SaveAndReimport();
    }

    private static void EnsureFolders()
    {
        string[] paths = { "Assets/Sprites/Generated", "Assets/Sprites/UI", "Assets/Editor", "Assets/Scenes", "Assets/Prefabs/Characters", "Assets/Prefabs/Interactables", "Assets/Prefabs/UI" };
        foreach (string path in paths)
        {
            if (!AssetDatabase.IsValidFolder(path))
            {
                string parent = path.Substring(0, path.LastIndexOf('/'));
                string leaf = path.Substring(path.LastIndexOf('/') + 1);
                AssetDatabase.CreateFolder(parent, leaf);
            }
        }
    }

    private static void CreateWhiteSprite()
    {
        string absoluteSpritePath = Path.Combine(Application.dataPath, "Sprites/Generated/NoirWhite.png");
        if (!File.Exists(absoluteSpritePath))
        {
            var texture = new Texture2D(8, 8, TextureFormat.RGBA32, false);
            var pixels = new Color[64];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
            texture.SetPixels(pixels);
            texture.Apply();
            File.WriteAllBytes(absoluteSpritePath, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
        }
        ImportSpriteAsset(SpritePath, 8f);
        whiteSprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath);
    }

    private static void AddBackdrop(Transform parent, string path, float shade)
    {
        var imageObject = new GameObject("Cinematic Noir Artwork", typeof(RectTransform), typeof(Image));
        imageObject.transform.SetParent(parent, false);
        var rect = imageObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero;
        var image = imageObject.GetComponent<Image>();
        image.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        image.color = new Color(shade, shade, shade, 1);
        image.preserveAspect = false;
        image.raycastTarget = false;
        if (uiMaterial != null) image.material = uiMaterial;
        imageObject.transform.SetAsFirstSibling();
    }

    private static void EnsureRuntimeUIMaterial()
    {
        uiMaterial = AssetDatabase.LoadAssetAtPath<Material>(UiMaterialPath);
        if (uiMaterial != null) return;
        Shader shader = Shader.Find("UI/Default");
        if (shader == null) throw new System.InvalidOperationException("Unity's UI/Default shader is unavailable.");
        uiMaterial = new Material(shader) { name = "Noir Runtime UI" };
        AssetDatabase.CreateAsset(uiMaterial, UiMaterialPath);
        AssetDatabase.SaveAssets();
    }

    private static void EnsureNoirFrameSprite()
    {
        uiFrameSprite = AssetDatabase.LoadAssetAtPath<Sprite>(UiFramePath);
        if (uiFrameSprite != null) return;
        const int size = 128;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            int edge = Mathf.Min(Mathf.Min(x, size - 1 - x), Mathf.Min(y, size - 1 - y));
            if (edge > 6) { pixels[y * size + x] = Color.clear; continue; }
            pixels[y * size + x] = edge < 2 ? new Color(.78f, .59f, .34f, 1f) : new Color(.14f, .12f, .10f, .85f);
        }
        texture.SetPixels(pixels);
        texture.Apply(false, false);
        File.WriteAllBytes(Path.Combine(Application.dataPath, "Sprites/UI/NoirGoldFrame-v1.png"), texture.EncodeToPNG());
        Object.DestroyImmediate(texture);
        ImportSpriteAsset(UiFramePath, 100f);
        var imp = (TextureImporter)AssetImporter.GetAtPath(UiFramePath);
        imp.spriteBorder = new Vector4(12, 12, 12, 12);
        imp.SaveAndReimport();
        uiFrameSprite = AssetDatabase.LoadAssetAtPath<Sprite>(UiFramePath);
    }

    private static void AddFrameOverlay(Transform parent)
    {
        var frame = new GameObject("Antique Gold Frame", typeof(RectTransform), typeof(Image));
        frame.transform.SetParent(parent, false);
        var rect = frame.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero;
        var image = frame.GetComponent<Image>();
        image.sprite = uiFrameSprite;
        image.type = Image.Type.Sliced;
        image.raycastTarget = false;
        if (uiMaterial != null) image.material = uiMaterial;
        frame.transform.SetAsFirstSibling();
    }

    private static void CreatePlayerPrefab()
    {
        var root = new GameObject("Alex Morgan");
        root.tag = "Player";
        var body = root.AddComponent<Rigidbody2D>();
        body.mass = 1f;
        body.gravityScale = 3f;
        body.freezeRotation = true;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        var capsule = root.AddComponent<CapsuleCollider2D>();
        capsule.size = new Vector2(1.0f, 3.2f);
        capsule.offset = new Vector2(0f, 0.3f);

        var visual = new GameObject("Noir Silhouette").transform;
        visual.SetParent(root.transform, false);
        var alexArt = visual.gameObject.AddComponent<SpriteRenderer>();
        alexArt.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(AlexSidePath);
        alexArt.sortingOrder = 7;

        var ground = new GameObject("Ground Check").transform;
        ground.SetParent(root.transform, false);
        ground.localPosition = new Vector3(0, -1.55f, 0);

        var controller = root.AddComponent<PlayerController>();
        SetObject(controller, "groundCheck", ground);
        SetObject(controller, "visual", visual);
        PrefabUtility.SaveAsPrefabAsset(root, PrefabDir + "Characters/AlexMorgan.prefab");
        Object.DestroyImmediate(root);
    }

    private static void CreateEvidencePrefab()
    {
        var clue = new GameObject("Evidence");
        var renderer = clue.AddComponent<SpriteRenderer>();
        renderer.sprite = whiteSprite;
        renderer.color = Color.white;
        renderer.sortingOrder = 6;
        var collider = clue.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = new Vector2(0.95f, 0.95f);
        clue.AddComponent<EvidenceInteractable>();
        PrefabUtility.SaveAsPrefabAsset(clue, PrefabDir + "Interactables/Evidence.prefab");
        Object.DestroyImmediate(clue);
    }

    private static void CreateSuspectPrefab()
    {
        var suspect = new GameObject("Suspect");
        var collider = suspect.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = new Vector2(1.25f, 4.0f);
        collider.offset = new Vector2(0f, 1.32f);
        suspect.AddComponent<SuspectInteractable>();
        var visual = new GameObject("Suspect Silhouette").transform;
        visual.SetParent(suspect.transform, false);
        PrefabUtility.SaveAsPrefabAsset(suspect, PrefabDir + "Characters/Suspect.prefab");
        Object.DestroyImmediate(suspect);
    }

    private static void CreateSplashScene()
    {
        Scene scene = NewScene("Splash");
        AddCamera(new Color(0.02f, 0.03f, 0.045f));
        new GameObject("Splash Screen").AddComponent<SplashScreenController>();
        Stage(scene);
    }

    private static void CreateButtonPrefab()
    {
        var parent = new GameObject("Prefab Parent", typeof(RectTransform));
        var root = MakeButton("Case Button", "CASE", Vector2.zero, new Vector2(316, 440), new Color(0.10f, 0.13f, 0.16f), parent.transform);
        root.transform.SetParent(null, false);
        PrefabUtility.SaveAsPrefabAsset(root, PrefabDir + "UI/NoirButton.prefab");
        Object.DestroyImmediate(root);
    }

    private static void CreateMainMenu()
    {
        var scene = NewScene("MainMenu");
        AddCamera(new Color(0.02f, 0.03f, 0.045f));
        var canvas = CreateCanvas();
        var root = new GameObject("Main Menu Systems");
        root.AddComponent<GameFlow>();
        root.AddComponent<SaveManager>();
        root.AddComponent<NoirAudioDirector>();

        AddBackdrop(canvas.transform, MenuCityPath, 0.96f);

        // Left-Center Foreground: Detective Alex Morgan Portrait Cutout + Warm Rim Glow
        Sprite portrait = AssetDatabase.LoadAssetAtPath<Sprite>(MenuPortraitPath);
        if (portrait != null)
        {
            var pObj = new GameObject("Detective Alex Portrait", typeof(RectTransform), typeof(Image));
            pObj.transform.SetParent(canvas.transform, false);
            var pRect = pObj.GetComponent<RectTransform>();
            pRect.anchorMin = pRect.anchorMax = new Vector2(0f, 0f);
            pRect.pivot = new Vector2(0.5f, 0f);
            pRect.anchoredPosition = new Vector2(440f, 0f);
            pRect.sizeDelta = new Vector2(820f, 820f);
            var pImg = pObj.GetComponent<Image>();
            pImg.sprite = portrait;
            pImg.preserveAspect = true;
            pImg.raycastTarget = false;
        }

        // Right-side sleek menu cartouche
        Panel(canvas.transform, "Menu Title Card", new Vector2(430, 318), new Vector2(680, 120), new Color(.03f, .04f, .06f, .86f), Vector2.zero);
        AddText(canvas.transform, "GAME TITLE", "المحقق: الدليل الأخير", 52, new Color(0.96f, 0.90f, 0.76f), new Vector2(430, 318), new Vector2(640, 82), TextAnchor.MiddleCenter);

        var buttons = new GameObject("Main Menu Buttons", typeof(RectTransform)).transform;
        buttons.SetParent(canvas.transform, false);
        string[] menuKeys = { "new", "continue", "settings", "how", "quit" };
        string[] menuIds = { "NEW CASE", "CONTINUE", "SETTINGS", "HOW TO PLAY", "QUIT" };
        for (int i = 0; i < menuIds.Length; i++)
        {
            Color btnColor = i == 0
                ? new Color(0.46f, 0.12f, 0.12f, 0.96f)
                : new Color(0.07f, 0.095f, 0.13f, 0.94f);
            MakeButton(menuIds[i], ArabicLocalization.Get(menuKeys[i]), new Vector2(430, 120 - i * 70), new Vector2(450, 56), btnColor, buttons);
        }

        var settings = Panel(canvas.transform, "Settings Panel", Vector2.zero, new Vector2(540, 340), new Color(0.04f, 0.055f, 0.08f, 0.98f), Vector2.zero);
        AddText(settings.transform, "Settings Heading", ArabicLocalization.Get("settings"), 28, new Color(0.92f, 0.78f, 0.50f), new Vector2(0, 118), new Vector2(460, 48), TextAnchor.MiddleCenter);
        AddText(settings.transform, "Volume Label", ArabicLocalization.Get("volume"), 19, Color.white, new Vector2(0, 52), new Vector2(420, 34), TextAnchor.MiddleRight);
        var slider = MakeSlider(settings.transform, new Vector2(0, 8));
        var toggle = MakeToggle(settings.transform, new Vector2(-100, -56), ArabicLocalization.Get("fullscreen"));
        MakeButton("BACK", ArabicLocalization.Get("back"), new Vector2(0, -124), new Vector2(220, 48), new Color(0.42f, 0.14f, 0.14f), settings.transform);
        settings.SetActive(false);

        var help = Panel(canvas.transform, "Help Panel", Vector2.zero, new Vector2(760, 490), new Color(0.04f, 0.055f, 0.08f, 0.98f), Vector2.zero);
        AddText(help.transform, "Help Heading", "طريقة اللعب", 30, new Color(0.92f, 0.78f, 0.50f), new Vector2(0, 194), new Vector2(680, 48), TextAnchor.MiddleCenter);
        string helpCopy =
            "A / D أو الأسهم — تحريك المحقق يميناً ويساراً\n" +
            "E — فحص الأدلة أو استجواب المشتبه بهم\n" +
            "I — فتح ملف الأدلة (المخزون)\n" +
            "J — فتح لوحة التحقيق وربط الخيوط الحمراء\n" +
            "Esc — الإيقاف المؤقت\n\n" +
            "تتبع الأدلة في القضايا الخمس، واجه المشتبه بهم بالأدلة،\n" +
            "اربط الخيوط على اللوحة ثم حدد الجاني والدليل القاطع.";
        AddText(help.transform, "Help Controls", helpCopy, 20, new Color(.92f, .90f, .84f), new Vector2(0, 10), new Vector2(680, 300), TextAnchor.MiddleCenter, true);
        MakeButton("HELP BACK", ArabicLocalization.Get("back"), new Vector2(0, -195), new Vector2(220, 48), new Color(0.42f, 0.14f, 0.14f), help.transform);
        help.SetActive(false);

        var menuController = canvas.gameObject.AddComponent<MainMenuController>();
        SetObject(menuController, "settingsPanel", settings);
        SetObject(menuController, "helpPanel", help);
        CreateOrUpdate<SettingsController>(settings, slider, toggle);
        Stage(scene);
    }

    private static void CreateCaseSelect()
    {
        var scene = NewScene("CaseSelect");
        AddCamera(new Color(0.025f, 0.035f, 0.05f));
        var canvas = CreateCanvas();
        AddBackdrop(canvas.transform, MenuCityPath, 0.45f);

        Panel(canvas.transform, "Case Files Cartouche", new Vector2(0, 408), new Vector2(960, 130), new Color(.03f, .04f, .06f, .88f), Vector2.zero);
        AddText(canvas.transform, "Case Select Title", ArabicLocalization.Get("case_files"), 40, new Color(0.95f, 0.88f, 0.72f), new Vector2(0, 428), new Vector2(900, 60), TextAnchor.MiddleCenter);
        AddText(canvas.transform, "Case Select Subheading", ArabicLocalization.Get("select_case"), 20, new Color(0.86f, 0.66f, 0.38f), new Vector2(0, 378), new Vector2(900, 36), TextAnchor.MiddleCenter);

        var list = new GameObject("Case Buttons", typeof(RectTransform)).transform;
        list.SetParent(canvas.transform, false);
        var listRect = list.GetComponent<RectTransform>();
        listRect.anchoredPosition = new Vector2(0f, -18f);
        listRect.sizeDelta = new Vector2(1740f, 480f);

        var grid = list.gameObject.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(316f, 440f);
        grid.spacing = new Vector2(24f, 24f);
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 5;
        grid.childAlignment = TextAnchor.MiddleCenter;

        var back = MakeButton("BACK", ArabicLocalization.Get("back"), new Vector2(-740, -455), new Vector2(220, 52), new Color(0.42f, 0.14f, 0.14f), canvas.transform);
        var manager = new GameObject("Case Selection");
        var select = manager.AddComponent<CaseSelectionController>();
        SetObject(select, "buttonContainer", list);
        SetObject(select, "caseButtonPrefab", AssetDatabase.LoadAssetAtPath<Button>(PrefabDir + "UI/NoirButton.prefab"));

        var artworkRefs = new Object[SceneArtPaths.Length];
        for (int i = 0; i < SceneArtPaths.Length; i++)
            artworkRefs[i] = AssetDatabase.LoadAssetAtPath<Sprite>(SceneArtPaths[i]);
        SetObjectArray(select, "caseArtwork", artworkRefs);

        var backBinder = back.gameObject.AddComponent<SceneButtonBinder>();
        backBinder.Configure(back.GetComponent<Button>(), "Menu");
        Stage(scene);
    }

    private static void CreateInvestigation()
    {
        var scene = NewScene("Investigation");
        AddCamera(new Color(0.025f, 0.035f, 0.05f));
        var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "Characters/AlexMorgan.prefab");
        var player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
        player.transform.position = new Vector3(-8.0f, -2.75f, 0);

        var cam = Camera.main;
        var follow = cam.gameObject.AddComponent<CameraFollow2D>();
        SetObject(follow, "target", player.transform);
        SetVector2(follow, "minBounds", new Vector2(-2.25f, -0.5f));
        SetVector2(follow, "maxBounds", new Vector2(2.25f, 0.5f));
        SetVector2(follow, "cinematicLookOffset", new Vector2(1.4f, 0f));

        var systems = new GameObject("Case Gameplay");
        var gameplay = systems.AddComponent<CaseGameplayController>();
        SetObject(gameplay, "player", player.transform);
        SetObject(gameplay, "shapeSprite", whiteSprite);
        SetObject(gameplay, "evidencePrefab", AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "Interactables/Evidence.prefab"));
        SetObject(gameplay, "suspectPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "Characters/Suspect.prefab"));

        var bgRefs = new Object[SceneArtPaths.Length];
        for (int i = 0; i < SceneArtPaths.Length; i++)
            bgRefs[i] = AssetDatabase.LoadAssetAtPath<Sprite>(SceneArtPaths[i]);
        SetObjectArray(gameplay, "caseBackgrounds", bgRefs);
        Stage(scene);
    }

    private static void CreateCaseResultScene()
    {
        Scene scene = NewScene("CaseResult");
        AddCamera(new Color(0.02f, 0.03f, 0.045f));
        new GameObject("Case Result Screen").AddComponent<CaseResultScreen>();
        Stage(scene);
    }

    private static void CreateFinaleScene()
    {
        Scene scene = NewScene("Finale");
        AddCamera(new Color(0.02f, 0.03f, 0.045f));
        new GameObject("Finale and Credits").AddComponent<FinaleCreditsScreen>();
        Stage(scene);
    }

    private static Scene NewScene(string name)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = name;
        return scene;
    }

    private static void Stage(Scene scene)
    {
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, SceneDir + scene.name + ".unity");
    }

    private static void ConfigureBuildScenes()
    {
        string[] names = { "Splash", "MainMenu", "CaseSelect", "Investigation", "CaseResult", "Finale" };
        var scenes = new EditorBuildSettingsScene[names.Length];
        for (int i = 0; i < names.Length; i++)
            scenes[i] = new EditorBuildSettingsScene(SceneDir + names[i] + ".unity", true);
        EditorBuildSettings.scenes = scenes;
    }

    private static Camera AddCamera(Color background)
    {
        var go = new GameObject("Main Camera");
        go.transform.position = new Vector3(0f, 0f, -10f);
        go.tag = "MainCamera";
        var camera = go.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 4.8f;
        camera.backgroundColor = background;
        camera.clearFlags = CameraClearFlags.SolidColor;
        go.AddComponent<AudioListener>();
        return camera;
    }

    private static Canvas CreateCanvas()
    {
        var go = new GameObject("UI Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        if (Object.FindFirstObjectByType<EventSystem>() == null)
        {
            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }
        return canvas;
    }

    private static GameObject Panel(Transform parent, string name, Vector2 position, Vector2 size, Color color, Vector2 unusedAnchor)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        var panelImage = go.GetComponent<Image>();
        panelImage.color = color;
        if (uiMaterial != null) panelImage.material = uiMaterial;
        if (uiFrameSprite != null) AddFrameOverlay(go.transform);
        return go;
    }

    private static Text AddText(Transform parent, string name, string value, int size, Color color, Vector2 position, Vector2 dimensions, TextAnchor alignment, bool wrapLines = false)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = dimensions;
        rect.anchoredPosition = position;
        var text = go.GetComponent<Text>();
        if (uiMaterial != null) text.material = uiMaterial;
        text.text = wrapLines ? ArabicLocalization.FixWrapped(value, 54) : ArabicLocalization.Fix(value);
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size;
        text.color = color;
        text.alignment = alignment;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        return text;
    }

    private static GameObject MakeButton(string name, string label, Vector2 position, Vector2 size, Color color, Transform parent = null)
    {
        if (parent == null) parent = Object.FindFirstObjectByType<Canvas>().transform;
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        var image = go.GetComponent<Image>();
        image.color = color;
        if (uiMaterial != null) image.material = uiMaterial;
        var button = go.GetComponent<Button>();
        button.targetGraphic = image;
        var colors = button.colors;
        colors.highlightedColor = new Color(Mathf.Min(color.r + 0.16f, 1), Mathf.Min(color.g + 0.14f, 1), Mathf.Min(color.b + 0.14f, 1), 1);
        colors.pressedColor = new Color(0.56f, 0.18f, 0.15f, 1);
        button.colors = colors;
        if (uiFrameSprite != null) AddFrameOverlay(go.transform);
        AddText(go.transform, "Label", label, 22, new Color(0.95f, 0.90f, 0.80f), Vector2.zero, size - new Vector2(20, 8), TextAnchor.MiddleCenter);
        return go;
    }

    private static Slider MakeSlider(Transform parent, Vector2 position)
    {
        var root = new GameObject("Volume Slider", typeof(RectTransform), typeof(Slider));
        root.transform.SetParent(parent, false);
        var rect = root.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(360, 26);
        ChildImage(root.transform, "Background", new Vector2(360, 8), new Color(0.25f, 0.27f, 0.27f), Vector2.zero);
        var fillArea = new GameObject("Fill Area", typeof(RectTransform)).transform;
        fillArea.SetParent(root.transform, false);
        var fillRect = fillArea.GetComponent<RectTransform>();
        fillRect.anchorMin = new Vector2(0, 0.25f); fillRect.anchorMax = new Vector2(1, 0.75f);
        fillRect.offsetMin = new Vector2(5, 0); fillRect.offsetMax = new Vector2(-5, 0);
        var fill = ChildImage(fillArea, "Fill", Vector2.zero, new Color(0.68f, 0.18f, 0.16f), Vector2.zero);
        var handleArea = new GameObject("Handle Slide Area", typeof(RectTransform)).transform;
        handleArea.SetParent(root.transform, false);
        var handleRect = handleArea.GetComponent<RectTransform>();
        handleRect.anchorMin = Vector2.zero; handleRect.anchorMax = Vector2.one;
        handleRect.offsetMin = new Vector2(10, 0); handleRect.offsetMax = new Vector2(-10, 0);
        var handle = ChildImage(handleArea, "Handle", new Vector2(22, 26), new Color(0.84f, 0.68f, 0.42f), Vector2.zero);
        var slider = root.GetComponent<Slider>();
        slider.targetGraphic = handle;
        slider.fillRect = fill.rectTransform;
        slider.handleRect = handle.rectTransform;
        slider.minValue = 0; slider.maxValue = 1; slider.value = 0.85f;
        return slider;
    }

    private static Toggle MakeToggle(Transform parent, Vector2 position, string label)
    {
        var root = new GameObject("Fullscreen Toggle", typeof(RectTransform), typeof(Toggle));
        root.transform.SetParent(parent, false);
        var rect = root.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position; rect.sizeDelta = new Vector2(280, 36);
        var bg = ChildImage(root.transform, "Box", new Vector2(26, 26), new Color(0.24f, 0.25f, 0.24f), new Vector2(-120, 0));
        var mark = ChildImage(root.transform, "Check", new Vector2(14, 14), new Color(0.76f, 0.22f, 0.16f), new Vector2(-120, 0));
        AddText(root.transform, "Label", label, 18, Color.white, new Vector2(20, 0), new Vector2(200, 34), TextAnchor.MiddleLeft);
        var toggle = root.GetComponent<Toggle>();
        toggle.targetGraphic = bg; toggle.graphic = mark; toggle.isOn = false;
        return toggle;
    }

    private static Image ChildImage(Transform parent, string name, Vector2 size, Color color, Vector2 position)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size; rect.anchoredPosition = position;
        var image = go.GetComponent<Image>(); image.color = color;
        if (uiMaterial != null) image.material = uiMaterial;
        return image;
    }

    private static void CreateOrUpdate<T>(GameObject panel, Slider slider, Toggle toggle) where T : Component
    {
        var settings = panel.AddComponent<SettingsController>();
        SetObject(settings, "volumeSlider", slider);
        SetObject(settings, "fullscreenToggle", toggle);
    }

    private static void SetObject(Object target, string property, Object value)
    {
        var serialized = new SerializedObject(target);
        serialized.FindProperty(property).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetObjectArray(Object target, string property, Object[] values)
    {
        var serialized = new SerializedObject(target);
        SerializedProperty array = serialized.FindProperty(property);
        if (array == null || !array.isArray) throw new System.InvalidOperationException("Missing serialized object array: " + property);
        array.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetVector2(Object target, string property, Vector2 value)
    {
        var serialized = new SerializedObject(target);
        serialized.FindProperty(property).vector2Value = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
#endif
