using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace IndieFounder {
 /// <summary>S10b "human touch": the hand-written content and the small rules around it.
 /// Development focus per phase (each genre has tastes the player learns), four critics with their own biases and voices,
 /// topic-aware game names, the founder's thoughts while working and fan mail after a release.</summary>
 public static class Flavor {
  // ---------------------------------------------------------------- development focus
  public class Focus { public string name, icon, line; public int comp; } // comp: 0 design, 1 graphics, 2 audio, 3 market, 4 everything
  public static readonly string[] PhaseNames = { "Concept", "Production", "Polish" };
  public static readonly string[] PhaseAsk = {
   "Where does the heart of this game live?",
   "Time to build it. What gets the most love?",
   "Last stretch. How do we finish it?" };
  public static readonly Focus[][] Focuses = {
   new[] { new Focus { name = "Gameplay", icon = "ic_gamepad-2_w", comp = 0, line = "Nail the core loop first." },
           new Focus { name = "Story", icon = "ic_book-open", comp = 0, line = "Characters people remember." },
           new Focus { name = "Tech", icon = "ic_wrench", comp = 4, line = "A solid engine under everything." } },
   new[] { new Focus { name = "Levels", icon = "ic_layers", comp = 0, line = "Worlds worth exploring." },
           new Focus { name = "Art", icon = "ic_sparkles", comp = 1, line = "Make every frame pretty." },
           new Focus { name = "Sound", icon = "ic_zap", comp = 2, line = "Music and juicy effects." } },
   new[] { new Focus { name = "Bug hunt", icon = "ic_check", comp = 4, line = "Fewer crashes, calmer critics." },
           new Focus { name = "Game feel", icon = "ic_sparkles", comp = 0, line = "Shake, squash, sparkle." },
           new Focus { name = "Hype", icon = "ic_users-round", comp = 3, line = "Trailers, posts, a little noise." } } };
  // per genre (Platformer, Puzzle, Action, RPG, Strategy, Horror, FPS) and phase: the focus players of that genre love, and the one they shrug at
  static readonly int[,] Loves = { { 0, 0, 1 }, { 0, 0, 0 }, { 2, 1, 1 }, { 1, 0, 0 }, { 0, 0, 0 }, { 1, 2, 1 }, { 2, 1, 2 } };
  static readonly int[,] Meh = { { 1, 2, 2 }, { 2, 1, 2 }, { 1, 0, 0 }, { 2, 2, 1 }, { 1, 1, 2 }, { 0, 0, 0 }, { 1, 0, 0 } };
  public static int Taste(int genre, int phase, int opt) => genre < 0 || genre >= Loves.GetLength(0) ? 0 : Loves[genre, phase] == opt ? 1 : Meh[genre, phase] == opt ? -1 : 0;

  /// <summary>Points a project's focus choices add to one component (0 design, 1 graphics, 2 audio, 3 market).</summary>
  public static float FocusBonus(Project p, int comp) {
   if (p.focus == null) return 0; float b = 0;
   for (int ph = 0; ph < p.focus.Count && ph < 3; ph++) {
    int o = p.focus[ph]; if (o < 0 || o > 2) continue; var f = Focuses[ph][o]; int t = Taste(p.genreId, ph, o);
    if (f.comp == 4) { if (comp != 3) b += t > 0 ? 5.5f : t < 0 ? -.5f : 2.5f; continue; } // Tech / Bug hunt: a little of everything except market
    if (comp == f.comp) b += t > 0 ? 10 : t < 0 ? -1 : 5;   // the focused part; a focus the genre's players shrug at is wasted love
    else if (comp == 0 && t > 0) b += 2;                    // a choice players of the genre love also reads as better design
   }
   return b;
  }
  public static int PhaseOf(Project p) => Mathf.Clamp(Mathf.FloorToInt(p.developmentProgress * 3 + 1e-4f), 0, 2);
  /// <summary>The phase waiting for the player's call, or -1. A phase starts at 0, 1/3 and 2/3 of the work.</summary>
  public static int PendingPhase(Project p) {
   if (p == null || p.isPublished || p.focus == null || p.developmentProgress >= 1 - 1e-5f) return -1;
   int ph = PhaseOf(p); return p.focus.Count <= ph ? ph : -1;
  }
  public static string NoteKey(int genre, int phase, int opt) => genre + ":" + phase + ":" + opt;

  // ---------------------------------------------------------------- critics
  public class Critic { public string outlet, voice; public int fav; public string[] high, mid, low; }
  public static readonly Critic[] Critics = {
   new Critic { outlet = "Pixel Post", voice = "loves a good-looking game", fav = 1,
    high = new[] { "{name} looks like a postcard you can play.", "We paused just to stare. Twice.", "Gorgeous, and somehow it runs on a toaster." },
    mid = new[] { "Pretty in places, plain in others.", "The art has charm. It just needs more of it.", "Nice palette. We wanted a few more wow moments." },
    low = new[] { "{name} looks like it was drawn during a power cut.", "Our screenshots folder is still empty.", "The art team deserves a raise. Or an art team." } },
   new Critic { outlet = "Couch Critic", voice = "only cares if it's fun", fav = 0,
    high = new[] { "One more run turned into four hours.", "{name} is the game we kept talking about at dinner.", "Tight, clever and very hard to put down." },
    mid = new[] { "Fun for an evening. Maybe two.", "A good idea that plays it a bit safe.", "Solid {genre}. Not one we'll remember in a month." },
    low = new[] { "We fell asleep on the couch. Twice.", "{name} has ideas. It forgot to make them fun.", "The controller is now under the sofa. On purpose." } },
   new Critic { outlet = "The Bassline", voice = "hears everything", fav = 2,
    high = new[] { "The soundtrack is still stuck in our heads.", "Headphones on. Trust us.", "Every jump, hit and click sounds just right." },
    mid = new[] { "The music is fine. The effects need punch.", "Good tunes, a little too few of them.", "We turned the volume up, then back down." },
    low = new[] { "We played it muted. It was better.", "The same eight-second loop, for six hours.", "{name} sounds like a fax machine with feelings." } },
   new Critic { outlet = "Indie Ledger", voice = "wants something new", fav = 5,
    high = new[] { "{topic} meets {genre}? Somehow it works.", "Fresh, a little weird, and fully its own thing.", "This is why we still play indie games." },
    mid = new[] { "Familiar ground, walked with some care.", "A safe bet from a studio that could take risks.", "Good, but we've seen this {genre} before." },
    low = new[] { "Another {topic} {genre}. We checked the date twice.", "{name} plays like a copy of a copy.", "Even the studio seems bored of this one." } } };

  /// <summary>Four critic scores (0–100). Each blends overall quality with the outlet's favourite part; Indie Ledger rewards new genre/topic combos.</summary>
  public static List<int> Scores(Project p, float quality, float[] comp, bool freshCombo, bool repeatCombo, System.Random rng) {
   var r = new List<int>();
   float bug = p.focus != null && p.focus.Count > 2 && p.focus[2] == 0 ? .5f : 1; // a bug hunt calms the critics down
   foreach (var c in Critics) {
    float fav = c.fav < 4 ? comp[c.fav] : quality + (freshCombo ? 12 : repeatCombo ? -12 : 0);
    float s = quality * .55f + fav * .45f + (float)(rng.NextDouble() * 10 - 5) * bug;
    r.Add(Mathf.RoundToInt(Mathf.Clamp(s, 5, 99)));
   }
   return r;
  }
  public static string Quote(int critic, int score, Project p, int seed) {
   var c = Critics[critic]; var pool = score >= 75 ? c.high : score >= 55 ? c.mid : c.low;
   return Fill(pool[Mathf.Abs(seed + critic * 7) % pool.Length], p);
  }
  static string Fill(string s, Project p) => s.Replace("{name}", p.gameName).Replace("{genre}", D.Genres[p.genreId].name.ToLowerInvariant()).Replace("{topic}", D.Topics[p.topicId].name);

  // ---------------------------------------------------------------- names
  static readonly string[][] NameA = {
   new[] { "Mossy", "Hollow", "Ember", "Willow", "Sunken", "Wandering", "Thistle", "Moonlit" },
   new[] { "Sunday", "Rainy", "Tiny", "Cozy", "Little", "Late", "Lazy", "Corner" },
   new[] { "Quantum", "Chrome", "Static", "Neon", "Glass", "Last", "Binary", "Paper" },
   new[] { "Orbital", "Silent", "Distant", "Lonely", "Red", "Drifting", "Zero-G", "Comet" },
   new[] { "Iron", "Crooked", "Black", "Broken", "Bannered", "Rusty", "Thorn", "Stone" },
   new[] { "Dead", "Rotten", "Quiet", "Long", "Hungry", "Last", "Night", "Undead" },
   new[] { "Golden", "Backyard", "Final", "Turbo", "Underdog", "Rainy", "Midnight", "Hometown" } };
  static readonly string[][] NameB = {
   new[] { "Crown", "Grove", "Spellbook", "Lantern", "Keep", "Wyrm", "Hearth", "Oath" },
   new[] { "Bakery", "Garden", "Apartment", "Diner", "Postcards", "Laundromat", "Rooftop", "Bookshop" },
   new[] { "Protocol", "Signal", "Circuit", "Horizon", "Android", "Echo", "Static", "Uplink" },
   new[] { "Station", "Nebula", "Outpost", "Frontier", "Moon", "Cargo", "Beacon", "Orbit" },
   new[] { "Siege", "Banner", "Abbey", "Ballad", "Bridge", "Tithe", "Joust", "Watch" },
   new[] { "Mall", "Winter", "Shift", "Suburbs", "Harvest", "Motel", "Commute", "Pantry" },
   new[] { "League", "Cup", "Rivals", "Kickoff", "Derby", "Season", "Comeback", "Shootout" } };
  public static string GameName(int topic, int genre, System.Random rng) {
   topic = Mathf.Clamp(topic, 0, NameA.Length - 1); var a = NameA[topic][rng.Next(NameA[topic].Length)]; var b = NameB[topic][rng.Next(NameB[topic].Length)];
   switch (rng.Next(5)) {
    case 0: return "The " + a + " " + b;
    case 1: return b + " of the " + a + (a.EndsWith("y") ? "" : " Ones");
    default: return a + " " + b;
   }
  }

  // ---------------------------------------------------------------- the founder thinking out loud while working
  static readonly string[][] Thoughts = {
   new[] { "Okay. Who is this game for?", "Core loop first. Everything else later.", "Fun beats features. Write that down.", "What would make a streamer scream?", "Genre locked in. No going back. (Maybe.)" },
   new[] { "This level needs a secret. Players love secrets.", "Why is the hero walking through walls again?", "That sound effect slaps. Don't touch it.", "The fans are going to lose it over this.", "Save. Save again. One more save." },
   new[] { "Found a bug. Named it Gary.", "One more pass on the jump. Just one.", "Reviewers WILL notice this. Fix it.", "Ship it? Almost. Almost.", "Who put a chicken in the final boss room?" } };
  public static string Thought(int phase, int n) { var t = Thoughts[Mathf.Clamp(phase, 0, 2)]; return t[Mathf.Abs(n) % t.Length]; }

  // ---------------------------------------------------------------- mail
  static readonly string[] FanNames = { "Mira, 14", "old_tom_plays", "speedrun_kai", "Ayla from Izmir", "a tired dad", "PixelPenguin", "Jun", "grandma_gamer" };
  static readonly string[] PartNames = { "gameplay", "graphics", "sound", "idea" };
  /// <summary>Letters that arrive after a release: one from a fan, one from the mentor.</summary>
  public static List<Mail> AfterRelease(Project p, int weakest, int bestCritic, int worstCritic, int published, System.Random rng) {
   var m = new List<Mail>(); string weak = PartNames[Mathf.Clamp(weakest, 0, 3)];
   string fan = FanNames[rng.Next(FanNames.Length)];
   string body = p.review >= 75 ? "I played " + p.gameName + " three times in a row. My mom says that's not normal. Please make another one!"
    : p.review >= 55 ? p.gameName + " was fun! The " + weak + " could be better, but I finished it and I'm telling my friends."
    : "I really wanted to like " + p.gameName + ". The " + weak + " let it down. I still think you can make something great.";
   m.Add(new Mail { from = fan, kind = "fan", subject = p.review >= 75 ? "Best game this year!!" : p.review >= 55 ? "About " + p.gameName : "Honest feedback", body = body });
   string ment = published <= 1 ? "Your first game is out. Most founders never get this far. Read the reviews, then start the next one."
    : p.review >= 75 ? Critics[bestCritic].outlet + " loved it. Enjoy today. Tomorrow, the next game matters more."
    : Critics[worstCritic].outlet + " " + Critics[worstCritic].voice + ", and they were not happy. Next time, give the " + weak + " more love.";
   m.Add(new Mail { from = "Mentor", kind = "mentor", subject = published <= 1 ? "You shipped!" : "About the reviews", body = ment });
   return m;
  }
 }

 /// <summary>A letter in the Inbox.</summary>
 [Serializable] public class Mail { public string from, kind, subject, body; public double at; public bool read;
  public string offer = ""; public int state, until, amount; public string yes = "", no = ""; // S16 event offers: state 0 open, 1 taken, 2 passed / expired
 }
}
