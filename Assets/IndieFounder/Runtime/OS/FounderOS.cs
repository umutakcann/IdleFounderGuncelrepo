using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;
namespace IndieFounder.ThreeD.OS {
 /// <summary>Founder OS shell (UI Toolkit). S10 layout = the approved screens (3 Dec 2026):
 /// top-left studio card (name, level, XP), top-right resource chips (cash, reputation 0–100, fans, team, settings),
 /// left column (Main Goals, Active Project or the Mentor card), bottom Founder OS dock with 8 apps, speed buttons bottom-right.
 /// The 3D office stays visible behind it; pointer input that lands on OS elements never reaches the room.</summary>
 public class FounderOS : MonoBehaviour {
  public Foundation Host { get; private set; }
  VisualElement root, desktop, toasts, hud, left, dock, speed, studio, chips;
  Label studioName, studioSub, lvPill, xpText, cashText, fansText, teamText, repText; VisualElement xpFill, more, rightCol;
  readonly List<OSApp> apps = new List<OSApp>(); readonly Dictionary<string, OSWindow> open = new Dictionary<string, OSWindow>();
  readonly Dictionary<string, string> signatures = new Dictionary<string, string>(); readonly Dictionary<string, VisualElement> dots = new Dictionary<string, VisualElement>();
  readonly Dictionary<string, VisualElement> icons = new Dictionary<string, VisualElement>(); readonly List<(int k, VisualElement b)> speedButtons = new List<(int, VisualElement)>();
  public readonly List<(float t, string text)> Log = new List<(float, string)>();
  TitleScreen title; Tutorial tutorial; IntroScene intro; GoalsPanel goals; ProjectCard project; ReleaseCard release; WorldBubbles world; VisualElement overlay;
  SetupApp setup; RoomBuilderBar placement; VisualElement placebar; float liveClock;
  int seenLevel = -1, seenStaff = -1, seenStage = -1, seenPublished = -1; AudioSource voice;
  static FontAsset regular, bold, mono, black;

  public static void Bold(VisualElement e) { if (bold != null) e.style.unityFontDefinition = new StyleFontDefinition(bold); }
  public static void Black(VisualElement e) { if (black != null) e.style.unityFontDefinition = new StyleFontDefinition(black); }
  public static void Mono(VisualElement e) { if (mono != null) e.style.unityFontDefinition = new StyleFontDefinition(mono); }
  public static Texture2D Icon(string name) => Resources.Load<Texture2D>("FounderOS/Icons/" + name);
  /// <summary>An icon element (white Lucide PNG) tinted by USS or by <paramref name="tint"/>.</summary>
  public static VisualElement Ico(VisualElement parent, string name, string cls, Color? tint = null) {
   var e = new VisualElement(); foreach (var c in cls.Split(' ')) if (c.Length > 0) e.AddToClassList(c); e.AddToClassList("ico");
   var t = Icon(name); if (t != null) e.style.backgroundImage = new StyleBackground(t); if (tint.HasValue) e.style.unityBackgroundImageTintColor = tint.Value;
   e.pickingMode = PickingMode.Ignore; parent?.Add(e); return e;
  }

  public void Init(Foundation host) {
   Host = host;
   var ps = ScriptableObject.CreateInstance<PanelSettings>();
   ps.themeStyleSheet = Resources.Load<ThemeStyleSheet>("FounderOS/FounderOSTheme");
   ps.scaleMode = PanelScaleMode.ScaleWithScreenSize; ps.referenceResolution = new Vector2Int(1600, 740); ps.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight; ps.match = .5f; ps.sortingOrder = 10;
   panel = ps; theme = UITheme.Load(); ThemeFonts(); ps.scale = theme.uiScale; // S21: colours, roundness, fonts and size come from UITheme.asset
   var go = new GameObject("Founder OS UI"); go.SetActive(false); go.transform.SetParent(transform, false);
   var doc = go.AddComponent<UIDocument>(); doc.panelSettings = ps; go.SetActive(true);
   voice = gameObject.AddComponent<AudioSource>(); voice.playOnAwake = false; GameAudio.Create(transform, voice);
   root = doc.rootVisualElement; root.AddToClassList("os-root"); root.pickingMode = PickingMode.Ignore;
   sheet = Resources.Load<StyleSheet>("FounderOS/FounderOS"); if (sheet != null) root.styleSheets.Add(sheet); else Debug.LogWarning("[FounderOS] FounderOS.uss missing");
   if (regular != null) root.style.unityFontDefinition = new StyleFontDefinition(regular);
   UITheme.Changed += Restyle;
   world = new WorldBubbles(this, root);
   // S17 UI sounds: a soft click on press and a tiny tick when the pointer moves onto something pressable
   root.RegisterCallback<PointerDownEvent>(e => { if (Pressable(e.target as VisualElement) != null) Sfx.Click(); }, TrickleDown.TrickleDown);
   root.RegisterCallback<PointerOverEvent>(e => { var p = Pressable(e.target as VisualElement); if (p != null && p != hovered && Time.unscaledTime - hoverAt > .06f) { hoverAt = Time.unscaledTime; Sfx.Hover(); } hovered = p; }, TrickleDown.TrickleDown);
   Game.OnAchievement = a => Sfx.Success();
   hud = UI.E(root, "hud"); hud.pickingMode = PickingMode.Ignore;
   BuildStudioCard(); BuildChips();
   left = UI.E(hud, "hud-left"); left.pickingMode = PickingMode.Ignore;
   goals = new GoalsPanel(this, left); project = new ProjectCard(this, left);
   desktop = new VisualElement(); desktop.AddToClassList("os-desktop"); desktop.pickingMode = PickingMode.Ignore; root.Add(desktop);
   // S17 dock: Office · Projects · Team · Store · Finance · Goals · Research · Marketing · Expansion (Inbox and Company open from the top bar)
   apps.Add(new OfficeApp()); apps.Add(new IdeApp()); apps.Add(new TalentApp()); apps.Add(new ShopApp()); apps.Add(new BankApp()); apps.Add(new GoalsApp()); apps.Add(new ResearchApp()); apps.Add(new MarketingApp()); apps.Add(new ExpansionApp()); apps.Add(new InboxApp()); apps.Add(new CompanyApp()); apps.Add(new SettingsApp());
   foreach (var a in apps) a.Os = this;
   BuildDock(); BuildSpeed();
   toasts = new VisualElement(); toasts.AddToClassList("toasts"); toasts.pickingMode = PickingMode.Ignore; root.Add(toasts);
   placement = new RoomBuilderBar(this); placebar = placement.Root; placebar.style.display = DisplayStyle.None; root.Add(placebar);
   setup = new SetupApp { Os = this };
   overlay = new VisualElement(); overlay.AddToClassList("overlay"); overlay.pickingMode = PickingMode.Ignore; root.Add(overlay);
   tutorial = new Tutorial(this, left); release = new ReleaseCard(this, overlay); title = new TitleScreen(this); intro = new IntroScene(this);
  }
  VisualElement hovered, mailDot; float hoverAt;
  static readonly string[] PressClasses = { "dock-app", "chip", "speed-btn", "title-card", "studio", "pick-chip", "nav-item" };
  static VisualElement Pressable(VisualElement e) {
   for (int i = 0; e != null && i < 6; e = e.parent, i++) { if (e is Button) return e; foreach (var c in PressClasses) if (e.ClassListContains(c)) return e; }
   return null;
  }
  PanelSettings panel; UITheme theme; StyleSheet sheet;
  void ThemeFonts() { regular = Font(theme.regular, "Inter-Regular"); bold = Font(theme.bold, "Inter-Bold"); black = Font(theme.heavy, "Inter-ExtraBold"); mono = Font(theme.mono, "IBMPlexMono-Regular"); }
  static FontAsset Font(UnityEngine.Font f, string fallback) => f != null ? FontAsset.CreateFontAsset(f) : Font(fallback);
  /// <summary>S21: the theme was edited (editor): reload the stylesheet so its new variables apply, and take the new size and body font.</summary>
  void Restyle() {
   if (root == null || theme == null) return;
   if (sheet != null) root.styleSheets.Remove(sheet); sheet = Resources.Load<StyleSheet>("FounderOS/FounderOS"); if (sheet != null) root.styleSheets.Add(sheet);
   if (panel != null) panel.scale = theme.uiScale; ThemeFonts(); if (regular != null) root.style.unityFontDefinition = new StyleFontDefinition(regular);
  }
  void OnDestroy() { UITheme.Changed -= Restyle; }
  static FontAsset Font(string name) { var f = Resources.Load<Font>("FounderOS/" + name); if (f == null) { Debug.LogWarning("[FounderOS] font missing: " + name); return null; } return FontAsset.CreateFontAsset(f); }

  // ---------------- pointer routing
  /// <summary>True when the screen point (pixels, origin bottom-left) is over an OS element (window, dock, cards).</summary>
  public bool IsOverUI(Vector2 screen) {
   if (root?.panel == null) return false;
   var p = RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(screen.x, Screen.height - screen.y));
   var hit = root.panel.Pick(p); return hit != null && hit != root && hit != desktop && hit != hud && hit != left && hit != overlay;
  }

  // ---------------- top bar
  void BuildStudioCard() {
   studio = UI.E(hud, "studio");
   var tile = UI.E(studio, "studio-tile"); Ico(tile, "ic_gamepad-2_w", "studio-tile-ico");
   var col = UI.E(studio, "studio-col");
   studioName = UI.L(col, "", "studio-name"); Black(studioName);
   studioSub = UI.L(col, "", "studio-sub");
   var row = UI.E(col, "studio-xp-row");
   lvPill = UI.L(row, "", "lv-pill"); Bold(lvPill);
   var bar = UI.E(row, "xp-bar"); xpFill = UI.E(bar, "xp-fill");
   xpText = UI.L(row, "", "xp-text"); Mono(xpText);
   foreach (var e in studio.Query<VisualElement>().ToList()) if (e != studio) e.pickingMode = PickingMode.Ignore;
   studio.RegisterCallback<ClickEvent>(_ => { if (Host.Game != null) Toggle("company"); });
  }
  void BuildChips() {
   chips = UI.E(hud, "chips"); chips.pickingMode = PickingMode.Ignore;
   cashText = Chip("ic_banknote_w", new Color(.13f, .77f, .37f), "bank", "Cash · tap for Finance");
   repText = Chip("ic_star_w", new Color(.98f, .75f, .25f), "company", "Reputation (0–100)");
   fansText = Chip("ic_users-round", new Color(.22f, .74f, .97f), "bank", "Fans");
   teamText = Chip("ic_users_w", Color.Lerp(theme.accent, Color.white, .35f), "talent", "Team / seats in this office");
   var mail = UI.E(chips, "chip chip--icon"); Ico(mail, "ic_mail", "chip-ico"); mail.tooltip = "Inbox"; mailDot = UI.E(mail, "dock-dot"); mailDot.style.display = DisplayStyle.None; mailDot.pickingMode = PickingMode.Ignore;
   mail.RegisterCallback<ClickEvent>(_ => { if (Host.Game != null) Toggle("inbox"); }); icons["inbox"] = mail;
   var gear = UI.E(chips, "chip chip--icon"); gear.style.display = DisplayStyle.None; // S19: Settings lives in the right column Ico(gear, "ic_settings_w", "chip-ico"); gear.tooltip = "Settings";
   gear.RegisterCallback<ClickEvent>(_ => { if (Host.Game != null) Toggle("settings"); });
  }
  Label Chip(string icon, Color tint, string app, string tip) {
   var c = UI.E(chips, "chip"); Ico(c, icon, "chip-ico", tint); var l = UI.L(c, "", "chip-text"); Bold(l); l.pickingMode = PickingMode.Ignore; c.tooltip = tip;
   c.RegisterCallback<ClickEvent>(_ => { if (Host.Game != null) Toggle(app); }); return l;
  }

  // ---------------- dock & speed
  void BuildDock() {
   dock = UI.E(hud, "dock");
   var brand = UI.E(dock, "dock-brand"); var grid = UI.E(brand, "dock-grid"); for (int i = 0; i < 4; i++) UI.E(grid, "dock-grid-cell");
   var bc = UI.E(brand, "dock-brand-col"); var t = UI.L(bc, "Founder OS", "dock-title"); Black(t); UI.L(bc, "My Studio Suite", "dock-sub");
   foreach (var e in brand.Query<VisualElement>().ToList()) e.pickingMode = PickingMode.Ignore;
   UI.E(dock, "dock-sep").pickingMode = PickingMode.Ignore;
   foreach (var a in apps.Where(x => x.InDock)) {
    var b = UI.E(dock, "dock-app"); Ico(b, a.Icon, "dock-app-ico"); var l = UI.L(b, a.Title, "dock-app-label"); Bold(l); l.pickingMode = PickingMode.Ignore;
    var dot = UI.E(b, "dock-dot"); dot.style.display = DisplayStyle.None; dot.pickingMode = PickingMode.Ignore; dots[a.Id] = dot;
    icons[a.Id] = b; b.tooltip = a.Title; var id = a.Id; b.RegisterCallback<ClickEvent>(_ => Toggle(id));
   }
   // S19: 7th tab "More" holds Research, Marketing, Expansion, Inbox, Company and Settings
   var mb = UI.E(dock, "dock-app"); Ico(mb, "ic_ellipsis", "dock-app-ico"); var ml = UI.L(mb, Loc.T("More", "Daha Fazla"), "dock-app-label"); Bold(ml); ml.pickingMode = PickingMode.Ignore;
   var mdot = UI.E(mb, "dock-dot"); mdot.pickingMode = PickingMode.Ignore; mdot.style.display = DisplayStyle.None; moreDot = mdot; mb.tooltip = "More"; icons["more"] = mb;
   mb.RegisterCallback<ClickEvent>(_ => { if (Host.Game != null) ToggleMore(); });
  }
  VisualElement moreDot;
  void BuildSpeed() {
   speed = UI.E(hud, "speed");
   void Btn(int k, string label, string icon) {
    var b = UI.E(speed, "speed-btn"); if (icon != null) Ico(b, icon, "speed-ico"); else { var l = UI.L(b, label, "speed-text"); Bold(l); l.pickingMode = PickingMode.Ignore; }
    b.RegisterCallback<ClickEvent>(_ => { if (k == 0) Host.Paused = !Host.Paused; else { Host.Speed = k; Host.Paused = false; } });
    speedButtons.Add((k, b));
   }
   Btn(0, null, "ic_pause"); Btn(1, "1x", null); Btn(2, "2x", null); Btn(3, "3x", null);
   BuildRight();
  }
  // ---------------- S19 right column (§04): settings, camera reset, zoom ±; Edit Room at the bottom right
  void BuildRight() {
   rightCol = UI.E(hud, "hud-right"); rightCol.pickingMode = PickingMode.Ignore;
   RoundBtn(rightCol, "ic_settings_w", () => Loc.T("Settings", "Ayarlar"), () => Toggle("settings"));
   RoundBtn(rightCol, "ic_locate", () => Loc.T("Reset camera", "Kamerayı sıfırla"), () => Host.ResetCamera());
   RoundBtn(rightCol, "ic_plus_w", () => Loc.T("Zoom in", "Yakınlaş"), () => Host.ZoomBy(.85f));
   RoundBtn(rightCol, "ic_minus", () => Loc.T("Zoom out", "Uzaklaş"), () => Host.ZoomBy(1 / .85f));
   var edit = UI.IconButton(hud, "ic_wrench", Loc.T("Edit Room", "Odayı Düzenle"), () => { if (Host.Game != null) Host.BeginEdit(); }, "ifb ifb--primary hud-edit"); edit.name = "edit-room";
   Loc.Changed += () => { var l = edit.Q<Label>(); if (l != null) l.text = Loc.T("Edit Room", "Odayı Düzenle"); };
  }
  void RoundBtn(VisualElement p, string icon, System.Func<string> tip, System.Action click) {
   var b = UI.E(p, "round-btn"); Ico(b, icon, "round-btn-ico"); b.tooltip = tip(); b.RegisterCallback<ClickEvent>(_ => { if (Host.Game != null) click(); });
  }
  // ---------------- S19 "More" sheet (§04): Research, Marketing, Expansion, Inbox, Company, Settings
  static readonly string[] MoreIds = { "research", "marketing", "expansion", "inbox", "company", "settings" };
  void ToggleMore() {
   if (more != null) { more.RemoveFromHierarchy(); more = null; return; }
   more = UI.E(root, "more-sheet");
   var h = UI.L(more, Loc.T("More", "Daha Fazla"), "more-title"); Black(h);
   var grid = UI.E(more, "more-grid");
   foreach (var id in MoreIds) {
    var a = App(id); if (a == null) continue; var it = UI.E(grid, "more-item"); var ic = UI.E(it, "more-ico"); ic.style.backgroundColor = a.Color; Ico(ic, a.Icon, "more-ico-img", Color.white);
    var l = UI.L(it, a.Title, "more-label"); Bold(l); foreach (var e in it.Query<VisualElement>().ToList()) if (e != it) e.pickingMode = PickingMode.Ignore;
    var k = id; it.RegisterCallback<ClickEvent>(_ => { ToggleMore(); Open(k); });
   }
  }

  // ---------------- windows
  public OSApp App(string id) => apps.FirstOrDefault(a => a.Id == id);
  public bool IsOpen(string id) => open.ContainsKey(id);
  public void Toggle(string id) { if (open.ContainsKey(id)) Close(id); else Open(id); }
  public void Open(string id) {
   if (Host.Game == null) return; var a = App(id); if (a == null) return;
   if (open.TryGetValue(id, out var existing)) { existing.BringToFront(); return; }
   // one app at a time (as on a phone): opening an app closes the others, so windows never pile up
   foreach (var other in open.Keys.ToList()) Close(other);
   var size = desktop.layout.size; if (float.IsNaN(size.x) || size.x < 10) size = new Vector2(1600, 740);
   // the window opens right of the left column (goals / project) and ends above the dock
   float w = Mathf.Min(a.Width, size.x - 440), y = 76, maxH = size.y - y - 104;
   var win = new OSWindow(id, a.Title, w, maxH, a.Icon, a.Color, a.Subtitle); desktop.Add(win);
   float x = a.DefaultX >= 0 ? a.DefaultX : size.x - w - 24;
   win.Place(Mathf.Clamp(x, 420, Mathf.Max(420, size.x - w - 16)), y);
   win.Closed = () => Close(id); win.Focused = () => { if (win.parent != null && win.parent.IndexOf(win) != win.parent.childCount - 1) win.BringToFront(); };
   open[id] = win; signatures[id] = null; Rebuild(a, win);
  }
  /// <summary>Closes every open app window (used when going back to the title screen).</summary>
  public void CloseAll() { if (more != null) { more.RemoveFromHierarchy(); more = null; } foreach (var id in new System.Collections.Generic.List<string>(open.Keys)) Close(id); }
  public void Close(string id) { if (!open.TryGetValue(id, out var w)) return; w.RemoveFromHierarchy(); open.Remove(id); signatures.Remove(id); }
  /// <summary>Rebuild an open app now (e.g. after a tab change inside it).</summary>
  public void Refresh(string id) { if (open.TryGetValue(id, out var w)) Rebuild(App(id), w); }
  void Rebuild(OSApp a, OSWindow w) { a.Binders.Clear(); w.Body.Clear(); a.Build(w.Body, Host.Game); signatures[a.Id] = a.Signature(Host.Game); a.Live(Host.Game); }

  // ---------------- speech, mentor voice, release card, tutorial targets
  public void Say(string text) => world?.Say(text);
  /// <summary>Plays Resources/FounderOS/Voice/{key} if the recorded line exists (voice-over slot, plan S10).</summary>
  public void Voice(string key) { var c = Resources.Load<AudioClip>("FounderOS/Voice/" + key); if (c != null) { voice.Stop(); voice.clip = c; voice.Play(); } }
  public void ShowRelease(Project p) => release.Show(Host.Game, p);
  public bool ReleaseOpen => release.Visible;
  public bool TutorialActive => Host.Game != null && Host.Game.S.tut3d >= 0 && Host.Game.S.tut3d < Tutorial.StepCount;
  public VisualElement HighlightTarget(string key) {
   switch (key) {
    case "goals": return goals.Root;
    case "dock": return dock;
    case "stats": return chips;
    case "speed": return speed;
    case "start": { var b = (App("ide") as IdeApp)?.StartBtn; return IsOpen("ide") && b != null && b.panel != null ? b : icons["ide"]; }
    case "publish": { var b = (App("ide") as IdeApp)?.PublishBtn; if (IsOpen("ide") && b != null && b.panel != null) return b; return TutorialActive ? icons["ide"] : project.Action; }
    default: return icons.TryGetValue(key, out var e) ? e : null;
   }
  }

  // ---------------- toasts
  public void Toast(string text) {
   if (string.IsNullOrEmpty(text) || toasts == null) return; Log.Add((Time.unscaledTime, text)); if (Log.Count > 60) Log.RemoveAt(0);
   var t = new Label(text); t.AddToClassList("toast"); toasts.Add(t); while (toasts.childCount > 2) toasts.RemoveAt(0);
   t.schedule.Execute(() => t.AddToClassList("toast--out")).StartingIn(3600);
   t.schedule.Execute(() => t.RemoveFromHierarchy()).StartingIn(4100);
  }

  // ---------------- per-frame
  void Update() {
   if (root == null) return; var g = Host.Game;
   if (Host.InTitle) { hud.style.display = DisplayStyle.None; world.Root.style.display = DisplayStyle.None; setup.Hide(); tutorial.Hide(); intro.Hide(); release.Hide(); title.Show(overlay); return; }
   title.Hide();
   bool setupMode = g == null;
   hud.style.display = setupMode ? DisplayStyle.None : DisplayStyle.Flex;
   if (setupMode) { world.Root.style.display = DisplayStyle.None; tutorial.Hide(); release.Hide(); setup.Show(desktop); return; } else setup.Hide();
   world.Live(g, Host.Cam, Host.CharacterHead());
   intro.Live(g, overlay); // S13: the opening conversation plays before the tutorial
   if (intro.Active) { tutorial.Hide(); world.Root.style.display = DisplayStyle.None; hud.style.display = DisplayStyle.None; desktop.style.display = DisplayStyle.None; return; } else tutorial.Live(g); // the conversation gets the whole screen
   // placement mode: a focused tool bar instead of windows
   bool placing = Host.Furniture.Editing; placebar.style.display = placing ? DisplayStyle.Flex : DisplayStyle.None; desktop.style.display = placing ? DisplayStyle.None : DisplayStyle.Flex; hud.style.display = placing ? DisplayStyle.None : DisplayStyle.Flex; // HUD, editor and windows never share input (§04)
   if (placing) placement.Live(g);
   liveClock += Time.unscaledDeltaTime;
   if (liveClock >= .2f) {
    liveClock = 0; var s = g.S;
    studioName.text = string.IsNullOrEmpty(s.companyName) ? "My Studio" : s.companyName;
    studioSub.text = CompanyCreator.SectorName(s.startupSector);
    lvPill.text = "Lv. " + s.level; int need = D.XpToNext(s.level);
    xpFill.style.width = Length.Percent(Mathf.Clamp01(s.xp / (float)need) * 100); xpText.text = s.xp.ToString("#,0", Inv) + " / " + need.ToString("#,0", Inv) + " XP";
    cashText.text = D.Money(s.cash); fansText.text = Num(s.fans); repText.text = Calc.RepScore(s.reputation).ToString();
    teamText.text = s.staff.Count + " / " + g.StaffCap;
    goals.Live(g, this); project.Live(g, !TutorialActive);
    if (mailDot != null) { var ib = App("inbox"); mailDot.style.display = ib.Badge(g) > 0 ? DisplayStyle.Flex : DisplayStyle.None; }
    if (moreDot != null) moreDot.style.display = MoreIds.Any(id => App(id) != null && App(id).Badge(g) > 0 && !open.ContainsKey(id)) ? DisplayStyle.Flex : DisplayStyle.None;
    if (more != null) icons["more"].AddToClassList("dock-app--open"); else icons["more"].RemoveFromClassList("dock-app--open");
    foreach (var a in apps.Where(x => x.InDock)) { icons[a.Id].EnableInClassList("dock-app--open", open.ContainsKey(a.Id)); dots[a.Id].style.display = a.Badge(g) > 0 && !open.ContainsKey(a.Id) ? DisplayStyle.Flex : DisplayStyle.None; }
    foreach (var (k, b) in speedButtons) b.EnableInClassList("speed-btn--on", k == 0 ? Host.Paused : !Host.Paused && Host.Speed == k);
    foreach (var kv in open.ToList()) { var a = App(kv.Key); var sig = a.Signature(g); if (sig != signatures[kv.Key]) Rebuild(a, kv.Value); else a.Live(g); kv.Value.SetSide(a.Side(g)); }
    TrackEvents(g);
   }
  }
  /// <summary>Pacing events for the plan's measurement table (first_publish, level_up, hire, office_move).</summary>
  void TrackEvents(Game g) {
   var s = g.S;
   if (seenLevel >= 0 && s.level > seenLevel) EventLog.Log("level_up", s, "lv" + s.level);
   if (seenStaff >= 0 && s.staff.Count > seenStaff) EventLog.Log("hire", s);
   if (seenStage >= 0 && s.stage > seenStage) EventLog.Log("office_move", s, D.Stages[s.stage].name);
   if (seenPublished == 0 && s.publishedGames > 0) EventLog.Log("first_publish", s);
   seenLevel = s.level; seenStaff = s.staff.Count; seenStage = s.stage; seenPublished = s.publishedGames;
  }
  public static readonly System.Globalization.CultureInfo Inv = System.Globalization.CultureInfo.InvariantCulture;
  public static string Num(double v) => Math.Floor(v).ToString("#,0", Inv);
  public static double IncomePerMinute(Game g) { double v = 0; foreach (var p in g.S.projects) if (p.isPublished) v += p.salesRate * Calc.Net(p) * 60; return v; }
  /// <summary>Running costs per minute of real time (rent and salaries are paid every D.DaySeconds).</summary>
  public static double CostPerMinute(Game g) => (D.Stages[g.S.stage].rent + g.S.staff.Sum(Game.SalaryOf)) * 60.0 / D.DaySeconds;
 }

 /// <summary>Tiny live line chart of recent samples, drawn with Painter2D.</summary>
 public class Spark : VisualElement {
  readonly List<float> v = new List<float>();
  public Spark() { generateVisualContent += Draw; pickingMode = PickingMode.Ignore; }
  public void Push(float x) { v.Add(x); if (v.Count > 60) v.RemoveAt(0); MarkDirtyRepaint(); }
  void Draw(MeshGenerationContext ctx) {
   if (v.Count < 2) return; var r = contentRect; float lo = v.Min(), hi = v.Max(); if (hi - lo < 1) hi = lo + 1;
   var p = ctx.painter2D; p.strokeColor = new Color(.61f, .91f, .77f); p.lineWidth = 2.5f; p.lineJoin = LineJoin.Round; p.BeginPath();
   for (int i = 0; i < v.Count; i++) { float x = r.xMin + r.width * i / (v.Count - 1), y = r.yMax - (v[i] - lo) / (hi - lo) * r.height; if (i == 0) p.MoveTo(new Vector2(x, y)); else p.LineTo(new Vector2(x, y)); }
   p.Stroke();
  }
 }
}
