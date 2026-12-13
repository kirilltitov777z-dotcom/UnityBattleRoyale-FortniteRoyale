using UnityEngine;
using UnityPUBG.Scripts.Logic;

namespace UnityPUBG.Scripts.Fortnite
{
    /// <summary>
    /// Меню в духе Fortnite: магазин скинов и мечей, настройки, кастом кнопок.
    /// IMGUI выбран намеренно: работает и в меню, и в катке, и на тач-экране без правки сцен.
    /// </summary>
    public class FortniteUI : MonoBehaviour
    {
        private const string InitKey = "FortniteUpgrade.Initialized";

        private bool shopOpen;
        private bool settingsOpen;
        private int shopTab;
        private int settingsTab;
        private Vector2 shopScroll;
        private string toast = "";
        private float toastUntil;
        private float scale;
        private float virtualWidth;
        private float virtualHeight;

        private void Start()
        {
            FortniteControls.Apply();

            if (PlayerPrefs.GetInt(InitKey, 0) == 0)
            {
                PlayerPrefs.SetInt(InitKey, 1);
                PlayerPrefs.Save();
                if (EcoWallet.Instance != null)
                {
                    EcoWallet.Instance.GrantDebugCoins(150);
                    ShowToast("Стартовый бонус: 150 " + EcoWallet.CurrencyName);
                }
            }
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.B))
            {
                shopOpen = !shopOpen;
                settingsOpen = false;
            }

            if (Input.GetKeyDown(KeyCode.F1))
            {
                settingsOpen = !settingsOpen;
                shopOpen = false;
            }

            if (Input.GetKeyDown(KeyCode.F2))
            {
                FortniteControls.PrettyQuality = !FortniteControls.PrettyQuality;
                FortniteControls.Apply();
                ShowToast(FortniteControls.PrettyQuality ? "Качество: КРАСИВО" : "Качество: БЫСТРО");
            }
        }

        public void ShowToast(string message)
        {
            toast = message;
            toastUntil = Time.unscaledTime + 3.5f;
        }

        private void OnGUI()
        {
            scale = Mathf.Clamp(Screen.width / 1000f, 0.62f, 1.5f);
            virtualWidth = Screen.width / scale;
            virtualHeight = Screen.height / scale;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

            DrawTopBar();

            if (shopOpen)
            {
                DrawShop();
            }

            if (settingsOpen)
            {
                DrawSettings();
            }

            if (Time.unscaledTime < toastUntil && !string.IsNullOrEmpty(toast))
            {
                float w = Mathf.Min(virtualWidth - 40f, 620f);
                var rect = new Rect((virtualWidth - w) * 0.5f, 78f, w, 48f);
                GUI.Box(rect, toast, FortniteArt.PanelStyle(new Color(0.08f, 0.10f, 0.18f, 0.94f), new Color(0.20f, 0.90f, 1f, 1f), 20));
            }
        }

        private void DrawTopBar()
        {
            int coins = EcoWallet.Instance == null ? 0 : EcoWallet.Instance.Balance;
            var coinRect = new Rect(12f, 12f, 190f, 46f);
            GUI.Label(coinRect, EcoWallet.CurrencyName + ": " + coins,
                FortniteArt.LabelStyle(24, new Color(1f, 0.92f, 0.25f), TextAnchor.MiddleLeft));

            float right = virtualWidth - 12f;
            var settingsRect = new Rect(right - 120f, 12f, 120f, 46f);
            if (GUI.Button(settingsRect, "НАСТРОЙКИ", FortniteArt.ButtonStyle(new Color(0.20f, 0.24f, 0.36f, 0.95f), 18)))
            {
                settingsOpen = !settingsOpen;
                shopOpen = false;
            }

            var shopRect = new Rect(right - 250f, 12f, 120f, 46f);
            if (GUI.Button(shopRect, "МАГАЗИН", FortniteArt.ButtonStyle(new Color(0.95f, 0.32f, 0.16f, 0.96f), 18)))
            {
                shopOpen = !shopOpen;
                settingsOpen = false;
            }
        }

        private void DrawShop()
        {
            float w = Mathf.Min(virtualWidth - 20f, 820f);
            float h = Mathf.Min(virtualHeight - 80f, 590f);
            var panel = new Rect((virtualWidth - w) * 0.5f, 66f, w, h);

            GUI.Box(panel, "", FortniteArt.PanelStyle(new Color(0.06f, 0.07f, 0.14f, 0.97f), new Color(0.28f, 0.85f, 1f, 1f), 18));

            GUI.Label(new Rect(panel.x + 18f, panel.y + 12f, 260f, 40f), "МАГАЗИН",
                FortniteArt.LabelStyle(30, Color.white, TextAnchor.MiddleLeft));

            int coins = EcoWallet.Instance == null ? 0 : EcoWallet.Instance.Balance;
            GUI.Label(new Rect(panel.xMax - 230f, panel.y + 12f, 210f, 40f), EcoWallet.CurrencyName + ": " + coins,
                FortniteArt.LabelStyle(24, new Color(1f, 0.92f, 0.25f), TextAnchor.MiddleRight));

            var skinTab = new Rect(panel.x + 18f, panel.y + 58f, 180f, 40f);
            var swordTab = new Rect(panel.x + 208f, panel.y + 58f, 180f, 40f);
            Color active = new Color(0.95f, 0.32f, 0.16f, 1f);
            Color passive = new Color(0.20f, 0.24f, 0.36f, 1f);

            if (GUI.Button(skinTab, "СКИНЫ", FortniteArt.ButtonStyle(shopTab == 0 ? active : passive, 20)))
            {
                shopTab = 0;
            }
            if (GUI.Button(swordTab, "МЕЧИ", FortniteArt.ButtonStyle(shopTab == 1 ? active : passive, 20)))
            {
                shopTab = 1;
            }

            var closeRect = new Rect(panel.xMax - 58f, panel.y + 58f, 40f, 40f);
            if (GUI.Button(closeRect, "X", FortniteArt.ButtonStyle(new Color(0.65f, 0.12f, 0.18f, 1f), 20)))
            {
                shopOpen = false;
            }

            CosmeticDef[] items = shopTab == 0 ? FortniteSkins.Skins : FortniteSkins.Swords;
            string equipped = shopTab == 0 ? FortniteSkins.EquippedSkinId : FortniteSkins.EquippedSwordId;

            float cardW = 170f;
            float cardH = 122f;
            float gap = 10f;
            int columns = Mathf.Max(2, Mathf.FloorToInt((panel.width - 36f + gap) / (cardW + gap)));
            int rows = Mathf.CeilToInt((float)items.Length / columns);

            var view = new Rect(panel.x + 14f, panel.y + 108f, panel.width - 28f, panel.height - 124f);
            var content = new Rect(0f, 0f, columns * (cardW + gap), rows * (cardH + gap) + 8f);
            shopScroll = GUI.BeginScrollView(view, shopScroll, content, false, true);

            for (int i = 0; i < items.Length; i++)
            {
                CosmeticDef def = items[i];
                int col = i % columns;
                int row = i / columns;
                var card = new Rect(col * (cardW + gap), row * (cardH + gap), cardW, cardH);

                bool isEquipped = def.id == equipped;
                bool owned = FortniteSkins.IsOwned(def);
                Color border = isEquipped ? new Color(1f, 0.92f, 0.2f, 1f) : new Color(0.35f, 0.55f, 0.75f, 1f);

                GUI.Box(card, "", FortniteArt.PanelStyle(new Color(def.primary.r * 0.35f, def.primary.g * 0.35f, def.primary.b * 0.35f, 0.95f), border, 14));

                GUI.DrawTexture(new Rect(card.x + 8f, card.y + 8f, card.width - 16f, 30f),
                    FortniteArt.Pattern(def.primary, def.secondary, def.pattern, def.id), ScaleMode.ScaleToFit, true);

                GUI.Label(new Rect(card.x + 6f, card.y + 42f, card.width - 12f, 32f), def.name,
                    FortniteArt.LabelStyle(15, Color.white, TextAnchor.MiddleCenter));

                var buttonRect = new Rect(card.x + 10f, card.y + 80f, card.width - 20f, 32f);
                string label;
                bool enabled;
                if (isEquipped)
                {
                    label = "НАДЕТО";
                    enabled = false;
                }
                else if (owned)
                {
                    label = "НАДЕТЬ";
                    enabled = true;
                }
                else
                {
                    label = def.price + " " + EcoWallet.CurrencyName;
                    enabled = EcoWallet.Instance != null && EcoWallet.Instance.Balance >= def.price;
                }

                Color buttonColor = !enabled ? new Color(0.28f, 0.30f, 0.36f, 1f)
                    : (owned ? new Color(0.15f, 0.65f, 0.35f, 1f) : new Color(0.95f, 0.45f, 0.10f, 1f));

                if (GUI.Button(buttonRect, label, FortniteArt.ButtonStyle(buttonColor, 15)) && enabled)
                {
                    BuyOrEquip(def, shopTab == 1);
                }
            }

            GUI.EndScrollView();
        }

        private void BuyOrEquip(CosmeticDef def, bool isSword)
        {
            if (!FortniteSkins.IsOwned(def))
            {
                if (!FortniteSkins.Buy(def, EcoWallet.Instance))
                {
                    ShowToast("Не хватает " + EcoWallet.CurrencyName);
                    return;
                }
                ShowToast("Куплено: " + def.name);
            }

            if (isSword)
            {
                FortniteSkins.EquippedSwordId = def.id;
            }
            else
            {
                FortniteSkins.EquippedSkinId = def.id;
            }

            ApplyCosmeticsNow();
            ShowToast("Надето: " + def.name);
        }

        private void ApplyCosmeticsNow()
        {
            Player myPlayer = EntityManager.Instance == null ? null : EntityManager.Instance.MyPlayer;
            if (myPlayer == null)
            {
                return;
            }

            GameObject go = myPlayer.gameObject;
            FortniteSkins.ApplyAll(go);

            var view = myPlayer.GetComponent<PhotonView>();
            if (view != null)
            {
                view.RPC("FortniteCosmeticSync", PhotonTargets.Others,
                    FortniteSkins.EquippedSkinId, FortniteSkins.EquippedSwordId);
            }
        }

        private void DrawSettings()
        {
            float w = Mathf.Min(virtualWidth - 20f, 620f);
            float h = Mathf.Min(virtualHeight - 80f, 560f);
            var panel = new Rect((virtualWidth - w) * 0.5f, 66f, w, h);

            GUI.Box(panel, "", FortniteArt.PanelStyle(new Color(0.06f, 0.07f, 0.14f, 0.97f), new Color(0.95f, 0.45f, 0.10f, 1f), 18));

            GUI.Label(new Rect(panel.x + 18f, panel.y + 12f, 250f, 40f), "НАСТРОЙКИ",
                FortniteArt.LabelStyle(30, Color.white, TextAnchor.MiddleLeft));

            var closeRect = new Rect(panel.xMax - 58f, panel.y + 14f, 40f, 40f);
            if (GUI.Button(closeRect, "X", FortniteArt.ButtonStyle(new Color(0.65f, 0.12f, 0.18f, 1f), 20)))
            {
                settingsOpen = false;
                FortniteControls.Apply();
            }

            var gameTab = new Rect(panel.x + 18f, panel.y + 60f, 180f, 38f);
            var controlTab = new Rect(panel.x + 208f, panel.y + 60f, 200f, 38f);
            if (GUI.Button(gameTab, "ГРАФИКА", FortniteArt.ButtonStyle(settingsTab == 0 ? new Color(0.95f, 0.32f, 0.16f, 1f) : new Color(0.20f, 0.24f, 0.36f, 1f), 18)))
            {
                settingsTab = 0;
            }
            if (GUI.Button(controlTab, "УПРАВЛЕНИЕ", FortniteArt.ButtonStyle(settingsTab == 1 ? new Color(0.95f, 0.32f, 0.16f, 1f) : new Color(0.20f, 0.24f, 0.36f, 1f), 18)))
            {
                settingsTab = 1;
            }

            float x = panel.x + 28f;
            float y = panel.y + 116f;
            float row = 46f;

            if (settingsTab == 0)
            {
                bool pretty = FortniteControls.PrettyQuality;
                pretty = GUI.Toggle(new Rect(x, y, panel.width - 56f, 36f), pretty, "Красивая графика (тоон + тени)", FortniteArt.LabelStyle(19, Color.white, TextAnchor.MiddleLeft));
                if (pretty != FortniteControls.PrettyQuality)
                {
                    FortniteControls.PrettyQuality = pretty;
                    FortniteControls.Apply();
                }
                y += row;

                bool outlines = FortniteControls.Outlines;
                outlines = GUI.Toggle(new Rect(x, y, panel.width - 56f, 36f), outlines, "Контуры персонажей", FortniteArt.LabelStyle(19, Color.white, TextAnchor.MiddleLeft));
                if (outlines != FortniteControls.Outlines)
                {
                    FortniteControls.Outlines = outlines;
                    ShowToast("Контуры: " + (outlines ? "ВКЛ" : "ВЫКЛ"));
                }
                y += row;

                GUI.Label(new Rect(x, y, 220f, 34f), "Фреймрейт: " + FortniteControls.TargetFps,
                    FortniteArt.LabelStyle(19, Color.white, TextAnchor.MiddleLeft));
                float fps = GUI.HorizontalSlider(new Rect(x + 220f, y + 9f, panel.width - 320f, 26f), FortniteControls.TargetFps, 30f, 120f);
                int fpsInt = Mathf.RoundToInt(fps / 30f) * 30;
                if (fpsInt != FortniteControls.TargetFps)
                {
                    FortniteControls.TargetFps = fpsInt;
                    Application.targetFrameRate = fpsInt;
                }
                y += row + 10f;

                GUI.Label(new Rect(x, y, panel.width - 56f, 60f),
                    "Текстуры и материалы генерируются на устройстве. Ничего скачивать не надо.",
                    FortniteArt.LabelStyle(16, new Color(0.75f, 0.82f, 0.95f), TextAnchor.UpperLeft));
            }
            else
            {
                GUI.Label(new Rect(x, y, 210f, 34f), "Размер кнопок", FortniteArt.LabelStyle(18, Color.white, TextAnchor.MiddleLeft));
                float size = GUI.HorizontalSlider(new Rect(x + 210f, y + 6f, panel.width - 270f, 26f), FortniteControls.Size, 0.6f, 1.8f);
                if (Mathf.Abs(size - FortniteControls.Size) > 0.01f)
                {
                    FortniteControls.Size = size;
                    FortniteControls.Apply();
                }
                y += row;

                GUI.Label(new Rect(x, y, 210f, 34f), "Прозрачность", FortniteArt.LabelStyle(18, Color.white, TextAnchor.MiddleLeft));
                float alpha = GUI.HorizontalSlider(new Rect(x + 210f, y + 6f, panel.width - 270f, 26f), FortniteControls.Alpha, 0.2f, 1f);
                if (Mathf.Abs(alpha - FortniteControls.Alpha) > 0.01f)
                {
                    FortniteControls.Alpha = alpha;
                    FortniteControls.Apply();
                }
                y += row;

                GUI.Label(new Rect(x, y, 210f, 34f), "Мёртвая зона", FortniteArt.LabelStyle(18, Color.white, TextAnchor.MiddleLeft));
                float dead = GUI.HorizontalSlider(new Rect(x + 210f, y + 6f, panel.width - 270f, 26f), FortniteControls.DeadZone, 0f, 0.4f);
                if (Mathf.Abs(dead - FortniteControls.DeadZone) > 0.01f)
                {
                    FortniteControls.DeadZone = dead;
                    FortniteControls.Apply();
                }
                y += row;

                GUI.Label(new Rect(x, y, 210f, 34f), "Кнопка атаки X", FortniteArt.LabelStyle(18, Color.white, TextAnchor.MiddleLeft));
                float ox = GUI.HorizontalSlider(new Rect(x + 210f, y + 6f, panel.width - 270f, 26f), FortniteControls.AttackOffsetX, -220f, 220f);
                if (Mathf.Abs(ox - FortniteControls.AttackOffsetX) > 1f)
                {
                    FortniteControls.AttackOffsetX = ox;
                }
                y += row;

                GUI.Label(new Rect(x, y, 210f, 34f), "Кнопка атаки Y", FortniteArt.LabelStyle(18, Color.white, TextAnchor.MiddleLeft));
                float oy = GUI.HorizontalSlider(new Rect(x + 210f, y + 6f, panel.width - 270f, 26f), FortniteControls.AttackOffsetY, -220f, 220f);
                if (Mathf.Abs(oy - FortniteControls.AttackOffsetY) > 1f)
                {
                    FortniteControls.AttackOffsetY = oy;
                }
                y += row;

                GUI.Label(new Rect(x, y, 210f, 34f), "Горячие клавиши", FortniteArt.LabelStyle(18, Color.white, TextAnchor.MiddleLeft));
                GUI.Label(new Rect(x + 210f, y, panel.width - 270f, 34f), "B - магазин | F1 - настройки | F2 - качество",
                    FortniteArt.LabelStyle(15, new Color(0.75f, 0.82f, 0.95f), TextAnchor.MiddleLeft));
                y += row;

                if (GUI.Button(new Rect(x, y, 200f, 42f), "ПРИМЕНИТЬ", FortniteArt.ButtonStyle(new Color(0.15f, 0.65f, 0.35f, 1f), 18)))
                {
                    FortniteControls.Apply();
                    ShowToast("Управление применено");
                }
                if (GUI.Button(new Rect(x + 220f, y, 200f, 42f), "СБРОСИТЬ", FortniteArt.ButtonStyle(new Color(0.70f, 0.20f, 0.20f, 1f), 18)))
                {
                    FortniteControls.Reset();
                    ShowToast("Настройки сброшены");
                }
            }
        }
    }
}
