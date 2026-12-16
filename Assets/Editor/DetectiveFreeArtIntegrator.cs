#if UNITY_EDITOR
using System;
using System.IO;
using DetectiveLastClue;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Imports and connects the free layered noir art without rebuilding generated scenes.</summary>
public static class DetectiveFreeArtIntegrator
{
    private const string CharactersPsd = "Assets/Sprites/ArtFree/Source/Larin.psd";
    private const string ArtFolder = "Assets/Sprites/ArtFree/Imported";
    private const string AlexPng = ArtFolder + "/AlexMorganSide.png";
    private static readonly string[] CasePsdPaths = {
        "Assets/Sprites/ArtFree/Source/OfficeKillingPlace.psd",
        "Assets/Sprites/ArtFree/Source/Street01.psd",
        "Assets/Sprites/ArtFree/Source/InstituteNewspaperRoom.psd",
        "Assets/Sprites/ArtFree/Source/OfficeManagerRoom.psd",
        "Assets/Sprites/ArtFree/Source/OfficeHall.psd"
    };
    private static readonly string[] SuspectPsdPaths = {
        "Assets/Sprites/ArtFree/Source/Daniel.psd",
        "Assets/Sprites/ArtFree/Source/Helen.psd",
        "Assets/Sprites/ArtFree/Source/Durnov.psd"
    };
    private static readonly RectInt[] SuspectCropRects = {
        new RectInt(455, 62, 545, 1645),
        new RectInt(325, 68, 485, 1620),
        new RectInt(340, 55, 550, 1640)
    };
    private static readonly string[] FallbackCaseBackgrounds = {
        "Assets/Sprites/Generated/NoirSilentApartment-v2.png",
        "Assets/Sprites/Generated/NoirCase02Station-v2.png",
        "Assets/Sprites/Generated/NoirCase03Archive-v2.png",
        "Assets/Sprites/Generated/NoirCase04Glasshouse-v2.png",
        "Assets/Sprites/Generated/NoirCase05Hall-v2.png"
    };

    [MenuItem("Detective/Preview Suspect Character Sheets")]
    public static void PreviewSuspectCharacterSheets()
    {
        string reviewFolder = Path.GetFullPath(Path.Combine(Application.dataPath, "../../work/ArtSheetReview"));
        Directory.CreateDirectory(reviewFolder);
        foreach (string path in new[] {
            "Assets/Sprites/ArtFree/Source/Daniel.psd",
            "Assets/Sprites/ArtFree/Source/Helen.psd",
            "Assets/Sprites/ArtFree/Source/Durnov.psd"
        })
        {
            Sprite source = LoadPsdSprite(path);
            Texture2D copy = ReadableCopy(source.texture);
            try { File.WriteAllBytes(Path.Combine(reviewFolder, Path.GetFileNameWithoutExtension(path) + ".png"), copy.EncodeToPNG()); }
            finally { UnityEngine.Object.DestroyImmediate(copy); }
        }
        Debug.Log("Character sheet review images written to " + reviewFolder);
    }

    [MenuItem("Detective/Integrate Free Noir Art")]
    public static void Integrate()
    {
        Directory.CreateDirectory(ArtFolder);
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

        Sprite characterSheet = LoadPsdSprite(CharactersPsd);
        Texture2D characterTexture = ReadableCopy(characterSheet.texture);
        SaveIsolatedCrop(characterTexture, new RectInt(1020, 175, 440, 1640), AlexPng, 880f);
        UnityEngine.Object.DestroyImmediate(characterTexture);

        string suspectFolder = ArtFolder + "/Suspects";
        Directory.CreateDirectory(suspectFolder);
        for (int i = 0; i < SuspectPsdPaths.Length; i++)
        {
            Sprite sheet = LoadPsdSprite(SuspectPsdPaths[i]);
            Texture2D texture = ReadableCopy(sheet.texture);
            string output = suspectFolder + "/Suspect" + (i + 1) + ".png";
            SaveIsolatedCrop(texture, SuspectCropRects[i], output, 900f);
            UnityEngine.Object.DestroyImmediate(texture);
        }

        var caseBackgrounds = new Sprite[CasePsdPaths.Length];
        for (int i = 0; i < CasePsdPaths.Length; i++)
        {
            string sourcePath = CasePsdPaths[i];
            string absolute = Path.Combine(Application.dataPath, sourcePath.Substring("Assets/".Length).Replace('/', Path.DirectorySeparatorChar));
            string outputPath = ArtFolder + "/Case0" + (i + 1) + "Background.png";
            if (File.Exists(absolute))
            {
                Sprite source = LoadPsdSprite(sourcePath);
                SaveTexture(source.texture, outputPath);
                caseBackgrounds[i] = AssetDatabase.LoadAssetAtPath<Sprite>(outputPath);
            }
            else
            {
                caseBackgrounds[i] = AssetDatabase.LoadAssetAtPath<Sprite>(FallbackCaseBackgrounds[i]);
            }
            if (caseBackgrounds[i] == null) throw new InvalidOperationException("Missing background art for case " + (i + 1) + ": " + sourcePath);
        }
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        Sprite detectiveSprite = AssetDatabase.LoadAssetAtPath<Sprite>(AlexPng);
        if (detectiveSprite == null) throw new InvalidOperationException("The imported character sprite is missing.");

        UpdatePlayerPrefab(detectiveSprite);
        var suspectPortraits = new Sprite[SuspectPsdPaths.Length];
        for (int i = 0; i < suspectPortraits.Length; i++)
            suspectPortraits[i] = AssetDatabase.LoadAssetAtPath<Sprite>(suspectFolder + "/Suspect" + (i + 1) + ".png");
        UpdateInvestigationScene(caseBackgrounds, suspectPortraits);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("FREE NOIR ART INTEGRATION PASS: Alex Morgan side-view sprite and " + caseBackgrounds.Length + " case backgrounds are connected to the playable investigation.");
        EditorUtility.DisplayDialog("Noir artwork connected", "Alex Morgan now uses the side-view illustrated character, and all five cases use illustrated noir environments.", "OK");
    }

    private static Sprite LoadPsdSprite(string path)
    {
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) throw new InvalidOperationException("PSD Sprite importer is unavailable for " + path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.alphaIsTransparency = true;
        importer.isReadable = true;
        importer.SaveAndReimport();
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite == null) throw new InvalidOperationException("The layered PSD did not import as a Sprite: " + path);
        Debug.Log("FREE ART SPRITE CHECK: " + path + " size=" + sprite.rect.width + "x" + sprite.rect.height);
        return sprite;
    }

    private static Texture2D ReadableCopy(Texture2D source)
    {
        RenderTexture rt = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        RenderTexture old = RenderTexture.active;
        try
        {
            Graphics.Blit(source, rt);
            RenderTexture.active = rt;
            var copy = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false, false);
            copy.ReadPixels(new Rect(0, 0, source.width, source.height), 0, 0);
            copy.Apply(false, false);
            return copy;
        }
        finally { RenderTexture.active = old; RenderTexture.ReleaseTemporary(rt); }
    }

    private static void SaveIsolatedCrop(Texture2D source, RectInt crop, string path, float pixelsPerUnit)
    {
        if (crop.xMin < 0 || crop.yMin < 0 || crop.xMax > source.width || crop.yMax > source.height)
            throw new InvalidOperationException("Character crop is outside the imported PSD bounds: " + source.width + "x" + source.height);
        Color32[] pixels = source.GetPixels32();
        int width = source.width, height = source.height;
        var background = new bool[pixels.Length];
        var queue = new int[pixels.Length];
        int head = 0, tail = 0;
        Color32 bg = pixels[0];
        Action<int> seed = index =>
        {
            if (!background[index] && IsBackground(pixels[index], bg)) { background[index] = true; queue[tail++] = index; }
        };
        for (int x = 0; x < width; x++) { seed(x); seed((height - 1) * width + x); }
        for (int y = 1; y < height - 1; y++) { seed(y * width); seed(y * width + width - 1); }
        while (head < tail)
        {
            int at = queue[head++], x = at % width, y = at / width;
            if (x > 0) seed(at - 1);
            if (x + 1 < width) seed(at + 1);
            if (y > 0) seed(at - width);
            if (y + 1 < height) seed(at + width);
        }

        var isolated = new Texture2D(crop.width, crop.height, TextureFormat.RGBA32, false, false);
        var output = new Color32[crop.width * crop.height];
        for (int y = 0; y < crop.height; y++)
        for (int x = 0; x < crop.width; x++)
        {
            Color32 pixel = pixels[(crop.y + y) * width + crop.x + x];
            if (background[(crop.y + y) * width + crop.x + x]) pixel.a = 0;
            output[y * crop.width + x] = pixel;
        }
        isolated.SetPixels32(output);
        isolated.Apply(false, false);
        string absolute = Path.Combine(Application.dataPath, path.Substring("Assets/".Length).Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(absolute));
        File.WriteAllBytes(absolute, isolated.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(isolated);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        ConfigureSprite(path, pixelsPerUnit);
    }

    private static bool IsBackground(Color32 color, Color32 bg)
    {
        int dr = color.r - bg.r, dg = color.g - bg.g, db = color.b - bg.b;
        return dr * dr + dg * dg + db * db <= 28 * 28;
    }

    private static void SaveTexture(Texture2D source, string path)
    {
        Texture2D copy = ReadableCopy(source);
        try
        {
            string absolute = Path.Combine(Application.dataPath, path.Substring("Assets/".Length).Replace('/', Path.DirectorySeparatorChar));
            File.WriteAllBytes(absolute, copy.EncodeToPNG());
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            ConfigureSprite(path, copy.height / 10.5f);
        }
        finally { UnityEngine.Object.DestroyImmediate(copy); }
    }

    private static void ConfigureSprite(string path, float ppu)
    {
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) throw new InvalidOperationException("Generated art importer was not a TextureImporter: " + path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = ppu;
        importer.alphaIsTransparency = true;
        importer.textureCompression = TextureImporterCompression.Compressed;
        importer.mipmapEnabled = false;
        importer.SaveAndReimport();
    }

    private static void UpdatePlayerPrefab(Sprite sprite)
    {
        const string path = "Assets/Prefabs/Characters/AlexMorgan.prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            Transform visual = root.transform.Find("Noir Silhouette");
            if (visual == null) throw new InvalidOperationException("Alex Morgan prefab is missing Noir Silhouette.");
            var renderer = visual.GetComponent<SpriteRenderer>();
            if (renderer == null) renderer = visual.gameObject.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = Color.white;
            renderer.sortingOrder = 7;
            visual.localScale = Vector3.one;
            visual.localPosition = Vector3.zero;
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    private static void UpdateInvestigationScene(Sprite[] sprites, Sprite[] portraits)
    {
        const string path = "Assets/Scenes/Investigation.unity";
        Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
        try
        {
            CaseGameplayController controller = null;
            foreach (GameObject root in scene.GetRootGameObjects())
                if (controller == null) controller = root.GetComponentInChildren<CaseGameplayController>(true);
            if (controller == null) throw new InvalidOperationException("Investigation scene is missing CaseGameplayController.");
            var serialized = new SerializedObject(controller);
            SerializedProperty backgrounds = serialized.FindProperty("caseBackgrounds");
            if (backgrounds == null || !backgrounds.isArray || backgrounds.arraySize < sprites.Length)
                throw new InvalidOperationException("Investigation scene does not have five caseBackgrounds slots.");
            for (int i = 0; i < sprites.Length; i++)
                backgrounds.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];
            SerializedProperty suspectArt = serialized.FindProperty("suspectPortraits");
            if (suspectArt == null || !suspectArt.isArray)
                throw new InvalidOperationException("Investigation scene has no suspect portrait array.");
            suspectArt.arraySize = portraits.Length;
            for (int i = 0; i < portraits.Length; i++)
                suspectArt.GetArrayElementAtIndex(i).objectReferenceValue = portraits[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
        finally { EditorSceneManager.CloseScene(scene, true); }
    }
}
#endif
