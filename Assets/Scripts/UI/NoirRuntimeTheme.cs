using System.Collections.Generic;
using UnityEngine;

namespace DetectiveLastClue
{
    /// <summary>Shared noir UI skin, typography, rain atmosphere, and corkboard graphics.</summary>
    internal static class NoirRuntimeTheme
    {
        public static float Scale => Mathf.Clamp(Mathf.Min(Screen.width / 1920f, Screen.height / 1080f), .62f, 1.45f);

        private static Font noirFont;
        private static Texture2D panelTexture;
        private static Texture2D cardTexture;
        private static Texture2D buttonTexture;
        private static Texture2D hoverTexture;
        private static Texture2D pressedTexture;
        private static Texture2D crimsonTexture;
        private static Texture2D crimsonHoverTexture;
        private static Texture2D vignetteTexture;
        private static Texture2D keycapTexture;
        private static GUIStyle panelStyle;
        private static GUIStyle cardStyle;
        private static GUIStyle buttonStyle;
        private static GUIStyle crimsonButtonStyle;
        private static GUIStyle hudButtonStyle;
        private static GUIStyle hudCrimsonButtonStyle;
        private static readonly Dictionary<long, GUIStyle> LabelCache = new Dictionary<long, GUIStyle>();

        public static Font UIFont
        {
            get
            {
                if (noirFont == null)
                {
                    noirFont = Font.CreateDynamicFontFromOSFont(
                        new[] { "Tahoma", "Arial", "Segoe UI Symbol", "Segoe UI" }, 24);
                    if (noirFont == null)
                        noirFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                }
                return noirFont;
            }
        }

        public static GUIStyle Panel
        {
            get
            {
                Ensure();
                if (panelStyle == null)
                {
                    panelStyle = new GUIStyle(GUI.skin.box)
                    {
                        normal = { background = panelTexture },
                        border = new RectOffset(14, 14, 14, 14),
                        padding = new RectOffset(18, 18, 16, 16),
                        margin = new RectOffset(4, 4, 4, 4)
                    };
                }
                return panelStyle;
            }
        }

        public static GUIStyle Card
        {
            get
            {
                Ensure();
                if (cardStyle == null)
                {
                    cardStyle = new GUIStyle(GUI.skin.box)
                    {
                        normal = { background = cardTexture },
                        border = new RectOffset(12, 12, 12, 12),
                        padding = new RectOffset(12, 12, 10, 10)
                    };
                }
                return cardStyle;
            }
        }

        public static GUIStyle Button
        {
            get
            {
                Ensure();
                if (buttonStyle == null)
                {
                    buttonStyle = new GUIStyle(GUI.skin.button)
                    {
                        font = UIFont,
                        normal = { background = buttonTexture, textColor = new Color(.93f, .89f, .80f) },
                        hover = { background = hoverTexture, textColor = Color.white },
                        active = { background = pressedTexture, textColor = new Color(1f, .86f, .62f) },
                        focused = { background = hoverTexture, textColor = Color.white },
                        border = new RectOffset(10, 10, 10, 10),
                        padding = new RectOffset(8, 8, 3, 3),
                        fontSize = Mathf.RoundToInt(19 * Scale),
                        fontStyle = FontStyle.Bold,
                        alignment = TextAnchor.MiddleCenter,
                        wordWrap = true
                    };
                }
                buttonStyle.fontSize = Mathf.RoundToInt(19 * Scale);
                return buttonStyle;
            }
        }

        public static GUIStyle CrimsonButton
        {
            get
            {
                Ensure();
                if (crimsonButtonStyle == null)
                {
                    crimsonButtonStyle = new GUIStyle(GUI.skin.button)
                    {
                        font = UIFont,
                        normal = { background = crimsonTexture, textColor = new Color(.98f, .93f, .85f) },
                        hover = { background = crimsonHoverTexture, textColor = Color.white },
                        active = { background = pressedTexture, textColor = Color.white },
                        focused = { background = crimsonHoverTexture, textColor = Color.white },
                        border = new RectOffset(10, 10, 10, 10),
                        padding = new RectOffset(8, 8, 3, 3),
                        fontSize = Mathf.RoundToInt(20 * Scale),
                        fontStyle = FontStyle.Bold,
                        alignment = TextAnchor.MiddleCenter,
                        wordWrap = true
                    };
                }
                crimsonButtonStyle.fontSize = Mathf.RoundToInt(20 * Scale);
                return crimsonButtonStyle;
            }
        }

        public static GUIStyle HudButton
        {
            get
            {
                Ensure();
                if (hudButtonStyle == null)
                {
                    hudButtonStyle = new GUIStyle(Button)
                    {
                        padding = new RectOffset(6, 6, 2, 2),
                        wordWrap = false
                    };
                }
                hudButtonStyle.fontSize = Mathf.RoundToInt(17 * Scale);
                return hudButtonStyle;
            }
        }

        public static GUIStyle HudCrimsonButton
        {
            get
            {
                Ensure();
                if (hudCrimsonButtonStyle == null)
                {
                    hudCrimsonButtonStyle = new GUIStyle(CrimsonButton)
                    {
                        padding = new RectOffset(6, 6, 2, 2),
                        wordWrap = false
                    };
                }
                hudCrimsonButtonStyle.fontSize = Mathf.RoundToInt(17 * Scale);
                return hudCrimsonButtonStyle;
            }
        }

        public static GUIStyle Label(int size, TextAnchor alignment = TextAnchor.MiddleCenter, Color? color = null, FontStyle fontStyle = FontStyle.Bold, bool wordWrap = true)
        {
            Color c = color ?? new Color(.90f, .86f, .78f);
            int scaled = Mathf.RoundToInt(size * Scale);
            long key = ((long)scaled << 40)
                | ((long)(wordWrap ? 1 : 0) << 39)
                | ((long)(int)alignment << 32)
                | ((long)(int)fontStyle << 28)
                | ((long)(Mathf.RoundToInt(c.r * 255) & 0xFF) << 16)
                | ((long)(Mathf.RoundToInt(c.g * 255) & 0xFF) << 8)
                | (long)(Mathf.RoundToInt(c.b * 255) & 0xFF);
            if (!LabelCache.TryGetValue(key, out GUIStyle style) || style == null || style.font != UIFont)
            {
                style = new GUIStyle(GUI.skin.label)
                {
                    font = UIFont,
                    fontSize = scaled,
                    alignment = alignment,
                    wordWrap = wordWrap,
                    fontStyle = fontStyle,
                    richText = false,
                    normal = { textColor = c }
                };
                LabelCache[key] = style;
            }
            return style;
        }

        public static void GoldRule(Rect rect)
        {
            GUI.color = new Color(.72f, .54f, .31f, .92f);
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        public static void CrimsonRule(Rect rect)
        {
            GUI.color = new Color(.68f, .17f, .16f, .95f);
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        public static void DrawBoxFilled(Rect rect, Color fill, Color border, int thickness = 2)
        {
            GUI.color = fill;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = border;
            GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, thickness), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(rect.x, rect.yMax - thickness, rect.width, thickness), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(rect.x, rect.y, thickness, rect.height), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(rect.xMax - thickness, rect.y, thickness, rect.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        public static void DrawKeycap(Rect rect, string keyLabel, string caption)
        {
            Ensure();
            float ui = Scale;
            Rect cap = new Rect(rect.x, rect.y, Mathf.Max(42 * ui, rect.height + 6 * ui), rect.height);
            GUI.color = Color.white;
            GUI.DrawTexture(cap, keycapTexture, ScaleMode.StretchToFill);
            GUI.Label(cap, keyLabel, Label(14, TextAnchor.MiddleCenter, new Color(.96f, .92f, .82f), FontStyle.Bold, false));
            GUI.Label(new Rect(cap.xMax + 8 * ui, rect.y, rect.width - cap.width - 8 * ui, rect.height),
                ArabicLocalization.Fix(caption), Label(16, TextAnchor.MiddleLeft, new Color(.84f, .82f, .76f), FontStyle.Bold, false));
        }

        public static void DrawRedYarn(Vector2 from, Vector2 to, float thickness = 3.5f)
        {
            Vector2 delta = to - from;
            float length = delta.magnitude;
            if (length < 2f) return;
            float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
            Matrix4x4 prevMatrix = GUI.matrix;
            GUIUtility.RotateAroundPivot(angle, from);
            GUI.color = new Color(.10f, .02f, .02f, .55f);
            GUI.DrawTexture(new Rect(from.x, from.y - thickness * .5f + 2f, length, thickness + 1f), Texture2D.whiteTexture);
            GUI.color = new Color(.78f, .16f, .15f, .96f);
            GUI.DrawTexture(new Rect(from.x, from.y - thickness * .5f, length, thickness), Texture2D.whiteTexture);
            GUI.matrix = prevMatrix;

            DrawPushPin(from);
            DrawPushPin(to);
            GUI.color = Color.white;
        }

        public static void DrawPushPin(Vector2 pos)
        {
            float r = 6f * Scale;
            GUI.color = new Color(.15f, .04f, .04f, .9f);
            GUI.DrawTexture(new Rect(pos.x - r - 1f, pos.y - r + 1f, (r + 1f) * 2f, (r + 1f) * 2f), Texture2D.whiteTexture);
            GUI.color = new Color(.84f, .22f, .18f, 1f);
            GUI.DrawTexture(new Rect(pos.x - r, pos.y - r, r * 2f, r * 2f), Texture2D.whiteTexture);
            GUI.color = new Color(.96f, .76f, .55f, .9f);
            GUI.DrawTexture(new Rect(pos.x - r * .35f, pos.y - r * .35f, r * .7f, r * .7f), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        public static void DrawCinematicOverlay(bool withRain = true)
        {
            if (vignetteTexture == null)
            {
                const int size = 192;
                vignetteTexture = new Texture2D(size, size, TextureFormat.RGBA32, false, true)
                {
                    name = "Noir Cinematic Vignette",
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Clamp,
                    hideFlags = HideFlags.HideAndDontSave
                };
                var pixels = new Color[size * size];
                for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float nx = Mathf.Abs((x + .5f) / size * 2f - 1f);
                    float ny = Mathf.Abs((y + .5f) / size * 2f - 1f);
                    float edge = Mathf.Clamp01((Mathf.Max(nx * .82f, ny * .90f) - .38f) / .62f);
                    pixels[y * size + x] = new Color(.004f, .007f, .012f, edge * .56f);
                }
                vignetteTexture.SetPixels(pixels);
                vignetteTexture.Apply(false, true);
            }

            if (withRain)
            {
                float t = Time.unscaledTime;
                GUI.color = new Color(.68f, .82f, .95f, .085f);
                for (int i = 0; i < 42; i++)
                {
                    float seed = i * 37.43f;
                    float x = ((seed * 19.1f + t * 55f) % (Screen.width + 120f)) - 60f;
                    float y = ((seed * 41.7f + t * 720f) % (Screen.height + 160f)) - 80f;
                    float len = 26f + (i % 4) * 10f;
                    Matrix4x4 m = GUI.matrix;
                    GUIUtility.RotateAroundPivot(10f, new Vector2(x, y));
                    GUI.DrawTexture(new Rect(x, y, 1.4f, len), Texture2D.whiteTexture);
                    GUI.matrix = m;
                }
            }

            GUI.color = Color.white;
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), vignetteTexture, ScaleMode.StretchToFill, true);
            GUI.color = new Color(.006f, .010f, .015f, .78f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, 8), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(0, Screen.height - 8, Screen.width, 8), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        private static void Ensure()
        {
            if (panelTexture != null) return;
            panelTexture = MakeFrame(new Color(.045f, .062f, .082f, .96f), new Color(.22f, .24f, .27f), new Color(.70f, .53f, .31f), 10);
            cardTexture = MakeFrame(new Color(.075f, .098f, .125f, .95f), new Color(.19f, .24f, .29f), new Color(.52f, .42f, .28f), 8);
            buttonTexture = MakeFrame(new Color(.095f, .125f, .160f, .96f), new Color(.22f, .27f, .33f), new Color(.64f, .49f, .30f), 8);
            hoverTexture = MakeFrame(new Color(.16f, .20f, .25f, .98f), new Color(.58f, .22f, .18f), new Color(.90f, .71f, .44f), 8);
            pressedTexture = MakeFrame(new Color(.06f, .08f, .10f, .98f), new Color(.72f, .24f, .18f), new Color(.84f, .60f, .35f), 8);
            crimsonTexture = MakeFrame(new Color(.42f, .10f, .11f, .97f), new Color(.68f, .20f, .18f), new Color(.86f, .62f, .36f), 8);
            crimsonHoverTexture = MakeFrame(new Color(.58f, .14f, .15f, .99f), new Color(.85f, .30f, .24f), new Color(.98f, .79f, .48f), 8);
            keycapTexture = MakeFrame(new Color(.11f, .13f, .16f, .98f), new Color(.28f, .32f, .37f), new Color(.68f, .54f, .36f), 6);
        }

        private static Texture2D MakeFrame(Color fill, Color innerEdge, Color outerGold, int radius)
        {
            const int size = 72;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false, false)
            {
                name = "Noir UI Frame V2",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                int cx = x < radius ? radius : x >= size - radius ? size - radius - 1 : x;
                int cy = y < radius ? radius : y >= size - radius ? size - radius - 1 : y;
                float corner = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                if (corner > radius + .5f) { pixels[y * size + x] = Color.clear; continue; }

                int edge = Mathf.Min(Mathf.Min(x, size - 1 - x), Mathf.Min(y, size - 1 - y));
                float grain = (Mathf.Sin(x * 1.9f + y * 1.3f) * .006f);
                Color value;
                if (edge < 2) value = outerGold;
                else if (edge < 4) value = innerEdge;
                else
                {
                    float grad = Mathf.Clamp01((float)y / size);
                    value = Color.Lerp(fill * .82f, fill, grad);
                }
                value.r = Mathf.Clamp01(value.r + grain);
                value.g = Mathf.Clamp01(value.g + grain);
                value.b = Mathf.Clamp01(value.b + grain);
                value.a = fill.a;
                pixels[y * size + x] = value;
            }
            texture.SetPixels(pixels);
            texture.Apply(false, true);
            return texture;
        }
    }
}
