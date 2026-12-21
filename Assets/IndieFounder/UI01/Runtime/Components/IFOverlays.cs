// Modal, confirmation dialog and pooled toasts.
using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace IndieFounder.UI01
{
    /// <summary>Scrim + centred modal. Only one modal is shown at a time per host (see <see cref="Show"/>).</summary>
    [UxmlElement]
    public partial class IFModal : VisualElement
    {
        public readonly VisualElement Content = new VisualElement();
        readonly Label _title = new Label();
        public event Action Dismissed;
        [UxmlAttribute] public string Title { get => _title.text; set => _title.text = value; }
        [UxmlAttribute] public bool DismissOnScrim { get; set; } = true;

        public IFModal()
        {
            AddToClassList("if-scrim");
            var box = new VisualElement(); box.AddToClassList("if-modal"); box.name = "if-modal-box";
            _title.AddToClassList("if-text-h2");
            box.Add(_title); box.Add(Content);
            Add(box);
            box.RegisterCallback<ClickEvent>(e => e.StopPropagation());
            RegisterCallback<ClickEvent>(_ => { if (DismissOnScrim) Hide(); });
            style.display = DisplayStyle.None;
        }

        public bool IsOpen => resolvedStyle.display != DisplayStyle.None && style.display.value != DisplayStyle.None;

        public void Show(VisualElement host)
        {
            if (host != null && parent != host)
            {
                // single-modal policy: close any other open modal in this host first
                foreach (var other in host.Query<IFModal>().ToList()) if (other != this) other.Hide();
                host.Add(this);
            }
            style.display = DisplayStyle.Flex;
            BringToFront();
        }

        public void Hide()
        {
            if (style.display.value == DisplayStyle.None) return;
            style.display = DisplayStyle.None;
            Dismissed?.Invoke();
        }
    }

    /// <summary>Confirm (primary, orange) + Cancel (tertiary, neutral). Use for Purchase/Hire/Upgrade.</summary>
    [UxmlElement]
    public partial class IFConfirmationDialog : IFModal
    {
        readonly Label _message = new Label();
        public readonly IFButton Confirm = new IFButton("Confirm", ButtonVariant.Primary);
        public readonly IFButton Cancel = new IFButton("Cancel", ButtonVariant.Tertiary);
        public event Action<bool> Answered;

        public IFConfirmationDialog()
        {
            DismissOnScrim = false;   // spending actions need an explicit answer
            _message.AddToClassList("if-text-body");
            _message.AddToClassList("if-text-secondary");
            _message.style.whiteSpace = WhiteSpace.Normal;
            var row = new VisualElement(); row.style.flexDirection = FlexDirection.Row; row.style.justifyContent = Justify.FlexEnd;
            row.Add(Cancel); row.Add(Confirm);
            Content.Add(_message); Content.Add(row);
            Confirm.Activated += () => { Answered?.Invoke(true); Hide(); };
            Cancel.Activated += () => { Answered?.Invoke(false); Hide(); };
        }

        public void Setup(string title, string message, string confirmLabel, ButtonVariant confirmVariant = ButtonVariant.Primary)
        {
            Title = title; _message.text = message; Confirm.Label = confirmLabel; Confirm.Variant = confirmVariant;
        }
    }

    public enum ToastKind { Info, Success, Warning, Error }

    [UxmlElement]
    public partial class IFToast : VisualElement
    {
        readonly Label _text = new Label();
        public IFToast() { AddToClassList("if-toast"); _text.AddToClassList("if-text-body-small"); Add(_text); pickingMode = PickingMode.Ignore; }
        public void Setup(string message, ToastKind kind)
        {
            _text.text = (kind == ToastKind.Error ? "Error: " : kind == ToastKind.Warning ? "Warning: " : "") + message;  // label, not colour only
            EnableInClassList("if-toast--success", kind == ToastKind.Success);
            EnableInClassList("if-toast--warning", kind == ToastKind.Warning);
            EnableInClassList("if-toast--error", kind == ToastKind.Error);
        }
    }

    /// <summary>Pooled toast stack: at most <see cref="MaxVisible"/> at once, elements are reused (no per-toast allocation).</summary>
    [UxmlElement]
    public partial class IFToastHost : VisualElement
    {
        readonly Stack<IFToast> _pool = new Stack<IFToast>();
        public int MaxVisible { get; set; } = 3;
        public long DurationMs { get; set; } = 2600;
        public int PooledCount => _pool.Count;

        public IFToastHost() { AddToClassList("if-toast-host"); pickingMode = PickingMode.Ignore; }

        public IFToast Show(string message, ToastKind kind = ToastKind.Info)
        {
            while (childCount >= MaxVisible) Recycle((IFToast)this[0]);
            var t = _pool.Count > 0 ? _pool.Pop() : new IFToast();
            t.Setup(message, kind);
            t.RemoveFromClassList("is-hidden");
            Add(t);
            t.schedule.Execute(() => { if (t.parent == this) Recycle(t); }).StartingIn(DurationMs);
            return t;
        }

        void Recycle(IFToast t) { t.RemoveFromHierarchy(); t.AddToClassList("is-hidden"); _pool.Push(t); }
    }
}
