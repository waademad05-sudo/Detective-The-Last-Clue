using System.Collections.Generic;
using UnityEngine;

namespace DetectiveLastClue
{
    /// <summary>Provides painted noir evidence icons, character portraits, world sprites, and scene art.</summary>
    public static class NoirEvidenceArt
    {
        private const int Size = 128;
        private static readonly Dictionary<string, Sprite> Sprites = new Dictionary<string, Sprite>();
        private static readonly Dictionary<string, Texture2D> Textures = new Dictionary<string, Texture2D>();
        private static readonly Dictionary<string, Sprite> LoadedSprites = new Dictionary<string, Sprite>();

        private static readonly string[] SceneResourcePaths =
        {
            "NoirV2/Scenes/Case01_SilentApartment",
            "NoirV2/Scenes/Case02_TrainStation",
            "NoirV2/Scenes/Case03_HarborPier9",
            "NoirV2/Scenes/Case04_Glasshouse",
            "NoirV2/Scenes/Case05_BlackwoodHall"
        };

        public static Sprite GetCaseSceneSprite(int caseIndex)
        {
            if (caseIndex < 0 || caseIndex >= SceneResourcePaths.Length) return null;
            return LoadCachedSprite(SceneResourcePaths[caseIndex]);
        }

        public static Texture2D GetCaseSceneTexture(int caseIndex)
        {
            Sprite s = GetCaseSceneSprite(caseIndex);
            return s != null ? s.texture : null;
        }

        public static Sprite GetSuspectPortrait(string portraitKey)
        {
            if (string.IsNullOrEmpty(portraitKey)) portraitKey = "man_suit";
            return LoadCachedSprite("NoirV2/Suspects/Portrait_" + portraitKey);
        }

        public static Texture2D GetSuspectPortraitTexture(string portraitKey)
        {
            Sprite s = GetSuspectPortrait(portraitKey);
            return s != null ? s.texture : null;
        }

        public static Sprite GetSuspectBody(string portraitKey)
        {
            if (string.IsNullOrEmpty(portraitKey)) portraitKey = "man_suit";
            return LoadCachedSprite("NoirV2/Suspects/Body_" + portraitKey);
        }

        public static Sprite LoadUISprite(string relativeName) => LoadCachedSprite("NoirV2/UI/" + relativeName);

        public static Texture2D LoadUITexture(string relativeName)
        {
            Sprite s = LoadUISprite(relativeName);
            return s != null ? s.texture : Resources.Load<Texture2D>("NoirV2/UI/" + relativeName);
        }

        public static Sprite LoadCharacterSprite(string relativeName) => LoadCachedSprite("NoirV2/Characters/" + relativeName);

        public static Sprite GetSprite(string idOrIconKey)
        {
            if (string.IsNullOrEmpty(idOrIconKey)) idOrIconKey = "evidence";
            if (Sprites.TryGetValue(idOrIconKey, out Sprite cached)) return cached;

            string iconKey = ResolveIconKey(idOrIconKey);
            Sprite resourceSprite = LoadCachedSprite("NoirV2/Evidence/" + iconKey);
            if (resourceSprite != null)
            {
                Sprites[idOrIconKey] = resourceSprite;
                Textures[idOrIconKey] = resourceSprite.texture;
                return resourceSprite;
            }

            Texture2D fallback = CreateFallback(idOrIconKey);
            Sprite created = Sprite.Create(fallback, new Rect(0, 0, Size, Size), new Vector2(.5f, .5f), Size);
            created.name = "Noir Evidence - " + idOrIconKey;
            Sprites[idOrIconKey] = created;
            return created;
        }

        public static Texture2D GetTexture(string idOrIconKey)
        {
            if (string.IsNullOrEmpty(idOrIconKey)) idOrIconKey = "evidence";
            if (!Textures.TryGetValue(idOrIconKey, out Texture2D texture) || texture == null)
            {
                Sprite s = GetSprite(idOrIconKey);
                if (s != null) texture = s.texture;
            }
            return texture;
        }

        private static Sprite LoadCachedSprite(string resourcePath)
        {
            if (LoadedSprites.TryGetValue(resourcePath, out Sprite s) && s != null) return s;
            s = Resources.Load<Sprite>(resourcePath);
            if (s != null) LoadedSprites[resourcePath] = s;
            return s;
        }

        private static string ResolveIconKey(string id)
        {
            string key = id.ToLowerInvariant();
            if (key.Contains("knife")) return "knife";
            if (key.Contains("print")) return "fingerprint";
            if (key.Contains("key_slip") || key.Contains("slip")) return "key_slip";
            if (key.Contains("letter") || key.Contains("chart") || key.Contains("note")) return "letter";
            if (key.Contains("soil_glass") || key.Contains("glass")) return key.Contains("case_05") ? "cocktail" : "glass";
            if (key.Contains("watch")) return "watch";
            if (key.Contains("ticket")) return "ticket";
            if (key.Contains("lantern")) return "lantern";
            if (key.Contains("telegraph")) return "telegraph";
            if (key.Contains("keycard") || key.Contains("badge")) return "keycard";
            if (key.Contains("key")) return "key";
            if (key.Contains("dispatch")) return "dispatch";
            if (key.Contains("hook")) return "hook";
            if (key.Contains("station_log") || key.Contains("customs_log") || key.Contains("bribe_list") || key.Contains("ledger")) return "ledger";
            if (key.Contains("boot")) return "boot";
            if (key.Contains("lighter")) return "lighter";
            if (key.Contains("bill_lading") || key.Contains("manifest")) return "manifest";
            if (key.Contains("seal") || key.Contains("impression")) return "seal";
            if (key.Contains("ink")) return "ink";
            if (key.Contains("twin_entry") || key.Contains("confession")) return "twin_entry";
            if (key.Contains("sheet_music") || key.Contains("music")) return "music";
            if (key.Contains("napkin")) return "napkin";
            if (key.Contains("call_log") || key.Contains("log")) return "log";
            if (key.Contains("vial") || key.Contains("solvent")) return "vial";
            if (key.Contains("contract") || key.Contains("deed")) return "contract";
            if (key.Contains("pruner")) return "pruner";
            if (key.Contains("film")) return "film";
            if (key.Contains("clinic_file") || key.Contains("syringe")) return "syringe";
            if (key.Contains("map")) return "map";
            if (key.Contains("reel")) return "reel";
            return key;
        }

        private static Texture2D CreateFallback(string id)
        {
            var t = new Texture2D(Size, Size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            Color[] pixels = new Color[Size * Size];
            Color brass = new Color(.78f, .59f, .32f, 1f);
            for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
            {
                float edge = Mathf.Min(Mathf.Min(x, y), Mathf.Min(Size - 1 - x, Size - 1 - y));
                pixels[y * Size + x] = edge < 3 ? brass : new Color(.06f, .08f, .10f, 1f);
            }
            t.SetPixels(pixels);
            t.Apply();
            Textures[id] = t;
            return t;
        }
    }
}
