#if UNITY_EDITOR
using System;
using System.IO;
using DetectiveLastClue;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Applies a coherent illustrated noir presentation to the existing campaign scenes.</summary>
public static class DetectiveCinematicDesignUpgrade
{
    private const string MenuBackdropPath = "Assets/Sprites/Generated/CinematicBlackwoodCity-v1.png";
    private const string RimGlowPath = "Assets/Sprites/Generated/CinematicRimGlow-v1.png";
    private const string MenuScenePath = "Assets/Scenes/MainMenu.unity";
    private const string CaseSelectScenePath = "Assets/Scenes/CaseSelect.unity";
    private const string InvestigationScenePath = "Assets/Scenes/Investigation.unity";
    private static readonly string[] SceneArtPaths = {
        "Assets/Sprites/ArtFree/Imported/Case01Background.png",
        "Assets/Sprites/ArtFree/Imported/Case02Background.png",
        "Assets/Sprites/ArtFree/Imported/Case03Background.png",
        "Assets/Sprites/ArtFree/Imported/Case04Background.png",
        "Assets/Sprites/ArtFree/Imported/Case05Background.png"
    };
    private static readonly float[] CardCenters = { .74f, .22f, .50f, .58f, .52f };

    [MenuItem("Detective/Apply Cinematic Noir Design")]
    private static void Apply()
    {
        CreateMenuBackdrop();
        CreatePortraitGlow();
        CreateCaseCards();
        UpdateMainMenu();
        UpdateCaseSelect();
        UpdateInvestigationCamera();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("CINEMATIC NOIR DESIGN PASS: menu portrait and city backdrop, illustrated case cards, crime-scene framing, and evidence lighting connected.");
    }

    // Also lets a headless editor apply the same menu command when the UI automation bridge is unavailable.
    public static void ApplyForBatch() => Apply();

    private static void CreateMenuBackdrop()
    {
        if (File.Exists(MenuBackdropPath)) return;
        const int width = 1920, height = 1080;
        Color32[] pixels = new Color32[width * height];
        for (int y = 0; y < height; y++)
        {
            float t = y / (float)(height - 1);
            Color sky = Color.Lerp(new Color(.008f, .018f, .032f), new Color(.045f, .125f, .19f), Mathf.Clamp01(t / .78f));
            if (t > .78f) sky = Color.Lerp(sky, new Color(.018f, .028f, .042f), (t - .78f) / .22f);
            for (int x = 0; x < width; x++)
            {
                float amber = Glow(x, y, 1170, 425, 490) * .48f;
                float red = Glow(x, y, 1640, 385, 320) * .32f;
                Color c = sky + new Color(amber, amber * .48f, amber * .17f) + new Color(red, red * .10f, red * .055f);
                pixels[y * width + x] = c;
            }
        }

        var random = new System.Random(1932);
        DrawCityLayer(pixels, width, height, random, 305, 190, 335, new Color32(9, 19, 29, 255), 0, 0);
        DrawCityLayer(pixels, width, height, random, 325, 265, 470, new Color32(10, 25, 37, 255), 5, 10);
        DrawCityLayer(pixels, width, height, random, 355, 320, 590, new Color32(12, 30, 44, 255), 7, 18);
        FillRect(pixels, width, height, 0, 0, width, 200, new Color32(5, 9, 13, 255));

        // A restrained Blackwood neon sign anchors the left skyline behind the detective.
        FillRect(pixels, width, height, 42, 610, 312, 58, new Color32(24, 13, 19, 220));
        DrawRect(pixels, width, height, 42, 610, 312, 58, new Color32(122, 33, 39, 255));
        DrawPixelWord(pixels, width, height, "BLACKWOOD", 61, 628, 4, new Color32(221, 70, 73, 255));

        // Wet pavement catches broken amber and red reflections.
        for (int i = 0; i < 260; i++)
        {
            int x = random.Next(width), y = random.Next(18, 185);
            int length = random.Next(9, 115);
            Color32 c = (x > 1480 && random.NextDouble() < .52) ? new Color32(129, 35, 39, 70) : new Color32(153, 107, 61, 56);
            DrawLine(pixels, width, height, x, y, Mathf.Min(width - 1, x + length), y + random.Next(-2, 3), c);
        }
        for (int i = 0; i < 460; i++)
        {
            int x = random.Next(width), y = random.Next(205, height);
            DrawLine(pixels, width, height, x, y, x + random.Next(3, 10), y - random.Next(24, 82), new Color32(117, 157, 184, 32));
        }

        SaveTexture(pixels, width, height, MenuBackdropPath, "Cinematic Blackwood City");
    }

    private static void DrawCityLayer(Color32[] pixels, int width, int height, System.Random random, int baseY, int minHeight, int maxHeight, Color32 building, int roofGap, int windowEvery)
    {
        int x = -15;
        while (x < width)
        {
            int w = random.Next(70, 210), h = random.Next(minHeight, maxHeight);
            int roof = baseY + h;
            FillRect(pixels, width, height, x, baseY, w, h, building);
            FillRect(pixels, width, height, x, roof, w, 4, new Color32(21, 41, 54, 255));
            if (roofGap > 0 && random.NextDouble() < .45)
                FillRect(pixels, width, height, x + w / 2 - 3, roof + 4, 6, random.Next(roofGap, roofGap + 40), new Color32(14, 29, 40, 255));
            int step = Mathf.Clamp(72 - windowEvery * 5, 36, 85);
            for (int wy = baseY + 34; wy < roof - 24; wy += step)
            for (int wx = x + 18; wx < x + w - 16; wx += 30)
            {
                if (random.NextDouble() < .30) continue;
                Color32 glow = random.NextDouble() < .78 ? new Color32(181, 132, 75, 115) : new Color32(81, 138, 166, 90);
                FillRect(pixels, width, height, wx, wy, 5, random.Next(9, 17), glow);
            }
            x += w + random.Next(8, 25);
        }
    }

    private static void CreatePortraitGlow()
    {
        if (File.Exists(RimGlowPath)) return;
        const int size = 256;
        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float dx = ((x + .5f) / size - .5f) * 2f, dy = ((y + .5f) / size - .5f) * 2f;
            float distance = Mathf.Sqrt(dx * dx + dy * dy);
            float alpha = Mathf.Pow(Mathf.Clamp01(1f - distance), 2.4f) * .78f;
            pixels[y * size + x] = new Color32(170, 94, 43, (byte)(alpha * 255));
        }
        SaveTexture(pixels, size, size, RimGlowPath, "Detective Portrait Rim Light");
    }

    private static void CreateCaseCards()
    {
        for (int i = 0; i < SceneArtPaths.Length; i++)
        {
            string outPath = "Assets/Sprites/Generated/CinematicCase0" + (i + 1) + "Card-v1.png";
            if (File.Exists(outPath)) continue;
            var importer = AssetImporter.GetAtPath(SceneArtPaths[i]) as TextureImporter;
            if (importer == null) throw new InvalidOperationException("Missing case illustration: " + SceneArtPaths[i]);
            bool wasReadable = importer.isReadable;
            if (!wasReadable) { importer.isReadable = true; importer.SaveAndReimport(); }
            try
            {
                Texture2D source = AssetDatabase.LoadAssetAtPath<Texture2D>(SceneArtPaths[i]);
                int cropHeight = source.height;
                int cropWidth = Mathf.Min(source.width, Mathf.RoundToInt(cropHeight * 1.28f));
                int left = Mathf.Clamp(Mathf.RoundToInt(source.width * CardCenters[i] - cropWidth * .5f), 0, source.width - cropWidth);
                var crop = new Texture2D(cropWidth, cropHeight, TextureFormat.RGBA32, false, true) { name = "Case Card Crop" };
                crop.SetPixels(source.GetPixels(left, 0, cropWidth, cropHeight));
                crop.Apply(false, false);
                SaveTexture(crop.GetPixels32(), cropWidth, cropHeight, outPath, "Blackwood Case Card " + (i + 1));
                UnityEngine.Object.DestroyImmediate(crop);
            }
            finally
            {
                if (!wasReadable)
                {
                    importer = AssetImporter.GetAtPath(SceneArtPaths[i]) as TextureImporter;
                    if (importer != null) { importer.isReadable = false; importer.SaveAndReimport(); }
                }
            }
        }
    }

    private static void UpdateMainMenu()
    {
        Scene scene = EditorSceneManager.OpenScene(MenuScenePath, OpenSceneMode.Additive);
        try
        {
            Canvas canvas = FindCanvas(scene);
            Image background = canvas.transform.Find("Cinematic Noir Artwork")?.GetComponent<Image>();
            Sprite backdrop = AssetDatabase.LoadAssetAtPath<Sprite>(MenuBackdropPath);
            if (background == null || backdrop == null) throw new InvalidOperationException("Main menu artwork or its canvas is missing.");
            background.sprite = backdrop;
            background.color = Color.white;
            background.preserveAspect = false;
            background.raycastTarget = false;

            Sprite glow = AssetDatabase.LoadAssetAtPath<Sprite>(RimGlowPath);
            Sprite portrait = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/ArtFree/Imported/Suspects/Suspect3.png");
            if (glow == null || portrait == null) throw new InvalidOperationException("The noir portrait assets are missing.");
            Image halo = AddMenuImage(canvas.transform, "Cinematic Detective Rim Light", glow, new Vector2(278, 515), new Vector2(660, 900), new Color(1f, .72f, .43f, .54f), false);
            Image hero = AddMenuImage(canvas.transform, "Cinematic Detective Portrait", portrait, new Vector2(265, 20), new Vector2(430, 1035), new Color(.94f, .87f, .75f, 1f), true);
            hero.rectTransform.localScale = new Vector3(-1.12f, 1f, 1f);
            var shadow = AddMenuImage(canvas.transform, "Detective Portrait Shadow", portrait, new Vector2(276, 12), new Vector2(438, 1035), new Color(.008f, .013f, .02f, .84f), true);
            shadow.rectTransform.localScale = new Vector3(-1.12f, 1f, 1f);
            halo.transform.SetSiblingIndex(1);
            shadow.transform.SetSiblingIndex(2);
            hero.transform.SetSiblingIndex(3);

            if (canvas.transform.Find("Investigator Badge") == null)
            {
                var badge = new GameObject("Investigator Badge", typeof(RectTransform), typeof(Text));
                badge.transform.SetParent(canvas.transform, false);
                RectTransform rect = badge.GetComponent<RectTransform>();
                rect.anchorMin = rect.anchorMax = Vector2.zero;
                rect.pivot = new Vector2(.5f, 0f);
                rect.anchoredPosition = new Vector2(265, 30);
                rect.sizeDelta = new Vector2(380, 42);
                Text text = badge.GetComponent<Text>();
                text.text = ArabicLocalization.Fix("المحقق أليكس مورغان  •  ملفات بلاكوود");
                text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                text.fontSize = 22;
                text.alignment = TextAnchor.MiddleCenter;
                text.color = new Color(.88f, .70f, .43f, .95f);
                text.raycastTarget = false;
                text.horizontalOverflow = HorizontalWrapMode.Overflow;
                text.verticalOverflow = VerticalWrapMode.Overflow;
            }
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
        finally { EditorSceneManager.CloseScene(scene, true); }
    }

    private static Image AddMenuImage(Transform parent, string name, Sprite sprite, Vector2 bottomLeftPosition, Vector2 size, Color color, bool preserveAspect)
    {
        Transform existing = parent.Find(name);
        GameObject go = existing != null ? existing.gameObject : new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = Vector2.zero;
        rect.pivot = new Vector2(.5f, 0f);
        rect.anchoredPosition = bottomLeftPosition;
        rect.sizeDelta = size;
        var image = go.GetComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.preserveAspect = preserveAspect;
        image.raycastTarget = false;
        return image;
    }

    private static void UpdateCaseSelect()
    {
        Scene scene = EditorSceneManager.OpenScene(CaseSelectScenePath, OpenSceneMode.Additive);
        try
        {
            CaseSelectionController controller = null;
            foreach (GameObject root in scene.GetRootGameObjects())
                if (controller == null) controller = root.GetComponentInChildren<CaseSelectionController>(true);
            if (controller == null) throw new InvalidOperationException("Case selection controller is missing.");
            var serialized = new SerializedObject(controller);
            SerializedProperty artwork = serialized.FindProperty("caseArtwork");
            if (artwork == null || !artwork.isArray) throw new InvalidOperationException("Case selection artwork list is missing.");
            artwork.arraySize = 5;
            for (int i = 0; i < 5; i++)
                artwork.GetArrayElementAtIndex(i).objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Generated/CinematicCase0" + (i + 1) + "Card-v1.png");
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
        finally { EditorSceneManager.CloseScene(scene, true); }
    }

    private static void UpdateInvestigationCamera()
    {
        Scene scene = EditorSceneManager.OpenScene(InvestigationScenePath, OpenSceneMode.Additive);
        try
        {
            CameraFollow2D follow = null;
            foreach (GameObject root in scene.GetRootGameObjects())
                if (follow == null) follow = root.GetComponentInChildren<CameraFollow2D>(true);
            if (follow == null) throw new InvalidOperationException("Investigation camera follow component is missing.");
            var serialized = new SerializedObject(follow);
            SerializedProperty offset = serialized.FindProperty("cinematicLookOffset");
            if (offset != null) offset.vector2Value = new Vector2(6f, 1.6f);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
        finally { EditorSceneManager.CloseScene(scene, true); }
    }

    private static Canvas FindCanvas(Scene scene)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            Canvas canvas = root.GetComponentInChildren<Canvas>(true);
            if (canvas != null) return canvas;
        }
        throw new InvalidOperationException("Could not find a Canvas in " + scene.name + ".");
    }

    private static float Glow(int x, int y, int cx, int cy, float radius)
    {
        float dx = x - cx, dy = (y - cy) * 1.25f;
        return Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy) / radius);
    }

    private static void FillRect(Color32[] pixels, int width, int height, int x, int y, int w, int h, Color32 color)
    {
        int x0 = Mathf.Clamp(x, 0, width), x1 = Mathf.Clamp(x + w, 0, width);
        int y0 = Mathf.Clamp(y, 0, height), y1 = Mathf.Clamp(y + h, 0, height);
        for (int py = y0; py < y1; py++)
        for (int px = x0; px < x1; px++) BlendPixel(pixels, width, height, px, py, color);
    }

    private static void DrawRect(Color32[] pixels, int width, int height, int x, int y, int w, int h, Color32 color)
    {
        DrawLine(pixels, width, height, x, y, x + w, y, color); DrawLine(pixels, width, height, x, y + h, x + w, y + h, color);
        DrawLine(pixels, width, height, x, y, x, y + h, color); DrawLine(pixels, width, height, x + w, y, x + w, y + h, color);
    }

    private static void DrawLine(Color32[] pixels, int width, int height, int x0, int y0, int x1, int y1, Color32 color)
    {
        int dx = Math.Abs(x1 - x0), sx = x0 < x1 ? 1 : -1, dy = -Math.Abs(y1 - y0), sy = y0 < y1 ? 1 : -1, error = dx + dy;
        while (true)
        {
            BlendPixel(pixels, width, height, x0, y0, color);
            if (x0 == x1 && y0 == y1) break;
            int twice = 2 * error;
            if (twice >= dy) { error += dy; x0 += sx; }
            if (twice <= dx) { error += dx; y0 += sy; }
        }
    }

    private static void DrawPixelWord(Color32[] pixels, int width, int height, string word, int x, int y, int scale, Color32 color)
    {
        string[] glyphs = { "1111010001111101000111110", "1000010000100001000011111", "0111010001111111000110001", "0111110000100001000001111", "1000110010111001001010001", "1000110001101011010101010", "0111010001100011000101110", "1111010001100011000111110", "0000000000000000000000000" };
        char[] letters = { 'B','L','A','C','K','W','O','D',' ' };
        int cursor = x;
        foreach (char ch in word)
        {
            int index = Array.IndexOf(letters, ch);
            if (index >= 0)
            {
                string glyph = glyphs[index];
                for (int i = 0; i < glyph.Length; i++)
                    if (glyph[i] == '1') FillRect(pixels, width, height, cursor + (i % 5) * scale, y + (4 - i / 5) * scale, scale, scale, color);
            }
            cursor += scale * 6;
        }
    }

    private static void BlendPixel(Color32[] pixels, int width, int height, int x, int y, Color32 over)
    {
        if ((uint)x >= (uint)width || (uint)y >= (uint)height) return;
        int index = y * width + x;
        float a = over.a / 255f, inv = 1f - a;
        Color32 under = pixels[index];
        pixels[index] = new Color32((byte)(under.r * inv + over.r * a), (byte)(under.g * inv + over.g * a), (byte)(under.b * inv + over.b * a), 255);
    }

    private static void SaveTexture(Color32[] pixels, int width, int height, string assetPath, string name)
    {
        var texture = new Texture2D(width, height, TextureFormat.RGBA32, false, true) { name = name, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
        texture.SetPixels32(pixels);
        // Keep CPU pixels readable until PNG encoding has completed.
        texture.Apply(false, false);
        string absolute = Path.Combine(Application.dataPath, assetPath.Substring("Assets/".Length).Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(absolute));
        File.WriteAllBytes(absolute, texture.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
        var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Compressed;
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
        }
    }
}
#endif
