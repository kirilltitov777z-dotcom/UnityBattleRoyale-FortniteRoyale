using System;
using UnityEngine;

namespace UnityPUBG.Scripts.Fortnite
{
    [Serializable]
    public class CosmeticDef
    {
        public string id;
        public string name;
        public Color primary;
        public Color secondary;
        public int price;
        public int pattern;
        public bool ownedByDefault;

        public CosmeticDef(string id, string name, Color primary, Color secondary, int price, int pattern, bool ownedByDefault)
        {
            this.id = id;
            this.name = name;
            this.primary = primary;
            this.secondary = secondary;
            this.price = price;
            this.pattern = pattern;
            this.ownedByDefault = ownedByDefault;
        }
    }

    /// <summary>
    /// Каталог скинов и мечей. Меч заменяет кирку: тот же слот, другой клинок.
    /// </summary>
    public static class FortniteSkins
    {
        private const string SkinKey = "FortniteUpgrade.EquippedSkin";
        private const string SwordKey = "FortniteUpgrade.EquippedSword";
        private const string OwnedPrefix = "FortniteUpgrade.Owned.";

        public static readonly CosmeticDef[] Skins =
        {
            new CosmeticDef("skin_default", "Стандарт", new Color(0.25f, 0.55f, 0.95f), new Color(0.95f, 0.95f, 0.95f), 0, 0, true),
            new CosmeticDef("skin_banana", "Банановый Бандит", new Color(1.00f, 0.86f, 0.18f), new Color(0.20f, 0.16f, 0.10f), 180, 0, false),
            new CosmeticDef("skin_alien", "Зелёный Пришелец", new Color(0.30f, 0.95f, 0.45f), new Color(0.08f, 0.25f, 0.12f), 320, 2, false),
            new CosmeticDef("skin_neon", "Неоновый Рейдер", new Color(0.95f, 0.20f, 0.65f), new Color(0.15f, 0.90f, 0.95f), 420, 5, false),
            new CosmeticDef("skin_hotdog", "Хот-Дог", new Color(0.95f, 0.38f, 0.12f), new Color(1.00f, 0.90f, 0.45f), 260, 1, false),
            new CosmeticDef("skin_robot", "Робот-Клоун", new Color(0.65f, 0.70f, 0.80f), new Color(1.00f, 0.25f, 0.20f), 380, 3, false),
            new CosmeticDef("skin_penguin", "Пингвин-Босс", new Color(0.10f, 0.12f, 0.18f), new Color(1.00f, 1.00f, 1.00f), 300, 4, false),
            new CosmeticDef("skin_camo", "Камо-Гопник", new Color(0.35f, 0.42f, 0.22f), new Color(0.62f, 0.52f, 0.30f), 340, 3, false),
            new CosmeticDef("skin_flame", "Огняный Фанат", new Color(1.00f, 0.32f, 0.08f), new Color(1.00f, 0.92f, 0.20f), 460, 5, false),
            new CosmeticDef("skin_ghost", "Белый Призрак", new Color(0.90f, 0.93f, 1.00f), new Color(0.40f, 0.50f, 0.70f), 520, 4, false),
            new CosmeticDef("skin_gold", "Золотой Дядя", new Color(1.00f, 0.78f, 0.10f), new Color(0.30f, 0.20f, 0.05f), 600, 1, false),
            new CosmeticDef("skin_grandma", "Баба-Боец", new Color(0.95f, 0.65f, 0.80f), new Color(0.35f, 0.15f, 0.30f), 240, 2, false)
        };

        public static readonly CosmeticDef[] Swords =
        {
            new CosmeticDef("sword_steel", "Стальной Меч", new Color(0.72f, 0.76f, 0.82f), new Color(0.25f, 0.16f, 0.10f), 0, 0, true),
            new CosmeticDef("sword_fire", "Меч Огня", new Color(1.00f, 0.30f, 0.06f), new Color(1.00f, 0.90f, 0.15f), 280, 5, false),
            new CosmeticDef("sword_ice", "Ледяной Клинок", new Color(0.35f, 0.85f, 1.00f), new Color(0.85f, 0.98f, 1.00f), 300, 4, false),
            new CosmeticDef("sword_gold", "Золотой Клинок", new Color(1.00f, 0.80f, 0.12f), new Color(0.45f, 0.28f, 0.04f), 420, 1, false),
            new CosmeticDef("sword_neon", "Неоновый Катана", new Color(0.95f, 0.15f, 0.70f), new Color(0.15f, 0.95f, 0.85f), 500, 5, false),
            new CosmeticDef("sword_toxic", "Ядовитый Меч", new Color(0.45f, 0.95f, 0.15f), new Color(0.08f, 0.25f, 0.05f), 360, 3, false)
        };

        public static string EquippedSkinId
        {
            get { return PlayerPrefs.GetString(SkinKey, "skin_default"); }
            set { PlayerPrefs.SetString(SkinKey, value); PlayerPrefs.Save(); }
        }

        public static string EquippedSwordId
        {
            get { return PlayerPrefs.GetString(SwordKey, "sword_steel"); }
            set { PlayerPrefs.SetString(SwordKey, value); PlayerPrefs.Save(); }
        }

        public static CosmeticDef FindSkin(string id)
        {
            return Find(Skins, id) ?? Skins[0];
        }

        public static CosmeticDef FindSword(string id)
        {
            return Find(Swords, id) ?? Swords[0];
        }

        private static CosmeticDef Find(CosmeticDef[] list, string id)
        {
            for (int i = 0; i < list.Length; i++)
            {
                if (list[i].id == id)
                {
                    return list[i];
                }
            }
            return null;
        }

        public static bool IsOwned(CosmeticDef def)
        {
            if (def == null || def.ownedByDefault)
            {
                return true;
            }
            return PlayerPrefs.GetInt(OwnedPrefix + def.id, 0) == 1;
        }

        public static bool Buy(CosmeticDef def, EcoWallet wallet)
        {
            if (def == null || wallet == null || IsOwned(def))
            {
                return false;
            }

            if (!wallet.Spend(def.price))
            {
                return false;
            }

            PlayerPrefs.SetInt(OwnedPrefix + def.id, 1);
            PlayerPrefs.Save();
            return true;
        }

        /// <summary>
        /// Накладываем тоон-материалы на персонажа. Лицо/волосы/глаза не трогаем,
        /// чтобы человечки оставались узнаваемыми и смешными.
        /// </summary>
        public static void ApplyCharacter(GameObject target, string skinId)
        {
            if (target == null)
            {
                return;
            }

            CosmeticDef skin = FindSkin(skinId);
            var renderers = target.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer r = renderers[i];
                if (IsProtected(r.name))
                {
                    continue;
                }

                int variant = (int)((uint)r.name.GetHashCode() % 3u);
                Color main = variant == 1 ? skin.secondary : skin.primary;
                Color alt = variant == 2 ? skin.primary : skin.secondary;
                Material mat = FortniteArt.ToonMaterial(main, alt, skin.pattern + variant, skin.id);
                r.sharedMaterial = mat;
            }
        }

        public static void ApplySword(GameObject target, string swordId)
        {
            if (target == null)
            {
                return;
            }

            CosmeticDef sword = FindSword(swordId);
            var renderers = target.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer r = renderers[i];
                Material mat = FortniteArt.ToonMaterial(sword.primary, sword.secondary, sword.pattern, sword.id);
                r.sharedMaterial = mat;
            }
        }

        public static void ApplyAll(GameObject playerObject)
        {
            if (playerObject == null)
            {
                return;
            }

            ApplyCharacter(playerObject, EquippedSkinId);

            Transform melee = playerObject.transform.Find("MeleeWeaponPosition");
            if (melee != null)
            {
                ApplySword(melee.gameObject, EquippedSwordId);
            }

            Transform range = playerObject.transform.Find("RangeWeaponPosition");
            if (range != null)
            {
                ApplySword(range.gameObject, EquippedSwordId);
            }
        }

        private static bool IsProtected(string objectName)
        {
            string n = objectName.ToLowerInvariant();
            return n.Contains("eye") || n.Contains("brow") || n.Contains("hair") ||
                   n.Contains("face") || n.Contains("minimap") || n.Contains("shadow") ||
                   n.Contains("outline");
        }
    }
}
