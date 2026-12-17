using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace IndieFounder.UI01
{
    public static class IFTheme
    {
        public const string ResourcePath = "UI01/IFTheme";
        public const string ScreensPath = "UI01/IFScreens";
        static StyleSheet _sheet, _screens;

        /// <summary>Adds the design-system stylesheet and root class to an element (idempotent).</summary>
        public static void Apply(VisualElement root)
        {
            if (root == null) return;
            if (_sheet == null) _sheet = Resources.Load<StyleSheet>(ResourcePath);
            if (_sheet == null) { Debug.LogError("[UI01] IFTheme.uss not found at Resources/" + ResourcePath); return; }
            if (!root.styleSheets.Contains(_sheet)) root.styleSheets.Add(_sheet);
            if (_screens == null) _screens = Resources.Load<StyleSheet>(ScreensPath);
            if (_screens != null && !root.styleSheets.Contains(_screens)) root.styleSheets.Add(_screens);
            root.AddToClassList("if-root");
            IFQuality.ApplyTo(root);
        }
    }

    /// <summary>Low graphics (opaque panels instead of glass) and Reduced Motion. Persisted in PlayerPrefs; no save-file change.</summary>
    public static class IFQuality
    {
        const string LowKey = "if.ui.lowQuality", MotionKey = "if.ui.reducedMotion";
        public static event Action Changed;

        public static bool LowQuality
        {
            get => PlayerPrefs.GetInt(LowKey, QualitySettings.GetQualityLevel() == 0 ? 1 : 0) == 1;
            set { PlayerPrefs.SetInt(LowKey, value ? 1 : 0); Changed?.Invoke(); }
        }

        public static bool ReducedMotion
        {
            get => PlayerPrefs.GetInt(MotionKey, 0) == 1;
            set { PlayerPrefs.SetInt(MotionKey, value ? 1 : 0); Changed?.Invoke(); }
        }

        public static void ApplyTo(VisualElement root)
        {
            root.EnableInClassList("if-quality-low", LowQuality);
            root.EnableInClassList("if-reduced-motion", ReducedMotion);
        }
    }


}
