// Studio IDE app (reference image 2): sidebar + New Game Planner. All options, budget range, cash and estimates come
// from IStudioIdeService; the planner never computes economy numbers itself.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace IndieFounder.UI01
{
    public sealed class IFStudioIdeWindow : IFWindow
    {
        readonly IStudioIdeService _svc;
        readonly GamePlanDraft _draft = new GamePlanDraft();
        readonly TextField _name = new TextField("Game Name *");
        readonly Label _counter = new Label();
        readonly Label _market = new Label();
        readonly Func<GamePlanDraft, string> _forecast;
        readonly DropdownField _genre, _topic, _platform, _size;
        readonly Slider _budget;
        readonly Label _budgetValue = new Label(), _time = new Label(), _review = new Label(), _issue = new Label();
        public readonly IFButton StartButton = new IFButton("Start Development", ButtonVariant.Primary);
        public event Action<GamePlanDraft> Started;
        public PlanIssue CurrentIssue { get; private set; }
        public GamePlanDraft Draft => _draft;

        public IFStudioIdeWindow(IStudioIdeService svc, Func<GamePlanDraft, string> forecast = null) : base("Studio IDE", "Create, plan and manage your games.", "code")
        {
            _svc = svc ?? throw new ArgumentNullException(nameof(svc));
            AddToClassList("if-ide");
            var split = new VisualElement(); split.AddToClassList("if-ide__split");

            _forecast = forecast;
            var side = new VisualElement(); side.AddToClassList("if-ide__side");
            side.Add(UiBits.L("Studio forecast", "if-text-h3"));
            _market.AddToClassList("if-text-body");
            _market.style.whiteSpace = WhiteSpace.Normal;
            _market.style.marginTop = 20;
            side.Add(_market);
            if (forecast != null)
            {
                var note = UiBits.L("PC favours simulations and RPGs. Mobile grows your audience. Avoid repeating the same genre and topic.", "if-text-caption");
                note.style.whiteSpace = WhiteSpace.Normal;
                note.style.marginTop = 20;
                side.Add(note);
            }

            var form = new VisualElement(); form.AddToClassList("if-card"); form.AddToClassList("if-ide__form");
            var h = new Label("New Game Planner"); h.AddToClassList("if-text-h2"); form.Add(h);

            _name.maxLength = GamePlanDraft.MaxNameLength; _name.AddToClassList("if-field");
            _counter.AddToClassList("if-text-caption"); _counter.AddToClassList("if-field__counter");
            _name.RegisterValueChangedCallback(e => { _draft.Name = e.newValue; Refresh(); });
            form.Add(_name); form.Add(_counter);

            _genre = Dropdown("Genre", svc.Genres, id => _draft.GenreId = id);
            _topic = Dropdown("Topic", svc.Topics, id => _draft.TopicId = id);
            _platform = Dropdown("Platform", svc.Platforms, id => _draft.PlatformId = id);
            _size = Dropdown("Size", svc.Sizes, id => _draft.SizeId = id);
            form.Add(Row(_genre, _topic)); form.Add(Row(_platform, _size));

            _budget = new Slider("Budget", svc.BudgetMin, Math.Max(svc.BudgetMin, svc.BudgetMax));
            _budget.AddToClassList("if-field"); _budget.style.flexGrow = 1;
            _draft.Budget = PlanValidator.SnapBudget(Math.Min(svc.Cash, (svc.BudgetMin + svc.BudgetMax) / 2.0), svc.BudgetMin, svc.BudgetMax, svc.BudgetStep);
            _budget.SetValueWithoutNotify(_draft.Budget);
            _budget.RegisterValueChangedCallback(e =>
            {
                _draft.Budget = PlanValidator.SnapBudget(e.newValue, svc.BudgetMin, svc.BudgetMax, svc.BudgetStep);
                _budget.SetValueWithoutNotify(_draft.Budget);
                Refresh();
            });
            _budgetValue.AddToClassList("if-text-h3"); _budgetValue.AddToClassList("if-text-mono");
            var budgetRow = Row(_budget, _budgetValue); budgetRow.AddToClassList("if-ide__budget"); form.Add(budgetRow);

            _time.AddToClassList("if-text-body-small"); _review.AddToClassList("if-text-body-small");
            form.Add(Row(_time, _review));
            _issue.AddToClassList("if-text-caption"); _issue.AddToClassList("if-ide__issue");
            form.Add(_issue);
            StartButton.AddToClassList("if-ide__start");
            StartButton.Activated += OnStart;
            form.Add(StartButton);

            split.Add(side); split.Add(form);
            Body.Add(split);
            Refresh();
        }

        DropdownField Dropdown(string label, IReadOnlyList<Option> opts, Action<string> set)
        {
            var list = (opts ?? Array.Empty<Option>()).ToList();
            var dd = new DropdownField(label, list.Select(o => o.Locked ? o.Label + " · " + (o.LockReason ?? "Locked") : o.Label).ToList(), -1);
            dd.AddToClassList("if-field"); dd.style.flexGrow = 1;
            var first = list.FindIndex(o => !o.Locked);
            if (first >= 0) { dd.SetValueWithoutNotify(dd.choices[first]); set(list[first].Id); }
            dd.RegisterValueChangedCallback(_ => { int i = dd.index; set(i >= 0 && i < list.Count ? list[i].Id : null); Refresh(); });
            return dd;
        }

        static VisualElement Row(params VisualElement[] items)
        {
            var r = new VisualElement(); r.AddToClassList("if-row");
            foreach (var i in items) r.Add(i);
            return r;
        }

        /// <summary>Sets the name programmatically (tutorial/tests); also works when the window is not on a panel yet.</summary>
        public void SetName(string value)
        {
            _name.SetValueWithoutNotify(value ?? "");
            _draft.Name = _name.value;
            Refresh();
        }

        // Label changes reflect tech unlocks; stable option ids preserve the draft.
        static void SyncLocks(DropdownField field, IReadOnlyList<Option> options, string selected)
        {
            if (options == null || field.choices.Count != options.Count) return;
            for (int i = 0; i < options.Count; i++)
            {
                var o = options[i];
                string label = o.Locked ? o.Label + " · " + (o.LockReason ?? "Locked") : o.Label;
                if (field.choices[i] == label) continue;
                field.choices[i] = label;
                if (o.Id == selected) field.SetValueWithoutNotify(label);
            }
        }

        public void Refresh()
        {
            SyncLocks(_genre, _svc.Genres, _draft.GenreId);
            SyncLocks(_size, _svc.Sizes, _draft.SizeId);
            _market.text = _forecast == null ? "Cash " + HudFormat.Cash(_svc.Cash) : _forecast(_draft);
            _counter.text = _draft.NameCounter;
            _budgetValue.text = HudFormat.Cash(_draft.Budget);
            var est = _svc.Estimate(_draft);
            _time.text = "Estimated time: " + (est.HasValue ? est.Value.TimeText : HudFormat.Unavailable);
            _review.text = "Expected review: " + (est.HasValue ? "★ " + est.Value.ReviewText : HudFormat.Unavailable);
            CurrentIssue = PlanValidator.Validate(_draft, _svc);
            _issue.text = PlanValidator.Message(CurrentIssue);
            _issue.style.display = CurrentIssue == PlanIssue.None ? DisplayStyle.None : DisplayStyle.Flex;
            StartButton.State = CurrentIssue == PlanIssue.None ? ControlState.Default : ControlState.Disabled;
        }

        void OnStart()
        {
            Refresh();
            if (CurrentIssue != PlanIssue.None) return;
            StartButton.State = ControlState.Loading;
            var err = _svc.StartDevelopment(_draft);
            if (err != null) { _issue.text = err; _issue.style.display = DisplayStyle.Flex; StartButton.State = ControlState.Error; return; }
            Started?.Invoke(_draft);
            Refresh();
        }
    }
}
