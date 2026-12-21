using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
namespace IndieFounder.ThreeD.OS {
 static class UI {
  public static Label L(VisualElement p, string text, string cls = "") { var l = new Label(text); foreach (var c in cls.Split(' ')) if (c.Length > 0) l.AddToClassList(c); p.Add(l); return l; }
  public static VisualElement E(VisualElement p, string cls = "") { var e = new VisualElement(); foreach (var c in cls.Split(' ')) if (c.Length > 0) e.AddToClassList(c); p.Add(e); return e; }
  public static Button TB(VisualElement p, Action click, string cls) { var b = new Button(click) { text = "" }; foreach (var c in cls.Split(' ')) if (c.Length > 0) b.AddToClassList(c); b.style.height = StyleKeyword.Auto; p.Add(b); return b; }
  public static Button B(VisualElement p, string text, Action click, string cls = "") { var b = new Button(click) { text = text }; b.AddToClassList("btn"); foreach (var c in cls.Split(' ')) if (c.Length > 0) b.AddToClassList(c); p.Add(b); return b; }
  /// <summary>Big button with a leading icon (icon is a child image so the label keeps the font).</summary>
  public static Button IconButton(VisualElement p, string icon, string text, Action click, string cls) {
   var b = TB(p, click, cls); var row = E(b, "ib-row"); row.pickingMode = PickingMode.Ignore;
   FounderOS.Ico(row, icon, "ib-ico"); var l = L(row, text, "ib-text"); l.pickingMode = PickingMode.Ignore; FounderOS.Black(l); return b;
  }
 }

 /// <summary>S08 start screen — Design System v1.1 "B1": centred logo, Continue save card, New Company (CTA), Settings, over the key art.</summary>
 public class TitleScreen {
  public VisualElement Root { get; private set; }
  readonly FounderOS os; VisualElement col, confirm, modal;
  public TitleScreen(FounderOS os) { this.os = os; }
  static Texture2D Tex(string n) => Resources.Load<Texture2D>("FounderOS/" + n);
  static VisualElement Img(VisualElement parent, string tex, string cls) {
   var e = UI.E(parent, cls); var t = Tex(tex); if (t != null) e.style.backgroundImage = new StyleBackground(t); e.pickingMode = PickingMode.Ignore; return e;
  }
  static Button IconButton(VisualElement parent, string icon, string text, Action click, string cls) {
   var b = UI.TB(parent, click, cls); b.text = "";
   var row = UI.E(b, "title-cta-row"); row.pickingMode = PickingMode.Ignore;
   Img(row, "Icons/" + icon, "title-cta-ico");
   var l = UI.L(row, text, "title-cta-text"); l.pickingMode = PickingMode.Ignore; FounderOS.Bold(l);
   return b;
  }
  RenderTexture thumbRT;
  /// <summary>Continue-card thumbnail: one render of the player's own office through the game camera.</summary>
  RenderTexture RenderRoomThumb() {
   var cam = os.Host.Cam; if (cam == null) return null;
   if (thumbRT == null) { thumbRT = new RenderTexture(368, 288, 24, RenderTextureFormat.ARGB32) { name = "Title Thumb", antiAliasing = 2 }; thumbRT.Create(); }
   var req = new UnityEngine.Rendering.RenderPipeline.StandardRequest { destination = thumbRT };
   if (UnityEngine.Rendering.RenderPipeline.SupportsRenderRequest(cam, req)) UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(cam, req);
   else { var old = cam.targetTexture; cam.targetTexture = thumbRT; cam.Render(); cam.targetTexture = old; }
   return thumbRT;
  }
  public void Show(VisualElement parent) {
   if (Root != null) return;
   Root = UI.E(parent, "title-root");
   var bg = Tex("TitleBG"); if (bg != null) { Root.style.backgroundImage = new StyleBackground(bg); Root.AddToClassList("title-root--art"); }
   if (bg != null) TitleLife.Attach(Root, bg); // S17: the key art breathes (lights, clouds, screens, steam)
   Img(Root, "TitleShade", "title-shade");
   col = UI.E(Root, "title-col");
   var s = os.Host.PendingSave;
   var tile = UI.E(col, "title-icon"); Img(tile, "Icons/ic_gamepad-2", "title-icon-img");
   if (s != null && s.stage >= D.Stages.Length - 1) tile.AddToClassList("title-icon--gold");
   float t0 = Time.realtimeSinceStartup; tile.schedule.Execute(() => tile.style.translate = new Translate(0, Mathf.Sin((Time.realtimeSinceStartup - t0) * 1.3f) * 5)).Every(33);
   var indie = UI.L(col, "INDIE", "title-indie"); FounderOS.Black(indie);
   var founder = UI.L(col, "FOUNDER", "title-founder"); FounderOS.Black(founder);
   var slogan = UI.L(col, "Start Small. Build Big. Become a Founder.", "title-slogan"); FounderOS.Bold(slogan);
   var studio = UI.E(col, "title-studio-row"); Img(studio, "Icons/ic_mountain", "title-studio-ico"); var sl = UI.L(studio, "Mighthawk Studios", "title-studio"); FounderOS.Bold(sl);
   if (s != null) { // the menu grows with the company: garage → office → HQ
    var tier = UI.E(col, "title-tier title-tier--" + Mathf.Clamp(s.stage, 0, 3)); Img(tier, "Icons/ic_building-2", "title-tier-ico");
    var tl = UI.L(tier, D.Stages[Mathf.Clamp(s.stage, 0, D.Stages.Length - 1)].name + " · Company Lv. " + s.companyLevel, "title-tier-text"); FounderOS.Bold(tl);
   }
   if (s != null) {
    var card = UI.TB(col, () => os.Host.ContinueGame(), "title-card");
    var th = UI.E(card, "title-thumb title-thumb--img");
    var letter = UI.L(th, string.IsNullOrEmpty(s.companyName) ? "S" : s.companyName.Substring(0, 1).ToUpperInvariant(), "title-thumb-letter"); FounderOS.Black(letter);
    th.schedule.Execute(() => { var rt = RenderRoomThumb(); if (rt != null && th.panel != null) { th.style.backgroundImage = new StyleBackground(Background.FromRenderTexture(rt)); letter.style.display = DisplayStyle.None; } }).StartingIn(250);
    var body = UI.E(card, "title-card-body");
    var t = UI.L(body, Loc.T("Continue", "Devam Et"), "title-card-big"); FounderOS.Black(t);
    var cn = UI.L(body, string.IsNullOrEmpty(s.companyName) ? "Your studio" : s.companyName, "title-card-small"); FounderOS.Bold(cn);
    var chips = UI.E(body, "title-chips");
    void Chip(string ico, string txt) { var c = UI.E(chips, "title-chip"); Img(c, "Icons/" + ico, "title-chip-ico"); var l = UI.L(c, txt, "title-chip-text"); FounderOS.Bold(l); }
    // approved-screen fix: no day counter — level, fans and cash
    Chip("ic_star", "Lv." + s.level);
    Chip("ic_users", FounderOS.Num(s.fans) + " fans");
    Chip("ic_banknote", D.Money(s.cash));
    Img(card, "Icons/ic_chevron-right", "title-chev");
    foreach (var e in card.Query<VisualElement>().ToList()) if (e != card) e.pickingMode = PickingMode.Ignore;
   }
   // S19 §05: Continue is the primary action when a save exists; New Game never deletes without a confirmation
   IconButton(col, "ic_plus", Loc.T("New Company", "Yeni Şirket"), () => { if (os.Host.PendingSave != null) AskConfirm(); else os.Host.NewCompany(); }, s != null ? "title-cta title-cta--ter" : "title-cta title-cta--pri");
   var r2 = UI.E(col, "title-row2");
   IconButton(r2, "ic_settings", Loc.T("Settings", "Ayarlar"), ShowSettings, "title-cta title-cta--ter title-cta--half");
   IconButton(r2, "ic_award", Loc.T("Achievements", "Başarımlar"), ShowAchievements, "title-cta title-cta--ter title-cta--half");
   if (!Application.isMobilePlatform) { var q = UI.TB(col, () => Application.Quit(), "title-link"); q.text = Loc.T("Quit", "Çıkış"); }
   // corners: studio (bottom-left), version (bottom), sound toggle (top-right)
   var snd = UI.E(Root, "title-sound"); var sndIco = Img(snd, GameSettings.Sound > 0 ? "Icons/ic_volume-2" : "Icons/ic_volume-x", "title-sound-ico"); snd.pickingMode = PickingMode.Position;
   snd.tooltip = Loc.T("Sound on / off", "Ses aç / kapat");
   snd.RegisterCallback<ClickEvent>(_ => { bool on = GameSettings.Sound > 0; if (on) { PlayerPrefs.SetFloat("IF3D.lastSound", GameSettings.Sound); GameSettings.Sound = 0; GameSettings.Music = 0; } else { GameSettings.Sound = PlayerPrefs.GetFloat("IF3D.lastSound", .8f); GameSettings.Music = .6f; } var tx = Tex(GameSettings.Sound > 0 ? "Icons/ic_volume-2" : "Icons/ic_volume-x"); if (tx != null) sndIco.style.backgroundImage = new StyleBackground(tx); });
   var ver = UI.L(Root, GameSettings.Version + " · Mighthawk Studios", "title-ver"); FounderOS.Mono(ver);
   var rights = UI.L(Root, GameSettings.Copyright, "title-rights"); FounderOS.Bold(rights);
   if (!booted) Boot();
  }
  static bool booted; static readonly string[] BootSteps = { "Unlocking the office…", "Waking up the team…", "Brewing coffee…", "Loading your studio…", "Ready!" };
  /// <summary>S13 loading screen (user notes "ana giriş ekranı"): once per launch a bar fills over the key art, then the menu fades in.
  /// The bar eases with small pauses so it reads as real loading; it takes about 2.8 s.</summary>
  void Boot() {
   booted = true; col.style.opacity = 0;
   var veil = UI.E(Root, "boot"); var bg = Tex("TitleBG"); if (bg != null) veil.style.backgroundImage = new StyleBackground(bg);
   Img(veil, "TitleShade", "title-shade");
   var box = UI.E(veil, "boot-box");
   var tile = UI.E(box, "title-icon"); Img(tile, "Icons/ic_gamepad-2", "title-icon-img");
   var t = UI.L(box, "INDIE FOUNDER", "boot-title"); FounderOS.Black(t);
   var track = UI.E(box, "boot-track"); var fill = UI.E(track, "boot-fill");
   var row = UI.E(box, "boot-row"); var step = UI.L(row, BootSteps[0], "boot-step"); FounderOS.Bold(step); var pct = UI.L(row, "0%", "boot-pct"); FounderOS.Mono(pct);
   var rights = UI.L(veil, GameSettings.Copyright, "title-rights"); FounderOS.Bold(rights);
   float start = Time.realtimeSinceStartup; const float Dur = 2.8f; bool done = false;
   veil.schedule.Execute(() => {
    if (done) return;
    float x = Mathf.Clamp01((Time.realtimeSinceStartup - start) / Dur);
    float k = x + Mathf.Sin(x * Mathf.PI * 4) * .035f; k = Mathf.Clamp01(k * k * (3 - 2 * k)); // smooth with small stalls
    fill.style.width = Length.Percent(k * 100); pct.text = Mathf.RoundToInt(k * 100) + "%";
    step.text = BootSteps[Mathf.Min(BootSteps.Length - 1, (int)(k * (BootSteps.Length - 1) + .02f))];
    if (x >= 1) {
     done = true; col.style.opacity = 1; veil.AddToClassList("boot--out");
     veil.schedule.Execute(() => veil.RemoveFromHierarchy()).StartingIn(450);
    }
   }).Every(16);
  }
  void AskConfirm() {
   if (confirm != null) return;
   confirm = new VisualElement(); confirm.AddToClassList("title-confirm"); col.Insert(Math.Max(0, col.childCount - 3), confirm);
   var h = UI.L(confirm, "Start a new company?", "title-card-big"); FounderOS.Bold(h);
   UI.L(confirm, "This replaces " + os.Host.PendingSave.companyName + " as your active save. A backup copy is kept.", "title-card-small").style.whiteSpace = WhiteSpace.Normal;
   var r = UI.E(confirm, "title-row");
   UI.B(r, "Cancel", () => { confirm.RemoveFromHierarchy(); confirm = null; });
   UI.B(r, "Start new", () => os.Host.NewCompany(), "btn--danger");
  }
  /// <summary>Pre-game settings: graphics quality (Unity quality levels → Low / High / Ultra profiles, see roadmap §5).</summary>
  void ShowSettings() {
   if (modal != null) return;
   modal = UI.E(Root, "modal-veil"); var m = UI.E(modal, "modal");
   var h = UI.L(m, Loc.T("Settings", "Ayarlar"), "title-card-big"); FounderOS.Black(h);
   var sc = new ScrollView(ScrollViewMode.Vertical); sc.AddToClassList("modal-scroll"); m.Add(sc);
   SettingsPanel.Language(sc); SettingsPanel.Audio(sc); SettingsPanel.Graphics(sc); SettingsPanel.Display(sc); SettingsPanel.Footer(sc);
   var close = UI.E(m, "title-row"); UI.B(close, Loc.T("Done", "Tamam"), () => { modal.RemoveFromHierarchy(); modal = null; }, "btn--pri");
  }
  /// <summary>S19 §05: achievements modal (unlocked ones lit, the rest show their goal).</summary>
  void ShowAchievements() {
   if (modal != null) return;
   modal = UI.E(Root, "modal-veil"); var m = UI.E(modal, "modal");
   var have = os.Host.PendingSave?.achv ?? new System.Collections.Generic.List<string>();
   var h = UI.L(m, Loc.T("Achievements", "Başarımlar") + "  " + have.Count + " / " + Game.Achievements.Length, "title-card-big"); FounderOS.Black(h);
   var sc = new ScrollView(ScrollViewMode.Vertical); sc.AddToClassList("modal-scroll"); m.Add(sc);
   foreach (var a in Game.Achievements) {
    bool got = have.Contains(a.id); var r = UI.E(sc, "achv-row" + (got ? " achv-row--got" : ""));
    var ic = UI.E(r, "achv-ico"); Img(ic, got ? "Icons/ic_trophy" : "Icons/ic_lock", "achv-ico-img");
    var c = UI.E(r, "achv-col"); var n = UI.L(c, a.name, "achv-name"); FounderOS.Bold(n); UI.L(c, a.desc, "achv-desc");
   }
   var close = UI.E(m, "title-row"); UI.B(close, Loc.T("Done", "Tamam"), () => { modal.RemoveFromHierarchy(); modal = null; }, "btn--pri");
  }
  static void Refresh(VisualElement row, Label hint) { int cur = GraphicsProfile.Current; foreach (var b in row.Children()) b.EnableInClassList("btn--sel", b.userData is int k && k == cur); hint.text = GraphicsProfile.Hints[cur]; }
  public void Hide() { if (Root != null) { Root.RemoveFromHierarchy(); Root = null; confirm = null; modal = null; } if (thumbRT != null) { thumbRT.Release(); UnityEngine.Object.Destroy(thumbRT); thumbRT = null; } }
 }

 /// <summary>S17 living key art: overlays placed in the painting's own coordinates (u, v in 0..1 of TitleBG) and animated every frame.
 /// Fairy lights and lamps glow, clouds drift past the window, the two monitors shimmer, steam rises from the mug.</summary>
 static class TitleLife {
  static Texture2D glowTex;
  static Texture2D Glow() {
   if (glowTex != null) return glowTex; const int S = 64; glowTex = new Texture2D(S, S, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "Title Glow" };
   for (int y = 0; y < S; y++) for (int x = 0; x < S; x++) { float d = new Vector2(x - S / 2f + .5f, y - S / 2f + .5f).magnitude / (S / 2f), a = Mathf.Clamp01(1 - d); glowTex.SetPixel(x, y, new Color(1, 1, 1, a * a * (3 - 2 * a))); }
   glowTex.Apply(); return glowTex;
  }
  // painting coordinates (fractions of the 1846 × 852 key art)
  static readonly Vector2[] Bulbs = { new Vector2(.293f, .018f), new Vector2(.313f, .056f), new Vector2(.337f, .079f), new Vector2(.361f, .083f), new Vector2(.386f, .067f), new Vector2(.410f, .055f), new Vector2(.439f, .015f),
   new Vector2(.614f, .014f), new Vector2(.642f, .050f), new Vector2(.676f, .074f), new Vector2(.724f, .087f), new Vector2(.762f, .086f), new Vector2(.801f, .070f), new Vector2(.831f, .045f), new Vector2(.858f, .014f) };
  static VisualElement At(VisualElement p, float u, float v, float w, float h, Color c, bool glow = true) {
   var e = new VisualElement(); e.pickingMode = PickingMode.Ignore; e.style.position = Position.Absolute;
   e.style.left = Length.Percent((u - w / 2) * 100); e.style.top = Length.Percent((v - h / 2) * 100); e.style.width = Length.Percent(w * 100); e.style.height = Length.Percent(h * 100);
   if (glow) { e.style.backgroundImage = new StyleBackground(Glow()); e.style.unityBackgroundImageTintColor = c; e.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Length) { x = Length.Percent(100), y = Length.Percent(100) }; }
   else e.style.backgroundColor = c;
   p.Add(e); return e;
  }
  static VisualElement Clip(VisualElement p, float u0, float v0, float u1, float v1) {
   var e = new VisualElement(); e.pickingMode = PickingMode.Ignore; e.style.position = Position.Absolute; e.style.overflow = Overflow.Hidden;
   e.style.left = Length.Percent(u0 * 100); e.style.top = Length.Percent(v0 * 100); e.style.width = Length.Percent((u1 - u0) * 100); e.style.height = Length.Percent((v1 - v0) * 100); p.Add(e); return e;
  }
  public static void Attach(VisualElement root, Texture2D art) {
   var layer = new VisualElement(); layer.AddToClassList("title-life"); layer.pickingMode = PickingMode.Ignore; root.Add(layer);
   void Fit() { // same rect as the scale-and-crop background
    float W = root.resolvedStyle.width, H = root.resolvedStyle.height; if (float.IsNaN(W) || W <= 0) return;
    float k = Mathf.Max(W / art.width, H / art.height), w = art.width * k, h = art.height * k;
    layer.style.left = (W - w) / 2; layer.style.top = (H - h) / 2; layer.style.width = w; layer.style.height = h;
   }
   root.RegisterCallback<GeometryChangedEvent>(_ => Fit());
   var warm = new Color(1f, .78f, .42f);
   var bulbs = Bulbs.Select(b => At(layer, b.x, b.y + .01f, .022f, .046f, warm)).ToList();
   var lamps = new[] { At(layer, .245f, .45f, .16f, .3f, new Color(1f, .7f, .35f)), At(layer, .925f, .76f, .12f, .22f, new Color(1f, .75f, .4f)), At(layer, .081f, .66f, .09f, .17f, new Color(1f, .65f, .3f)), At(layer, .962f, .24f, .07f, .13f, new Color(1f, .85f, .35f)) };
   // window: drifting clouds and blinking city windows
   var win = Clip(layer, .222f, .09f, .316f, .335f);
   var clouds = new List<(VisualElement e, float speed, float off)>();
   for (int i = 0; i < 3; i++) clouds.Add((At(win, 0, .18f + i * .17f, .7f, .16f, new Color(.78f, .62f, 1f, .42f)), .012f + i * .005f, i * .37f));
   // (blinking city windows removed: flat squares over the painting read as stray pixels in the top-left)
   // monitors: a scan shimmer and a coin bobbing over the platformer
   var mons = new[] { Clip(layer, .057f, .428f, .149f, .585f), Clip(layer, .156f, .425f, .227f, .576f) };
   var scans = mons.Select(m => At(m, .5f, 0, 1.2f, .25f, new Color(1f, 1f, 1f, .10f))).ToArray();
   var coin = At(mons[0], .72f, .38f, .09f, .1f, new Color(1f, .9f, .35f));
   // steam from the mug
   var steam = new List<VisualElement>(); for (int i = 0; i < 3; i++) steam.Add(At(layer, .21f, .56f, .012f, .05f, new Color(1, 1, 1, .5f)));
   float start = Time.realtimeSinceStartup;
   layer.schedule.Execute(() => {
    float t = Time.realtimeSinceStartup - start;
    for (int i = 0; i < bulbs.Count; i++) bulbs[i].style.opacity = .25f + .35f * Mathf.PerlinNoise(t * .9f, i * 1.7f) + .1f * Mathf.Sin(t * 2.1f + i);
    for (int i = 0; i < lamps.Length; i++) lamps[i].style.opacity = .30f + .12f * Mathf.PerlinNoise(t * .6f, 9 + i);
    foreach (var (e, sp, off) in clouds) { float x = 1.3f - Mathf.Repeat(t * sp + off, 1) * 1.9f; e.style.left = Length.Percent(x * 100 - 35); }
    for (int i = 0; i < scans.Length; i++) { float y = Mathf.Repeat(t * .28f + i * .5f, 1.4f) - .2f; scans[i].style.top = Length.Percent(y * 100 - 12); }
    coin.style.translate = new Translate(0, Mathf.Abs(Mathf.Sin(t * 2.6f)) * -8); coin.style.opacity = .75f + .25f * Mathf.Sin(t * 5);
    for (int i = 0; i < steam.Count; i++) { float k = Mathf.Repeat(t * .33f + i / 3f, 1); var e = steam[i];
     e.style.translate = new Translate(Mathf.Sin(k * 6 + i) * 6, -k * 70); e.style.opacity = Mathf.Sin(k * Mathf.PI) * .55f; e.style.scale = new Scale(new Vector3(1 + k * 1.6f, 1 + k * .8f, 1)); }
   }).Every(33);
  }
 }

 /// <summary>S10 Tutorial v2 (plan: "Çekirdek tur"): six learn-by-doing steps told by the Mentor. Each line ≤ 12 words (voice-over slot: Resources/FounderOS/Voice/mentor_{key}).
 /// Steps advance on real game events; always skippable. Progress lives in SaveData.tut3d (-1 not started, 0..5 step, 999 done).
 /// Funnel events: tut_step_start / tut_step_done / tut_skip (EventLog).</summary>
 public class Tutorial {
  public const int Done = 999; public static int StepCount => Steps.Length;
  class Step { public string key, mood = "happy", line, hint, hl; public bool next; public Func<Game, FounderOS, bool> done; public Action<FounderOS> enter; }
  readonly FounderOS os; readonly VisualElement parent; VisualElement card, lit, portrait; Label text, hint, counter, pill; Button nextBtn; int shown = -2;
  // S14: the founder explains the whole game from scratch, in their own words (portrait mood per line)
  static readonly Step[] Steps = {
   new Step { key = "garage", mood = "excited", line = "Okay! This is {company}. Let me show you how this works.", hint = "We make games, people buy them, the studio grows. That's it.", next = true, enter = o => o.Host.ZoomPunch(.7f) },
   new Step { key = "stats", mood = "unsure", line = "Top right: cash, fans and team. Cash runs out. Fans don't.", hint = "Cash pays for games and gear. Fans buy what we ship next.", hl = "stats", next = true },
   new Step { key = "code", mood = "happy", line = "Every game starts in Projects. Tap the code icon.", hint = "It's the second button on the bottom bar.", hl = "ide", done = (g, o) => o.IsOpen("ide") || g.Active != null || g.S.publishedGames > 0 },
   new Step { key = "combo", mood = "excited", line = "Pick a topic and a genre. Some combos just click.", hint = "First game? Keep the defaults and press Start Development.", hl = "start", done = (g, o) => g.Active != null || g.S.publishedGames > 0 },
   new Step { key = "work", mood = "happy", line = "Now I code. The bubble over my head shows how far I am.", hint = "When it says \"Your call!\", open the IDE and choose where I focus.", next = true },
   new Step { key = "drag", mood = "happy", line = "While I work, take a closer look. Pinch or scroll to zoom.", hint = "Zoom in, then tap me to say hi.", enter = o => { o.Host.CameraMoved = false; o.Host.CharacterTapped = false; },
    done = (g, o) => g.CannotPublish() == null || g.S.publishedGames > 0 || (o.Host.CameraMoved && o.Host.CharacterTapped) },
   new Step { key = "speed", mood = "unsure", line = "Too slow? Speed up time bottom right. Pause if you need a break.", hint = "1x, 2x, 3x. I code faster. I don't sleep more.", hl = "speed", next = true },
   new Step { key = "ship", mood = "surprised", line = "It's done! Publish before I add 'one more feature'.", hint = "Press Publish. The score card explains the review.", hl = "publish", done = (g, o) => g.S.publishedGames > 0 },
   new Step { key = "dock", mood = "happy", line = "Sales roll in for a while. Then we make the next one, bigger.", hint = "Talent hires help. Shop buys gear. Research unlocks new stuff.", hl = "dock", next = true },
   new Step { key = "goals", mood = "excited", line = "Goals are top left. Clear them and this garage becomes a studio.", hint = "That's everything. Let's make hits!", hl = "goals", next = true },
  };
  public Tutorial(FounderOS os, VisualElement parent) { this.os = os; this.parent = parent; }
  public void Live(Game g) {
   int i = g.S.tut3d;
   if (i < 0 || i >= Steps.Length || os.ReleaseOpen) { if (i < 0 || i >= Steps.Length) Hide(); else if (card != null) card.style.display = DisplayStyle.None; return; }
   var st = Steps[i];
   // step 4 waits while the build is still running; once it is ready it hands over to "ship"
   if (st.done != null && st.done(g, os)) { Advance(g); return; }
   if (card == null) Build();
   card.style.display = DisplayStyle.Flex;
   if (shown != i) {
    shown = i; text.text = Fill(st.line, g); hint.text = Fill(st.hint ?? "", g); hint.style.display = string.IsNullOrEmpty(st.hint) ? DisplayStyle.None : DisplayStyle.Flex;
    counter.text = (i + 1) + " / " + Steps.Length;
    nextBtn.style.display = st.next ? DisplayStyle.Flex : DisplayStyle.None; nextBtn.text = i == Steps.Length - 1 ? "Let's go" : "Next";
    var face = Resources.Load<Texture2D>("FounderOS/Portraits/founder_" + st.mood); if (face != null) portrait.style.backgroundImage = new StyleBackground(face);
    st.enter?.Invoke(os); os.Voice("founder_" + st.key); EventLog.Log("tut_step_start", g.S, st.key);
   }
   Light(st.hl == null ? null : os.HighlightTarget(st.hl)); // re-resolved every frame: the target may appear (IDE opened) or move
   // S14: steady highlight, no blinking
  }
  static string Fill(string s, Game g) => s.Replace("{company}", string.IsNullOrEmpty(g.S.companyName) ? "your studio" : g.S.companyName).Replace("{founder}", string.IsNullOrEmpty(g.S.look?.name) ? "your founder" : g.S.look.name);
  void Build() {
   card = UI.E(parent, "mentor");
   var head = UI.E(card, "mentor-head");
   portrait = UI.E(head, "mentor-portrait tut-face");
   var g0 = os.Host.Game; pill = UI.L(head, g0 != null && !string.IsNullOrEmpty(g0.S.look?.name) ? g0.S.look.name : "Founder", "mentor-pill tut-pill"); FounderOS.Bold(pill);
   UI.E(head, "grow");
   counter = UI.L(head, "", "mentor-count"); FounderOS.Mono(counter);
   text = UI.L(card, "", "mentor-text"); FounderOS.Bold(text);
   hint = UI.L(card, "", "mentor-hint");
   var row = UI.E(card, "mentor-row");
   UI.B(row, "Skip tutorial", () => Skip(os.Host.Game), "btn btn--ghost btn--small");
   UI.E(row, "grow");
   nextBtn = UI.B(row, "Next", () => Advance(os.Host.Game), "btn btn--cta");
  }
  void Advance(Game g) {
   int i = g.S.tut3d; if (i >= 0 && i < Steps.Length) EventLog.Log("tut_step_done", g.S, Steps[i].key);
   g.S.tut3d++; if (g.S.tut3d >= Steps.Length) Finish(g); else Game.Save(g.S);
  }
  void Skip(Game g) { EventLog.Log("tut_skip", g.S, g.S.tut3d >= 0 && g.S.tut3d < Steps.Length ? Steps[g.S.tut3d].key : "?"); Finish(g); }
  void Finish(Game g) { g.S.tut3d = Done; Game.Save(g.S); Hide(); os.Toast("Tutorial complete — the studio is yours."); }
  void Light(VisualElement e) { if (lit == e) return; if (lit != null) { lit.RemoveFromClassList("tut-hl"); lit.RemoveFromClassList("tut-hl--on"); } lit = e; lit?.AddToClassList("tut-hl"); }
  public void Hide() { Light(null); if (card != null) { card.RemoveFromHierarchy(); card = null; } shown = -2; }
 }

 /// <summary>"Main Goals" card (approved screens): three rows with checkbox, text, count and a progress bar. During the tutorial it lists the tutorial goals.</summary>
 public class GoalsPanel {
  public class Goal { public string text; public Func<SaveData, double> cur; public double target; public bool money; }
  static Goal G(string t, Func<SaveData, double> cur, double target, bool money = false) => new Goal { text = t, cur = cur, target = target, money = money };
  public static readonly Goal[] All = {
   G("Develop your first game", s => s.projects.Count, 1),
   G("Publish your first game", s => s.publishedGames, 1),
   G("Earn $250 from game sales", s => s.gameRevenue, 250, true),
   G("Reach Founder Level 2", s => s.level >= 2 ? 1 : 0, 1),
   G("Reach 250 fans", s => s.fans, 250),
   G("Publish 3 games", s => s.publishedGames, 3),
   G("Hire your first employee", s => s.staff.Count, 1),
   G("Earn $2,000 from game sales", s => s.gameRevenue, 2000, true),
   G("Make a hit game (score 6+)", s => s.goodGames, 1),
   G("Reach 5,000 fans", s => s.fans, 5000),
   G("Reach Company Level 3", s => s.companyLevel - 1, 2),
   G("Publish 10 games", s => s.publishedGames, 10),
  };
  static readonly Goal[] Tut = {
   G("Open Projects", s => s.tut3d > 1 || s.projects.Count > 0 ? 1 : 0, 1),
   G("Create your first game", s => s.projects.Count, 1),
   G("Publish the game", s => s.publishedGames, 1),
  };
  public VisualElement Root { get; private set; }
  readonly FounderOS os; readonly Label sub; readonly List<(VisualElement row, VisualElement box, Label t, Label n, VisualElement bar, VisualElement fill)> rows = new List<(VisualElement, VisualElement, Label, Label, VisualElement, VisualElement)>(); int known = -1;
  public GoalsPanel(FounderOS os, VisualElement parent) {
   this.os = os; Root = UI.E(parent, "goals");
   var head = UI.E(Root, "goals-head"); FounderOS.Ico(head, "ic_target", "goals-ico"); var h = UI.L(head, "Main Goals", "goals-title"); FounderOS.Black(h); sub = UI.L(head, "(Tutorial)", "goals-sub");
   for (int i = 0; i < 3; i++) {
    var r = UI.E(Root, "goal"); var top = UI.E(r, "goal-top");
    var box = UI.E(top, "goal-box"); FounderOS.Ico(box, "ic_check", "goal-check");
    var t = UI.L(top, "", "goal-text"); var n = UI.L(top, "", "goal-count"); FounderOS.Mono(n);
    var bar = UI.E(r, "goal-bar"); var f = UI.E(bar, "goal-fill");
    rows.Add((r, box, t, n, bar, f));
   }
   foreach (var e in Root.Query<VisualElement>().ToList()) if (e != Root) e.pickingMode = PickingMode.Ignore;
  }
  public static string Fmt(Goal x, double v) => x.money ? D.Money(v) : FounderOS.Num(v);
  public void Live(Game g, FounderOS os) {
   var s = g.S; bool tut = os.TutorialActive;
   int completeTotal = All.Count(x => x.cur(s) >= x.target);
   if (known >= 0 && completeTotal > known) { var just = All.Where(x => x.cur(s) >= x.target).Select(x => x.text).LastOrDefault(); os.Toast("Goal complete: " + just); os.Host.Celebrate(); }
   known = completeTotal;
   sub.style.display = tut ? DisplayStyle.Flex : DisplayStyle.None;
   var list = tut ? Tut.ToList() : All.Where(x => x.cur(s) < x.target).Take(3).ToList();
   for (int i = 0; i < rows.Count; i++) {
    var (row, box, t, n, bar, fill) = rows[i]; bool has = i < list.Count; row.style.visibility = has ? Visibility.Visible : Visibility.Hidden; if (!has) continue; // S13: the panel keeps its size
    var x = list[i]; double cur = Math.Min(x.cur(s), x.target); bool done = cur >= x.target; float p = (float)(cur / x.target);
    t.text = done ? "<s>" + x.text + "</s>" : x.text; box.EnableInClassList("goal-box--done", done); row.EnableInClassList("goal--done", done);
    n.text = Fmt(x, cur) + " / " + Fmt(x, x.target);
    bool showBar = x.target > 1; bar.style.visibility = showBar ? Visibility.Visible : Visibility.Hidden; fill.style.width = Length.Percent(p * 100);
   }
  }
 }

 /// <summary>"Active Project" card (approved main screen): cover tile, name, genre · platform, progress, phase and real-time ETA, Continue Coding / Publish.</summary>
 public class ProjectCard {
  public VisualElement Root { get; private set; } public Button Action { get; private set; }
  readonly FounderOS os; readonly Label name, meta, pct, phase, eta, empty, cover; readonly VisualElement fill, info, bar, coverTile; readonly Label actText; string mode = "";
  static Color[] GenreColors => System.Array.ConvertAll(new[] { 0, 1, 2, 3, 4, 5, 6 }, IdeApp.CoverColor); // S21: same covers as the Projects app
  public ProjectCard(FounderOS os, VisualElement parent) {
   this.os = os; Root = UI.E(parent, "project");
   var head = UI.E(Root, "project-head"); FounderOS.Ico(head, "ic_layers", "project-head-ico"); var h = UI.L(head, "Active Project", "project-kicker"); FounderOS.Black(h);
   info = UI.E(Root, "project-row");
   coverTile = UI.E(info, "project-cover"); cover = UI.L(coverTile, "", "project-cover-letter"); FounderOS.Black(cover);
   var col = UI.E(info, "project-col"); name = UI.L(col, "", "project-name"); FounderOS.Black(name); meta = UI.L(col, "", "project-meta");
   var br = UI.E(col, "project-bar-row"); bar = UI.E(br, "project-bar"); fill = UI.E(bar, "project-fill"); pct = UI.L(br, "", "project-pct"); FounderOS.Bold(pct);
   var r2 = UI.E(Root, "project-foot"); FounderOS.Ico(r2, "ic_code-xml", "project-foot-ico"); phase = UI.L(r2, "", "project-foot-text"); UI.E(r2, "grow"); FounderOS.Ico(r2, "ic_clock", "project-foot-ico"); eta = UI.L(r2, "", "project-foot-text"); FounderOS.Mono(eta);
   empty = UI.L(Root, "No game in development. Plan your next one in Projects.", "project-empty");
   Action = UI.TB(Root, OnAction, "cta-btn"); var ar = UI.E(Action, "ib-row"); ar.pickingMode = PickingMode.Ignore; FounderOS.Ico(ar, "ic_code-xml", "ib-ico"); actText = UI.L(ar, "", "ib-text"); actText.pickingMode = PickingMode.Ignore; FounderOS.Black(actText);
   foreach (var e in Root.Query<VisualElement>().ToList()) if (e != Root && e != Action) e.pickingMode = PickingMode.Ignore;
  }
  void OnAction() {
   var g = os.Host.Game; if (g == null) return;
   if (mode == "publish") { if (g.Publish()) Game.Save(g.S); }
   else os.Open("ide");
  }
  public void Live(Game g, bool visible) {
   Root.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None; if (!visible) return;
   var p = g.Active; bool has = p != null, ready = has && g.CannotPublish() == null;
   info.style.display = has ? DisplayStyle.Flex : DisplayStyle.None; empty.style.display = has ? DisplayStyle.None : DisplayStyle.Flex;
   phase.parent.style.display = has ? DisplayStyle.Flex : DisplayStyle.None;
   int pending = has ? Flavor.PendingPhase(p) : -1;
   mode = ready ? "publish" : has ? "code" : "new";
   actText.text = ready ? "Publish Game" : pending >= 0 ? "Make the Call" : has ? "Continue Coding" : "New Game";
   Action.EnableInClassList("cta-btn--go", ready || pending >= 0);
   if (!has) return;
   name.text = p.gameName; meta.text = D.Genres[p.genreId].name + " · " + D.Platforms[p.platformId].name;
   cover.text = p.gameName.Length > 0 ? p.gameName.Substring(0, 1).ToUpperInvariant() : "G"; coverTile.style.backgroundColor = GenreColors[p.genreId % GenreColors.Length];
   float v = Mathf.Clamp01(p.developmentProgress); fill.style.width = Length.Percent(v * 100); pct.text = Mathf.FloorToInt(v * 100) + "%";
   phase.text = ready ? "Ready to publish" : pending >= 0 ? Flavor.PhaseNames[pending] + ": waiting for you" : Calc.Phase(p);
   float left = Calc.EtaSeconds(p, g.Stats(), g.TeamDevRate) / Mathf.Max(1, os.Host.Speed); eta.text = ready ? "done" : "~" + D.FmtDur(left);
  }
 }

 /// <summary>S10 release score card (approved "Game Released" screen + plan step 5): score with reasons (Design / Graphics / Audio / Market),
 /// a one-line tip for the weakest part, launch forecast (sales, revenue, fans, reputation) and the founder's reaction. No "first 24h": there are no days.</summary>
 public class ReleaseCard {
  readonly FounderOS os; readonly VisualElement parent; VisualElement veil;
  public bool Visible => veil != null;
  public ReleaseCard(FounderOS os, VisualElement parent) { this.os = os; this.parent = parent; }
  public void Show(Game g, Project p) {
   Hide(); var st = g.Stats();
   float design = Calc.Design(p, st), gfx = Calc.GraphicsQ(p, st), audio = Calc.AudioQ(p, st), market = Calc.Market(p);
   float mkt = 1 + g.S.staff.Where(e => e.role == "mkt").Sum(e => .08f * e.skill);
   float copies = Calc.ForecastCopies(p, g.S.reputation, mkt); float revenue = copies * Calc.Net(p) * g.PayoutMul, fans = copies * Calc.FansPerCopy(p);
   float gain = Calc.RepGain(p.review); int repAfter = Calc.RepScore(g.S.reputation), repBefore = Calc.RepScore(g.S.reputation - gain);
   veil = UI.E(parent, "release-veil"); var card = UI.E(veil, "release");
   var t = UI.L(card, "GAME RELEASED!", "release-title"); FounderOS.Black(t);
   var rib = UI.L(card, p.gameName, "release-ribbon"); FounderOS.Black(rib);
   var boxes = UI.E(card, "release-boxes");
   var sb = UI.E(boxes, "release-score");
   UI.L(sb, "Review Score", "release-label");
   var sr = UI.E(sb, "release-score-row"); var big = UI.L(sr, (p.review / 10).ToString("0.0", FounderOS.Inv), "release-big"); FounderOS.Black(big); UI.L(sr, "/ 10", "release-of");
   var stars = UI.E(sb, "release-stars"); int full = Mathf.RoundToInt(p.review / 20f);
   for (int i = 0; i < 5; i++) FounderOS.Ico(stars, "ic_star_w", "release-star", i < full ? new Color(.98f, .8f, .08f) : new Color(1, 1, 1, .18f));
   var stats = UI.E(boxes, "release-stats");
   void Stat(string ico, Color tint, string label, string value) { var r = UI.E(stats, "release-stat"); FounderOS.Ico(r, ico, "release-stat-ico", tint); UI.L(r, label, "release-stat-label"); UI.E(r, "grow"); var v = UI.L(r, value, "release-stat-value"); FounderOS.Bold(v); FounderOS.Ico(r, "ic_arrow-up", "release-up"); }
   Stat("ic_chart-column", new Color(.55f, .6f, .98f), "Launch sales (forecast)", FounderOS.Num(copies) + " copies");
   Stat("ic_banknote_w", new Color(.13f, .77f, .37f), "Revenue (forecast)", D.Money(revenue));
   Stat("ic_users-round", new Color(.22f, .74f, .97f), "New fans", "+" + FounderOS.Num(fans));
   // S13: reputation is no longer shown (it still raises sales behind the scenes)
   // the mastery loop: the score opens with its reasons
   var why = UI.E(card, "release-why");
   void Part(string n, float v) { var c = UI.E(why, "release-part"); var top = UI.E(c, "row"); UI.L(top, n, "release-part-name"); UI.E(top, "grow"); var num = UI.L(top, Mathf.RoundToInt(v).ToString(), "release-part-num"); FounderOS.Bold(num); var b = UI.E(c, "release-part-bar"); var f = UI.E(b, "release-part-fill"); f.style.width = Length.Percent(Mathf.Clamp(v, 0, 100)); }
   Part("Design", design); Part("Graphics", gfx); Part("Audio", audio); Part("Market", market);
   // S10b: four critics, each with a taste and a voice (the review score is their average)
   if (p.critics != null && p.critics.Count == Flavor.Critics.Length) {
    var cr = UI.E(card, "critics"); int seed = p.gameName.Length * 31 + g.S.publishedGames * 7;
    for (int i = 0; i < Flavor.Critics.Length; i++) {
     var c = UI.E(cr, "critic"); var top = UI.E(c, "critic-top"); var on = UI.L(top, Flavor.Critics[i].outlet, "critic-outlet"); FounderOS.Bold(on); UI.E(top, "grow");
     int s = p.critics[i]; var sc = UI.L(top, (s / 10f).ToString("0.0", FounderOS.Inv), "critic-score " + (s >= 75 ? "critic--good" : s >= 55 ? "critic--ok" : "critic--bad")); FounderOS.Black(sc);
     UI.L(c, "“" + Flavor.Quote(i, s, p, seed) + "”", "critic-quote");
    }
   }
   // the tip: a genre taste the player missed first (it is learnable), else the weakest part
   string tip = null;
   if (p.repeats >= 2) tip = "Players have seen a lot of " + D.Genres[p.genreId].name + " or " + D.Topics[p.topicId].name + " lately: sales " + Mathf.RoundToInt((Balance.FatigueMul(p.repeats) - 1) * 100) + "%. Something new will sell better.";
   for (int ph = 0; ph < p.focus.Count && ph < 3 && tip == null; ph++) if (p.focus[ph] >= 0 && Flavor.Taste(p.genreId, ph, p.focus[ph]) < 0) tip = D.Genres[p.genreId].name + " players shrugged at the " + Flavor.Focuses[ph][p.focus[ph]].name.ToLowerInvariant() + " focus. Your notebook remembers.";
   if (tip == null) {
    float lo = Mathf.Min(Mathf.Min(design, gfx), Mathf.Min(audio, market));
    tip = lo == audio ? "Better audio gear will raise Audio." : lo == gfx ? "A drawing tablet or an artist will raise Graphics." : lo == design ? "Some genre and topic combos fit better. Try new ones." : "Pick a topic and platform players want.";
   }
   var tipRow = UI.E(card, "release-tip"); FounderOS.Ico(tipRow, "ic_lightbulb", "release-tip-ico"); UI.L(tipRow, tip, "release-tip-text");
   // the founder's reaction moves to a speech bubble over the character, so the card stays readable
   bool first = g.S.publishedGames <= 1;
   os.Say(first ? "Our first game is out. Pinch me." : p.review >= 75 ? "They actually like it. They LIKE it!" : p.review >= 55 ? "Solid. Not perfect. Fans want more." : "Okay. Deep breath. Next one will crush it.");
   UI.IconButton(card, "ic_play", "Continue", Hide, "cta-btn cta-btn--big");
   veil.schedule.Execute(() => veil?.AddToClassList("release-veil--in")).StartingIn(20);
  }
  public void Hide() { if (veil != null) { veil.RemoveFromHierarchy(); veil = null; } }
 }

 /// <summary>S08 world-space UI: the progress bubble above the founder, speech bubbles and "+$" sales pops, all anchored to the 3D character.</summary>
 public class WorldBubbles {
  public VisualElement Root { get; private set; }
  readonly FounderOS os; readonly VisualElement work, workFill, speech; readonly Label workText, workPct, speechText; float speechLeft, popClock, thinkClock = 14; int thoughtN; string lastPending = ""; double lastRevenue = -1;
  public WorldBubbles(FounderOS os, VisualElement parent) {
   this.os = os; Root = UI.E(parent, "world"); Root.pickingMode = PickingMode.Ignore;
   work = UI.E(Root, "bubble"); var top = UI.E(work, "bubble-top"); FounderOS.Ico(top, "ic_code-xml", "bubble-ico"); workText = UI.L(top, "", "bubble-text"); FounderOS.Bold(workText); UI.E(top, "grow"); workPct = UI.L(top, "", "bubble-pct"); FounderOS.Bold(workPct);
   var bar = UI.E(work, "bubble-bar"); workFill = UI.E(bar, "bubble-fill");
   speech = UI.E(Root, "speech"); speechText = UI.L(speech, "", "speech-text"); speech.style.display = DisplayStyle.None;
   foreach (var e in Root.Query<VisualElement>().ToList()) e.pickingMode = PickingMode.Ignore;
  }
  public void Say(string text, float seconds = 3.2f) { speechText.text = text; speechLeft = seconds; speech.style.display = DisplayStyle.Flex; }
  public void Live(Game g, Camera cam, Vector3? head) {
   if (Root.panel == null || cam == null || head == null) { Root.style.display = DisplayStyle.None; return; }
   Root.style.display = DisplayStyle.Flex;
   var p = RuntimePanelUtils.CameraTransformWorldToPanel(Root.panel, head.Value + Vector3.up * .25f, cam);
   var a = g.Active; bool ready = a != null && g.CannotPublish() == null;
   work.style.display = a != null ? DisplayStyle.Flex : DisplayStyle.None;
   if (a != null) {
    int pending = Flavor.PendingPhase(a);
    workText.text = ready ? "Ready!" : pending >= 0 ? "Your call!" : Calc.Phase(a) + "..."; workPct.text = Mathf.FloorToInt(a.developmentProgress * 100) + "%";
    workFill.style.width = Length.Percent(Mathf.Clamp01(a.developmentProgress) * 100); work.EnableInClassList("bubble--ready", ready || pending >= 0);
    // S10b: a toast once per phase decision, and the founder thinking out loud while the work runs
    string key = a.projectId + ":" + pending;
    if (pending >= 0 && key != lastPending) { lastPending = key; if (!os.TutorialActive) os.Toast(Flavor.PhaseNames[pending] + " phase: your call. Open Projects."); }
    if (pending < 0 && !ready && os.Host.Speed > 0) { thinkClock += Time.unscaledDeltaTime; if (thinkClock >= 28 && speechLeft <= 0 && !os.TutorialActive) { thinkClock = 0; Say(Flavor.Thought(Flavor.PhaseOf(a), thoughtN++), 3.6f); } }
    work.style.left = p.x - 120; work.style.top = p.y - 78;
   }
   if (speechLeft > 0) { speechLeft -= Time.unscaledDeltaTime; speech.style.left = p.x - 120; speech.style.top = p.y - (a != null ? 150 : 72); if (speechLeft <= 0) speech.style.display = DisplayStyle.None; }
   // sales pops
   popClock += Time.unscaledDeltaTime;
   if (popClock >= 2.5f) { popClock = 0; if (lastRevenue >= 0 && g.S.gameRevenue - lastRevenue >= 1) Pop("+" + D.Money(g.S.gameRevenue - lastRevenue), p); lastRevenue = g.S.gameRevenue; }
  }
  void Pop(string text, Vector2 at) {
   var l = UI.L(Root, text, "pop"); FounderOS.Bold(l); l.pickingMode = PickingMode.Ignore; l.style.left = at.x + 40; l.style.top = at.y - 10;
   l.schedule.Execute(() => l.AddToClassList("pop--up")).StartingIn(30);
   l.schedule.Execute(() => l.RemoveFromHierarchy()).StartingIn(1800);
  }
 }
}
