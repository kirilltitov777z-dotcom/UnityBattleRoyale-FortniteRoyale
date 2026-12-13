using System.Collections.Generic;
using UnityEngine;

namespace UnityPUBG.Scripts.Fortnite
{
    /// <summary>
    /// Процедурный "фортиковый" арт: тоон-материалы, узоры, панели меню.
    /// Nothing is downloaded: everything is generated on device, so the APK stays self contained.
    /// </summary>
    public static class FortniteArt
    {
        private const string ToonShaderName = "Fortnite/ToonOutline";

        private static Shader toonShader;
        private static Texture2D ramp;
        private static readonly Dictionary<string, Material> materialCache = new Dictionary<string, Material>();
        private static readonly Dictionary<string, Texture2D> patternCache = new Dictionary<string, Texture2D>();
        private static readonly Dictionary<string, GUIStyle> styleCache = new Dictionary<string, GUIStyle>();

        public static Shader ToonShader
        {
            get
            {
                if (toonShader == null)
                {
                    toonShader = Shader.Find(ToonShaderName);
                }
                return toonShader;
            }
        }

        public static Texture2D Ramp
        {
            get
            {
                if (ramp == null)
                {
                    ramp = new Texture2D(4, 1, TextureFormat.RGBA32, false);
                    ramp.name = "Fortnite Toon Ramp";
                    ramp.wrapMode = TextureWrapMode.Clamp;
                    ramp.filterMode = FilterMode.Point;
                    ramp.SetPixels(new[]
                    {
                        new Color(0.32f, 0.30f, 0.42f),
                        new Color(0.62f, 0.58f, 0.72f),
                        new Color(0.90f, 0.86f, 0.95f),
                        Color.white
                    });
                    ramp.Apply();
                }
                return ramp;
            }
        }

        /// <summary>
        /// Яркая тооновая текстура с узором. style: 0 - полосы, 1 - клетка, 2 - точки,
        /// 3 - камуфляж, 4 - градиент, 5 - молнии.
        /// </summary>
        public static Texture2D Pattern(Color a, Color b, int style, string key)
        {
            string id = key + "_" + style + "_" + a + "_" + b;
            Texture2D cached;
            if (patternCache.TryGetValue(id, out cached) && cached != null)
            {
                return cached;
            }

            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
            tex.name = id;
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Bilinear;

            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool useB;
                    switch (style % 6)
                    {
                        case 0:
                            useB = ((x / 8) % 2) == 0;
                            break;
                        case 1:
                            useB = (((x / 8) + (y / 8)) % 2) == 0;
                            break;
                        case 2:
                            useB = ((x % 16) - 8) * ((x % 16) - 8) + ((y % 16) - 8) * ((y % 16) - 8) < 20;
                            break;
                        case 3:
                            useB = (Mathf.PerlinNoise(x * 0.11f + 3f, y * 0.11f + 7f) > 0.52f);
                            break;
                        case 4:
                            useB = y > size * 0.55f;
                            break;
                        default:
                            useB = ((x + y) % 17) < 4;
                            break;
                    }
                    pixels[y * size + x] = useB ? b : a;
                }
            }

            tex.SetPixels(pixels);
            tex.Apply(true, false);
            patternCache[id] = tex;
            return tex;
        }

        /// <summary>
        /// Материал в стиле Fortnite: плоские цвета, жёсткий свет, чёрный контур.
        /// </summary>
        public static Material ToonMaterial(Color baseColor, Color patternColor, int patternStyle, string key)
        {
            string id = key + "_" + baseColor + "_" + patternColor + "_" + patternStyle;
            Material cached;
            if (materialCache.TryGetValue(id, out cached) && cached != null)
            {
                return cached;
            }

            Shader shader = ToonShader;
            if (shader == null)
            {
                shader = Shader.Find("Lightweight Render Pipeline/Lit");
            }
            if (shader == null)
            {
                shader = Shader.Find("Universal Render Pipeline/Lit");
            }
            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }

            var mat = new Material(shader);
            mat.name = "Fortnite Skin " + key;
            if (mat.HasProperty("_Color"))
            {
                mat.SetColor("_Color", Color.white);
            }
            if (mat.HasProperty("_MainTex"))
            {
                mat.SetTexture("_MainTex", Pattern(baseColor, patternColor, patternStyle, key));
            }
            if (mat.HasProperty("_Ramp"))
            {
                mat.SetTexture("_Ramp", Ramp);
            }
            if (mat.HasProperty("_OutlineColor"))
            {
                mat.SetColor("_OutlineColor", new Color(0.04f, 0.03f, 0.07f, 1f));
            }
            if (mat.HasProperty("_OutlineWidth"))
            {
                mat.SetFloat("_OutlineWidth", 0.018f);
            }
            mat.renderQueue = 2000;

            materialCache[id] = mat;
            return mat;
        }

        /// <summary>
        /// Текстура панели с закруглёнными краями и яркой обводкой.
        /// </summary>
        public static Texture2D PanelTexture(Color fill, Color border)
        {
            string id = "panel_" + fill + "_" + border;
            Texture2D cached;
            if (patternCache.TryGetValue(id, out cached) && cached != null)
            {
                return cached;
            }

            const int size = 48;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.name = id;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;

            var pixels = new Color[size * size];
            float radius = 9f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Max(radius - x, x - (size - 1 - radius), 0f);
                    float dy = Mathf.Max(radius - y, y - (size - 1 - radius), 0f);
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    bool inside = dist <= radius;
                    bool edge = inside && dist > radius - 3f;
                    if (!inside)
                    {
                        pixels[y * size + x] = Color.clear;
                    }
                    else if (edge)
                    {
                        pixels[y * size + x] = border;
                    }
                    else
                    {
                        pixels[y * size + x] = fill;
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            patternCache[id] = tex;
            return tex;
        }

        public static GUIStyle PanelStyle(Color fill, Color border, int fontSize)
        {
            string id = "style_panel_" + fill + border + fontSize;
            GUIStyle style;
            if (styleCache.TryGetValue(id, out style))
            {
                return style;
            }

            style = new GUIStyle(GUI.skin.box);
            style.normal.background = PanelTexture(fill, border);
            style.border = new RectOffset(12, 12, 12, 12);
            style.padding = new RectOffset(14, 14, 10, 10);
            style.fontSize = fontSize;
            style.fontStyle = FontStyle.Bold;
            style.alignment = TextAnchor.MiddleCenter;
            style.normal.textColor = Color.white;
            style.wordWrap = true;
            styleCache[id] = style;
            return style;
        }

        public static GUIStyle ButtonStyle(Color fill, int fontSize)
        {
            string id = "style_button_" + fill + fontSize;
            GUIStyle style;
            if (styleCache.TryGetValue(id, out style))
            {
                return style;
            }

            style = new GUIStyle(GUI.skin.button);
            style.normal.background = PanelTexture(fill, new Color(1f, 1f, 1f, 0.9f));
            style.hover.background = PanelTexture(Color.Lerp(fill, Color.white, 0.25f), Color.white);
            style.active.background = PanelTexture(Color.Lerp(fill, Color.black, 0.2f), Color.white);
            style.border = new RectOffset(12, 12, 12, 12);
            style.fontSize = fontSize;
            style.fontStyle = FontStyle.Bold;
            style.alignment = TextAnchor.MiddleCenter;
            style.normal.textColor = Color.white;
            style.hover.textColor = Color.white;
            style.active.textColor = Color.yellow;
            styleCache[id] = style;
            return style;
        }

        public static GUIStyle LabelStyle(int fontSize, Color color, TextAnchor anchor)
        {
            string id = "style_label_" + fontSize + color + anchor;
            GUIStyle style;
            if (styleCache.TryGetValue(id, out style))
            {
                return style;
            }

            style = new GUIStyle(GUI.skin.label);
            style.fontSize = fontSize;
            style.fontStyle = FontStyle.Bold;
            style.alignment = anchor;
            style.normal.textColor = color;
            style.wordWrap = true;
            styleCache[id] = style;
            return style;
        }

        /// <summary>
        /// Качество картинки: сглаживание, анизотропия, тени, фреймрейт.
        /// </summary>
        public static void ApplyQuality(bool pretty)
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = pretty ? 60 : 30;
            QualitySettings.antiAliasing = pretty ? 4 : 0;
            QualitySettings.anisotropicFiltering = pretty ? AnisotropicFiltering.ForceEnable : AnisotropicFiltering.Disable;
            QualitySettings.shadows = pretty ? ShadowQuality.All : ShadowQuality.HardOnly;
            QualitySettings.shadowDistance = pretty ? 70f : 35f;
            QualitySettings.lodBias = pretty ? 1.8f : 1f;
            QualitySettings.maxQueuedFrames = 1;
        }
    }
}
