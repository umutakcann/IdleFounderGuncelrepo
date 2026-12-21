using System;
using UnityEngine.UIElements;

namespace IndieFounder.UI01.Demo
{
    // A shared workshop drives both app windows. Reopening a window reads the latest session.
    public sealed class IFWorkshopWindow : IFWindow
    {
        readonly DemoSession _session;
        readonly DemoWorkshop _workshop;
        readonly IFMainHud _hud;
        readonly bool _research;
        readonly VisualElement _list = new VisualElement();
        readonly string[] _names = { "Window", "Atrium", "East" };
        readonly string[] _styles = { "Amber", "Orchid", "Ocean" };

        public IFWorkshopWindow(DemoSession session, IFMainHud hud, bool research)
            : base(research ? "Research" : "Office", "", research ? "flask" : "chair")
        {
            _session = session;
            _workshop = session.Workshop;
            _hud = hud;
            _research = research;
            var scroll = new ScrollView(ScrollViewMode.Vertical);
            scroll.style.flexGrow = 1;
            scroll.Add(_list);
            Body.Add(scroll);
        }

        public void Rebuild()
        {
            _list.Clear();
            if (_research) Research();
            else Office();
        }

        static IFButton ActionButton(string label, Action action, bool primary = false, bool disabled = false)
        {
            var b = new IFButton(label, primary ? ButtonVariant.Primary : ButtonVariant.Tertiary);
            if (disabled) b.State = ControlState.Disabled;
            b.Activated += action;
            return b;
        }

        VisualElement Row(string title, string note)
        {
            var details = new VisualElement();
            details.style.flexGrow = 1;
            details.Add(UiBits.L(title, "if-text-h3"));
            var description = UiBits.L(note, "if-text-body-small", "if-text-secondary");
            description.style.whiteSpace = WhiteSpace.Normal;
            details.Add(description);
            var row = UiBits.Row(details);
            row.AddToClassList("if-card");
            row.AddToClassList("if-candidate");
            _list.Add(row);
            return row;
        }

        void Apply(string error, string success)
        {
            _hud.Toasts.Show(error ?? success, error == null ? ToastKind.Success : ToastKind.Error);
            Rebuild();
        }

        void Confirm(string title, string description, string label, Action operation)
        {
            var dialog = new IFConfirmationDialog();
            dialog.Setup(title, description, label);
            dialog.Answered += yes => { if (yes) operation(); };
            dialog.Dismissed += () => dialog.RemoveFromHierarchy();
            dialog.Show(_hud.ModalLayer);
        }

        void Research()
        {
            Subtitle = _workshop.Insight + " RP available   /   +" + DemoWorkshop.PointsPerRelease +
                " per release   /   " + _workshop.Count + " of " + DemoWorkshop.Tree.Count + " unlocked";
            foreach (var tech in DemoWorkshop.Tree)
            {
                string reason = _workshop.ResearchBlock(tech);
                var row = Row(tech.Title, tech.Benefit + (reason == null ? "" : "   ·   " + reason));
                row.name = "tech-" + tech.Id;
                var button = ActionButton(_workshop.Has(tech.Id) ? "Unlocked" : "Research   " + tech.Cost + " RP",
                    () => Apply(_workshop.Research(tech.Id), tech.Title + " unlocked"), true, reason != null);
                row.Add(button);
            }
        }

        void Office()
        {
            Subtitle = _workshop.Installed + " / " + _workshop.Capacity +
                " stations   ·   Bonuses apply when you start your next project.";
            var styles = Row("Studio lighting", "Choose a free colour palette.");
            for (int i = 0; i < _styles.Length; i++)
            {
                int style = i;
                styles.Add(ActionButton(_styles[i], () => Apply(_workshop.Decorate(style),
                    _styles[style] + " lighting"), style == _workshop.Style));
            }

            var slots = _workshop.Slots;
            for (int i = 0; i < _workshop.Equipment.Count; i++)
            {
                int item = i;
                var it = _workshop.Equipment[item];
                var bonus = it.Bonuses[0];
                int current = Array.IndexOf(slots, item);
                var row = Row(it.Name, bonus.Label + " " + bonus.ValueText);
                row.name = "station-" + it.Id;
                if (!it.Owned)
                {
                    bool locked = it.RequiredLevel > _session.Wallet.Level;
                    bool affordable = _session.Wallet.Cash >= it.Price + DemoWorkshop.MinimumCapital;
                    string cost = HudFormat.Cash(it.Price);
                    row.Add(ActionButton(locked ? "Unlock at Lv. " + it.RequiredLevel : "Buy   " + cost, () =>
                        Confirm("Buy " + it.Name + "?", "Spend " + cost + " and choose a location.", "Buy", () =>
                            Apply(_session.Shop.Buy(it.Id), "Choose a location for " + it.Name)),
                            true, locked || !affordable));
                    continue;
                }
                for (int j = 0; j < _workshop.Capacity; j++)
                {
                    int slot = j;
                    bool taken = slots[slot] >= 0;
                    string label = current == slot ? _names[slot] + " · Here"
                        : taken && current >= 0 ? "Swap · " + _names[slot] : _names[slot];
                    row.Add(ActionButton(label, () => Apply(_workshop.Place(item, slot),
                        it.Name + " at " + _names[slot]), current == slot, current == slot || (current < 0 && taken)));
                }
                if (current >= 0)
                    row.Add(ActionButton("Store", () => Apply(_workshop.Store(current), it.Name + " stored")));
            }

            bool built = _workshop.Expansion > 0;
            bool unlocked = _session.Wallet.Level >= 5;
            string price = HudFormat.Cash(DemoWorkshop.ExpansionCost);
            var wing = Row("East wing", "+1 equipment slot and +1 team capacity");
            wing.Add(ActionButton(built ? "Open" : unlocked ? "Expand   " + price : "Release two games", () =>
                Confirm("Open the east wing?", "Spend " + price + " to expand the studio.", "Expand",
                    () => Apply(_workshop.Expand(), "East wing open")), true,
                    built || !unlocked || _session.Wallet.Cash < DemoWorkshop.ExpansionCost + DemoWorkshop.MinimumCapital));
            _list.Add(UiBits.L("Keep $1,000 in reserve. Store equipment for free or swap installed stations.",
                "if-text-caption"));
        }
    }
}
