using UnityEngine;
using UnityEngine.UIElements;

namespace IndieFounder.UI01
{
    /// <summary>Applies screen insets to the active UIDocument view in panel units.
    /// Menu and HUD can replace each other without a resolution change.</summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class IFSafeArea : MonoBehaviour
    {
        public string containerName = "if-safe-area";
        UIDocument _document;
        VisualElement _root, _target;
        Rect _lastSafe;
        Vector2Int _lastScreen;
        float _lastPanelWidth;
        string _lastName;
        StyleLength _left, _right, _top, _bottom;

        void OnEnable() => _document = GetComponent<UIDocument>();

        void RestorePadding()
        {
            if (_target == null) return;
            _target.style.paddingLeft = _left;
            _target.style.paddingRight = _right;
            _target.style.paddingTop = _top;
            _target.style.paddingBottom = _bottom;
            _target = null;
        }

        void OnDisable()
        {
            RestorePadding();
            _root = null;
        }

        public static VisualElement ResolveContainer(VisualElement root, string name) =>
            root.Q(name) ?? root.Q("if-main-menu") ?? root;

        void Update()
        {
            var root = _document.rootVisualElement;
            if (root == null || root.panel == null) return;
            float width = root.panel.visualTree.layout.width;
            if (float.IsNaN(width) || width <= 0) return;

            // Re-query only when a view is replaced, or while waiting for the named view.
            var target = _target;
            if (root != _root || target == null || target == root ||
                target.panel != root.panel || _lastName != containerName)
                target = ResolveContainer(root, containerName);

            var safe = Screen.safeArea;
            var scr = new Vector2Int(Screen.width, Screen.height);
            if (root == _root && target == _target && _lastName == containerName &&
                safe == _lastSafe && scr == _lastScreen && width == _lastPanelWidth) return;
            if (target != _target)
            {
                RestorePadding();
                _target = target;
                _left = target.style.paddingLeft;
                _right = target.style.paddingRight;
                _top = target.style.paddingTop;
                _bottom = target.style.paddingBottom;
            }

            var i = SafeAreaMath.Compute(scr.x, scr.y, safe.x, safe.y, safe.width, safe.height, scr.x / width);
            target.style.paddingLeft = i.Left;
            target.style.paddingRight = i.Right;
            target.style.paddingTop = i.Top;
            target.style.paddingBottom = i.Bottom;
            _lastSafe = safe;
            _lastScreen = scr;
            _lastPanelWidth = width;
            _lastName = containerName;
            _root = root;
        }
    }
}
