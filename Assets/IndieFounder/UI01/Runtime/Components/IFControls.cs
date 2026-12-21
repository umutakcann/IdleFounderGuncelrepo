// UI-01 component library (UI Toolkit, Unity 6 [UxmlElement]). Styling lives in IFTheme.uss;
// these classes only build structure, toggle state classes and raise events.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace IndieFounder.UI01
{
    public static class IFState
    {
        /// <summary>Replace all state classes on <paramref name="ve"/> with those in <paramref name="s"/>.</summary>
        public static void Apply(VisualElement ve, ControlState s)
        {
            foreach (var single in ButtonStyles.SingleStates)
                ve.EnableInClassList(ButtonStyles.StateClass(single), (s & single) != 0);
        }
    }

    /// <summary>Text button with a role (variant) and the nine states. Listen to <see cref="Activated"/>,
    /// which never fires while disabled, locked or loading.</summary>
    [UxmlElement]
    public partial class IFButton : Button
    {
        ButtonVariant _variant = ButtonVariant.Primary;
        ControlState _state;
        string _label = "";
        public event Action Activated;

        [UxmlAttribute] public ButtonVariant Variant { get => _variant; set { _variant = value; ApplyVariant(); } }
        [UxmlAttribute] public string Label { get => _label; set { _label = value ?? ""; RefreshText(); } }
        public ControlState State { get => _state; set { _state = value; ApplyState(); } }
        public bool Interactable => ButtonStyles.IsInteractable(_state);

        public IFButton() : this("", ButtonVariant.Primary) { }

        public IFButton(string label, ButtonVariant variant)
        {
            AddToClassList("if-btn");
            _label = label ?? "";
            _variant = variant;
            ApplyVariant();
            RefreshText();
            clicked += () => { if (Interactable) Activated?.Invoke(); };
        }

        void ApplyVariant()
        {
            foreach (var v in ButtonStyles.AllVariants) RemoveFromClassList(ButtonStyles.For(v).UssClass);
            AddToClassList(ButtonStyles.For(_variant).UssClass);
        }

        void ApplyState()
        {
            IFState.Apply(this, _state);
            SetEnabled((_state & ControlState.Disabled) == 0);
            RefreshText();
        }

        void RefreshText()
        {
            // Text label, never colour alone (§7): locked/loading say so.
            if ((_state & ControlState.Loading) != 0) text = _label + " …";
            else if ((_state & ControlState.Locked) != 0) text = _label + " · Locked";   // no emoji: Inter has no glyph for it
            else text = _label;
        }
    }

    /// <summary>Square icon-only button (gear, close). Always carries an accessible name in <see cref="Label"/>.</summary>
    [UxmlElement]
    public partial class IFIconButton : IFButton
    {
        readonly VisualElement _icon = new VisualElement();
        public IFIconButton() : this("Icon", ButtonVariant.Tertiary, null) { }
        public IFIconButton(string accessibleName, ButtonVariant variant, Texture2D icon) : base("", variant)
        {
            AddToClassList("if-icon-btn");
            _icon.AddToClassList("if-btn__icon");
            if (icon != null) _icon.style.backgroundImage = new StyleBackground(icon);
            Add(_icon);
            tooltip = accessibleName;
            name = accessibleName;
        }
    }

    [UxmlElement]
    public partial class IFPanel : VisualElement
    {
        public IFPanel() { AddToClassList("if-panel"); }
    }

    [UxmlElement]
    public partial class IFCard : VisualElement
    {
        public IFCard() { AddToClassList("if-card"); }
    }

    [UxmlElement]
    public partial class IFBadge : Label
    {
        int _count;
        [UxmlAttribute] public int Count { get => _count; set { _count = Math.Max(0, value); text = _count > 99 ? "99+" : _count.ToString(); style.display = _count > 0 ? DisplayStyle.Flex : DisplayStyle.None; } }
        public IFBadge() { AddToClassList("if-badge"); pickingMode = PickingMode.Ignore; Count = 0; }
    }

    /// <summary>0..1 bar. Variants: default (green), xp (purple), warning.</summary>
    [UxmlElement]
    public partial class IFProgressBar : VisualElement
    {
        readonly VisualElement _fill = new VisualElement();
        float _value;
        [UxmlAttribute] public float Value { get => _value; set { _value = Mathf.Clamp01(value); _fill.style.width = Length.Percent(_value * 100f); } }
        [UxmlAttribute] public bool Xp { get => ClassListContains("if-progress--xp"); set => EnableInClassList("if-progress--xp", value); }
        public IFProgressBar()
        {
            AddToClassList("if-progress");
            _fill.AddToClassList("if-progress__fill");
            Add(_fill);
            Value = 0;
        }
    }

    [UxmlElement]
    public partial class IFTooltip : Label
    {
        public IFTooltip() { AddToClassList("if-tooltip"); pickingMode = PickingMode.Ignore; style.display = DisplayStyle.None; }
        public void ShowAt(Vector2 panelPos, string message) { text = message; style.left = panelPos.x; style.top = panelPos.y; style.display = DisplayStyle.Flex; BringToFront(); }
        public void Hide() => style.display = DisplayStyle.None;
    }

    [UxmlElement]
    public partial class IFMentorBubble : VisualElement
    {
        readonly VisualElement _avatar = new VisualElement();
        readonly Label _tag = new Label("Mentor");
        readonly Label _message = new Label();
        [UxmlAttribute] public string Message { get => _message.text; set => _message.text = value; }
        public IFMentorBubble()
        {
            AddToClassList("if-mentor");
            _avatar.AddToClassList("if-mentor__avatar");
            IFVectorIcon.Attach(_avatar, IFVectorIcon.Shape.Message, 50);
            var bubble = new VisualElement(); bubble.AddToClassList("if-mentor__bubble");
            _tag.AddToClassList("if-mentor__tag");
            _message.AddToClassList("if-text-body");
            _message.style.whiteSpace = WhiteSpace.Normal;
            bubble.Add(_tag); bubble.Add(_message);
            Add(_avatar); Add(bubble);
            // The bubble must never block office interaction behind it except on itself.
            pickingMode = PickingMode.Ignore;
        }
        public void SetAvatar(Texture2D t) { _avatar.Clear(); _avatar.style.backgroundImage = new StyleBackground(t); }
    }
}
