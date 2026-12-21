// UI-03 windows: Talent, Bank, Inbox, Company, Settings, plus the main menu. Built from UI-01 components; data from services.
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace IndieFounder.UI01
{
    static class UiBits
    {
        public static Label L(string text, params string[] classes) { var l = new Label(text); foreach (var c in classes) l.AddToClassList(c); return l; }
        public static VisualElement Row(params VisualElement[] items) { var r = new VisualElement(); r.AddToClassList("if-row"); foreach (var i in items) r.Add(i); return r; }
        public static VisualElement KeyValue(string key, string value, bool mono = true)
        {
            var k = L(key, "if-text-body-small", "if-text-secondary"); k.style.flexGrow = 1;
            var v = mono ? L(value, "if-text-body", "if-text-mono") : L(value, "if-text-body");
            var r = Row(k, v); r.AddToClassList("if-kv"); return r;
        }
    }

    // ---------------------------------------------------------------- Talent
    public sealed class IFTalentWindow : IFWindow
    {
        readonly ITalentService _svc;
        readonly VisualElement _candidates = new VisualElement(), _team = new VisualElement();
        readonly Label _capacity = new Label();
        readonly IFConfirmationDialog _confirm = new IFConfirmationDialog();
        Candidate _pending;
        public Func<VisualElement> ModalHost;
        public event Action<Candidate> Hired;
        public event Action<string> Failed;

        public IFTalentWindow(ITalentService svc) : base("Talent", "Find and hire people for your studio.", "people")
        {
            _svc = svc ?? throw new ArgumentNullException(nameof(svc));
            AddToClassList("if-talent");
            var split = new VisualElement(); split.AddToClassList("if-shop__split");
            var left = new VisualElement(); left.AddToClassList("if-talent__candidates"); left.style.flexGrow = 1;
            left.Add(UiBits.L("Candidates", "if-text-h3"));
            var scroll = new ScrollView(); scroll.style.flexGrow = 1; scroll.Add(_candidates); left.Add(scroll);
            var right = new VisualElement(); right.AddToClassList("if-card"); right.AddToClassList("if-talent__team");
            right.Add(UiBits.L("Your Team", "if-text-h3"));
            _capacity.AddToClassList("if-text-body"); _capacity.AddToClassList("if-text-mono");
            right.Add(_capacity); right.Add(_team);
            split.Add(left); split.Add(right); Body.Add(split);
            _confirm.Answered += ok => { if (ok && _pending != null) DoHire(_pending); _pending = null; };
            Rebuild();
        }

        public void Rebuild()
        {
            int count = _svc.Employees?.Count ?? 0, cap = Math.Max(1, _svc.TeamCapacity); long cash = _svc.Cash;
            _capacity.text = "Team " + HudFormat.Team(count, cap);
            _team.Clear();
            foreach (var e in _svc.Employees ?? Array.Empty<Employee>())
                _team.Add(UiBits.KeyValue(e.Name + " · " + e.Role, "Skill " + Math.Max(0, Math.Min(100, e.Skill))));
            if (count == 0) _team.Add(UiBits.L("Just you for now.", "if-text-body-small", "if-text-secondary"));

            _candidates.Clear();
            foreach (var c in TalentRules.Sorted(_svc.Candidates))
            {
                var card = new VisualElement(); card.AddToClassList("if-card"); card.AddToClassList("if-candidate"); card.name = "candidate-" + c.Id;
                var avatar = new VisualElement(); avatar.AddToClassList("if-candidate__avatar");
                IFVectorIcon.Attach(avatar, IFVectorIcon.Shape.User, 48);
                var info = new VisualElement(); info.style.flexGrow = 1;
                info.Add(UiBits.L(c.Name, "if-text-body", "if-candidate__name"));
                info.Add(UiBits.L(c.Role + " · " + c.SalaryText, "if-text-caption"));
                var skill = new IFProgressBar { Value = c.SkillClamped / 100f }; skill.style.width = 220; skill.style.marginTop = 6;
                var skillRow = UiBits.Row(UiBits.L("Skill", "if-text-caption"), skill, UiBits.L(c.SkillClamped.ToString(), "if-text-caption", "if-text-mono"));
                info.Add(skillRow);
                var block = TalentRules.CanHire(c, count, cap, cash);
                var hire = new IFButton(TalentRules.CtaLabel(c), ButtonVariant.Primary) { State = block == HireBlock.None ? ControlState.Default : ControlState.Disabled };
                hire.name = "hire-" + c.Id;
                var captured = c; hire.Activated += () => AskHire(captured);
                var col = new VisualElement(); col.AddToClassList("if-candidate__cta"); col.Add(hire);
                var reason = TalentRules.Reason(block, c, cash);
                if (reason.Length > 0) col.Add(UiBits.L(reason, "if-text-caption", "if-ide__issue"));
                card.Add(avatar); card.Add(info); card.Add(col);
                _candidates.Add(card);
            }
            if ((_svc.Candidates?.Count ?? 0) == 0) _candidates.Add(UiBits.L("No candidates right now.", "if-text-secondary"));
        }

        void AskHire(Candidate c)
        {
            _pending = c;
            _confirm.Setup("Hire " + c.Name + "?", "Hiring costs " + HudFormat.Cash(c.HireCost) + ". Salary " + c.SalaryText + ".", "Hire");
            _confirm.Show(ModalHost?.Invoke() ?? this);
        }

        void DoHire(Candidate c)
        {
            var err = _svc.Hire(c.Id);
            if (err != null) Failed?.Invoke(err); else Hired?.Invoke(c);
            Rebuild();
        }
    }

    // ---------------------------------------------------------------- Bank (read-only)
    public sealed class IFBankWindow : IFWindow
    {
        readonly IBankSource _src;
        readonly VisualElement _summary = new VisualElement(), _cats = new VisualElement(), _list = new VisualElement();

        public IFBankWindow(IBankSource src) : base("Bank", "Where your money comes from and goes.", "chart")
        {
            _src = src ?? throw new ArgumentNullException(nameof(src));
            AddToClassList("if-bank");
            var split = new VisualElement(); split.AddToClassList("if-shop__split");
            var left = new VisualElement(); left.AddToClassList("if-card"); left.AddToClassList("if-bank__summary");
            left.Add(UiBits.L("Summary", "if-text-h3")); left.Add(_summary);
            left.Add(UiBits.L("By category", "if-text-h3")); left.Add(_cats);
            var right = new VisualElement(); right.style.flexGrow = 1;
            right.Add(UiBits.L("Recent transactions", "if-text-h3"));
            var scroll = new ScrollView(); scroll.style.flexGrow = 1; scroll.Add(_list); right.Add(scroll);
            split.Add(left); split.Add(right); Body.Add(split);
            Rebuild();
        }

        public void Rebuild()
        {
            var s = Ledger.Summarize(_src.Entries);
            _summary.Clear();
            _summary.Add(UiBits.KeyValue("Cash", HudFormat.Cash(_src.Cash)));
            _summary.Add(UiBits.KeyValue("Income", s.IncomeText));
            _summary.Add(UiBits.KeyValue("Expenses", s.ExpensesText));
            _summary.Add(UiBits.KeyValue("Net", s.NetText));
            _cats.Clear();
            foreach (var (cat, amount) in s.ByCategory) _cats.Add(UiBits.KeyValue(cat, UiFormat.SignedCash(amount)));
            _list.Clear();
            foreach (var e in Ledger.Recent(_src.Entries))
            {
                var row = UiBits.KeyValue(e.Label + " · " + e.Category, e.AmountText);
                row.AddToClassList(e.IsIncome ? "is-income" : "is-expense");
                _list.Add(row);
            }
            if ((_src.Entries?.Count ?? 0) == 0) _list.Add(UiBits.L("No transactions yet.", "if-text-secondary"));
        }
    }

    // ---------------------------------------------------------------- Inbox
    public sealed class IFInboxWindow : IFWindow
    {
        readonly IInboxService _svc;
        readonly VisualElement _list = new VisualElement(), _reader = new VisualElement();
        string _openId;

        public IFInboxWindow(IInboxService svc) : base("Inbox", "Messages, offers and reviews.", "mail")
        {
            _svc = svc ?? throw new ArgumentNullException(nameof(svc));
            AddToClassList("if-inbox");
            var split = new VisualElement(); split.AddToClassList("if-shop__split");
            var scroll = new ScrollView(); scroll.AddToClassList("if-inbox__list"); scroll.Add(_list);
            _reader.AddToClassList("if-card"); _reader.AddToClassList("if-inbox__reader");
            split.Add(scroll); split.Add(_reader); Body.Add(split);
            _svc.Changed += Rebuild;
            RegisterCallback<DetachFromPanelEvent>(_ => _svc.Changed -= Rebuild);
            RegisterCallback<AttachToPanelEvent>(_ => { _svc.Changed -= Rebuild; _svc.Changed += Rebuild; });
            Rebuild();
        }

        public void Open(string id) { _openId = id; _svc.MarkRead(id); Rebuild(); }

        public void Rebuild()
        {
            var sorted = InboxModel.Sorted(_svc.Messages);
            if (_openId == null && sorted.Count > 0) _openId = sorted[0].Id;
            _list.Clear();
            foreach (var m in sorted)
            {
                var item = new VisualElement(); item.AddToClassList("if-inbox__item"); item.name = "msg-" + m.Id; item.focusable = true;
                item.EnableInClassList("is-unread", !m.Read); item.EnableInClassList("is-selected", m.Id == _openId);
                var top = UiBits.Row(UiBits.L(InboxModel.Tag(m.Kind), "if-inbox__tag"), UiBits.L(m.From, "if-text-caption"));
                if (!m.Read) top.Add(UiBits.L("New", "if-inbox__new"));
                item.Add(top);
                item.Add(UiBits.L(m.Subject, "if-text-body", "if-inbox__subject"));
                item.Add(UiBits.L(InboxModel.Preview(m.Body), "if-text-caption"));
                var id = m.Id;
                item.RegisterCallback<ClickEvent>(_ => Open(id));
                item.RegisterCallback<NavigationSubmitEvent>(_ => Open(id));
                _list.Add(item);
            }
            _reader.Clear();
            var open = sorted.FirstOrDefault(m => m.Id == _openId);
            if (open == null) { _reader.Add(UiBits.L("No messages.", "if-text-secondary")); return; }
            _reader.Add(UiBits.L(open.Subject, "if-text-h2"));
            _reader.Add(UiBits.L("From " + open.From + " · " + InboxModel.Tag(open.Kind), "if-text-caption"));
            var body = UiBits.L(open.Body, "if-text-body"); body.style.whiteSpace = WhiteSpace.Normal; body.style.marginTop = 16;
            _reader.Add(body);
        }
    }

    // ---------------------------------------------------------------- Company
    public sealed class IFCompanyWindow : IFWindow
    {
        readonly ICompanySource _src; readonly VisualElement _rows = new VisualElement();
        public IFCompanyWindow(ICompanySource src) : base("Company", "Your studio at a glance.", "building")
        {
            _src = src ?? throw new ArgumentNullException(nameof(src));
            AddToClassList("if-company");
            var card = new VisualElement(); card.AddToClassList("if-card"); card.AddToClassList("if-company__card");
            card.Add(_rows); Body.Add(card);
            Rebuild();
        }
        public void Rebuild()
        {
            var o = _src.Read();
            Title = o.StudioName;
            _rows.Clear();
            foreach (var (label, value) in o.Rows) _rows.Add(UiBits.KeyValue(label, value));
        }
    }

    // ---------------------------------------------------------------- Settings (UI options only)
    public sealed class IFSettingsWindow : IFWindow
    {
        readonly Toggle _low = new Toggle("Low graphics (opaque panels, no glass)");
        readonly Toggle _motion = new Toggle("Reduced motion");
        public Func<VisualElement> ThemeRoot;   // element that carries the quality/motion classes (usually the UIDocument root)

        public IFSettingsWindow(string versionText = null) : base("Settings", "Display and accessibility.", "gear")
        {
            AddToClassList("if-settings");
            var card = new VisualElement(); card.AddToClassList("if-card"); card.AddToClassList("if-settings__card");
            foreach (var t in new[] { _low, _motion }) { t.AddToClassList("if-field"); t.AddToClassList("if-toggle"); card.Add(t); }
            _low.SetValueWithoutNotify(IFQuality.LowQuality); _motion.SetValueWithoutNotify(IFQuality.ReducedMotion);
            _low.RegisterValueChangedCallback(e => SetLowQuality(e.newValue));
            _motion.RegisterValueChangedCallback(e => SetReducedMotion(e.newValue));
            card.Add(UiBits.L("These options are stored on this device and do not change your save.", "if-text-caption"));
            if (!string.IsNullOrEmpty(versionText)) card.Add(UiBits.L(versionText, "if-text-caption", "if-text-mono"));
            Body.Add(card);
        }

        public void SetLowQuality(bool v) { IFQuality.LowQuality = v; _low.SetValueWithoutNotify(v); Apply(); }
        public void SetReducedMotion(bool v) { IFQuality.ReducedMotion = v; _motion.SetValueWithoutNotify(v); Apply(); }
        void Apply() { var r = ThemeRoot?.Invoke() ?? panel?.visualTree; if (r != null) IFQuality.ApplyTo(r); }
    }

    // ---------------------------------------------------------------- Main menu (reference image 5, without "Day N")
    [UxmlElement]
    public partial class IFMainMenu : VisualElement
    {
        readonly VisualElement _continue = new VisualElement();
        readonly Label _studio = new Label(), _info = new Label(), _action = UiBits.L("Continue", "if-text-h2");
        public readonly IFButton NewCompanyButton = new IFButton("+  New Company", ButtonVariant.Primary);
        public readonly IFButton SettingsButton = new IFButton("Settings", ButtonVariant.Tertiary);
        public event Action ContinueClicked;

        public IFMainMenu()
        {
            name = "if-main-menu"; AddToClassList("if-menu");
            var col = new VisualElement(); col.AddToClassList("if-menu__col");
            var logo = new VisualElement(); logo.AddToClassList("if-brand__logo"); logo.AddToClassList("if-menu__logo");
            IFVectorIcon.Attach(logo, IFVectorIcon.Shape.Hawk, 92);
            col.Add(logo);
            col.Add(UiBits.L("INDIE", "if-menu__title"));
            col.Add(UiBits.L("FOUNDER", "if-menu__title", "if-menu__title--accent"));
            col.Add(UiBits.L("Mighthawk Studios", "if-text-body", "if-text-secondary", "if-menu__studio"));
            _continue.AddToClassList("if-menu__continue"); _continue.focusable = true; _continue.name = "menu-continue";
            _studio.AddToClassList("if-text-body"); _studio.AddToClassList("if-text-secondary");
            _info.AddToClassList("if-text-body"); _info.AddToClassList("if-text-mono");
            _continue.Add(_action); _continue.Add(_studio); _continue.Add(_info);
            _continue.RegisterCallback<ClickEvent>(_ => ContinueClicked?.Invoke());
            _continue.RegisterCallback<NavigationSubmitEvent>(_ => ContinueClicked?.Invoke());
            NewCompanyButton.AddToClassList("if-menu__btn"); SettingsButton.AddToClassList("if-menu__btn");
            col.Add(_continue); col.Add(NewCompanyButton); col.Add(SettingsButton);
            Add(col);
            SetSave(null);
        }

        public void SetSave(SaveSummary? s, bool sample = false)
        {
            _action.text = sample ? "Try sample career" : "Continue";
            _continue.style.display = s.HasValue ? DisplayStyle.Flex : DisplayStyle.None;
            if (!s.HasValue) return;
            _studio.text = s.Value.StudioName; _info.text = s.Value.InfoLine;
        }

        public void Bind(IMainMenuService svc)
        {
            SetSave(svc.CurrentSave);
            ContinueClicked += svc.Continue;
            NewCompanyButton.Activated += svc.NewCompany;
            SettingsButton.Activated += svc.OpenSettings;
        }
    }

    public static class IFMainHudExtensions
    {
        /// <summary>Keeps the Inbox dock badge equal to the unread count, even while the Inbox window is closed.</summary>
        public static void BindInboxBadge(this IFMainHud hud, IInboxService inbox)
        {
            void Update() { var d = hud.Navigation.Get(FounderApp.Inbox); if (d == null) return; d.Badge = InboxModel.Unread(inbox.Messages); hud.Dock.RefreshAll(); }
            inbox.Changed += Update; Update();
        }
    }
}
