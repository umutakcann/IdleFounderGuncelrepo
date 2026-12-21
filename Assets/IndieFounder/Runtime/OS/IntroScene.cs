using UnityEngine;
using UnityEngine.UIElements;
namespace IndieFounder.ThreeD.OS {
 /// <summary>S13 opening conversation (user notes "Oyun içinde geçecek konuşmalar"): plays once for a new company, before the tutorial.
 /// Visual-novel style: the founder's portrait (Resources/FounderOS/Portraits/founder_{mood}) on the left, the Mentor on the right,
 /// a typed-out line, Next / Skip. Voice-over slot per line: Resources/FounderOS/Voice/intro_01 … intro_10 (played if present).
 /// Progress: SaveData.intro3d (-1 old save, 0 pending, 1 done).</summary>
 public class IntroScene {
  public struct Line { public bool mentor; public string mood, text; }
  static Line F(string mood, string t) => new Line { mood = mood, text = t };
  static Line M(string t) => new Line { mentor = true, text = t };
  // v2 (S13d): Tuber-Sim-style — short, self-aware, funny, and every line teaches the game loop (make → ship → fans → cash → upgrades).
  public static readonly Line[] Script = {
   F("unsure",    "Day one. One laptop, one garage, zero fans. Totally how empires start."),
   M(             "Hi! I'm your mentor. I've met a thousand founders. Most never shipped a single game."),
   F("surprised", "Wait. Never shipped? Like... nothing?"),
   M(             "Nothing. Don't be them. The whole job: make a game, ship it, get fans, repeat."),
   F("unsure",    "I've got {cash}. Is that a lot?"),
   M(             "It's one game's worth. Spend it on games, not on fancy furniture."),
   F("sad",       "...But the furniture looks so good."),
   M(             "Hits pay for furniture. And a bigger room. And a team. Games first."),
   F("excited",   "Fans, money, a bigger garage... I'm hyped. Let's make a game!"),
   M(             "That's the spirit. Open Projects — {company}'s first game starts now."),
  };
  readonly FounderOS os; VisualElement root, founderImg, mentorBox, founderBox; Label nameTag, text, counter; Button next; int index = -1; string full = ""; float typed; bool active;
  public bool Active => active;
  public IntroScene(FounderOS os) { this.os = os; }
  static Texture2D Portrait(string mood) => Resources.Load<Texture2D>("FounderOS/Portraits/founder_" + mood);

  public void Live(Game g, VisualElement parent) {
   if (g == null || g.S.intro3d != 0) { Hide(); return; }
   if (root == null) Build(parent, g);
   if (index < 0) Show(0, g);
   if (typed < full.Length) { typed = Mathf.Min(full.Length, typed + Time.unscaledDeltaTime * 48f); text.text = full.Substring(0, (int)typed); }
  }
  void Build(VisualElement parent, Game g) {
   active = true; root = UI.E(parent, "intro"); root.pickingMode = PickingMode.Position;
   root.RegisterCallback<ClickEvent>(_ => Advance(g));
   var stage = UI.E(root, "intro-stage"); stage.pickingMode = PickingMode.Ignore;
   founderBox = UI.E(stage, "intro-founder"); founderImg = UI.E(founderBox, "intro-founder-img");
   UI.E(stage, "grow");
   mentorBox = UI.E(stage, "intro-mentor"); var mp = UI.E(mentorBox, "intro-mentor-portrait"); var mt = Resources.Load<Texture2D>("FounderOS/Mentor");
   if (mt != null) mp.style.backgroundImage = new StyleBackground(mt); else { var l = UI.L(mp, "M", "intro-mentor-letter"); FounderOS.Black(l); }
   var box = UI.E(root, "intro-box");
   var head = UI.E(box, "intro-head"); nameTag = UI.L(head, "", "intro-name"); FounderOS.Bold(nameTag); UI.E(head, "grow"); counter = UI.L(head, "", "intro-count"); FounderOS.Mono(counter);
   text = UI.L(box, "", "intro-text"); FounderOS.Bold(text);
   var row = UI.E(box, "intro-row");
   var skip = UI.B(row, "Skip intro", () => Finish(g), "btn--ghost btn--small"); skip.RegisterCallback<ClickEvent>(e => e.StopPropagation());
   UI.E(row, "grow");
   next = UI.B(row, "Next", () => Advance(g), "btn--cta"); next.RegisterCallback<ClickEvent>(e => e.StopPropagation());
   foreach (var e in stage.Query<VisualElement>().ToList()) e.pickingMode = PickingMode.Ignore;
  }
  static string Fill(string s, Game g) => s.Replace("{company}", string.IsNullOrEmpty(g.S.companyName) ? "My studio" : g.S.companyName).Replace("{cash}", D.Money(g.S.cash)).Replace("{founder}", string.IsNullOrEmpty(g.S.look?.name) ? "Founder" : g.S.look.name);
  void Show(int i, Game g) {
   index = i; var ln = Script[i]; full = Fill(ln.text, g); typed = 0; text.text = "";
   counter.text = (i + 1) + " / " + Script.Length;
   nameTag.text = ln.mentor ? "Mentor" : (string.IsNullOrEmpty(g.S.look?.name) ? "Founder" : g.S.look.name);
   nameTag.EnableInClassList("intro-name--mentor", ln.mentor);
   if (!ln.mentor) { var t = Portrait(ln.mood); if (t != null) founderImg.style.backgroundImage = new StyleBackground(t); }
   founderBox.EnableInClassList("intro-dim", ln.mentor); mentorBox.EnableInClassList("intro-dim", !ln.mentor);
   founderBox.EnableInClassList("intro-talk", !ln.mentor); mentorBox.EnableInClassList("intro-talk", ln.mentor);
   next.text = i == Script.Length - 1 ? "Let's go" : "Next";
   os.Voice("intro_" + (i + 1).ToString("00"));
  }
  void Advance(Game g) {
   if (typed < full.Length) { typed = full.Length; text.text = full; return; } // first tap finishes the line
   if (index + 1 < Script.Length) Show(index + 1, g); else Finish(g);
  }
  void Finish(Game g) { g.S.intro3d = 1; Game.Save(g.S); EventLog.Log("intro_done", g.S, index.ToString()); Hide(); }
  public void Hide() { if (root != null) { root.RemoveFromHierarchy(); root = null; } index = -1; active = false; }
 }
}
