using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

namespace UnityPUBG.Scripts.Fortnite
{
    /// <summary>
    /// Кастомизация сенсорных кнопок: размер, прозрачность, мёртвая зона, позиция.
    /// Всё сохраняется в PlayerPrefs и применяется к существующим джойстикам/кнопкам.
    /// </summary>
    public static class FortniteControls
    {
        private static readonly Dictionary<int, Vector2> baseButtonPositions = new Dictionary<int, Vector2>();

        public const string SizeKey = "FortniteUpgrade.ControlSize";
        public const string AlphaKey = "FortniteUpgrade.ControlAlpha";
        public const string DeadZoneKey = "FortniteUpgrade.ControlDeadZone";
        public const string QualityKey = "FortniteUpgrade.PrettyQuality";
        public const string OutlineKey = "FortniteUpgrade.Outlines";
        public const string FpsKey = "FortniteUpgrade.TargetFps";
        public const string OffsetXKey = "FortniteUpgrade.AttackOffsetX";
        public const string OffsetYKey = "FortniteUpgrade.AttackOffsetY";

        public static float Size
        {
            get { return PlayerPrefs.GetFloat(SizeKey, 1f); }
            set { PlayerPrefs.SetFloat(SizeKey, Mathf.Clamp(value, 0.6f, 1.8f)); }
        }

        public static float Alpha
        {
            get { return PlayerPrefs.GetFloat(AlphaKey, 0.85f); }
            set { PlayerPrefs.SetFloat(AlphaKey, Mathf.Clamp(value, 0.2f, 1f)); }
        }

        public static float DeadZone
        {
            get { return PlayerPrefs.GetFloat(DeadZoneKey, 0.12f); }
            set { PlayerPrefs.SetFloat(DeadZoneKey, Mathf.Clamp(value, 0f, 0.4f)); }
        }

        public static bool PrettyQuality
        {
            get { return PlayerPrefs.GetInt(QualityKey, 1) == 1; }
            set { PlayerPrefs.SetInt(QualityKey, value ? 1 : 0); }
        }

        public static bool Outlines
        {
            get { return PlayerPrefs.GetInt(OutlineKey, 1) == 1; }
            set { PlayerPrefs.SetInt(OutlineKey, value ? 1 : 0); }
        }

        public static int TargetFps
        {
            get { return PlayerPrefs.GetInt(FpsKey, 60); }
            set { PlayerPrefs.SetInt(FpsKey, value); }
        }

        public static float AttackOffsetX
        {
            get { return PlayerPrefs.GetFloat(OffsetXKey, 0f); }
            set { PlayerPrefs.SetFloat(OffsetXKey, value); }
        }

        public static float AttackOffsetY
        {
            get { return PlayerPrefs.GetFloat(OffsetYKey, 0f); }
            set { PlayerPrefs.SetFloat(OffsetYKey, value); }
        }

        public static void Reset()
        {
            PlayerPrefs.DeleteKey(SizeKey);
            PlayerPrefs.DeleteKey(AlphaKey);
            PlayerPrefs.DeleteKey(DeadZoneKey);
            PlayerPrefs.DeleteKey(QualityKey);
            PlayerPrefs.DeleteKey(OutlineKey);
            PlayerPrefs.DeleteKey(FpsKey);
            PlayerPrefs.DeleteKey(OffsetXKey);
            PlayerPrefs.DeleteKey(OffsetYKey);
            PlayerPrefs.Save();
            Apply();
        }

        /// <summary>
        /// Применяем настройки ко всем живым и выключенным джойстикам/кнопкам в сцене.
        /// </summary>
        public static void Apply()
        {
            FortniteArt.ApplyQuality(PrettyQuality);
            Application.targetFrameRate = TargetFps;

            var joysticks = Resources.FindObjectsOfTypeAll<Joystick>();
            for (int i = 0; i < joysticks.Length; i++)
            {
                Joystick j = joysticks[i];
                if (j == null || !j.gameObject.scene.IsValid())
                {
                    continue;
                }

                j.transform.localScale = Vector3.one * Size;
                SetAlpha(j.gameObject, Alpha);
                SetPrivateFloat(j, "deadZone", DeadZone);
            }

            var buttons = Resources.FindObjectsOfTypeAll<Button>();
            for (int i = 0; i < buttons.Length; i++)
            {
                Button b = buttons[i];
                if (b == null || !b.gameObject.scene.IsValid())
                {
                    continue;
                }

                string name = b.gameObject.name.ToLowerInvariant();
                bool isAction = name.Contains("attack") || name.Contains("fire") ||
                                name.Contains("swap") || name.Contains("loot") ||
                                name.Contains("jump") || name.Contains("reload") ||
                                name.Contains("use") || name.Contains("pickup");
                if (!isAction)
                {
                    continue;
                }

                b.transform.localScale = Vector3.one * Size;
                SetAlpha(b.gameObject, Alpha);

                var rect = b.GetComponent<RectTransform>();
                if (rect != null && name.Contains("attack"))
                {
                    int id = b.GetInstanceID();
                    Vector2 origin;
                    if (!baseButtonPositions.TryGetValue(id, out origin))
                    {
                        origin = rect.anchoredPosition;
                        baseButtonPositions[id] = origin;
                    }
                    rect.anchoredPosition = origin + new Vector2(AttackOffsetX, AttackOffsetY);
                }
            }
        }

        private static void SetAlpha(GameObject go, float alpha)
        {
            CanvasGroup group = go.GetComponent<CanvasGroup>();
            if (group == null)
            {
                group = go.AddComponent<CanvasGroup>();
            }
            group.alpha = alpha;
        }

        private static void SetPrivateFloat(object target, string fieldName, float value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            if (field != null)
            {
                field.SetValue(target, value);
            }
        }
    }
}
