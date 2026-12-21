using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
namespace IndieFounder.ThreeD.OS {
 /// <summary>Base for a Founder OS app. Build() makes the window content; it is rebuilt only when Signature() changes,
 /// so buttons are never replaced under the player's finger. Live values update through Binders every 0.2 s.</summary>
 public abstract class OSApp {
  public FounderOS Os; public readonly List<Action> Binders = new List<Action>();
  public abstract string Id { get; } public abstract string Title { get; } public abstract string Icon { get; } public abstract Color Color { get; }
  public virtual string Subtitle => null; public virtual bool InDock => true;
  public virtual float Width => 520; public virtual float DefaultX => -1;
  public abstract string Signature(Game g); public abstract void Build(VisualElement body, Game g);
  public void Live(Game g) { foreach (var b in Binders) b(); }
  public virtual string Side(Game g) => ""; public virtual int Badge(Game g) => 0;
  protected Foundation Host => Os.Host;

  // ---- UI helpers
  protected static Label L(VisualElement p, string text, string cls = "p") { var l = new Label(text); foreach (var c in cls.Split(' ')) if (c.Length > 0) l.AddToClassList(c); if (cls.Contains("h1") || cls.Contains("h2")) FounderOS.Black(l); if (cls.Contains("mono")) FounderOS.Mono(l); p.Add(l); return l; }
  protected static Button B(VisualElement p, string text, Action click, string cls = "") { var b = new Button(click) { text = text }; b.AddToClassList("btn"); foreach (var c in cls.Split(' ')) if (c.Length > 0) b.AddToClassList(c); p.Add(b); return b; }
  protected static VisualElement E(VisualElement p, string cls = "") { var e = new VisualElement(); foreach (var c in cls.Split(' ')) if (c.Length > 0) e.AddToClassList(c); p.Add(e); return e; }
  protected static VisualElement Row(VisualElement p) => E(p, "row");
  protected static VisualElement Card(VisualElement p, bool hl = false) => E(p, hl ? "card card--hl" : "card");
  protected static void Sep(VisualElement p) => E(p, "sep");
  protected static Label Avatar(VisualElement p, string letter, Color c) { var a = new Label(letter); a.AddToClassList("avatar"); a.style.backgroundColor = c; FounderOS.Black(a); p.Add(a); return a; }
  protected static VisualElement Head(VisualElement p, string icon, string text) { var r = E(p, "app-head"); FounderOS.Ico(r, icon, "app-head-ico"); L(r, text, "h2"); return r; }
  protected void Bind(Label l, Func<string> f) { Binders.Add(() => { var t = f(); if (l.text != t) l.text = t; }); }
  protected void BindEnabled(VisualElement e, Func<bool> f) { Binders.Add(() => e.SetEnabled(f())); }
  protected VisualElement Bar(VisualElement p, Func<float> f, Color? c = null, string cls = "bar") {
   var bar = E(p, cls); var fill = E(bar, "bar-fill"); if (c.HasValue) fill.style.backgroundColor = c.Value;
   Binders.Add(() => fill.style.width = Length.Percent(Mathf.Clamp01(f()) * 100)); return bar;
  }
  protected static Button Cta(VisualElement p, string icon, string text, Action click, string extra = "") => UI.IconButton(p, icon, text, click, "cta-btn " + extra);
  protected static Color Hex(string h) { ColorUtility.TryParseHtmlString("#" + h, out var c); return c; }
  protected static void Save(Game g) => Game.Save(g.S);
  protected static string Score(Project p) => (p.review / 10).ToString("0.0", FounderOS.Inv);
  protected static string ScoreCls(Project p) => p.review >= 70 ? "good" : p.review >= 55 ? "warn" : "bad";
 }

 // ======================================================================== Studio IDE (approved screen: sidebar + New Game Planner)
 public class IdeApp : OSApp {
  public override string Id => "ide"; public override string Title => "Projects"; public override string Icon => "ic_code-xml"; public override Color Color => UITheme.Current != null ? UITheme.Current.accent : Hex("2F9E8F");
  public override string Subtitle => "Create, plan and manage your games."; public override float Width => 1000;
  public Button StartBtn { get; private set; } public Button PublishBtn { get; private set; }
  string tab = "new"; Project draft;
  public override string Signature(Game g) { var p = g.Active; return tab + "|" + (p == null ? "none" : p.projectId + (p.developmentProgress >= 1 - 1e-5f ? ":ready" : ":dev") + ":" + p.focus.Count + ":" + Flavor.PendingPhase(p)) + "|" + g.S.level + "|" + string.Join(",", g.S.projects.Where(x => x.isPublished).Select(x => x.updates)); }
  public override string Side(Game g) => g.Active == null ? "" : (g.Active.developmentProgress * 100).ToString("0") + "%";
  public override int Badge(Game g) => g.CannotPublish() == null || Flavor.PendingPhase(g.Active) >= 0 ? 1 : 0;
  public override void Build(VisualElement body, Game g) {
   StartBtn = PublishBtn = null;
   var wrap = E(body, "ide-wrap"); var side = E(wrap, "ide-side"); var main = E(wrap, "ide-main");
   int released = g.S.projects.Count(x => x.isPublished);
   Nav(side, g.Active != null ? "ic_code-xml" : "ic_plus", g.Active != null ? "Current Game" : "New Game", "new", null);
   Nav(side, "ic_folder", "My Games", "games", released > 0 ? released.ToString() : null);
   Nav(side, "ic_chart-column", "Game Stats", "stats", null);
   if (tab == "games") Games(main, g); else if (tab == "stats") StatsTab(main, g); else if (g.Active != null) Dev(main, g); else Planner(main, g);
  }
  void Nav(VisualElement side, string icon, string text, string key, string count) {
   var n = E(side, tab == key ? "ide-nav ide-nav--on" : "ide-nav"); FounderOS.Ico(n, icon, "ide-nav-ico"); var l = L(n, text, "ide-nav-text"); FounderOS.Bold(l);
   if (count != null) { E(n, "grow"); var c = L(n, count, "ide-nav-count"); FounderOS.Bold(c); }
   n.RegisterCallback<ClickEvent>(_ => { tab = key; Os.Refresh(Id); });
  }

  // ---- New Game Planner (S14: clickable option cards instead of dropdowns, a live game card on the right)
  static readonly string[] GenreCol = { "3E8E83", "4F7CAC", "C0504D", "D9973A", "6E9E4F", "7A6A60", "B5577A" }; // S21: earthy covers that sit with the theme
  public static Color CoverColor(int genre) => Hex(GenreCol[Mathf.Clamp(genre, 0, GenreCol.Length - 1)]);
  void Planner(VisualElement main, Game g) {
   if (draft == null || g.S.projects.Contains(draft)) draft = g.NewDraft();
   var d = draft;
   var h = E(main, "ide-title-row"); FounderOS.Ico(h, "ic_gamepad-2_w", "ide-title-ico"); L(h, "New Game Planner", "h1");
   g.EnsureTrend();
   var tr = E(main, "trend"); FounderOS.Ico(tr, "ic_zap", "trend-ico"); var tl = L(tr, "", "trend-text grow"); FounderOS.Bold(tl);
   Bind(tl, () => "Trending now: " + D.Genres[g.S.trendGenre].name + " & " + D.Topics[g.S.trendTopic].name);
   var td = L(tr, "", "trend-days"); Bind(td, () => g.TrendDaysLeft + (g.TrendDaysLeft == 1 ? " day left" : " days left"));
   var wrap = E(main, "plan-wrap"); var left = E(wrap, "plan-left"); var right = E(wrap, "plan-card");
   // left: what are we making?
   var nr = E(left, "ide-label-row"); L(nr, "Game name", "ide-label"); E(nr, "grow"); var cnt = L(nr, "", "ide-count mono"); Bind(cnt, () => d.gameName.Length + " / 30");
   var nameRow = E(left, "ide-name-row");
   var name = new TextField { value = d.gameName, maxLength = 30 }; name.AddToClassList("field"); name.AddToClassList("ide-name"); name.RegisterValueChangedCallback(e => d.gameName = e.newValue); nameRow.Add(name);
   var dice = UI.IconButton(nameRow, "ic_sparkles", "Suggest", () => name.value = g.SuggestName(d), "btn ide-dice"); dice.tooltip = "A name that fits the topic";
   var seqs = g.SequelCandidates();
   if (seqs.Count > 0) {
    var sq = E(left, "pick"); L(sq, "Make a sequel?", "ide-label"); var sr = E(sq, "pick-row"); var seqCards = new List<(VisualElement c, Project o)>();
    var none = UI.TB(sr, () => { d.sequelOf = ""; }, "pick-chip"); var nn = L(none, "New game", "pick-name"); FounderOS.Bold(nn); nn.pickingMode = PickingMode.Ignore; seqCards.Add((none, null));
    foreach (var o in seqs) { var oo = o; var c = UI.TB(sr, () => { g.MakeSequel(d, oo); name.SetValueWithoutNotify(d.gameName); }, "pick-chip"); var n1 = L(c, o.gameName + " 2", "pick-name"); FounderOS.Bold(n1); var s1 = L(c, "Score " + (o.review / 10).ToString("0.0", FounderOS.Inv) + (o.award ? " · GOTY" : ""), "pick-sub"); n1.pickingMode = s1.pickingMode = PickingMode.Ignore; seqCards.Add((c, o)); }
    Binders.Add(() => { foreach (var (c, o) in seqCards) c.EnableInClassList("pick-chip--on", o == null ? string.IsNullOrEmpty(d.sequelOf) : d.sequelOf == o.projectId); });
   }
   Chips(left, "Genre", D.Genres, () => d.genreId, v => d.genreId = v, g, false, () => g.S.trendGenre);
   Chips(left, "Topic", D.Topics, () => d.topicId, v => d.topicId = v, g, false, () => g.S.trendTopic);
   var two = E(left, "plan-two");
   SliderInt budget = null;
   Chips(E(two, "plan-half"), "Platform", D.Platforms, () => d.platformId, v => d.platformId = v, g, true);
   Chips(E(two, "plan-half"), "Size", D.Sizes, () => d.sizeId, v => { d.sizeId = v; if (budget != null) { budget.highValue = Calc.MaxBudget(v); budget.value = Mathf.Min(budget.value, budget.highValue); } }, g);
   var two2 = E(left, "plan-two");
   Chips(E(two2, "plan-half"), "Graphics", D.Graphics, () => d.graphicsLevel, v => d.graphicsLevel = v, g, true);
   Chips(E(two2, "plan-half"), "Audio", D.Audio, () => d.audioLevel, v => d.audioLevel = v, g, true);
   var bc = E(left, "ide-budget"); FounderOS.Ico(bc, "ic_coins", "ide-budget-ico");
   var bl = L(bc, "Polish", "ide-budget-label"); FounderOS.Bold(bl); bc.tooltip = "Extra budget: up to +10 graphics and audio";
   budget = new SliderInt(0, Calc.MaxBudget(d.sizeId)) { value = d.budget }; budget.AddToClassList("ide-slider");
   budget.RegisterValueChangedCallback(e => { int v = Mathf.RoundToInt(e.newValue / (float)D.BudgetStep) * D.BudgetStep; d.budget = v; if (v != e.newValue) budget.SetValueWithoutNotify(v); }); bc.Add(budget);
   var bv = L(bc, "", "ide-budget-value"); FounderOS.Black(bv); Bind(bv, () => D.Money(d.budget));
   // right: the game box, updating live
   var cover = E(right, "plan-cover"); var letter = L(cover, "", "plan-cover-letter"); FounderOS.Black(letter);
   Bind(letter, () => string.IsNullOrEmpty(d.gameName) ? "?" : d.gameName.Substring(0, 1).ToUpperInvariant());
   Binders.Add(() => cover.style.backgroundColor = CoverColor(d.genreId));
   var gn = L(right, "", "plan-name"); FounderOS.Black(gn); Bind(gn, () => string.IsNullOrEmpty(d.gameName) ? "Untitled game" : d.gameName);
   var meta = L(right, "", "plan-meta"); Bind(meta, () => D.Genres[d.genreId].name + " · " + D.Topics[d.topicId].name + "\n" + D.Platforms[d.platformId].name + " · " + D.Sizes[d.sizeId].name);
   var stats = E(right, "plan-stats");
   Stat(stats, "ic_clock", null, "Time", () => "~" + D.FmtDur(Calc.Size(d).work / Mathf.Max(.1f, 1 + g.Stats().speed + g.TeamDevRate)));
   Stat(stats, "ic_star_w", new Color(.98f, .8f, .08f), "Review", () => { float q = Calc.Quality(d, g.Stats()); return (Mathf.Clamp(q - 6, 0, 100) / 10).ToString("0.0", FounderOS.Inv) + " – " + (Mathf.Clamp(q + 6, 0, 100) / 10).ToString("0.0", FounderOS.Inv); });
   Stat(stats, "ic_banknote_w", new Color(.13f, .77f, .37f), "Cost", () => D.Money(Calc.Cost(d)));
   var sqh = L(right, "", "plan-hot"); FounderOS.Bold(sqh); Bind(sqh, () => { var o = g.SequelSource(d); return o == null ? "" : "Sequel hype: +" + Mathf.RoundToInt((.5f * o.review / 100f + (o.award ? .2f : 0)) * 100) + "% sales"; });
   Binders.Add(() => sqh.style.display = g.SequelSource(d) != null ? DisplayStyle.Flex : DisplayStyle.None);
   var hot = L(right, "", "plan-hot"); FounderOS.Bold(hot); Bind(hot, () => { int h = g.TrendHits(d); return h == 0 ? "" : "On trend: +" + (h * 30) + "% sales"; });
   Binders.Add(() => hot.style.display = g.TrendHits(d) > 0 ? DisplayStyle.Flex : DisplayStyle.None);
   // S11 genre fatigue: the planner says up front what a repeat will cost
   var fat = L(right, "", "ide-fatigue"); Bind(fat, () => { int r = Balance.Repeats(g.S, d.genreId, d.topicId); if (g.S.publishedGames == 0) return ""; if (r == 0) return "Fresh pick: players haven't seen this lately."; return "Seen " + r + (r == 1 ? " recent release" : " recent releases") + " like this: sales " + Mathf.RoundToInt((Balance.FatigueMul(r) - 1) * 100) + "%."; });
   Binders.Add(() => { int r = Balance.Repeats(g.S, d.genreId, d.topicId); fat.style.display = g.S.publishedGames == 0 ? DisplayStyle.None : DisplayStyle.Flex; fat.EnableInClassList("ide-fatigue--bad", r > 0); });
   var why = L(right, "", "ide-why warn"); Bind(why, () => g.CannotStartProject(d) ?? "");
   Binders.Add(() => why.style.display = g.CannotStartProject(d) != null ? DisplayStyle.Flex : DisplayStyle.None);
   StartBtn = Cta(right, "ic_play", "Start Development", () => { if (g.StartProject(d)) { Save(g); draft = null; Os.Refresh(Id); } }, "cta-btn--big");
   BindEnabled(StartBtn, () => g.CannotStartProject(d) == null);
  }
  void Stat(VisualElement p, string icon, Color? tint, string label, Func<string> v) {
   var r = E(p, "plan-stat"); FounderOS.Ico(r, icon, "plan-stat-ico", tint); L(r, label, "plan-stat-label"); E(r, "grow"); var l = L(r, "", "plan-stat-value"); FounderOS.Bold(l); Bind(l, v);
  }
  /// <summary>One option group as a row of cards: the chosen one is lit, locked ones say what unlocks them (no hidden info in a dropdown).</summary>
  void Chips(VisualElement parent, string label, Opt[] opts, Func<int> get, Action<int> set, Game g, bool showCost = false, Func<int> hot = null) {
   var sec = E(parent, "pick"); L(sec, label, "ide-label"); var row = E(sec, "pick-row"); var st = g.Stats(); var cards = new List<VisualElement>(); var hots = new List<VisualElement>();
   for (int i = 0; i < opts.Length; i++) {
    int k = i; var o = opts[i]; var lk = Calc.Locked(o, st);
    var c = UI.TB(row, () => { var why = Calc.Locked(opts[k], g.Stats()); if (why != null) { Os.Toast(opts[k].name + " unlocks at " + why + "."); return; } set(k); }, lk != null ? "pick-chip pick-chip--locked" : "pick-chip");
    var nr = E(c, "pick-top"); var n = L(nr, o.name, "pick-name"); FounderOS.Bold(n); var hb = L(nr, "HOT", "pick-hot"); FounderOS.Black(hb); hots.Add(hb);
    if (lk != null) L(c, lk, "pick-sub"); else if (showCost && o.cost > 0) L(c, D.Money(o.cost), "pick-sub pick-sub--cost");
    foreach (var e in c.Query<VisualElement>().ToList()) if (e != c) e.pickingMode = PickingMode.Ignore;
    cards.Add(c);
   }
   Binders.Add(() => { int cur = get(), h = hot != null ? hot() : -1; for (int i = 0; i < cards.Count; i++) { cards[i].EnableInClassList("pick-chip--on", i == cur); hots[i].style.display = i == h ? DisplayStyle.Flex : DisplayStyle.None; } });
  }

  // ---- game in development (S14: cover + phase stepper + progress card)
  void Dev(VisualElement main, Game g) {
   var p = g.Active;
   var head = E(main, "dev-head"); var cov = L(head, p.gameName.Substring(0, 1).ToUpperInvariant(), "dev-cover"); FounderOS.Black(cov); cov.style.backgroundColor = CoverColor(p.genreId);
   var hc = E(head, "grow"); L(hc, p.gameName, "h1"); L(hc, D.Genres[p.genreId].name + " · " + D.Topics[p.topicId].name + " · " + D.Platforms[p.platformId].name + " · " + D.Sizes[p.sizeId].name, "dim");
   int pending = Flavor.PendingPhase(p);
   var steps = E(main, "steps");
   for (int ph = 0; ph < 3; ph++) {
    // a phase's focus is picked when it starts: the last picked phase is the one running now
    bool ready = p.developmentProgress >= 1 - 1e-5f, picked = ph < p.focus.Count;
    bool now = ph == pending || (pending < 0 && !ready && ph == p.focus.Count - 1), done = picked && !now;
    var s = E(steps, "step" + (done ? " step--done" : now ? " step--on" : ""));
    var num = L(s, (ph + 1).ToString(), "step-num"); FounderOS.Black(num);
    var col = E(s, "grow"); var t = L(col, Flavor.PhaseNames[ph], "step-name"); FounderOS.Bold(t);
    string pick = picked ? (p.focus[ph] >= 0 ? Flavor.Focuses[ph][p.focus[ph]].name : "let pass") : "";
    L(col, ph == pending ? "Your call" : now ? pick + " · now" : done ? pick : "Later", "step-sub");
   }
   if (pending >= 0) { FocusPicker(main, g, p, pending); return; }
   var card = E(main, "dev-card");
   var row = Row(card); var phase = L(row, "", "ide-phase grow"); FounderOS.Bold(phase); var pct = L(row, "", "dev-pct"); FounderOS.Black(pct);
   Bind(phase, () => g.CannotPublish() == null ? "Ready to publish" : Calc.Phase(p) + "...");
   Bind(pct, () => Mathf.FloorToInt(p.developmentProgress * 100) + "%");
   Bar(card, () => p.developmentProgress, null, "bar bar--big");
   var r2 = Row(card); var who = L(r2, "", "dim grow"); Bind(who, () => "Founder: " + Host.FounderStatus + (g.TeamDevRate > 0 ? " · team +" + D.R1(g.TeamDevRate) + " work/s" : ""));
   var eta = L(r2, "", "mono"); Bind(eta, () => { float left = Calc.EtaSeconds(p, g.Stats(), g.TeamDevRate) / Mathf.Max(1, Host.Speed); return left <= 0 ? "done" : "~" + D.FmtDur(left) + " left"; });
   var code = E(main, "code");
   var file = p.gameName.ToLowerInvariant().Replace(' ', '_');
   L(code, "-- " + file + "/main.lua", "mono dim");
   L(code, "local world = Grid(" + (8 + p.genreId * 2) + ", " + (8 + p.topicId * 2) + ")", "mono");
   L(code, "world:spawn(\"" + D.Topics[p.topicId].name.ToLowerInvariant() + "\")", "mono");
   var cursor = L(code, "", "mono"); Bind(cursor, () => "player:update(dt)" + ((int)(Time.unscaledTime * 2) % 2 == 0 ? " |" : ""));
   PublishBtn = Cta(main, "ic_play", "Publish Game", () => { if (g.Publish()) Save(g); }, "cta-btn--big");
   BindEnabled(PublishBtn, () => g.CannotPublish() == null);
  }

  /// <summary>S10b: at the start of each phase the founder asks where the love should go. Notes from earlier games show what each genre's players liked.</summary>
  void FocusPicker(VisualElement main, Game g, Project p, int ph) {
   var box = E(main, "focus");
   var k = L(box, "PHASE " + (ph + 1) + " OF 3 · " + Flavor.PhaseNames[ph].ToUpperInvariant(), "focus-kicker"); FounderOS.Bold(k);
   var q = L(box, Flavor.PhaseAsk[ph], "focus-ask"); FounderOS.Black(q);
   var row = E(box, "focus-row");
   for (int o = 0; o < 3; o++) {
    int opt = o; var f = Flavor.Focuses[ph][o];
    var c = UI.TB(row, () => { if (g.ChooseFocus(opt)) { Save(g); Os.Refresh(Id); } }, "focus-card"); var top = Row(c); FounderOS.Ico(top, f.icon, "focus-ico"); var n = L(top, f.name, "focus-name"); FounderOS.Black(n);
    L(c, f.line, "focus-line");
    var note = Note(g, p.genreId, ph, o);
    if (note != null) { var nl = L(c, note.Value.text, note.Value.taste > 0 ? "focus-note focus-note--good" : note.Value.taste < 0 ? "focus-note focus-note--bad" : "focus-note"); FounderOS.Bold(nl); }
    foreach (var e in c.Query<VisualElement>().ToList()) if (e != c) e.pickingMode = PickingMode.Ignore;
   }
   L(box, "Work pauses until you choose. " + D.Genres[p.genreId].name + " players have their own tastes; your notes remember them.", "dim");
  }
  static (string text, int taste)? Note(Game g, int genre, int ph, int opt) {
   var key = Flavor.NoteKey(genre, ph, opt) + ":"; var hit = g.S.notes.FirstOrDefault(n => n.StartsWith(key)); if (hit == null) return null;
   int t = int.Parse(hit.Substring(key.Length), FounderOS.Inv); string gn = D.Genres[genre].name;
   return (t > 0 ? gn + " fans loved it" : t < 0 ? gn + " fans shrugged" : "Tried: it was fine", t);
  }

  // ---- released games
  void Games(VisualElement main, Game g) {
   var h = E(main, "ide-title-row"); FounderOS.Ico(h, "ic_folder", "ide-title-ico"); L(h, "My Games", "h1");
   var list = g.S.projects.Where(x => x.isPublished).Reverse().ToList();
   if (list.Count == 0) { L(main, "No released games yet. Your first one will show up here.", "dim"); return; }
   foreach (var gp in list) {
    int idx = g.S.projects.IndexOf(gp); var c = Card(main); var r = Row(c);
    var cov = L(r, gp.gameName.Substring(0, 1).ToUpperInvariant(), "game-cover"); FounderOS.Black(cov); cov.style.backgroundColor = CoverColor(gp.genreId);
    var col = E(r, "grow"); var n = L(col, gp.gameName, "p strong"); FounderOS.Bold(n); L(col, D.Genres[gp.genreId].name + " · " + D.Topics[gp.topicId].name + " · " + D.Platforms[gp.platformId].name, "dim");
    if (gp.award) { var aw = L(r, "GOTY", "goty-badge"); FounderOS.Black(aw); }
    var sc = L(r, Score(gp), "score-badge " + ScoreCls(gp)); FounderOS.Black(sc);
    var stats = L(c, "", "dim"); Bind(stats, () => (gp.salesRate > 0 ? "+" + D.Money(gp.salesRate * Calc.Net(gp) * 60) + "/min · " : "sales ended · ") + FounderOS.Num(gp.totalSales) + " sold · " + D.Money(gp.totalRevenue));
    if (gp.updates < D.MaxUpdates) { var u = B(c, "Release update  " + D.Money(Calc.UpdateCost(gp)) + "  (" + gp.updates + "/" + D.MaxUpdates + ")", () => { if (g.UpdateGame(idx)) Save(g); }, "btn--small"); BindEnabled(u, () => g.CannotUpdate(idx) == null); }
   }
  }
  void StatsTab(VisualElement main, Game g) {
   var h = E(main, "ide-title-row"); FounderOS.Ico(h, "ic_chart-column", "ide-title-ico"); L(h, "Game Stats", "h1");
   var pub = g.S.projects.Where(x => x.isPublished).ToList();
   var grid = E(main, "stat-grid");
   void Tile(string label, Func<string> v) { var t = E(grid, "stat-tile"); L(t, label, "dim"); var l = L(t, "", "stat-value"); FounderOS.Black(l); Bind(l, v); }
   Tile("Games released", () => pub.Count.ToString());
   Tile("Average score", () => pub.Count == 0 ? "–" : (pub.Average(x => x.review) / 10).ToString("0.0", FounderOS.Inv));
   Tile("Copies sold", () => FounderOS.Num(pub.Sum(x => (double)x.totalSales)));
   Tile("Game revenue", () => D.Money(g.S.gameRevenue));
   Tile("Fans", () => FounderOS.Num(g.S.fans));
   var best = pub.OrderByDescending(x => x.review).FirstOrDefault();
   if (best != null) L(main, "Best game: " + best.gameName + " (" + Score(best) + ")", "p");
  }
 }

 // ======================================================================== Talent
 public class TalentApp : OSApp {
  public override string Id => "talent"; public override string Title => "Team"; public override string Icon => "ic_users_w"; public override Color Color => Hex("4F7CAC");
  public override string Subtitle => "Hire and manage your team.";
  string confirm = "";
  string Reason(Game g, Employee e) => g.S.staff.Count >= g.StaffCap ? "All seats taken (" + g.StaffCap + " in this office)" : g.CannotHire(e);
  public override string Signature(Game g) { g.EnsureCandidates(); return string.Join(",", g.S.staff.Select(e => e.id)) + "|" + string.Join(",", g.S.cand.Select(e => e.id + ":" + Reason(g, e))) + "|" + confirm; }
  public override int Badge(Game g) => g.S.staff.Count == 0 && g.S.level >= D.HireLevel ? g.S.cand.Count : 0;
  public override string Side(Game g) => g.S.staff.Count + " / " + g.StaffCap + " seats";
  public override void Build(VisualElement body, Game g) {
   int payroll = g.S.staff.Sum(Game.SalaryOf);
   Head(body, "ic_users_w", "Team · payroll " + D.Money(payroll * 60.0 / D.DaySeconds) + " / min");
   if (g.S.staff.Count == 0) L(body, "No employees yet." + (g.S.level < D.HireLevel ? " Hiring unlocks at Founder Lv " + D.HireLevel + "." : ""), "dim");
   foreach (var e in g.S.staff.ToArray()) {
    var c = Card(body); var r = Row(c); Avatar(r, e.look.name.Substring(0, 1), Hex(D.Roles[e.role].color)); var info = E(r, "grow");
    L(info, e.look.name + " · " + D.SkillNames[e.skill] + " " + D.Roles[e.role].name, "p"); L(info, D.Roles[e.role].desc(e.skill) + " · " + D.Money(Game.SalaryOf(e)) + D.Per, "dim");
    var br = Row(c); var id = e.id;
    if (confirm == id) { B(br, "Confirm dismissal", () => { g.Fire(id); Save(g); confirm = ""; }, "btn--danger btn--small"); B(br, "Keep", () => confirm = "", "btn--small"); }
    else B(br, "Dismiss", () => confirm = id, "btn--small");
   }
   Head(body, "ic_sparkles", "Applicants");
   foreach (var e in g.S.cand.ToArray()) {
    var c = Card(body); var r = Row(c); Avatar(r, e.look.name.Substring(0, 1), Hex(D.Roles[e.role].color)); var info = E(r, "grow");
    L(info, e.look.name + " · " + D.SkillNames[e.skill] + " " + D.Roles[e.role].name, "p"); L(info, D.Roles[e.role].desc(e.skill), "dim");
    L(info, "Hire " + D.Money(Game.HireCostOf(e)) + " · salary " + D.Money(Game.SalaryOf(e)) + D.Per, "dim");
    var why = Reason(g, e); if (why != null) L(c, why, "dim warn");
    var id = e.id; var b = B(c, "Hire " + e.look.name, () => { if (Reason(g, e) == null && g.Hire(id)) Save(g); }, "btn--pri btn--small"); b.SetEnabled(why == null);
   }
  }
 }

 // ======================================================================== Office (S19: Room Builder entry, inventory, stations, bonuses)
 public class OfficeApp : OSApp {
  public override string Id => "office"; public override string Title => Loc.T("Office", "Ofis"); public override string Icon => "ic_armchair"; public override Color Color => Hex("D9973A");
  public override string Subtitle => Loc.T("Arrange furniture, workstations and your inventory.", "Eşyaları, çalışma istasyonlarını ve envanterini düzenle.");
  public override float Width => 560;
  FurniturePanel F => Host.Furniture;
  public override string Signature(Game g) => Host.Inspect + "|" + string.Join(",", g.S.placed3d.Select(p => p.uid + p.cx + p.cz + p.rot)) + "|" + string.Join(",", g.S.stored3d.Select(p => p.uid)) + "|" + g.S.staff.Count
    + "|" + g.S.stage + "|" + g.S.room.nx + "x" + g.S.room.ny + "|" + Loc.TR;
  public override string Side(Game g) => D.Stages[g.S.stage].name;
  public override void Build(VisualElement body, Game g) {
   var top = Card(body, true); var tr = Row(top); var tl = L(tr, Loc.T("Room Builder", "Oda Düzenleyici"), "h2 grow");
   Cta(tr, "ic_wrench", Loc.T("Edit Room", "Odayı Düzenle"), () => { Os.Close(Id); Host.BeginEdit(); }, "ifb ifb--primary");
   L(top, Loc.T("Move, rotate, store, style and sell. Nothing is saved until you press Done; Cancel restores the room. Tip: long-press the room.", "Taşı, döndür, depola, stil değiştir, sat. Bitti'ye basana kadar hiçbir şey kaydedilmez; İptal odayı geri yükler. İpucu: odaya uzun bas."), "dim");
   // ---- inspected piece (tap in the room)
   var ip = Host.Inspect != null ? g.PlacedByUid(Host.Inspect) : null;
   if (ip != null) {
    var f = Furn3D.Get(ip.id); var d = D.DecorItem(f.decor); var c = Card(body); var r = Row(c); FounderOS.Ico(r, ShopCat.Icons[ShopCat.Of(f)], "app-head-ico"); L(r, f.Name, "h2 grow");
    L(c, Loc.Layer(f.layer) + " · " + ShopCat.SizeM(f, true).ToString("0.#", FounderOS.Inv) + " × " + ShopCat.SizeM(f, false).ToString("0.#", FounderOS.Inv) + " m" + (d == null || d.effect == Fx.None ? "" : " · " + D.EffectLabel(d.effect, d.value)), "dim");
    var rr = Row(c); B(rr, Loc.T("Edit in Room Builder", "Oda Düzenleyici'de aç"), () => { Os.Close(Id); Host.BeginEdit(); F.Select(ip.uid); }, "btn--small btn--pri"); B(rr, Loc.T("Close", "Kapat"), () => Host.Inspect = null, "btn--small");
   }
   // ---- workstations (§09)
   var st = Stations.Find(g.S.placed3d); int ok = st.Count(x => x.Ok); var map = g.StationMap; int waiting = g.S.staff.Count(e => !map.ContainsKey(e.id));
   Head(body, "ic_monitor", Loc.T("Workstations", "Çalışma İstasyonları"));
   var sc = Card(body); L(sc, ok + " " + Loc.T("ready (desk + chair + PC)", "hazır (masa + sandalye + bilgisayar)") + " · " + g.S.staff.Count + " " + Loc.T("employees", "çalışan"), "p");
   if (waiting > 0) L(sc, waiting + " " + Loc.T("employee(s) wait for a desk and work at 50% from a laptop. Buy a desk, chair and PC in the Store.", "çalışan masa bekliyor ve dizüstüyle %50 hızda çalışıyor. Mağaza'dan masa, sandalye ve bilgisayar al."), "warn");
   foreach (var x in st.Where(x => !x.Ok)) L(sc, "• " + Furn3D.Get(x.desk.id).Name + ": " + (x.seat == null ? Loc.T("needs a chair in front", "önüne sandalye gerekiyor") : Loc.T("needs a PC on the desk", "üstüne bilgisayar gerekiyor")), "dim");
   // ---- bonuses: only placed pieces count, with caps (§09)
   Head(body, "ic_zap", Loc.T("Room bonuses", "Oda bonusları"));
   var bc = Card(body);
   foreach (var e in new[] { Fx.Speed, Fx.Xp, Fx.Payout }) { float v = Furn3D.DecorBonus(g.S, e), cap = Furn3D.Cap(e); var r = Row(bc); L(r, D.EffectLabel(e, v), "p grow"); L(r, Loc.T("cap ", "sınır ") + Mathf.RoundToInt(cap * 100) + "%", v >= cap - 1e-4f ? "warn" : "dim"); }
   L(bc, Loc.T("Copies of the same item count less (100%, 50%, 25%…). Stored items give nothing.", "Aynı eşyanın kopyaları daha az sayılır (%100, %50, %25…). Depodakiler bonus vermez."), "dim");
   // ---- inventory
   var groups = g.S.stored3d.GroupBy(p => p.id).ToList();
   Head(body, "ic_box", Loc.T("Inventory", "Envanter") + " (" + g.S.stored3d.Count + ")");
   if (groups.Count == 0) L(body, Loc.T("Empty. Pieces you buy or store wait here.", "Boş. Satın aldığın ya da depoladığın eşyalar burada bekler."), "dim");
   foreach (var gr in groups) {
    var f = Furn3D.Get(gr.Key); var c = Card(body); var r = Row(c); L(r, f.Name + (gr.Count() > 1 ? "  ×" + gr.Count() : ""), "p grow");
    var uid = gr.First().uid; B(r, Loc.T("Place", "Yerleştir"), () => { Os.Close(Id); Host.BeginEdit(); F.BeginInventory(g, uid); }, "btn--small btn--pri");
   }
   var ex = Card(body); var exr = Row(ex); var ext = L(exr, Loc.T("Need more space?", "Daha fazla alan mı lazım?"), "p grow"); FounderOS.Bold(ext); B(exr, Loc.T("Open Expansion", "Genişleme"), () => Os.Open("expansion"), "btn--small btn--pri");
   L(ex, Loc.T("Room size: ", "Oda boyutu: ") + g.S.room.nx + " × " + g.S.room.ny + " m · " + D.Stages[g.S.stage].name, "dim");
  }
 }

 // ======================================================================== Shop v2 (S12): categories, quality tiers, next-tier locks, featured / detail panel
 public class ShopApp : OSApp {
  public override string Id => "shop"; public override string Title => "Store"; public override string Icon => "ic_shopping-cart"; public override Color Color => Hex("D96C3A");
  public override string Subtitle => "Furniture and gear that make your studio better."; public override float Width => 860;
  static readonly Color[] TierCol = { Hex("94A3B8"), Hex("22C55E"), Hex("8B5CF6"), Hex("F59E0B") };
  int cat = -1, quality = -1, sort; string sel, search = ""; bool narrow;
  public override string Signature(Game g) => cat + "|" + quality + "|" + sort + "|" + search + "|" + sel + "|" + narrow + "|" + string.Join(",", Furn3D.Shop.Select(f => g.CannotBuy3D(f) ?? "ok")) + "|" + g.S.stage + "|" + g.S.placed3d.Count + "|" + g.S.stored3d.Count + "|" + Loc.TR;
  static DecorDef Dd(FurnDef f) => D.DecorItem(f.decor);
  public override void Build(VisualElement body, Game g) {
   var all = Furn3D.Shop.ToList(); var forSale = all; // S19: several copies of an item are allowed (each is its own instance)
   var locked = forSale.Where(f => !ShopCat.Unlocked(g, Dd(f))).ToList();
   int nextRank = locked.Count > 0 ? locked.Min(f => ShopCat.Rank(Dd(f))) : int.MaxValue;
   var root = E(body, "shop2" + (narrow ? " shop2--narrow" : ""));
   root.RegisterCallback<GeometryChangedEvent>(e => { bool n = e.newRect.width < 620; if (n != narrow) { narrow = n; root.EnableInClassList("shop2--narrow", n); } });
   // ---- left menu: All + categories that have something (the others arrive with new furniture packs)
   var side = E(root, "shop-side");
   SideItem(side, -1, "ic_layout-grid", Loc.T("All", "Tümü"), forSale.Count);
   for (int c = 0; c < ShopCat.Names.Length; c++) { int cc = c; int n = forSale.Count(f => ShopCat.Of(f) == cc); if (n > 0 || all.Any(f => ShopCat.Of(f) == cc)) SideItem(side, c, ShopCat.Icons[c], Loc.Cat(c), n); }
   var main = E(root, "shop-main");
   var inCat = forSale.Where(f => (cat < 0 || ShopCat.Of(f) == cat) && (search.Length == 0 || f.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
   // ---- search + sort (§08)
   var tools = E(main, "shop-tools"); var sf = new TextField { value = search }; sf.AddToClassList("field"); sf.AddToClassList("shop-search"); sf.textEdition.placeholder = Loc.T("Search furniture…", "Eşya ara…"); sf.textEdition.hidePlaceholderOnFocus = true;
   sf.RegisterCallback<FocusOutEvent>(_ => search = sf.value.Trim()); sf.RegisterCallback<KeyDownEvent>(e => { if (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter) search = sf.value.Trim(); }); tools.Add(sf);
   string[] sorts = { Loc.T("Best", "Önerilen"), Loc.T("Price ↑", "Fiyat ↑"), Loc.T("Price ↓", "Fiyat ↓"), Loc.T("Level", "Seviye") };
   for (int k = 0; k < sorts.Length; k++) { int kk = k; var ch = L(tools, sorts[k], "shop-chip" + (sort == k ? " shop-chip--on" : "")); ch.AddManipulator(new Clickable(() => sort = kk)); }
   if (search.Length > 0) { var cl = L(tools, "✕ " + search, "shop-chip shop-chip--on"); cl.AddManipulator(new Clickable(() => search = "")); }
   // ---- quality filter
   var chips = E(main, "shop-chips");
   Chip(chips, -1, Loc.T("All quality", "Tüm kaliteler"), null);
   string[] ranges = { "1-3", "4-6", "7-9", "10" };
   for (int t = 0; t < 4; t++) { int tt = t; if (inCat.Any(f => ShopCat.Tier(ShopCat.Stars(Dd(f))) == tt)) Chip(chips, t, ranges[t] + " " + Loc.Tier(t), TierCol[t]); }
   var shown = inCat.Where(f => quality < 0 || ShopCat.Tier(ShopCat.Stars(Dd(f))) == quality).ToList();
   // ---- featured / selected
   var pick = shown.FirstOrDefault(f => f.id == sel) ?? forSale.FirstOrDefault(f => f.id == sel);
   bool featured = pick == null;
   if (pick == null) pick = forSale.Where(f => ShopCat.Unlocked(g, Dd(f))).OrderByDescending(f => Dd(f).lvl).ThenByDescending(f => Dd(f).price).FirstOrDefault();
   if (pick != null) Hero(main, g, pick, featured, nextRank);
   // ---- cards
   var grid = E(main, "shop-grid2");
   IEnumerable<FurnDef> ord = shown.OrderBy(f => ShopCat.Unlocked(g, Dd(f)) ? 0 : 1);
   ord = sort == 1 ? ((IOrderedEnumerable<FurnDef>)ord).ThenBy(f => Dd(f).price) : sort == 2 ? ((IOrderedEnumerable<FurnDef>)ord).ThenByDescending(f => Dd(f).price) : sort == 3 ? ((IOrderedEnumerable<FurnDef>)ord).ThenBy(f => Dd(f).lvl).ThenBy(f => Dd(f).price) : ((IOrderedEnumerable<FurnDef>)ord).ThenBy(f => ShopCat.Rank(Dd(f))).ThenBy(f => Dd(f).price);
   foreach (var f in ord) CardFor(grid, g, f, nextRank);
   if (shown.Count == 0) L(main, Loc.T("Nothing here with this filter.", "Bu filtreyle bir şey yok."), "dim");
   int owned = g.S.placed3d.Count + g.S.stored3d.Count; L(main, owned + " " + Loc.T("pieces owned · ", "eşyan var · ") + g.S.stored3d.Count + " " + Loc.T("in inventory (Office → Inventory)", "envanterde (Ofis → Envanter)"), "dim");
  }
  void SideItem(VisualElement side, int c, string icon, string name, int n) {
   var it = E(side, "shop-side-item" + (cat == c ? " shop-side-item--on" : "")); it.tooltip = name;
   FounderOS.Ico(it, icon, "shop-side-ico"); var l = L(it, name, "shop-side-name"); if (cat == c) FounderOS.Bold(l); L(it, n.ToString(), "shop-side-count");
   it.AddManipulator(new Clickable(() => { cat = c; quality = -1; sel = null; }));
  }
  void Chip(VisualElement p, int t, string text, Color? col) {
   var ch = L(p, text, "shop-chip" + (quality == t ? " shop-chip--on" : "")); if (col.HasValue && quality == t) ch.style.backgroundColor = col.Value;
   ch.AddManipulator(new Clickable(() => { quality = t; sel = null; }));
  }
  static void Stars(VisualElement p, int n, Color c) {
   var r = E(p, "shop-stars"); for (int i = 0; i < 10; i++) FounderOS.Ico(r, "ic_star", "shop-star" + (i < n ? "" : " shop-star--off"), i < n ? c : (Color?)new Color(1, 1, 1, .18f));
  }
  static VisualElement Thumb(VisualElement p, FurnDef f, int tier, bool big) {
   var th = E(p, big ? "shop-thumb shop-thumb--big" : "shop-thumb"); var c = TierCol[tier]; th.style.backgroundColor = new Color(c.r, c.g, c.b, .22f); th.style.borderTopColor = th.style.borderBottomColor = th.style.borderLeftColor = th.style.borderRightColor = new Color(c.r, c.g, c.b, .7f);
   FounderOS.Ico(th, ShopCat.Icons[ShopCat.Of(f)], "shop-thumb-ico", Color.white); return th;
  }
  void Hero(VisualElement main, Game g, FurnDef f, bool featured, int nextRank) {
   var d = Dd(f); int st = ShopCat.Stars(d), tier = ShopCat.Tier(st); bool open = ShopCat.Unlocked(g, d), next = !open && ShopCat.Rank(d) <= nextRank;
   var h = E(main, "shop-hero"); var top = Row(h); Thumb(top, f, tier, true);
   var info = E(top, "grow"); var tag = L(info, featured ? Loc.T("FEATURED · BEST YOU CAN GET", "ÖNE ÇIKAN · ALABİLECEĞİN EN İYİSİ") : Loc.T("SELECTED", "SEÇİLİ"), "shop-hero-tag"); FounderOS.Bold(tag);
   var nm = L(info, open || next ? d.name : "???", "shop-hero-name"); FounderOS.Black(nm);
   var tr = L(info, Loc.Tier(tier) + " · " + Loc.Cat(ShopCat.Of(f)) + " · " + Loc.Layer(f.layer), "shop-tier"); tr.style.color = TierCol[tier]; FounderOS.Bold(tr);
   Stars(info, st, TierCol[tier]);
   var boxes = Row(h); boxes.AddToClassList("shop-boxes");
   bool known = open || next;
   Box(boxes, Loc.T("Bonus", "Bonus"), !known ? "???" : d.effect == Fx.None ? Loc.T("Decor only", "Sadece dekor") : D.EffectLabel(d.effect, d.value), known && d.effect != Fx.None);
   Box(boxes, Loc.T("Quality", "Kalite"), st + " / 10", false);
   Box(boxes, Loc.T("Footprint", "Kapladığı alan"), f.w + "×" + f.d + " (" + ShopCat.SizeM(f, true).ToString("0.#", FounderOS.Inv) + " × " + ShopCat.SizeM(f, false).ToString("0.#", FounderOS.Inv) + " m)", false);
   Box(boxes, Loc.T("Owned", "Sahip olunan"), g.Owned(f).ToString(), false);
   if (known && (f.desk || f.seat || f.pc || f.role.Length > 0)) L(h, f.desk ? Loc.T("Workstation desk: with a chair in front and a PC on top it seats one employee.", "İstasyon masası: önünde sandalye, üstünde bilgisayar varsa bir çalışan oturur.") : f.seat ? Loc.T("Workstation chair: put it in front of a desk.", "İstasyon sandalyesi: bir masanın önüne koy.") : f.pc ? Loc.T("Goes on a desk: completes a workstation.", "Masaya konur: istasyonu tamamlar.") : Loc.T("Room role: ", "Oda rolü: ") + f.role, "dim");
   var br = Row(h); br.AddToClassList("shop-hero-buy");
   if (open) {
    var why = g.CannotBuy3D(f); var pr = L(br, D.Money(d.price), "shop-price grow"); FounderOS.Black(pr);
    B(br, Loc.T("Preview in room", "Odada önizle"), () => Preview(g, f), "ifb ifb--secondary");
    var inv = B(br, Loc.T("Buy to inventory", "Envantere al"), () => BuyToInventory(g, f), "ifb ifb--secondary"); inv.SetEnabled(why == null);
    var b = B(br, Loc.T("Buy & place", "Al ve yerleştir"), () => Preview(g, f), "ifb ifb--primary"); b.SetEnabled(why == null); if (why != null) L(h, Loc.Why(why), "dim warn");
   } else { FounderOS.Ico(br, "ic_lock", "shop-lock-ico"); L(br, next ? Loc.T("Unlocks at ", "Kilit açılır: ") + ShopCat.Req(d) : Loc.T("Unlocks later. Keep growing!", "Daha sonra açılır. Büyümeye devam!"), "dim grow"); }
  }
  static void Box(VisualElement p, string k, string v, bool good) { var b = E(p, "shop-box"); L(b, k, "shop-box-k"); var l = L(b, v, "shop-box-v" + (good ? " good" : "")); FounderOS.Bold(l); }
  void CardFor(VisualElement grid, Game g, FurnDef f, int nextRank) {
   var d = Dd(f); int st = ShopCat.Stars(d), tier = ShopCat.Tier(st); bool open = ShopCat.Unlocked(g, d), next = !open && ShopCat.Rank(d) <= nextRank;
   var c = E(grid, "shop-card2" + (sel == f.id ? " shop-card2--sel" : "") + (open ? "" : " shop-card2--locked"));
   Thumb(c, f, open || next ? tier : 0, false);
   if (!open && !next) { var q = L(c, "???", "shop-card-name"); FounderOS.Black(q); L(c, Loc.T("Unlocks later", "Daha sonra açılır"), "dim"); return; }
   var n = L(c, d.name, "shop-card-name"); FounderOS.Bold(n); Stars(c, st, TierCol[tier]);
   L(c, d.effect == Fx.None ? Loc.T("Decor only", "Sadece dekor") : D.EffectLabel(d.effect, d.value), d.effect == Fx.None ? "shop-card-fx dim" : "shop-card-fx good");
   int own = g.Owned(f); L(c, f.w + "×" + f.d + " · " + Loc.Layer(f.layer) + (own > 0 ? " · " + Loc.T("owned ", "sende ") + own : ""), "shop-card-meta dim");
   var br = Row(c); br.AddToClassList("shop-card-bottom");
   if (open) { var pr = L(br, D.Money(d.price), "shop-price grow"); FounderOS.Black(pr); var b = B(br, Loc.T("Buy", "Satın al"), () => Preview(g, f), "ifb ifb--primary ifb--small"); b.SetEnabled(g.CannotBuy3D(f) == null); }
   else { FounderOS.Ico(br, "ic_lock", "shop-lock-ico"); var rq = L(br, ShopCat.Req(d), "shop-req grow"); FounderOS.Bold(rq); }
   c.AddManipulator(new Clickable(() => sel = f.id));
  }
  /// <summary>Free preview in the room (ghost with footprint); paying happens only on Place (§08 flow).</summary>
  void Preview(Game g, FurnDef f) { Os.Close(Id); Host.BeginEdit(); Host.Furniture.BeginPreview(g, f); }
  /// <summary>Buys one instance straight into the inventory (idempotent operation id).</summary>
  void BuyToInventory(Game g, FurnDef f) { var uid = g.Buy(f, Guid.NewGuid().ToString("N")); if (uid != null) { Save(g); Sfx.Coin(); Os.Toast(f.Name + Loc.T(" added to your inventory.", " envantere eklendi.")); } else Os.Toast(Loc.Why(g.S.lastMessage)); }
 }

 // ======================================================================== Research = Idea Notebook (plan: curiosity loop; genre + topic fit is hidden until tried)
 public class ResearchApp : OSApp {
  public override bool InDock => false; // S19: lives in the "More" sheet
  public override string Id => "research"; public override string Title => "Research"; public override string Icon => "ic_flask-conical"; public override Color Color => Hex("7A9E4F");
  public override string Subtitle => "Idea Notebook: what you learned from every game."; public override float Width => 760;
  public override string Signature(Game g) => g.S.projects.Count(p => p.isPublished) + "|" + g.S.level + "|" + g.S.notes.Count;
  public override void Build(VisualElement body, Game g) {
   var tried = new Dictionary<(int, int), float>();
   foreach (var p in g.S.projects.Where(x => x.isPublished)) { var k = (p.genreId, p.topicId); tried[k] = Mathf.Max(tried.TryGetValue(k, out var v) ? v : 0, p.review); }
   L(body, "Every genre + topic you ship is noted here. Some combos just click.", "p");
   L(body, tried.Count + " / " + (D.Genres.Length * D.Topics.Length) + " combos discovered", "dim");
   var table = E(body, "nb-table"); var hr = E(table, "nb-row"); E(hr, "nb-head nb-corner");
   foreach (var t in D.Topics) { var l = L(hr, t.name, "nb-head"); FounderOS.Bold(l); }
   for (int gi = 0; gi < D.Genres.Length; gi++) {
    var r = E(table, "nb-row"); var gl = L(r, D.Genres[gi].name, "nb-head nb-genre"); FounderOS.Bold(gl);
    for (int ti = 0; ti < D.Topics.Length; ti++) {
     bool locked = g.S.level < D.Genres[gi].minLevel || g.S.level < D.Topics[ti].minLevel;
     if (tried.TryGetValue((gi, ti), out var best)) { int fit = D.Fit[gi, ti]; var (w, cls) = fit >= 85 ? ("Great", "nb--great") : fit >= 70 ? ("Good", "nb--good") : fit >= 55 ? ("OK", "nb--ok") : ("Poor", "nb--poor"); var c = L(r, w + "\n" + (best / 10).ToString("0.0", FounderOS.Inv), "nb-cell " + cls); FounderOS.Bold(c); }
     else L(r, locked ? "" : "?", locked ? "nb-cell nb--locked" : "nb-cell");
    }
   }
   L(body, "Fit only counts toward Design. Graphics, Audio and Market come from your gear, team and platform.", "dim");
   // S10b: what each genre's players liked, learned from the focus calls of released games
   Head(body, "ic_lightbulb", "Genre tastes");
   if (g.S.notes.Count == 0) { L(body, "Each phase of development asks where the love goes. Ship a game and you'll learn what its players liked.", "dim"); return; }
   for (int gi = 0; gi < D.Genres.Length; gi++) {
    var mine = g.S.notes.Where(n => n.StartsWith(gi + ":")).ToList(); if (mine.Count == 0) continue;
    var r = E(body, "taste-row"); var gl = L(r, D.Genres[gi].name, "taste-genre"); FounderOS.Bold(gl);
    foreach (var n in mine.OrderBy(x => x)) {
     var parts = n.Split(':'); int ph = int.Parse(parts[1], FounderOS.Inv), o = int.Parse(parts[2], FounderOS.Inv), t = int.Parse(parts[3], FounderOS.Inv);
     var chip = L(r, Flavor.Focuses[ph][o].name + (t > 0 ? " · loved" : t < 0 ? " · meh" : " · fine"), t > 0 ? "focus-note focus-note--good" : t < 0 ? "focus-note focus-note--bad" : "focus-note"); FounderOS.Bold(chip);
    }
   }
  }
 }

 // ======================================================================== Bank
 public class BankApp : OSApp {
  public override string Id => "bank"; public override string Title => "Finance"; public override string Icon => "ic_chart-column"; public override Color Color => Hex("5E9C5A");
  public override string Subtitle => "Income, costs, profit and sales."; public override float Width => 580;
  public override string Signature(Game g) => g.S.projects.Count(p => p.isPublished) + "|" + g.S.staff.Count + "|" + g.S.stage;
  static readonly List<float> history = new List<float>(); static float sampledAt = -99;
  public override void Build(VisualElement body, Game g) {
   var hero = E(body, "fin-hero"); var hl = E(hero, "fin-hero-col"); L(hl, "CASH", "kicker"); var cash = L(hl, "", "fin-cash"); FounderOS.Black(cash); Bind(cash, () => D.Money(g.S.cash));
   var profit = L(hl, "", "fin-profit"); FounderOS.Bold(profit);
   Bind(profit, () => { double n = FounderOS.IncomePerMinute(g) - FounderOS.CostPerMinute(g); return (n >= 0 ? "▲ +" : "▼ −") + D.Money(Math.Abs(n)) + " / min profit"; });
   Binders.Add(() => { double n = FounderOS.IncomePerMinute(g) - FounderOS.CostPerMinute(g); profit.EnableInClassList("good", n >= 0); profit.EnableInClassList("bad", n < 0); });
   var chartBox = E(hero, "fin-chart"); var spark = new Spark(); spark.AddToClassList("fin-spark"); chartBox.Add(spark); L(chartBox, "cash, last few minutes", "fin-chart-label");
   foreach (var v in history) spark.Push(v);
   Binders.Add(() => { if (Time.unscaledTime - sampledAt < 3) return; sampledAt = Time.unscaledTime; float c = (float)g.S.cash; history.Add(c); if (history.Count > 60) history.RemoveAt(0); spark.Push(c); });
   var grid = E(body, "stat-grid");
   void Tile(string label, Func<string> v, string cls = "") { var t = E(grid, "stat-tile " + cls); L(t, label, "kicker"); var l = L(t, "", "stat-value"); FounderOS.Black(l); Bind(l, v); }
   Tile("Income / min", () => "+" + D.Money(FounderOS.IncomePerMinute(g)), "stat-tile--good");
   Tile("Costs / min", () => "−" + D.Money(FounderOS.CostPerMinute(g)), "stat-tile--bad");
   Tile("Game revenue", () => D.Money(g.S.gameRevenue));
   Tile("Lifetime earned", () => D.Money(g.S.lifetimeEarned));
   Tile("Salaries / min", () => D.Money(g.S.staff.Sum(Game.SalaryOf) * 60.0 / D.DaySeconds));
   Tile("Rent / min", () => D.Money(D.Stages[g.S.stage].rent * 60.0 / D.DaySeconds));
   var pub = g.S.projects.Where(p => p.isPublished).OrderByDescending(p => p.totalRevenue).Take(6).ToList();
   Head(body, "ic_trophy", "Sales by game");
   if (pub.Count == 0) { L(body, "Publish a game to see its sales here.", "dim"); return; }
   double max = Math.Max(1, pub.Max(x => x.totalRevenue));
   foreach (var p in pub) {
    var r = E(body, "fin-row"); var cov = L(r, p.gameName.Substring(0, 1).ToUpperInvariant(), "fin-cover"); cov.style.backgroundColor = IdeApp.CoverColor(p.genreId); FounderOS.Black(cov);
    var col = E(r, "fin-col"); var top = Row(col); var n = L(top, p.gameName, "p grow"); FounderOS.Bold(n); var v = L(top, "", "mono"); Bind(v, () => D.Money(p.totalRevenue));
    var pp = p; Bar(col, () => (float)(pp.totalRevenue / max), IdeApp.CoverColor(p.genreId));
    var sub = L(col, "", "dim"); Bind(sub, () => "Score " + Score(pp) + " · " + (pp.salesRate > 0 ? "selling " + D.Money(pp.salesRate * Calc.Net(pp) * 60) + " / min" : "sales ended") + (pp.award ? " · GOTY" : ""));
   }
  }
 }

 // ======================================================================== Goals (S17): main goals, company level, achievements
 public class GoalsApp : OSApp {
  public override string Id => "goals"; public override string Title => "Goals"; public override string Icon => "ic_target"; public override Color Color => Hex("C9A227");
  public override string Subtitle => "Missions, achievements and company targets."; public override float Width => 620;
  public override string Signature(Game g) => (g.S.achv?.Count ?? 0) + "|" + GoalsPanel.All.Count(x => x.cur(g.S) >= x.target) + "|" + g.S.companyLevel;
  public override int Badge(Game g) => 0;
  public override void Build(VisualElement body, Game g) {
   var s = g.S; int done = GoalsPanel.All.Count(x => x.cur(s) >= x.target), got = s.achv?.Count ?? 0;
   var sum = E(body, "goal-sum");
   void Big(string k, string v, string sub) { var c = E(sum, "goal-sum-tile"); L(c, k, "kicker"); var l = L(c, v, "stat-value"); FounderOS.Black(l); L(c, sub, "dim"); }
   Big("MISSIONS", done + " / " + GoalsPanel.All.Length, "main goals done"); Big("ACHIEVEMENTS", got + " / " + Game.Achievements.Length, "+50 XP each"); Big("COMPANY", "Lv. " + s.companyLevel, Game.NextGoal(s.companyLevel));
   Head(body, "ic_target", "Missions");
   foreach (var x in GoalsPanel.All) {
    bool ok = x.cur(s) >= x.target; var r = E(body, ok ? "mission mission--done" : "mission"); var box = E(r, "mission-box"); if (ok) FounderOS.Ico(box, "ic_check", "mission-check");
    var col = E(r, "fin-col"); var top = Row(col); var t = L(top, x.text, "p grow"); FounderOS.Bold(t); var xx = x; var n = L(top, "", "mono"); Bind(n, () => GoalsPanel.Fmt(xx, Math.Min(xx.cur(s), xx.target)) + " / " + GoalsPanel.Fmt(xx, xx.target));
    if (!ok && x.target > 1) Bar(col, () => (float)(xx.cur(s) / xx.target), Hex("EAB308"));
   }
   Head(body, "ic_trophy", "Achievements");
   var shelf = E(body, "achv-grid");
   foreach (var a in Game.Achievements) {
    bool on = s.achv != null && s.achv.Contains(a.id); var t = E(shelf, on ? "achv achv--on" : "achv"); t.tooltip = a.desc;
    var ic = E(t, "achv-badge"); FounderOS.Ico(ic, on ? "ic_trophy" : "ic_lock", "achv-ico");
    var col = E(t, "achv-col"); var n = L(col, a.name, "achv-name"); FounderOS.Bold(n); L(col, a.desc, "achv-desc");
   }
  }
 }

 // ======================================================================== Marketing (S17): campaigns, trailer hype, the current trend
 public class MarketingApp : OSApp {
  public override bool InDock => false; // S19: lives in the "More" sheet
  public override string Id => "marketing"; public override string Title => "Marketing"; public override string Icon => "ic_megaphone"; public override Color Color => Hex("C0504D");
  public override string Subtitle => "Ads, fans and campaigns."; public override float Width => 600;
  public override string Signature(Game g) => g.S.day + "|" + g.S.level + "|" + string.Join(",", Game.Campaigns.Select(c => g.CannotRun(c) ?? "ok")) + "|" + g.S.trendGenre + g.S.trendTopic;
  public override void Build(VisualElement body, Game g) {
   var s = g.S;
   var hero = E(body, "mkt-hero");
   void Stat(string k, Func<string> v) { var c = E(hero, "mkt-stat"); L(c, k, "kicker"); var l = L(c, "", "stat-value"); FounderOS.Black(l); Bind(l, v); }
   Stat("FANS", () => FounderOS.Num(s.fans)); Stat("SALES BOOST", () => s.boostLeft > 0 ? "2x · " + Mathf.CeilToInt(s.boostLeft) + " s" : "off");
   Stat("NEXT LAUNCH", () => { var p = s.projects.LastOrDefault(x => !x.isPublished); return p != null && s.trailerFor == p.projectId ? "+25% trailer" : "no trailer"; });
   if (s.trendGenre >= 0) {
    var tr = E(body, "trend"); FounderOS.Ico(tr, "ic_zap", "trend-ico"); var tt = L(tr, "Trending now: " + D.Genres[s.trendGenre].name + " · " + D.Topics[s.trendTopic].name + ". Games on trend sell up to +60%.", "trend-text"); FounderOS.Bold(tt);
   }
   Head(body, "ic_megaphone", "Campaigns");
   foreach (var c in Game.Campaigns) {
    var why = g.CannotRun(c); bool locked = s.level < c.minLevel;
    var card = E(body, locked ? "camp camp--locked" : "camp"); var ic = E(card, "camp-ico"); FounderOS.Ico(ic, locked ? "ic_lock" : c.icon, "camp-ico-img");
    var col = E(card, "fin-col"); var n = L(col, c.name, "camp-name"); FounderOS.Bold(n); L(col, c.desc, "dim");
    if (why != null) L(col, why, "dim warn");
    var right = E(card, "camp-right"); var price = L(right, D.Money(g.CampaignCost(c)), "camp-price"); FounderOS.Black(price);
    var cc = c; var b = B(right, "Launch", () => { if (g.RunCampaign(cc)) { Save(g); Sfx.Success(); } }, "btn--pri btn--small"); b.SetEnabled(why == null);
   }
   L(body, "Tip: offers in your Inbox (streamers, IndieCon) are free marketing too.", "dim");
  }
 }

 // ======================================================================== Expansion (S17): bigger rooms and bigger offices
 public class ExpansionApp : OSApp {
  public override bool InDock => false; // S19: lives in the "More" sheet
  public override string Id => "expansion"; public override string Title => "Expansion"; public override string Icon => "ic_building-2"; public override Color Color => Hex("4A90A4");
  public override string Subtitle => "Grow your room, then move to bigger offices."; public override float Width => 600;
  public override string Signature(Game g) => g.S.stage + "|" + (g.CannotMove() ?? "ok") + "|" + g.S.room.nx + "x" + g.S.room.ny + (g.S.room.building ? "b" + g.S.room.bdir : "") + "|" + (g.CannotExpand() ?? "ok") + "|" + g.RewardsLeft + "|" + g.S.level;
  public override string Side(Game g) => D.Stages[g.S.stage].name;
  public override void Build(VisualElement body, Game g) {
   Head(body, "ic_building-2", "Company headquarters");
   var road = E(body, "hq-road");
   for (int i = 0; i < D.Stages.Length; i++) {
    var st = D.Stages[i]; bool cur = i == g.S.stage, past = i < g.S.stage, next = i == g.S.stage + 1;
    var c = E(road, "hq" + (cur ? " hq--cur" : past ? " hq--past" : next ? " hq--next" : " hq--locked"));
    var num = L(c, past ? "✓" : (i + 1).ToString(), "hq-num"); FounderOS.Black(num);
    var col = E(c, "fin-col"); var n = L(col, st.name + (cur ? "  ·  you are here" : ""), "camp-name"); FounderOS.Bold(n);
    L(col, st.desc + (st.rent > 0 ? " Rent " + D.Money(st.rent) + D.Per + "." : "") + " " + D.StaffCap[Mathf.Min(i, D.StaffCap.Length - 1)] + (D.StaffCap[Mathf.Min(i, D.StaffCap.Length - 1)] == 1 ? " seat." : " seats."), "dim");
    if (next) {
     // S19 §11 move preview: what changes, what it costs, what happens to the furniture
     int capNow = D.StaffCap[Mathf.Min(g.S.stage, D.StaffCap.Length - 1)], capNew = D.StaffCap[Mathf.Min(i, D.StaffCap.Length - 1)];
     var pv = E(col, "card"); L(pv, Loc.T("Move preview", "Taşınma önizlemesi"), "h2");
     L(pv, Loc.T("Team seats: ", "Ekip koltuğu: ") + capNow + " → " + capNew + "  ·  " + Loc.T("cost ", "maliyet ") + D.Money(st.moveCost) + (st.rent > 0 ? "  ·  " + Loc.T("rent ", "kira ") + D.Money(st.rent) + D.Per : ""), "p");
     L(pv, Loc.T("All ", "Tüm ") + Furn3D.Owned(g.S).Count() + Loc.T(" pieces come with you. Anything that no longer fits waits in your inventory; nothing is sold or lost.", " eşyan seninle gelir. Sığmayanlar envanterde bekler; hiçbir şey satılmaz ya da kaybolmaz."), "dim");
     var why = g.CannotMove(); if (why != null) L(col, why, "dim warn");
     var r = Row(col); var b = B(r, "Move here · " + D.Money(st.moveCost), () => { if (g.MoveOffice()) { Save(g); Sfx.Success(); } }, "btn--pri btn--small"); b.SetEnabled(why == null);
     L(r, "Founder Lv " + st.minLevel, "dim");
    }
   }
   RoomSize(body, g);
  }
  // S12: grow the room one metre at a time (right wall, then back wall). Construction runs in game time; the window, garden and props move with the wall.
  void RoomSize(VisualElement body, Game g) {
   var rm = g.S.room; Head(body, "ic_layout-grid", "Room size: " + rm.nx + " × " + rm.ny + " m");
   var steps = E(body, "exp-steps"); for (int i = 0; i < D.ExpandSteps; i++) E(steps, "exp-step" + (i < g.ExpandIndex ? " exp-step--done" : i == g.ExpandIndex && rm.building ? " exp-step--now" : ""));
   if (rm.building) {
    var c = Card(body, true); var t = L(c, "Construction: the " + (rm.bdir == "x" ? "right" : "back") + " wall is moving out 1 m", "p"); FounderOS.Bold(t);
    Bar(c, () => 1 - g.BuildLeft / Mathf.Max(1f, g.S.room.btotal), Hex("F59E0B"), "bar bar--big");
    var left = L(c, "", "dim"); Bind(left, () => D.FmtDur(g.BuildLeft) + " left · keep working, it builds itself");
    if (g.RewardsLeft > 0) B(c, "Finish now (daily reward, " + g.RewardsLeft + " left)", () => { if (g.GrantReward("build")) Save(g); }, "btn--small");
    return;
   }
   var n = g.NextExpand();
   if (n == null) { L(body, "Your room is at its biggest. Time to think about a bigger office.", "dim"); return; }
   var card = Card(body); var r = Row(card); var nn = L(r, "Move the " + (n.dir == "x" ? "right" : "back") + " wall out 1 m", "p grow"); FounderOS.Bold(nn); L(r, D.Money(n.price), "mono warn");
   L(card, "Step " + (n.i + 1) + " of " + D.ExpandSteps + " · Founder Lv " + n.lvl + " · builds in " + D.FmtDur(n.time) + " · room becomes " + n.nx + " × " + n.ny + " m, +1 decor slot", "dim");
   var why = g.CannotExpand(); if (why != null) L(card, why, "dim warn");
   var b = B(card, "Start construction", () => { if (g.StartExpand()) Save(g); }, "btn--pri btn--small"); b.SetEnabled(why == null);
  }
 }

 // ======================================================================== Inbox
 public class InboxApp : OSApp {
  public override string Id => "inbox"; public override string Title => "Inbox"; public override string Icon => "ic_mail"; public override Color Color => Hex("B5577A"); public override bool InDock => false;
  public override string Subtitle => "News from your company."; public override float Width => 480;
  public override string Signature(Game g) => g.S.mail.Count + "|" + g.S.mail.Count(m => !m.read) + "|" + g.S.mail.Count(m => m.state != 0) + "|" + g.S.day + "|" + Os.Log.Count / 5;
  // the badge counts letters from people, not system notices
  public override int Badge(Game g) => Os.IsOpen(Id) ? 0 : Mathf.Min(9, g.S.mail.Count(m => !m.read) + (g.OpenOffer != null ? 1 : 0));
  public override void Build(VisualElement body, Game g) {
   if (g.S.mail.Count == 0) { var w = Card(body, true); var wr = Row(w); Avatar(wr, "M", Hex("8B5CF6")); var wc = E(wr, "mail-col"); var wh = L(wc, "Mentor", "mail-from"); FounderOS.Bold(wh); L(wc, "Welcome to the garage", "mail-subject");
    L(w, "This is where people write to you: fans, critics, me. Ship your first game and the letters will start coming.", "p"); }
   foreach (var m in g.S.mail.Take(20)) {
    var c = Card(body, !m.read); var r = Row(c);
    Avatar(r, m.from.Substring(0, 1).ToUpperInvariant(), m.kind == "mentor" ? Hex("8B5CF6") : m.kind == "critic" ? Hex("F59E0B") : m.kind == "news" ? Hex("10B981") : m.kind == "offer" ? Hex("FF9F43") : Hex("EC4899"));
    var col = E(r, "mail-col"); var f = L(col, m.from, "mail-from"); FounderOS.Bold(f); var s = L(col, m.subject, "mail-subject"); FounderOS.Bold(s);
    L(r, Ago(m.at), "mono dim"); L(c, m.body, "p mail-body");
    if (!string.IsNullOrEmpty(m.offer)) {
     var or = E(c, "offer-row"); var mm = m;
     if (m.state == 0) { var y = B(or, m.yes, () => { if (g.ResolveOffer(mm, true)) { Save(g); Os.Refresh(Id); } }, "btn--pri btn--small"); BindEnabled(y, () => g.CannotTake(mm) == null); B(or, m.no, () => { if (g.ResolveOffer(mm, false)) { Save(g); Os.Refresh(Id); } }, "btn--small"); E(or, "grow"); L(or, "Expires in " + Mathf.Max(0, m.until - g.S.day + 1) + "d", "mono dim"); }
     else { var st = L(or, m.state == 1 ? "Accepted" : "Passed", m.state == 1 ? "offer-done offer-done--yes" : "offer-done"); FounderOS.Bold(st); }
    }
   }
   if (Os.Log.Count > 0) {
    Head(body, "ic_info", "Studio log");
    foreach (var (t, text) in Os.Log.AsEnumerable().Reverse().Take(12)) { var r = Row(body); L(r, text, "dim grow"); L(r, AgoLocal(t), "mono dim"); }
   }
   bool changed = false; foreach (var m in g.S.mail) if (!m.read) { m.read = true; changed = true; } if (changed) Save(g);
  }
  static string Ago(double unix) { var s = Math.Max(0, Game.NowMs / 1000 - unix); return s < 60 ? "now" : s < 3600 ? Mathf.FloorToInt((float)s / 60) + "m" : s < 86400 ? Mathf.FloorToInt((float)s / 3600) + "h" : Mathf.FloorToInt((float)s / 86400) + "d"; }
  static string AgoLocal(float t) { int s = Mathf.FloorToInt(Time.unscaledTime - t); return s < 60 ? s + "s" : (s / 60) + "m"; }
 }

 // ======================================================================== Company (company level, finances, businesses)
 public class CompanyApp : OSApp {
  public override string Id => "company"; public override string Title => "Company"; public override string Icon => "ic_building-2"; public override Color Color => Hex("7A5C8E"); public override bool InDock => false;
  public override string Subtitle => "Your company at a glance."; public override float Width => 540;
  public override string Signature(Game g) => g.S.companyLevel + "|" + g.S.unlockedSectors + "|" + g.S.stage + "|" + (g.S.achv?.Count ?? 0);
  public override void Build(VisualElement body, Game g) {
   var s = g.S;
   L(body, s.companyName, "h1"); L(body, CompanyCreator.SectorName(s.startupSector) + " · founded by " + s.look.name + " · " + D.Stages[s.stage].name, "dim");
   var grid = E(body, "stat-grid");
   void Tile(string label, Func<string> v) { var t = E(grid, "stat-tile"); L(t, label, "dim"); var l = L(t, "", "stat-value"); FounderOS.Black(l); Bind(l, v); }
   Tile("Company level", () => s.companyLevel.ToString()); Tile("Year", () => g.Year + " · day " + ((s.day - 1) % Game.YearDays + 1) + "/" + Game.YearDays); Tile("Fans", () => FounderOS.Num(s.fans));
   Tile("Income / min", () => D.Money(FounderOS.IncomePerMinute(g))); Tile("Costs / min", () => D.Money(FounderOS.CostPerMinute(g))); Tile("Team", () => s.staff.Count + " / " + g.StaffCap);
   Head(body, "ic_target", "Next company level"); L(body, Game.NextGoal(s.companyLevel), "p");
   var gb = Row(body); B(gb, "Goals & achievements", () => Os.Open("goals"), "btn--small"); B(gb, "Inbox", () => Os.Open("inbox"), "btn--small");
   Head(body, "ic_sparkles", "Businesses");
   for (int i = 0; i < D.Sectors.Length; i++) { bool on = (s.unlockedSectors & (1 << i)) != 0; var r = Row(Card(body)); FounderOS.Ico(r, on ? "ic_check" : "ic_lock", "nb-lock", on ? new Color(.29f, .87f, .5f) : new Color(.58f, .64f, .72f)); var n = L(r, D.Sectors[i].name, "p grow"); FounderOS.Bold(n); L(r, on ? (i == 0 ? "Active" : "Unlocked") : D.Sectors[i].cond, on ? "dim good" : "dim"); }
  }
 }

 // ======================================================================== Settings (gear chip)
 public class SettingsApp : OSApp {
  public override string Id => "settings"; public override string Title => "Settings"; public override string Icon => "ic_settings_w"; public override Color Color => Hex("5A4D46");
  public override bool InDock => false; public override float Width => 440;
  public override string Signature(Game g) => "s" + g.S.tipsOff + g.S.tut3d;
  public override void Build(VisualElement body, Game g) {
   if (!Host.fixedCamera) { L(body, "Camera angle", "h2"); var yaw = new Slider(-180, 180) { value = Host.Yaw }; yaw.AddToClassList("slider"); yaw.RegisterValueChangedCallback(e => Host.Yaw = e.newValue); body.Add(yaw); }
   SettingsPanel.Language(body);
   SettingsPanel.Audio(body);
   SettingsPanel.Graphics(body);
   SettingsPanel.Display(body);
   L(body, Loc.T("Zoom", "Yakınlaştırma"), "h2"); var zoom = new Slider(CameraGestures.MinZoom, CameraGestures.MaxZoom) { value = Host.Zoom }; zoom.AddToClassList("slider"); zoom.RegisterValueChangedCallback(e => Host.Zoom = e.newValue); body.Add(zoom);
   L(body, Loc.T("Mentor tips", "İpuçları"), "h2"); var tr = Row(body);
   B(tr, Loc.T("On", "Açık"), () => { g.S.tipsOff = false; Save(g); }, g.S.tipsOff ? "btn--small" : "btn--small btn--sel"); B(tr, Loc.T("Off", "Kapalı"), () => { g.S.tipsOff = true; Save(g); }, g.S.tipsOff ? "btn--small btn--sel" : "btn--small");
   var rr = Row(body); B(rr, Loc.T("Replay tutorial", "Öğreticiyi tekrar oynat"), () => { g.S.tut3d = 0; Save(g); Os.Close(Id); }, "btn--small");
   var r = Row(body); r.style.marginTop = 12; B(r, Loc.T("Save now", "Şimdi kaydet"), () => { Game.BackupTick(); Save(g); Os.Toast(Loc.T("Saved", "Kaydedildi")); }, "btn--pri");
   SettingsPanel.Exit(body, Os);
   SettingsPanel.Footer(body);
  }
 }

 // ======================================================================== Setup wizard (first run)
 public class SetupApp {
  public FounderOS Os; OSWindow win;
  static readonly string[] Keys = { "game", "software", "commerce", "fashion", "ai" }, Names = { "Game Studio", "Software Company", "E-Commerce", "Fashion Company", "AI Company" };
  static readonly (string id, string hex)[] Colors = { ("teal", "2BB39A"), ("blue", "4C7DFF"), ("gold", "E8B23A"), ("purple", "9A6CFF") };
  static readonly string[] Marks = { "circle", "diamond", "square" }, Skins = { "Light", "Medium", "Dark" }, Outfits = { "Blue", "Green", "Gray" };
  string company = "My Studio", founder = "Founder", backup = "", error = ""; int sector, background = 1, color, mark, skin = 1, outfit;
  public void Hide() { if (win != null) { win.RemoveFromHierarchy(); win = null; } }
  public void Show(VisualElement desktop) {
   if (win != null) return; win = new OSWindow("setup", "Founder OS Setup", 580, 690, "ic_gamepad-2_w", UITheme.Current != null ? UITheme.Current.accent : new Color(.42f, .36f, .91f), "Create your company"); desktop.Add(win);
   win.Place(510, 24); win.Closed = () => { }; Render();
  }
  void Render() {
   var b = win.Body; b.Clear();
   Lbl(b, "Welcome, founder.", "h1"); Lbl(b, "Install Founder OS for your new company. You can't change the name later.", "dim");
   Lbl(b, "Company name", "h2"); var cn = new TextField { value = company, maxLength = 48 }; cn.AddToClassList("field"); cn.RegisterValueChangedCallback(e => company = e.newValue); b.Add(cn);
   Lbl(b, "Founder name", "h2"); var fn = new TextField { value = founder, maxLength = 32 }; fn.AddToClassList("field"); fn.RegisterValueChangedCallback(e => founder = e.newValue); b.Add(fn);
   Lbl(b, "Sector", "h2"); var sr = Wrap(b); for (int i = 0; i < Names.Length; i++) { int k = i; Btn(sr, Names[i], () => { sector = k; Render(); }, sector == i); }
   if (sector != 0) Lbl(b, "Sector identity only for now: game projects are the playable business.", "dim warn");
   Lbl(b, "Background", "h2"); for (int i = 0; i < D.Backgrounds.Length; i++) { int k = i; var c = new VisualElement(); c.AddToClassList("card"); if (background == i) c.AddToClassList("card--hl"); b.Add(c); Lbl(c, D.Backgrounds[i].name + " · " + D.Money(D.Backgrounds[i].cash), "p"); Lbl(c, D.Backgrounds[i].desc, "dim"); c.RegisterCallback<ClickEvent>(_ => { background = k; Render(); }); }
   Lbl(b, "Brand colour & logo", "h2"); var cr = new VisualElement(); cr.AddToClassList("row"); b.Add(cr);
   for (int i = 0; i < Colors.Length; i++) { int k = i; var s = new VisualElement(); s.AddToClassList("swatch"); if (color == i) s.AddToClassList("swatch--sel"); ColorUtility.TryParseHtmlString("#" + Colors[i].hex, out var col); s.style.backgroundColor = col; s.RegisterCallback<ClickEvent>(_ => { color = k; Render(); }); cr.Add(s); }
   for (int i = 0; i < Marks.Length; i++) { int k = i; Btn(cr, Marks[i], () => { mark = k; Render(); }, mark == i); }
   Lbl(b, "Founder look", "h2"); var lr = Wrap(b); for (int i = 0; i < 3; i++) { int k = i; Btn(lr, Skins[i], () => { skin = k; Render(); }, skin == i); }
   var or = Wrap(b); for (int i = 0; i < 3; i++) { int k = i; Btn(or, Outfits[i] + " outfit", () => { outfit = k; Render(); }, outfit == i); }
   if (error.Length > 0) Lbl(b, error, "bad");
   var go = new Button(Create) { text = "Install & start" }; go.AddToClassList("btn"); go.AddToClassList("btn--pri"); go.style.marginTop = 12; go.style.height = 46; FounderOS.Bold(go); b.Add(go);
   Lbl(b, "Have an IE1 backup code? Paste it here to import a copy.", "dim");
   var bk = new TextField { value = backup, multiline = true }; bk.AddToClassList("field"); bk.style.height = 60; bk.RegisterValueChangedCallback(e => backup = e.newValue); b.Add(bk);
   var imp = new Button(() => { var r = Game.ImportCode(backup); if (r.data != null) Os.Host.Attach(r.data, true); else { error = r.err; Render(); } }) { text = "Import copy" }; imp.AddToClassList("btn"); b.Add(imp);
  }
  void Create() {
   if (string.IsNullOrWhiteSpace(company) || string.IsNullOrWhiteSpace(founder)) { error = "Enter both names."; Render(); return; }
   var s = Game.NewRun(new Look { name = founder.Trim(), skin = skin, outfit = outfit }, background, company.Trim());
   s.startupSector = Keys[sector]; s.brandColor = Colors[color].id; s.brandMark = Marks[mark]; s.lastMessage = "The journey begins: " + Names[sector];
   Os.Host.Attach(s, true); // the Mentor tour guides the first steps, so no windows pop open here
  }
  static Label Lbl(VisualElement p, string t, string cls) { var l = new Label(t); foreach (var c in cls.Split(' ')) l.AddToClassList(c); if (cls.Contains("h")) FounderOS.Bold(l); p.Add(l); return l; }
  static VisualElement Wrap(VisualElement p) { var r = new VisualElement(); r.AddToClassList("row"); r.style.flexWrap = UnityEngine.UIElements.Wrap.Wrap; p.Add(r); return r; }
  static void Btn(VisualElement p, string t, Action a, bool sel) { var b = new Button(a) { text = t }; b.AddToClassList("btn"); b.AddToClassList("btn--small"); if (sel) b.AddToClassList("btn--sel"); p.Add(b); }
 }

}
