// Indie Founder — game rules. Line-by-line port of the web edition (game.js) so both builds play the same.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using UnityEngine;

namespace IndieFounder {
 public enum Fx { None, Speed, EnergySave, Regen, Payout, Xp, GraphicsQuality, AudioQuality, Capacity }

 [Serializable] public class StageDef { public string name, desc; public int minLevel, moveCost, rent, minExpansions; public float payout; public string[] cats; }
 [Serializable] public class BgDef { public string name, desc, icon; public int cash; public Fx effect; public float value; }
 [Serializable] public class RoomOpt { public string id, name; public int price, lvl, stage; }
 [Serializable] public class RoomCfg { public int size = 8, nx, ny; public bool building; public string bdir = ""; public double buntil; public float btotal; public string floor = "default", wall = "default", win = "classic"; public List<string> own = new List<string>(); }
 [Serializable] public class DecorDef { public string id, name, side; public int pack, price, lvl; public float tw, value; public Fx effect; public bool wall; }
 [Serializable] public class DecorEntry { public string id, wall = ""; public bool on; public float x, y, u; }
 [Serializable] public class ItemDef { public string id, cat, name; public int tier, price, lvl, stage; public Fx effect; public float value; }
 [Serializable] public class Opt { public string name; public int minLevel, cost, capacity = -1; public float value, audience = 1, priceMult = 1, work, price, decay; }
 public class LookDef { public string label; public string[] names, hex; }
 public class RoleDef { public string name, shortName, icon, color; public Func<int, string> desc; }
 public class SectorDef { public string name, icon, cond; public Func<Facts, bool> met; }
 public class Facts { public int level, companyLevel, goodGames, greatGames, unlocked; public double cash, gameRevenue; }

 [Serializable] public class Look { public string name = "Founder"; public int skin = 1, face, eyes, hair, hairColor = 1, outfit, accessory;
  public Look Clone() => (Look)MemberwiseClone();
  public int Get(string k) => k switch { "skin" => skin, "face" => face, "eyes" => eyes, "hair" => hair, "hairColor" => hairColor, "outfit" => outfit, _ => accessory };
  public void Set(string k, int v) { switch (k) { case "skin": skin = v; break; case "face": face = v; break; case "eyes": eyes = v; break; case "hair": hair = v; break; case "hairColor": hairColor = v; break; case "outfit": outfit = v; break; default: accessory = v; break; } }
 }
 [Serializable] public class Project {
  public string gameName = "", projectId = ""; public int genreId, topicId, platformId, graphicsLevel, audioLevel, sizeId, budget;
  public float developmentProgress, quality, review, popularity, salesFraction, workDone, salesRate; public int developmentDays, startDay, publishedDay, updates; public bool isPublished;
  public long totalSales; public double totalRevenue;
  public string sequelOf = ""; public float hype; public bool award; // S16b: sequel of which project, extra sales from hype, won Game of the Year
  public int trend; public float cut; // S16: how many market trends the game hit at launch (genre, topic) and a publisher's share of its sales
  public int repeats; // S11: genre + topic repeats among the last releases at launch (each costs sales)
  public List<int> focus = new List<int>(), critics = new List<int>(); // S10b: focus picked per phase (-1 = let pass) and the four critic scores
 }
 [Serializable] public class Employee { public string id, role; public int skill; public Look look = new Look(); }
 [Serializable] public class Task { public string k; public float target, prog; public bool claimed; }
 [Serializable] public class Daily { public string date = ""; public int streak; public bool allClaimed; public List<Task> tasks = new List<Task>(); }
 [Serializable] public class Rewards { public string date = ""; public int used; }
 [Serializable] public class LayoutEntry { public string key; public float x, y; }
 [Serializable] public class SaveData {
  public int version = 4; public bool created; public Look look = new Look(); public int background, sector, stage, level = 1, xp, day = 1;
  public double cash; public float energy = 100, dayClock, playSeconds, swimLeft, boostLeft; public bool resting, swimming;
  public List<string> owned = new List<string>(); public double lifetimeEarned; public string lastMessage = "";
  public string companyName = "", companyId = ""; public string startupSector = "game", brandColor = "teal", brandMark = "circle"; public int companyLevel = 1, unlockedSectors = 1, publishedGames, goodGames, greatGames, activeProject = -1;
  public float reputation; public double gameRevenue; public List<Project> projects = new List<Project>();
  public List<Employee> staff = new List<Employee>(), cand = new List<Employee>(); public int candDay = -1, candSalt;
  public Daily daily = new Daily(); public Rewards rewards = new Rewards(); public List<LayoutEntry> layout = new List<LayoutEntry>(); public List<DecorEntry> decor = new List<DecorEntry>(); public List<string> seenDecor = new List<string>(); public RoomCfg room = new RoomCfg();
  public List<Placed3D> placed3d = new List<Placed3D>(); // S06: 3D furniture positions (v3)
  public List<Placed3D> stored3d = new List<Placed3D>(); public int nextUid; public List<string> ops = new List<string>(); // S19 (v4): inventory instances, next instance number (never reused), processed purchase ids
  public int tut = -1; public long lastBackup;
  public int intro3d = -1; // S13 opening conversation: -1 old save (skip), 0 pending, 1 done
  public List<int> mktDay = new List<int>(); public string trailerFor = ""; // S17 marketing: last day each campaign ran; project that has a trailer out
  public List<string> achv = new List<string>(); public int awardYear; // S16 achievements unlocked (ids); last Indie Awards year held
  public int trendGenre = -1, trendTopic = -1, trendUntil, eventDay; public float dealCut; // S16 living market: current trend, last event day, publisher cut for the next game
  public int tut3d = -1; // S08: 3D tutorial step (-1 never seen, 999 done). Separate from the 2D-era "tut" so old saves are not confused.
  public List<Mail> mail = new List<Mail>(); public List<string> notes = new List<string>(); // S10b: Inbox letters; what the player learned about genre tastes ("genre:phase:opt:taste")
  public double fans; public bool tipsOff; // S10: player audience (1 per copy sold, 1.5 for games scoring 7+) and the Tips On/Off setting
  public Vector2 Off(string key) { foreach (var e in layout) if (e.key == key) return new Vector2(e.x, e.y); return Vector2.zero; }
  public void SetOff(string key, float x, float y) { foreach (var e in layout) if (e.key == key) { e.x = x; e.y = y; return; } layout.Add(new LayoutEntry { key = key, x = x, y = y }); }
 }
 public class Stats { public int level, capacity; public float speed, energySave, graphicsBonus, audioBonus, reputation, salesMul; }

 public static class D {
  // Feature switches (Oyun Ayarları > Ekonomi). Energy off: development never stops; Regen / EnergySave effects count as dev speed.
  // Calendar off: no "Day N" on screen; rent, salaries and sales still tick every DaySeconds of real time.
  public static bool UseEnergy = false, ShowCalendar = false;
  public static float RegenToSpeed = .2f, SaveToSpeed = .5f;
  public static string Per => ShowCalendar ? "/day" : "/min";
  public static int DaySeconds = 60, MaxEnergy = 100, SwimCost = 15; public static float BaseRegen = .5f, RestRegen = 10, SwimDuration = 6;
  public static StageDef[] Stages = {
   new StageDef { name = "Garage", desc = "No rent. Everything starts here.", minLevel = 1, cats = new[] { "desk","chair","pc","monitor","lamp","plant","coffee","poster","keyboard","mic","tablet","server" } },
   new StageDef { name = "Coworking Space", desc = "Rented desk, new connections: +15% earnings.", minLevel = 3, moveCost = 1500, rent = 60, payout = .15f, cats = new[] { "desk","chair","pc","monitor","lamp","plant","coffee","poster","shelf","keyboard","mic","tablet","server" } },
   new StageDef { name = "Small Office", desc = "Your own door, your own sign: +35% earnings.", minLevel = 6, moveCost = 6000, rent = 200, payout = .35f, cats = new[] { "desk","chair","pc","monitor","lamp","plant","coffee","poster","shelf","comfort","keyboard","mic","tablet","server" } },
  };
  public static BgDef[] Backgrounds = {
   new BgDef { name = "Self-taught", desc = "Work 8% faster, start with $300.", cash = 300, effect = Fx.Speed, value = .08f, icon = "idea" },
   new BgDef { name = "University graduate", desc = "15% more experience (XP), start with $500.", cash = 500, effect = Fx.Xp, value = .15f, icon = "xp" },
   new BgDef { name = "Ex-corporate employee", desc = "Has savings: start with $1,200.", cash = 1200, effect = Fx.None, value = 0, icon = "briefcase" },
   new BgDef { name = "Social networker", desc = "6% more earnings, start with $400.", cash = 400, effect = Fx.Payout, value = .06f, icon = "group" },
  };
  static ItemDef I(string cat, int tier, string name, int price, int lvl, int stage, Fx e, float v) => new ItemDef { id = cat + tier, cat = cat, tier = tier, name = name, price = price, lvl = lvl, stage = stage, effect = e, value = v };
  public static ItemDef[] Items = {
   I("desk",0,"Old desk",0,1,0,Fx.None,0), I("desk",1,"Wide desk",800,2,0,Fx.Speed,.05f), I("desk",2,"Standing desk",3500,5,1,Fx.Speed,.10f),
   I("chair",0,"Stool",0,1,0,Fx.None,0), I("chair",1,"Office chair",500,2,0,Fx.EnergySave,.10f), I("chair",2,"Ergonomic chair",3000,5,1,Fx.EnergySave,.20f),
   I("pc",0,"Old laptop",0,1,0,Fx.None,0), I("pc",1,"Powerful desktop PC",1200,2,0,Fx.Speed,.08f), I("pc",2,"Workstation",7000,7,2,Fx.Speed,.15f),
   I("monitor",0,"Single monitor",300,1,0,Fx.Speed,.02f), I("monitor",1,"Dual monitors",1200,3,0,Fx.Speed,.05f), I("monitor",2,"Ultrawide monitor",4000,6,1,Fx.Speed,.08f),
   I("lamp",0,"Desk lamp",150,1,0,Fx.Xp,.05f), I("lamp",1,"Floor lamp",700,3,0,Fx.Xp,.10f), I("lamp",2,"Smart lighting",2500,6,1,Fx.Xp,.15f),
   I("plant",0,"Potted cactus",100,1,0,Fx.Regen,.2f), I("plant",1,"Big house plant",600,3,0,Fx.Regen,.4f), I("plant",2,"Vertical garden",3000,7,2,Fx.Regen,.8f),
   I("coffee",0,"Kettle",200,1,0,Fx.Regen,.3f), I("coffee",1,"Coffee machine",1200,3,1,Fx.Regen,.6f), I("coffee",2,"Espresso bar",5000,7,2,Fx.Regen,1.2f),
   I("poster",0,"Inspiration poster",150,1,0,Fx.Payout,.02f), I("poster",1,"Neon sign",1500,4,1,Fx.Payout,.05f), I("poster",2,"Arcade machine",5000,8,2,Fx.Payout,.10f),
   I("shelf",0,"Wall shelf",250,2,1,Fx.Xp,.05f), I("shelf",1,"Bookcase",900,4,1,Fx.Xp,.10f), I("shelf",2,"Library wall",3500,7,2,Fx.Xp,.20f),
   I("comfort",0,"Beanbag",400,6,2,Fx.Regen,.2f), I("comfort",1,"Sofa",2000,6,2,Fx.Regen,.5f), I("comfort",2,"Chill corner",6000,8,2,Fx.Regen,1.0f),
   I("keyboard",0,"Membrane keyboard",150,1,0,Fx.Speed,.03f), I("keyboard",1,"Mechanical keyboard",600,3,0,Fx.Speed,.06f), I("keyboard",2,"Programmer keyboard",2500,7,1,Fx.Speed,.10f),
   I("mic",0,"USB microphone",200,2,0,Fx.AudioQuality,6), I("mic",1,"Studio microphone",1200,5,0,Fx.AudioQuality,12), I("mic",2,"Vocal booth",6000,9,2,Fx.AudioQuality,20),
   I("tablet",0,"Drawing tablet",300,2,0,Fx.GraphicsQuality,6), I("tablet",1,"Pen display",2000,5,0,Fx.GraphicsQuality,12), I("tablet",2,"Pro pen display",7000,9,2,Fx.GraphicsQuality,20),
   I("server",0,"Home server",1500,4,0,Fx.Capacity,1), I("server",1,"Rack server",8000,8,1,Fx.Capacity,2), I("server",2,"Cloud cluster",30000,14,2,Fx.Capacity,3),
  };
  public static readonly Dictionary<string, RoomOpt[]> RoomOpts = new Dictionary<string, RoomOpt[]> {
   { "floor", new[] { new RoomOpt { id = "default", name = "Original", price = 0, lvl = 1, stage = 0 }, new RoomOpt { id = "concrete", name = "Polished concrete", price = 300, lvl = 1, stage = 0 }, new RoomOpt { id = "carpet", name = "Blue carpet", price = 500, lvl = 1, stage = 0 }, new RoomOpt { id = "oak", name = "Oak planks", price = 600, lvl = 2, stage = 0 }, new RoomOpt { id = "checker", name = "Checker tiles", price = 800, lvl = 2, stage = 0 }, new RoomOpt { id = "parquet", name = "Parquet", price = 1200, lvl = 3, stage = 0 }, new RoomOpt { id = "walnut", name = "Walnut planks", price = 1500, lvl = 3, stage = 0 }, new RoomOpt { id = "marble", name = "White marble", price = 3000, lvl = 5, stage = 0 }, new RoomOpt { id = "darkmarble", name = "Black marble", price = 3500, lvl = 6, stage = 0 } } },
   { "wall", new[] { new RoomOpt { id = "default", name = "Original", price = 0, lvl = 1, stage = 0 }, new RoomOpt { id = "paint_cream", name = "Cream paint", price = 200, lvl = 1, stage = 0 }, new RoomOpt { id = "paint_sage", name = "Sage paint", price = 200, lvl = 1, stage = 0 }, new RoomOpt { id = "paint_sky", name = "Sky paint", price = 200, lvl = 1, stage = 0 }, new RoomOpt { id = "paint_blush", name = "Blush paint", price = 200, lvl = 1, stage = 0 }, new RoomOpt { id = "paint_mint", name = "Mint paint", price = 200, lvl = 1, stage = 0 }, new RoomOpt { id = "paint_charcoal", name = "Charcoal paint", price = 300, lvl = 2, stage = 0 }, new RoomOpt { id = "concrete", name = "Concrete", price = 500, lvl = 2, stage = 0 }, new RoomOpt { id = "stripes", name = "Striped wallpaper", price = 700, lvl = 2, stage = 0 }, new RoomOpt { id = "brick", name = "Red brick", price = 900, lvl = 3, stage = 0 }, new RoomOpt { id = "tiles", name = "White tiles", price = 1000, lvl = 3, stage = 0 }, new RoomOpt { id = "wood", name = "Wood panels", price = 1400, lvl = 4, stage = 0 } } },
   { "win", new[] { new RoomOpt { id = "classic", name = "Classic", price = 0, lvl = 1, stage = 0 }, new RoomOpt { id = "none", name = "No window", price = 0, lvl = 1, stage = 0 }, new RoomOpt { id = "twin", name = "Twin windows", price = 1500, lvl = 2, stage = 0 }, new RoomOpt { id = "panorama", name = "Panorama", price = 4000, lvl = 4, stage = 0 } } } };
  public static readonly (string k, string label)[] RoomKinds = { ("floor", "Floor"), ("wall", "Walls"), ("win", "Windows") };
  // room expansion (Tuber-style): start 6x6, one row per step, walls alternate; cash + build time
  public static int RoomMin = 6, RoomMax = 9; public static int ExpandSteps => (RoomMax - RoomMin) * 2;
  // One entry per expansion step; steps past the end reuse the last value (price stays flat).
  public static int[] ExpandPrices = { 200, 400, 800, 1600, 3200, 5000 }, ExpandLevels = { 2, 3, 5, 6, 8, 10 }, ExpandTimes = { 20, 45, 90, 180, 300, 480 };
  static int At(int[] a, int i, int def) => a == null || a.Length == 0 ? def : a[Mathf.Clamp(i, 0, a.Length - 1)];
  public static int ExpandPrice(int i) => At(ExpandPrices, i, 5000);
  public static int ExpandLevel(int i) => At(ExpandLevels, i, 10);
  public static int ExpandTime(int i) => At(ExpandTimes, i, 480);
  public static string FmtDur(float s) => s >= 60 ? Mathf.FloorToInt(s / 60) + "m " + Mathf.FloorToInt(s % 60).ToString("00") + "s" : Mathf.CeilToInt(s) + "s";
  public static string[] DecorPackNames = { "Garage finds", "Small studio", "Office HQ", "Cosmetics", "Cozy home" };
  public static int[] DecorPackStage = { 0, 1, 2, 0, 0 };
  public static DecorDef[] Decor = {
   new DecorDef { id = "whiteboard", name = "Whiteboard", pack = 0, tw = 2.6f, price = 180, lvl = 1, effect = Fx.Xp, value = 0.03f, wall = true, side = "L" },
   new DecorDef { id = "fridge", name = "Sticker fridge", pack = 0, tw = 1.8f, price = 250, lvl = 1, effect = Fx.Regen, value = 0.15f, wall = false },
   new DecorDef { id = "cans", name = "Energy drink stack", pack = 0, tw = 1.0f, price = 60, lvl = 1, effect = Fx.Regen, value = 0.1f, wall = false },
   new DecorDef { id = "fchair", name = "Folding chair", pack = 0, tw = 1.3f, price = 40, lvl = 1, effect = Fx.Regen, value = 0.05f, wall = false },
   new DecorDef { id = "boxes", name = "Box pile", pack = 0, tw = 2.2f, price = 20, lvl = 1, effect = Fx.None, value = 0f, wall = false },
   new DecorDef { id = "trestle", name = "Trestle table", pack = 0, tw = 3.6f, price = 220, lvl = 2, effect = Fx.Xp, value = 0.03f, wall = false },
   new DecorDef { id = "router", name = "Wi-Fi router", pack = 0, tw = 1.0f, price = 120, lvl = 1, effect = Fx.Payout, value = 0.01f, wall = false },
   new DecorDef { id = "pizza", name = "Pizza boxes", pack = 0, tw = 1.5f, price = 25, lvl = 1, effect = Fx.Regen, value = 0.05f, wall = false },
   new DecorDef { id = "beanbag", name = "Beanbag", pack = 0, tw = 1.9f, price = 150, lvl = 2, effect = Fx.Regen, value = 0.15f, wall = false },
   new DecorDef { id = "retropc", name = "Retro computer", pack = 0, tw = 1.8f, price = 300, lvl = 3, effect = Fx.Xp, value = 0.04f, wall = false },
   new DecorDef { id = "wdesk", name = "Wooden table", pack = 1, tw = 3.8f, price = 600, lvl = 3, effect = Fx.Xp, value = 0.04f, wall = false },
   new DecorDef { id = "arcade", name = "Arcade cabinet", pack = 1, tw = 2.0f, price = 1800, lvl = 4, effect = Fx.Payout, value = 0.03f, wall = false },
   new DecorDef { id = "espresso", name = "Espresso station", pack = 1, tw = 1.4f, price = 900, lvl = 3, effect = Fx.Regen, value = 0.3f, wall = false },
   new DecorDef { id = "sofa", name = "Grey sofa", pack = 1, tw = 3.2f, price = 1100, lvl = 3, effect = Fx.Regen, value = 0.3f, wall = false },
   new DecorDef { id = "books", name = "Bookshelf", pack = 1, tw = 2.0f, price = 700, lvl = 3, effect = Fx.Xp, value = 0.05f, wall = false },
   new DecorDef { id = "flamp", name = "Floor lamp", pack = 1, tw = 0.9f, price = 350, lvl = 3, effect = Fx.Xp, value = 0.03f, wall = false },
   new DecorDef { id = "cork", name = "Cork board", pack = 1, tw = 2.0f, price = 250, lvl = 3, effect = Fx.Xp, value = 0.03f, wall = true, side = "R" },
   new DecorDef { id = "dualdesk", name = "Dual-monitor desk", pack = 1, tw = 3.4f, price = 1500, lvl = 4, effect = Fx.Payout, value = 0.03f, wall = false },
   new DecorDef { id = "gchair", name = "Gaming chair", pack = 1, tw = 1.5f, price = 800, lvl = 4, effect = Fx.Regen, value = 0.2f, wall = false },
   new DecorDef { id = "monstera", name = "Monstera plant", pack = 1, tw = 1.5f, price = 300, lvl = 3, effect = Fx.Regen, value = 0.2f, wall = false },
   new DecorDef { id = "nas", name = "Server box", pack = 1, tw = 1.6f, price = 1200, lvl = 4, effect = Fx.Payout, value = 0.02f, wall = false },
   new DecorDef { id = "tridesk", name = "Triple-monitor desk", pack = 2, tw = 3.6f, price = 4000, lvl = 6, effect = Fx.Payout, value = 0.05f, wall = false },
   new DecorDef { id = "glassdesk", name = "Glass meeting table", pack = 2, tw = 4.2f, price = 3000, lvl = 6, effect = Fx.Xp, value = 0.06f, wall = false },
   new DecorDef { id = "tvwall", name = "Big screen", pack = 2, tw = 2.8f, price = 3500, lvl = 6, effect = Fx.Payout, value = 0.04f, wall = true, side = "R" },
   new DecorDef { id = "ergo", name = "Ergonomic chair", pack = 2, tw = 1.4f, price = 1500, lvl = 6, effect = Fx.Regen, value = 0.25f, wall = false },
   new DecorDef { id = "foosball", name = "Foosball table", pack = 2, tw = 3.2f, price = 2500, lvl = 6, effect = Fx.Regen, value = 0.4f, wall = false },
   new DecorDef { id = "kitchen", name = "Kitchen counter", pack = 2, tw = 3.8f, price = 4000, lvl = 7, effect = Fx.Regen, value = 0.5f, wall = false },
   new DecorDef { id = "trophy", name = "Trophy cabinet", pack = 2, tw = 1.6f, price = 5000, lvl = 8, effect = Fx.Payout, value = 0.05f, wall = false },
   new DecorDef { id = "vending", name = "Vending & aquarium", pack = 2, tw = 2.4f, price = 4500, lvl = 7, effect = Fx.Regen, value = 0.4f, wall = false },
   new DecorDef { id = "catbasket", name = "Cat basket", pack = 3, tw = 2.0f, price = 500, lvl = 4, effect = Fx.Regen, value = 0.2f, wall = false },
   new DecorDef { id = "console", name = "Console corner", pack = 3, tw = 2.8f, price = 1600, lvl = 5, effect = Fx.Regen, value = 0.3f, wall = false },
   new DecorDef { id = "lava", name = "Lava lamp", pack = 3, tw = 0.7f, price = 300, lvl = 4, effect = Fx.Xp, value = 0.03f, wall = false },
   new DecorDef { id = "neon", name = "Gamepad neon sign", pack = 3, tw = 2.2f, price = 1200, lvl = 5, effect = Fx.Payout, value = 0.03f, wall = true, side = "L" },
   new DecorDef { id = "vinyl", name = "Record player", pack = 3, tw = 2.0f, price = 1400, lvl = 5, effect = Fx.Xp, value = 0.05f, wall = false },
   new DecorDef { id = "c_armchair", name = "Blue armchair", pack = 4, tw = 2.3f, price = 450, lvl = 2, effect = Fx.Regen, value = 0.15f, wall = false },
   new DecorDef { id = "c_recliner", name = "Red recliner", pack = 4, tw = 2.6f, price = 700, lvl = 3, effect = Fx.Regen, value = 0.2f, wall = false },
   new DecorDef { id = "c_couch", name = "Long blue couch", pack = 4, tw = 3.9f, price = 1200, lvl = 4, effect = Fx.Regen, value = 0.3f, wall = false },
   new DecorDef { id = "c_loveseat", name = "Pink loveseat", pack = 4, tw = 3.0f, price = 950, lvl = 3, effect = Fx.Regen, value = 0.25f, wall = false },
   new DecorDef { id = "c_coffeetbl", name = "Round coffee table", pack = 4, tw = 2.1f, price = 220, lvl = 2, effect = Fx.Regen, value = 0.05f, wall = false },
   new DecorDef { id = "c_stool", name = "Wooden stool", pack = 4, tw = 1.2f, price = 60, lvl = 1, effect = Fx.Regen, value = 0.05f, wall = false },
   new DecorDef { id = "c_pcchair", name = "Pink office chair", pack = 4, tw = 1.9f, price = 500, lvl = 2, effect = Fx.Regen, value = 0.15f, wall = false },
   new DecorDef { id = "c_standdesk", name = "Standing desk", pack = 4, tw = 2.7f, price = 900, lvl = 3, effect = Fx.Xp, value = 0.04f, wall = false },
   new DecorDef { id = "c_shelf", name = "Wooden shelf", pack = 4, tw = 1.8f, price = 400, lvl = 2, effect = Fx.Xp, value = 0.03f, wall = false },
   new DecorDef { id = "c_wardrobe", name = "Teal wardrobe", pack = 4, tw = 1.6f, price = 650, lvl = 3, effect = Fx.None, value = 0f, wall = false },
   new DecorDef { id = "c_nightstand", name = "Little drawer", pack = 4, tw = 1.3f, price = 180, lvl = 1, effect = Fx.None, value = 0f, wall = false },
   new DecorDef { id = "c_longtable", name = "Dark wood table", pack = 4, tw = 3.1f, price = 800, lvl = 3, effect = Fx.Xp, value = 0.03f, wall = false },
   new DecorDef { id = "c_pc", name = "Pastel PC setup", pack = 4, tw = 1.7f, price = 1100, lvl = 3, effect = Fx.Payout, value = 0.02f, wall = false },
   new DecorDef { id = "c_books", name = "Book row", pack = 4, tw = 1.2f, price = 90, lvl = 1, effect = Fx.Xp, value = 0.02f, wall = false },
   new DecorDef { id = "c_guitar", name = "Acoustic guitar", pack = 4, tw = 1.8f, price = 380, lvl = 2, effect = Fx.Regen, value = 0.1f, wall = false },
   new DecorDef { id = "c_bike", name = "Exercise bike", pack = 4, tw = 2.0f, price = 1500, lvl = 5, effect = Fx.Regen, value = 0.3f, wall = false },
   new DecorDef { id = "c_lamp", name = "Tripod lamp", pack = 4, tw = 1.2f, price = 260, lvl = 2, effect = Fx.Xp, value = 0.02f, wall = false },
   new DecorDef { id = "c_clock", name = "Grandfather clock", pack = 4, tw = 1.4f, price = 1300, lvl = 5, effect = Fx.None, value = 0f, wall = false },
   new DecorDef { id = "c_rccar", name = "RC car", pack = 4, tw = 0.8f, price = 150, lvl = 1, effect = Fx.Regen, value = 0.05f, wall = false },
   new DecorDef { id = "c_pic_flower", name = "Flower print", pack = 4, tw = 1.4f, price = 140, lvl = 1, effect = Fx.Xp, value = 0.02f, wall = true, side = "L" },
   new DecorDef { id = "c_pic_orbit", name = "Orbit print", pack = 4, tw = 1.5f, price = 160, lvl = 2, effect = Fx.Xp, value = 0.02f, wall = true, side = "L" },
   new DecorDef { id = "c_pic_prism", name = "Prism print", pack = 4, tw = 1.4f, price = 220, lvl = 2, effect = Fx.Xp, value = 0.03f, wall = true, side = "L" },
   new DecorDef { id = "c_fridge", name = "Pastel fridge", pack = 4, tw = 1.8f, price = 700, lvl = 3, effect = Fx.Regen, value = 0.2f, wall = false },
   new DecorDef { id = "c_cabinet", name = "Peach cabinet", pack = 4, tw = 1.7f, price = 420, lvl = 2, effect = Fx.None, value = 0f, wall = false },
   new DecorDef { id = "c_flower", name = "Potted daisy", pack = 4, tw = 0.8f, price = 80, lvl = 1, effect = Fx.Regen, value = 0.05f, wall = false },
   new DecorDef { id = "c_plant", name = "Leafy plant", pack = 4, tw = 1.1f, price = 200, lvl = 2, effect = Fx.Regen, value = 0.1f, wall = false },
   new DecorDef { id = "c_palm", name = "Tall palm", pack = 4, tw = 2.2f, price = 450, lvl = 3, effect = Fx.Regen, value = 0.15f, wall = false },
   // S19 (Master design §08–§09): workstation parts, rugs, ceiling and wall pieces. Prices are base values (x Balance.decorPriceMult).
   new DecorDef { id = "desk_wood", name = "Wooden Desk", pack = 0, tw = 2.6f, price = 80, lvl = 1, effect = Fx.None, value = 0f },
   new DecorDef { id = "chair_office", name = "Founder Chair", pack = 0, tw = 1.2f, price = 60, lvl = 1, effect = Fx.Speed, value = 0.03f },
   new DecorDef { id = "pc_starter", name = "Starter PC", pack = 0, tw = 1f, price = 150, lvl = 1, effect = Fx.Speed, value = 0.05f },
   new DecorDef { id = "desklamp", name = "Desk Lamp", pack = 0, tw = .8f, price = 20, lvl = 1, effect = Fx.Xp, value = 0.01f },
   new DecorDef { id = "rug_soft", name = "Soft Rug", pack = 0, tw = 3f, price = 40, lvl = 1, effect = Fx.None, value = 0f },
   new DecorDef { id = "poster_game", name = "Game Poster", pack = 0, tw = 1.6f, price = 30, lvl = 1, effect = Fx.Xp, value = 0.01f, wall = true, side = "L" },
   new DecorDef { id = "ceil_lamp", name = "Pendant Lamp", pack = 0, tw = 1f, price = 50, lvl = 2, effect = Fx.Xp, value = 0.01f },
   new DecorDef { id = "rgb_strip", name = "RGB Light Strip", pack = 0, tw = 2.4f, price = 80, lvl = 2, effect = Fx.Xp, value = 0.01f, wall = true, side = "R" },
   new DecorDef { id = "coffee_maker", name = "Coffee Machine", pack = 0, tw = 1f, price = 130, lvl = 2, effect = Fx.Speed, value = 0.02f },
   new DecorDef { id = "monitor_dual", name = "Dual Monitor", pack = 0, tw = 1f, price = 230, lvl = 3, effect = Fx.Speed, value = 0.04f },
   new DecorDef { id = "server_rack", name = "Server Rack", pack = 0, tw = 1.4f, price = 500, lvl = 4, effect = Fx.Payout, value = 0.02f },
   new DecorDef { id = "meeting_table", name = "Meeting Table", pack = 0, tw = 3.6f, price = 400, lvl = 4, effect = Fx.Xp, value = 0.04f },
   new DecorDef { id = "pro_station", name = "Pro Workstation", pack = 0, tw = 2.8f, price = 2830, lvl = 12, effect = Fx.Speed, value = 0.12f },
  };
  public static readonly float[][] DecorSlots = { new[]{1.0f,6.6f}, new[]{3.0f,7.1f}, new[]{5.2f,7.1f}, new[]{7.1f,5.6f}, new[]{7.2f,3.0f}, new[]{1.0f,4.4f}, new[]{6.9f,7.1f}, new[]{5.6f,4.6f}, new[]{2.6f,5.0f}, new[]{4.2f,5.6f}, new[]{6.3f,2.6f}, new[]{7.0f,1.9f} };
  public static DecorDef DecorItem(string id) { foreach (var d in Decor) if (d.id == id) return d; return null; }
  public static ItemDef Item(string id) { foreach (var i in Items) if (i.id == id) return i; return null; }
  public static readonly string[] EquipCats = { "pc","monitor","keyboard","chair","mic","tablet","server" }, DecorCats = { "desk","lamp","plant","coffee","poster","shelf","comfort" };
  public static readonly string[] AllCats = { "desk","chair","pc","monitor","lamp","plant","coffee","poster","shelf","comfort","keyboard","mic","tablet","server" };
  public static readonly Dictionary<string, string> CatLabel = new Dictionary<string, string> { {"desk","Desk"},{"chair","Chair"},{"pc","Computer"},{"monitor","Monitor"},{"lamp","Lighting"},{"plant","Plant"},{"coffee","Drinks"},{"poster","Decor"},{"shelf","Shelf"},{"comfort","Lounge"},{"keyboard","Keyboard"},{"mic","Microphone"},{"tablet","Drawing"},{"server","Server"} };
  public static string Pct(float v) => Mathf.RoundToInt(v * 100).ToString();
  public static string EffectLabel(Fx e, float v) {
   if (!UseEnergy && e == Fx.Regen) return "+" + Pct(v * RegenToSpeed) + "% speed";
   if (!UseEnergy && e == Fx.EnergySave) return "+" + Pct(v * SaveToSpeed) + "% speed";
   switch (e) { case Fx.Speed: return "+" + Pct(v) + "% speed"; case Fx.EnergySave: return "-" + Pct(v) + "% energy use"; case Fx.Regen: return "+" + v.ToString("0.0", CultureInfo.InvariantCulture) + " energy/s";
    case Fx.Payout: return "+" + Pct(v) + "% earnings"; case Fx.Xp: return "+" + Pct(v) + "% XP"; case Fx.GraphicsQuality: return "+" + v + " graphics quality";
    case Fx.AudioQuality: return "+" + v + " audio quality"; case Fx.Capacity: return "capacity " + v + " (big projects)"; default: return "starter item"; }
  }
  public static int XpBase = 100, XpPerLevel = 80;
  public static int XpToNext(int l) => Balance.XpToNext(l); // S11: 240 · 1.55^(L-1), from balance.json
  public static readonly Dictionary<string, LookDef> LookOpts = new Dictionary<string, LookDef> {
   { "skin", new LookDef { label = "SKIN TONE", names = new[] { "Light","Wheat","Bronze","Tan","Dark","Deep" }, hex = new[] { "F6D7C3","E8B894","C98E64","A86B45","7A4A2E","4E2F1D" } } },
   { "face", new LookDef { label = "FACE SHAPE", names = new[] { "Oval","Round","Square","Long" } } },
   { "eyes", new LookDef { label = "EYE COLOR", names = new[] { "Brown","Hazel","Green","Blue","Gray" }, hex = new[] { "4B2E1E","7A5A2B","3E7A4A","3D6FB6","7D8794" } } },
   { "hair", new LookDef { label = "HAIR", names = new[] { "Short","Curly","Long","Bun","Mohawk","Bald" } } },
   { "hairColor", new LookDef { label = "HAIR COLOR", names = new[] { "Black","Brown","Light brown","Blonde","Red","Purple" }, hex = new[] { "1F1A17","4A2C1B","8A5A35","E3C16F","B5452A","7B5CC9" } } },
   { "outfit", new LookDef { label = "OUTFIT", names = new[] { "Hoodie","Shirt","T-shirt","Jacket","Sporty" }, hex = new[] { "3F4C6B","E9E4D8","2BB39A","26324A","EE8B45" } } },
   { "accessory", new LookDef { label = "ACCESSORY", names = new[] { "None","Glasses","Cap","Headphones","Beanie" } } },
  };
  public static readonly string[] LookKeys = { "skin","face","eyes","hair","hairColor","outfit","accessory" };

  // ---- game studio
  static Opt O(string n, int lvl, float val = 0, int cost = 0) => new Opt { name = n, minLevel = lvl, value = val, cost = cost };
  public static Opt[] Genres = { O("Platformer",1), O("Puzzle",1), O("Action",3), O("RPG",5), O("Strategy",7), O("Horror",9), O("FPS",12) };
  public static Opt[] Topics = { O("Fantasy",1,60), O("Slice of life",1,50), O("Sci-fi",3,65), O("Space",4,60), O("Medieval",6,62), O("Zombies",8,70), O("Sports",10,66) };
  public static Opt[] Platforms = { new Opt { name = "PC", minLevel = 1, cost = 0, audience = 1, priceMult = 1 }, new Opt { name = "Mobile", minLevel = 6, cost = 200, audience = 1.6f, priceMult = .5f }, new Opt { name = "Console", minLevel = 12, cost = 2500, audience = 1.1f, priceMult = 1.6f } };
  public static Opt[] Graphics = { O("2D Simple",1,40,0), O("2D Pixel Art",3,58,150), O("3D Low-poly",7,72,800), O("3D Realistic",14,88,4000) };
  public static Opt[] Audio = { O("Basic",1,40,0), O("Studio",4,62,300), O("Orchestral",10,85,2500) };
  public static Opt[] Sizes = {
   new Opt { name = "Mini", minLevel = 1, capacity = 0, work = 60, audience = 1, price = 4, decay = 90 }, new Opt { name = "Small", minLevel = 4, capacity = 0, work = 160, audience = 1.6f, price = 7, decay = 110 },
   new Opt { name = "Medium", minLevel = 8, capacity = 1, work = 400, audience = 3, price = 12, decay = 130 }, new Opt { name = "Large", minLevel = 15, capacity = 2, work = 1000, audience = 6, price = 20, decay = 150 } };
  public static int BudgetStep = 50, MaxBudgetPerSize = 300, MaxUpdates = 3; public static float PlatformCut = .30f, EnergyPerWorkPoint = 1.2f, BasePeakSales = 5.1f, UpdateQuality = 4, UpdatePopularity = .25f, UpdateEnergy = 20;
  public static readonly int[,] Fit = { {80,70,60,65,55,50,40},{60,85,55,50,45,35,40},{65,40,80,75,70,85,55},{95,45,75,70,90,60,30},{70,40,80,85,90,55,50},{55,50,60,55,50,95,20},{40,30,85,70,45,90,50} };
  public static readonly int[,] Pop = { {60,75,70},{55,90,40},{70,60,80},{80,55,75},{85,50,50},{70,45,65},{90,40,85} };
  public static readonly string[] NameA = { "Lost","Last","Neon","Hidden","Flying","Silent","Golden","Tiny","Dark","Shiny","Endless","Crazy" };
  public static readonly string[] NameB = { "Kingdom","Island","Robot","Forest","Star","Castle","City","Hero","Maze","Dragon","Planet","Quest" };

  // ---- empire
  public static int[] CompanyGames = { 1,3,5,8,12,18,25 }; public static double[] CompanyRev = { 0,1500,8000,30000,100000,300000,1000000 };
  public static readonly SectorDef[] Sectors = {
   new SectorDef { name = "Game Studio", icon = "game", cond = "Start", met = f => true },
   new SectorDef { name = "Software Company", icon = "pc", cond = "First hit game (score 60+)", met = f => f.goodGames >= 1 },
   new SectorDef { name = "Web Agency", icon = "web", cond = "Company level 3", met = f => f.companyLevel >= 3 },
   new SectorDef { name = "E-commerce", icon = "cart", cond = "$20,000 cash and Level 8", met = f => f.cash >= 20000 && f.level >= 8 },
   new SectorDef { name = "Mobile App Company", icon = "app", cond = "Software company + company level 5", met = f => (f.unlocked & 2) != 0 && f.companyLevel >= 5 },
   new SectorDef { name = "Publishing Company", icon = "rocket", cond = "3 games scoring 70+", met = f => f.greatGames >= 3 },
   new SectorDef { name = "Tech Company", icon = "chart", cond = "$250,000 total game revenue", met = f => f.gameRevenue >= 250000 },
   new SectorDef { name = "Investment Holding", icon = "briefcase", cond = "Company level 7 and $500,000 cash", met = f => f.companyLevel >= 7 && f.cash >= 500000 },
  };
  // ---- staff
  public static readonly Dictionary<string, RoleDef> Roles = new Dictionary<string, RoleDef> {
   { "dev", new RoleDef { name = "Programmer", shortName = "Code", icon = "pc", color = "4C9BFF", desc = s => "+" + (0.3f * s).ToString("0.0", CultureInfo.InvariantCulture) + " work/s, keeps working while you rest" } },
   { "art", new RoleDef { name = "Artist", shortName = "Art", icon = "poster", color = "FF5FA2", desc = s => "+" + (4 * s) + " graphics quality" } },
   { "snd", new RoleDef { name = "Sound designer", shortName = "Sound", icon = "mic", color = "8B7CFF", desc = s => "+" + (4 * s) + " audio quality" } },
   { "mkt", new RoleDef { name = "Marketer", shortName = "Marketing", icon = "chart", color = "FF8A4C", desc = s => "+" + (8 * s) + "% sales" } },
  };
  public static readonly string[] RoleKeys = { "dev","art","snd","mkt" }, SkillNames = { "", "Junior", "Mid-level", "Senior" };
  public static int[] SalaryBy = { 0, 15, 35, 70 }, StaffCap = { 1, 3, 5 }; public static int HireLevel = 2;
  public static readonly string[] FirstNames = { "Ava","Max","Zoe","Sam","Ella","Kai","Nora","Liam","Emma","Leo","Mia","Noah","Lina","Omar","Yuki","Ines","Ravi","Sofia","Jonah","Ece" };
  public static readonly string[] GoalKeys = { "publish","earn","buy","develop","swim","update","hire","play" };
  public static readonly Dictionary<string, (string name, string desc)> RewardDefs = new Dictionary<string, (string, string)> {
   { "energy", ("Refill energy", "Your energy instantly goes to 100.") }, { "boost", ("2x sales for 2 min", "All your games sell double for 2 minutes.") }, { "cand", ("New candidates", "3 new job candidates arrive.") }, { "build", ("Finish construction", "Your room expansion finishes right away.") } };
  public static int RewardLimit = 5;

  public static string Money(double v) => (v < 0 ? "-" : "") + "$" + Math.Abs(Math.Round(v)).ToString("#,0", CultureInfo.InvariantCulture);
  public static string R1(float v) => (Mathf.Round(v * 10) / 10f).ToString("0.0", CultureInfo.InvariantCulture);
  public static float C100(float v) => Mathf.Clamp(v, 0, 100);
 }

 public static class Calc {
  public static Opt Size(Project p) => D.Sizes[p.sizeId];
  public static int MaxBudget(int s) => D.MaxBudgetPerSize * (s + 1);
  static float BudgetBonus(Project p) => 10 * Mathf.Min(1, p.budget / (float)MaxBudget(p.sizeId));
  public static float Design(Project p, Stats s) => D.C100(D.Fit[p.genreId, p.topicId] * .75f + Mathf.Min(100, 30 + s.level * 4) * .25f + Flavor.FocusBonus(p, 0));
  public static float GraphicsQ(Project p, Stats s) => D.C100(D.Graphics[p.graphicsLevel].value + s.graphicsBonus + BudgetBonus(p) + Flavor.FocusBonus(p, 1));
  public static float AudioQ(Project p, Stats s) => D.C100(D.Audio[p.audioLevel].value + s.audioBonus + BudgetBonus(p) + Flavor.FocusBonus(p, 2));
  public static float Market(Project p) => D.C100(D.Pop[p.genreId, p.platformId] * .6f + D.Topics[p.topicId].value * .4f + Flavor.FocusBonus(p, 3));
  public static float Quality(Project p, Stats s) => D.C100(.35f * Design(p, s) + .25f * GraphicsQ(p, s) + .20f * AudioQ(p, s) + .20f * Market(p));
  public static int Cost(Project p) => D.Graphics[p.graphicsLevel].cost + D.Audio[p.audioLevel].cost + D.Platforms[p.platformId].cost + p.budget;
  public static float Duration(Project p, Stats s) => Size(p).work / (1 + s.speed);
  public static float EnergyNeeded(Project p, Stats s) => Size(p).work * D.EnergyPerWorkPoint * Mathf.Max(.4f, 1 - s.energySave);
  public static float Price(Project p) => Size(p).price * D.Platforms[p.platformId].priceMult;
  public static float Net(Project p) => Price(p) * (1 - D.PlatformCut);
  static float RepMul(float r) => 1 + .5f * Mathf.Max(0, r) / (Mathf.Max(0, r) + 30);
  public static float Peak(Project p, float rep) { float q = p.quality / 100f; return D.BasePeakSales * Size(p).audience * D.Platforms[p.platformId].audience * RepMul(rep) * q * q * Balance.FatigueMul(p.repeats); }
  public static int Xp(Project p) => Mathf.RoundToInt(Size(p).work * Balance.B.xpPerWork);
  public static string Locked(Opt o, Stats s) => s.level < o.minLevel ? "Level " + o.minLevel : (o.capacity >= 0 && s.capacity < o.capacity ? "Server" : null);
  public static string CannotStart(Project p, Stats s, double cash) {
   if (string.IsNullOrWhiteSpace(p.gameName)) return "Give your game a name.";
   var why = Locked(D.Genres[p.genreId], s) ?? Locked(D.Topics[p.topicId], s) ?? Locked(D.Platforms[p.platformId], s) ?? Locked(D.Graphics[p.graphicsLevel], s) ?? Locked(D.Audio[p.audioLevel], s) ?? Locked(D.Sizes[p.sizeId], s);
   if (why != null) return "Requires " + why + ".";
   if (cash < Cost(p)) return "This project needs $" + Cost(p) + ".";
   return null;
  }
  public static string Phase(Project p) => p.isPublished ? "Live" : p.developmentProgress >= 1 - 1e-5f ? "Ready" : p.developmentProgress < .3f ? "Design" : p.developmentProgress < .8f ? "Coding" : "Testing";
  public static int UpdateCost(Project p) => Balance.B.updateCostPerSize * (p.sizeId + 1);
  // S10 (plan: Ekonomi v2): fans and the 0–100 reputation shown in the top bar. Reputation itself stays unbounded; the display uses the same curve as RepMul.
  public static float FansPerCopy(Project p) => p.review >= Balance.B.greatReview ? Balance.B.fansPerCopyGreat : Balance.B.fansPerCopy;
  public static int RepScore(float r) => Mathf.Clamp(Mathf.RoundToInt(100 * Mathf.Max(0, r) / (Mathf.Max(0, r) + 30)), 0, 100);
  public static float RepGain(float review) => Mathf.Max(0, (review - 45) / 10);
  /// <summary>Expected lifetime copies of a fresh release: sales decay exponentially, so the total is peak × decay.</summary>
  public static float ForecastCopies(Project p, float rep, float mkt) => Peak(p, rep) * mkt * Size(p).decay;
  /// <summary>Development time in seconds with the founder plus the team coding.</summary>
  public static float EtaSeconds(Project p, Stats s, float team) => Size(p).work * (1 - p.developmentProgress) / Mathf.Max(.1f, 1 + s.speed + team);
 }

 /// <summary>All gameplay rules; the UI reads S and calls the actions.</summary>
 public class Game {
  public const string SaveKey = "indieFounder3D_S01";
  public SaveData S; public Action<string> Msg = m => { };
  bool lowWarned; System.Random rng = new System.Random();
  public Game(SaveData s) { Balance.Apply(); S = s; if (s.room != null) FurnGrid.SetRoom(s.room.nx, s.room.ny); }
  public void Say(string m) { S.lastMessage = m; Msg(m); }

  public static SaveData NewRun(Look look, int bg, string company) {
   var b = D.Backgrounds[bg];
   var s = new SaveData { created = true, look = look, background = bg, cash = b.cash, lastMessage = "The journey begins: Game Studio",
    companyName = string.IsNullOrWhiteSpace(company) ? DefaultCompany(look.name) : company.Trim(), companyId = "C" + ((uint)UnityEngine.Random.Range(int.MinValue, int.MaxValue)).ToString("X8"), tut = 0 };
   s.owned.AddRange(new[] { "desk0", "chair0", "pc0" }); s.room.nx = s.room.ny = D.RoomMin;
   Furn3D.AddStarters(s); Furn3D.GiveStations(s, 1); Furn3D.SyncDecor(s); // S19: the first employee's desk + chair + PC
   return s;
  }
  public static string DefaultCompany(string n) => (string.IsNullOrWhiteSpace(n) ? "Founder" : n.Trim()) + " Games";

  // ---- staff
  public int StaffCap => D.StaffCap[Mathf.Clamp(S.stage, 0, 2)];
  float StaffSum(string role, Func<int, float> f) { float v = 0; var map = StationMap; foreach (var e in S.staff) if (e.role == role) v += f(e.skill) * (map.ContainsKey(e.id) ? 1f : WaitingRate); return v; }
  /// <summary>S19 §09: staff work at a station (desk + PC + seat); without one they work from a laptop at this rate (never fired).</summary>
  public const float WaitingRate = .5f;
  string stationSig; Dictionary<string, Stations.Station> stationMap;
  public Dictionary<string, Stations.Station> StationMap {
   get { var sb = new StringBuilder(); foreach (var p in S.placed3d) sb.Append(p.uid).Append(p.cx).Append(',').Append(p.cz).Append(',').Append(p.rot).Append(p.parent).Append(';'); foreach (var e in S.staff) sb.Append(e.id).Append('|');
    var sig = sb.ToString(); if (sig != stationSig || stationMap == null) { stationSig = sig; stationMap = Stations.Assign(S); } return stationMap; }
  }
  public static int SalaryOf(Employee e) => D.SalaryBy[e.skill];
  public static int HireCostOf(Employee e) => SalaryOf(e) * 3;
  static Func<double> Seed(long n) { uint x = (uint)((n * 2654435761L) & 0xffffffffL); return () => { x ^= x << 13; x ^= x >> 17; x ^= x << 5; return x / 4294967296.0; }; }
  long CompanyNum(long dflt) { try { return Convert.ToInt64(S.companyId.Substring(1, Math.Min(8, S.companyId.Length - 1)), 16); } catch { return dflt; } }
  List<Employee> MakeCandidates(int salt) {
   var r = Seed(CompanyNum(7) + S.day * 131 + salt * 7919); var outL = new List<Employee>();
   for (int i = 0; i < 3; i++) {
    var role = D.RoleKeys[(int)(r() * 4)]; double q = r() + S.companyLevel * .08; int skill = q > 1.05 ? 3 : q > .7 ? 2 : 1;
    var look = new Look { name = D.FirstNames[(int)(r() * D.FirstNames.Length)], skin = (int)(r() * 6), face = (int)(r() * 4), eyes = (int)(r() * 5), hair = (int)(r() * 6), hairColor = (int)(r() * 6), outfit = (int)(r() * 5) };
    look.accessory = (int)(r() * 3) == 0 ? 1 + (int)(r() * 4) : 0;
    outL.Add(new Employee { id = "E" + S.day + "-" + salt + "-" + i, role = role, skill = skill, look = look });
   }
   return outL;
  }
  public void EnsureCandidates() { if (S.candDay != S.day) { S.cand = MakeCandidates(S.candSalt); S.candDay = S.day; } }
  public void RefreshCandidates() { S.candSalt++; S.cand = MakeCandidates(S.candSalt); S.candDay = S.day; }
  public string CannotHire(Employee e) {
   if (S.level < D.HireLevel) return "Reach Level " + D.HireLevel + " to hire staff.";
   if (S.staff.Count >= StaffCap) return "No room in the office (" + StaffCap + " people). Move to a bigger office.";
   if (S.cash < HireCostOf(e)) return "Hiring costs $" + HireCostOf(e) + ".";
   return null;
  }
  public bool Hire(string id) { EnsureCandidates(); var e = S.cand.Find(c => c.id == id); if (e == null) return false; var w = CannotHire(e); if (w != null) { Say(w); return false; }
   S.cash -= HireCostOf(e); S.staff.Add(e); S.cand.Remove(e); GoalEvent("hire", 1); Say(e.look.name + " joined the team: " + D.SkillNames[e.skill] + " " + D.Roles[e.role].name + "."); return true; }
  public bool Fire(string id) { var e = S.staff.Find(x => x.id == id); if (e == null) return false; S.staff.Remove(e); Say(e.look.name + " left the team."); return true; }
  public float TeamDevRate => StaffSum("dev", s => .3f * s);
  public bool TeamWorking { get { var p = Active; return p != null && !p.isPublished && p.developmentProgress < 1 - 1e-5f && TeamDevRate > 0; } }

  // ---- daily goals
  public static string TodayStr() => DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
  static int DayDiff(string a, string b) { try { return (int)Math.Round((DateTime.ParseExact(b, "yyyy-MM-dd", CultureInfo.InvariantCulture) - DateTime.ParseExact(a, "yyyy-MM-dd", CultureInfo.InvariantCulture)).TotalDays); } catch { return 99; } }
  public float GoalTarget(string k) => k switch { "earn" => 40 + 30 * S.level, "develop" => 60, "play" => 300, _ => 1 };
  public static string GoalText(string k, float n) => k switch { "publish" => "Publish " + n + " game", "earn" => "Earn $" + n + " from sales", "buy" => "Buy 1 item in the shop", "develop" => "Develop for " + n + " seconds",
   "swim" => "Go to the pool", "update" => "Update one of your games", "hire" => "Hire an employee", _ => "Play for 5 minutes" };
  public void EnsureGoals() {
   var today = TodayStr(); if (S.daily != null && S.daily.date == today) return;
   var prev = S.daily; int streak = prev != null && prev.allClaimed && DayDiff(prev.date, today) == 1 ? prev.streak : (prev != null && DayDiff(prev.date, today) == 0 ? prev.streak : 0);
   var r = Seed(long.Parse(today.Replace("-", "")) + CompanyNum(3));
   var pool = new List<string> { "publish", "earn", "buy", "develop", "swim", "update", "play" }; if (!D.UseEnergy) pool.Remove("swim"); if (S.level >= D.HireLevel) { pool.Add("hire"); pool.Add("hire"); }
   if (S.publishedGames == 0) pool.Remove("update");
   var pick = new List<string>(); int guard = 0; while (pick.Count < 3 && guard++ < 500) { var k = pool[(int)(r() * pool.Count)]; if (!pick.Contains(k)) pick.Add(k); }
   S.daily = new Daily { date = today, streak = streak, tasks = pick.Select(k => new Task { k = k, target = GoalTarget(k) }).ToList() };
  }
  public void GoalEvent(string k, float n) { if (S.daily == null) return; foreach (var t in S.daily.tasks) if (t.k == k && !t.claimed) t.prog = Mathf.Min(t.target, t.prog + n); }
  public int GoalCash => 30 + 20 * S.level;
  public bool ClaimGoal(int i) {
   if (S.daily == null || i < 0 || i >= S.daily.tasks.Count) return false; var t = S.daily.tasks[i]; if (t.claimed || t.prog < t.target) return false;
   t.claimed = true; S.cash += GoalCash; AddXp(20);
   if (S.daily.tasks.All(x => x.claimed)) { S.daily.allClaimed = true; S.daily.streak++; int b = 100 * S.level; S.cash += b; Say("All daily tasks done! Bonus $" + b + " · streak " + S.daily.streak + " days"); }
   else Say("Task complete: +$" + GoalCash + ", +20 XP"); return true;
  }
  // ---- rewarded offers
  public int RewardsLeft { get { if (S.rewards == null || S.rewards.date != TodayStr()) S.rewards = new Rewards { date = TodayStr() }; return D.RewardLimit - S.rewards.used; } }
  public bool GrantReward(string k) {
   if (RewardsLeft <= 0) { Say("No rewards left today. They reset tomorrow."); return false; }
   S.rewards.used++;
   if (k == "energy") { S.energy = D.MaxEnergy; S.resting = false; Say("Reward: energy refilled!"); }
   if (k == "boost") { S.boostLeft = 120; Say("Reward: 2x sales for 2 minutes!"); }
   if (k == "cand") { RefreshCandidates(); Say("Reward: new candidates arrived."); }
   if (k == "build") FinishExpand(true);
   return true;
  }

  // ---- items, office, energy
  public ItemDef Equipped(string cat) { var st = D.Stages[S.stage]; if (Array.IndexOf(st.cats, cat) < 0) return null; ItemDef best = null; foreach (var id in S.owned) { var it = D.Item(id); if (it != null && it.cat == cat && (best == null || it.tier > best.tier)) best = it; } return best; }
  public int OwnedTier(string cat) { int t = -1; foreach (var id in S.owned) { var it = D.Item(id); if (it != null && it.cat == cat) t = Mathf.Max(t, it.tier); } return t; }
  public ItemDef NextItem(string cat) { int t = OwnedTier(cat); foreach (var i in D.Items) if (i.cat == cat && i.tier == t + 1) return i; return null; }
  float Bonus(Fx e) { float v = 0; foreach (var cat in D.AllCats) { var it = Equipped(cat); if (it != null && it.effect == e) v += it.value; } var b = D.Backgrounds[S.background]; if (b.effect == e) v += b.value; if (e == Fx.Payout) v += D.Stages[S.stage].payout; v += Furn3D.DecorBonus(S, e); return v; } // S19: placed pieces only, diminishing copies, per-effect ceiling
  public float PayoutMul => 1 + Bonus(Fx.Payout); // S11: office, background and decor earnings bonuses now reach sales
  public Stats Stats() => new Stats { level = S.level, speed = Bonus(Fx.Speed) + (D.UseEnergy ? 0 : Bonus(Fx.Regen) * D.RegenToSpeed + Bonus(Fx.EnergySave) * D.SaveToSpeed), energySave = Bonus(Fx.EnergySave), graphicsBonus = Bonus(Fx.GraphicsQuality) + StaffSum("art", s => 4 * s), audioBonus = Bonus(Fx.AudioQuality) + StaffSum("snd", s => 4 * s), capacity = Mathf.RoundToInt(Bonus(Fx.Capacity)), reputation = S.reputation, salesMul = 1 + StaffSum("mkt", s => .08f * s) };
  float Regen => D.BaseRegen + Bonus(Fx.Regen) + (S.resting ? D.RestRegen : 0) + (S.swimming ? D.MaxEnergy / D.SwimDuration : 0);
  public Project Active => S.activeProject >= 0 && S.activeProject < S.projects.Count ? S.projects[S.activeProject] : null;
  public bool Developing { get { var p = Active; return p != null && !p.isPublished && p.developmentProgress < 1 && (!D.UseEnergy || (!S.resting && !S.swimming && S.energy > .01f)); } }
  public string CannotBuy(ItemDef it) {
   if (it == null) return "Unknown item."; if (S.owned.Contains(it.id)) return "You already own this."; if (S.level < it.lvl) return "Requires Level " + it.lvl + ".";
   if (S.stage < it.stage) return "Requires " + D.Stages[it.stage].name + "."; if (S.cash < it.price) return "Not enough money.";
   if (OwnedTier(it.cat) >= it.tier) return "You already have a better one."; return null;
  }
  public bool Buy(string id) { var it = D.Item(id); var w = CannotBuy(it); if (w != null) { Say(w); return false; } S.cash -= it.price; S.owned.Add(id); GoalEvent("buy", 1); Say(it.name + " bought (" + D.EffectLabel(it.effect, it.value) + ")."); return true; }
  // ---- furniture
  public int DecorCap => 4 + S.stage * 2 + ExpandIndex;
  public static double NowMs => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
  public int ExpandIndex => (S.room.nx - D.RoomMin) + (S.room.ny - D.RoomMin);
  public class ExpandInfo { public int i, nx, ny, price, lvl, time; public string dir; }
  public ExpandInfo NextExpand() { int i = ExpandIndex; if (i >= D.ExpandSteps) return null; var dir = S.room.nx <= S.room.ny ? "x" : "y"; return new ExpandInfo { i = i, dir = dir, nx = S.room.nx + (dir == "x" ? 1 : 0), ny = S.room.ny + (dir == "y" ? 1 : 0), price = D.ExpandPrice(i), lvl = D.ExpandLevel(i), time = D.ExpandTime(i) }; }
  public string CannotExpand() { if (S.room.building) return "Construction already in progress."; var n = NextExpand(); if (n == null) return "Your room is at its biggest."; if (S.level < n.lvl) return "Requires Level " + n.lvl + "."; if (S.cash < n.price) return "Not enough money."; return null; }
  public bool StartExpand() { var w = CannotExpand(); if (w != null) { Say(w); return false; } var n = NextExpand(); S.cash -= n.price; S.room.building = true; S.room.bdir = n.dir; S.room.buntil = NowMs + n.time * 1000.0; S.room.btotal = n.time; GoalEvent("buy", 1); Say("Construction started: " + (n.dir == "x" ? "right" : "back") + " wall moves out 1 m (" + D.FmtDur(n.time) + ")."); return true; }
  public bool FinishExpand(bool fast) { if (!S.room.building) return false; if (S.room.bdir == "x") S.room.nx++; else S.room.ny++; S.room.building = false; S.room.bdir = ""; FurnGrid.SetRoom(S.room.nx, S.room.ny); Say((fast ? "Built! " : "") + "Your room is now " + S.room.nx + " × " + S.room.ny + " m."); return true; }
  public float BuildLeft => S.room.building ? Mathf.Max(0, (float)((S.room.buntil - NowMs) / 1000.0)) : 0;
  public float[] MapSlot(float x, float y) => new[] { Mathf.Min(S.room.nx - .7f, x > 5 ? x + S.room.nx - 8 : x), Mathf.Min(S.room.ny - .7f, y > 4 ? y + S.room.ny - 8 : y) };
  public string RoomCur(string k) => k == "floor" ? S.room.floor : k == "wall" ? S.room.wall : S.room.win;
  public bool RoomOwns(string k, string id) { var o = D.RoomOpts[k].FirstOrDefault(x => x.id == id); return o != null && (o.price == 0 || S.room.own.Contains(k + ":" + id)); }
  public string CannotRoom(string k, string id) { var o = D.RoomOpts[k].FirstOrDefault(x => x.id == id); if (o == null) return "Unknown option."; if (RoomOwns(k, id)) return null; if (S.level < o.lvl) return "Requires Level " + o.lvl + "."; if (o.stage > 0 && S.stage < o.stage) return "Requires " + D.Stages[o.stage].name + "."; if (S.cash < o.price) return "Not enough money."; return null; }
  public bool SetRoom(string k, string id) {
   var o = D.RoomOpts[k].FirstOrDefault(x => x.id == id); var w = CannotRoom(k, id); if (w != null) { Say(w); return false; }
   if (!RoomOwns(k, id)) { S.cash -= o.price; S.room.own.Add(k + ":" + id); GoalEvent("buy", 1); }
   if (k == "floor") S.room.floor = id; else if (k == "wall") S.room.wall = id; else S.room.win = id;
   Say(o.name + " applied."); return true;
  }
  public DecorEntry DecorOwned(string id) { foreach (var e in S.decor) if (e.id == id) return e; return null; }
  public int DecorOnCount() { int n = 0; foreach (var e in S.decor) if (e.on) n++; return n; }
  public string CannotBuyDecor(DecorDef d) {
   if (d == null) return "Unknown item."; if (DecorOwned(d.id) != null) return "You already own this."; if (S.level < d.lvl) return "Requires Level " + d.lvl + ".";
   int needFans = Balance.FansFor(d.lvl); if (S.fans < needFans) return "Requires " + needFans.ToString("#,0", CultureInfo.InvariantCulture) + " fans.";
   int st = D.DecorPackStage[d.pack]; if (S.stage < st) return "Requires " + D.Stages[st].name + "."; if (S.cash < d.price) return "Not enough money."; return null;
  }
  float[] FreeSlot(string id) {
   float me = D.DecorItem(id)?.tw ?? 2;
   foreach (var sl0 in D.DecorSlots) { var sl = MapSlot(sl0[0], sl0[1]); bool ok = true; foreach (var e in S.decor) { if (!e.on || e.id == id || e.wall != "") continue; var dd = D.DecorItem(e.id); if (dd == null) continue; if (Mathf.Sqrt((e.x - sl[0]) * (e.x - sl[0]) + (e.y - sl[1]) * (e.y - sl[1])) < (dd.tw + me) / 4.4f) { ok = false; break; } } if (ok) return sl; }
   var fb = D.DecorSlots[DecorOnCount() % D.DecorSlots.Length]; return MapSlot(fb[0], fb[1]);
  }
  public (string w, float u) FreeWallSlot(string id) {
   var d = D.DecorItem(id); float nx = S.room.nx, ny = S.room.ny, half = d.tw / 2 + .1f; var others = S.decor.Where(e => e.on && e.id != id && e.wall != "").ToList();
   var nat = d.side; var oth = nat == "R" ? "L" : "R";
   var cand = new (string w, float u)[] { (nat, nat == "R" ? nx / 2 : ny / 2 + .4f), (oth, 3), (nat, nat == "R" ? nx - half - .2f : ny - half - .2f), (nat, half + .3f) };
   foreach (var c in cand) { float len = c.w == "R" ? nx : ny, u = Mathf.Clamp(c.u, half + .15f, len - half - .15f); bool hit = false; foreach (var o in others) if (o.wall == c.w && Mathf.Abs(o.u - u) < D.DecorItem(o.id).tw / 2 + half) { hit = true; break; } if (!hit) return (c.w, u); }
   return (nat, nat == "R" ? nx / 2 : ny / 2);
  }
  void PlaceDecor(DecorEntry o) { var d = D.DecorItem(o.id); if (d.wall) { var (w, u) = FreeWallSlot(o.id); o.wall = w; o.u = u; } else { var sl = FreeSlot(o.id); o.x = sl[0]; o.y = sl[1]; o.wall = ""; } }
  public bool BuyDecor(string id) { var d = D.DecorItem(id); var w = CannotBuyDecor(d); if (w != null) { Say(w); return false; } bool on = DecorOnCount() < DecorCap; S.cash -= d.price; var ne = new DecorEntry { id = id, on = on }; S.decor.Add(ne); PlaceDecor(ne); GoalEvent("buy", 1); Say(d.name + (on ? " placed in your room." : " bought — room is full, it went to storage.")); return true; }
  public bool ToggleDecor(string id) {
   var o = DecorOwned(id); if (o == null) return false; if (!o.on && DecorOnCount() >= DecorCap) { Say("Room is full (" + DecorCap + " items). Store something first."); return false; }
   o.on = !o.on; if (o.on) { PlaceDecor(o); S.layout.RemoveAll(e => e.key == "d_" + id); }
   Say(D.DecorItem(id).name + (o.on ? " placed." : " stored.")); return true;
  }
  public string CannotMove() { if (S.stage >= D.Stages.Length - 1) return "You are in the biggest office."; var n = D.Stages[S.stage + 1]; if (S.level < n.minLevel) return "Requires Level " + n.minLevel + "."; if (ExpandIndex < n.minExpansions) return "Expand your room " + n.minExpansions + " times first (" + ExpandIndex + " so far)."; if (S.cash < n.moveCost) return "Moving costs $" + n.moveCost + "."; return null; }
  public bool MoveOffice() { var w = CannotMove(); if (w != null) { Say(w); return false; } var n = D.Stages[S.stage + 1]; S.cash -= n.moveCost; S.stage++; Say(n.name + " rented! Rent: $" + n.rent + D.Per + "."); return true; }
  public string CannotSwim() { if (!D.UseEnergy) return "No energy system."; if (S.swimming) return "You are already swimming."; if (S.cash < D.SwimCost) return "Pool entry is $" + D.SwimCost + "."; return null; }
  public bool GoSwim() { var w = CannotSwim(); if (w != null) { Say(w); return false; } S.cash -= D.SwimCost; S.swimming = true; S.resting = false; S.swimLeft = D.SwimDuration; GoalEvent("swim", 1); Say("Off to the pool (-$" + D.SwimCost + ")."); return true; }
  public void SetResting(bool on) { if (on && S.swimming) return; S.resting = on; }
  public void AddXp(int n) { S.xp += n; while (S.xp >= D.XpToNext(S.level)) { S.xp -= D.XpToNext(S.level); S.level++; Say("Level up! Level " + S.level); } }

  // ---- projects
  public Project NewDraft() => new Project { gameName = Flavor.GameName(0, 0, rng) };
  public string SuggestName(Project p) => Flavor.GameName(p.topicId, p.genreId, rng);
  /// <summary>S10b: the player's call for the current development phase. A phase the player let pass stays -1 (no bonus).</summary>
  public bool ChooseFocus(int opt) {
   var p = Active; int ph = Flavor.PendingPhase(p); if (ph < 0 || opt < 0 || opt > 2) return false;
   while (p.focus.Count < ph) p.focus.Add(-1); p.focus.Add(opt);
   Say(Flavor.PhaseNames[ph] + ": " + Flavor.Focuses[ph][opt].name + " it is."); OnFocus?.Invoke(Flavor.NoteKey(p.genreId, ph, opt)); return true;
  }
  public static Action<string> OnFocus;
  bool InTutorial => S.tut3d >= 0 && S.tut3d < 999;
  /// <summary>Work runs to the start of the next phase; there it waits for the player's call.</summary>
  float PhaseCap(Project p) { var size = Calc.Size(p); int done = p.focus.Count; return done >= 3 ? size.work : Mathf.Max(p.workDone, size.work * done / 3f); }
  // the tutorial's first game keeps the six-step tour simple: the mentor picks what the genre's players love
  void TutorialFocus(Project p) {
   int ph = Flavor.PendingPhase(p); if (ph < 0) return; int pick = 1;
   for (int o = 0; o < 3; o++) if (Flavor.Taste(p.genreId, ph, o) > 0) pick = o;
   while (p.focus.Count < ph) p.focus.Add(-1); p.focus.Add(pick);
  }
  public string CannotStartProject(Project p) { if (Active != null) return "Finish and publish your current project first."; return Calc.CannotStart(p, Stats(), S.cash); }
  public bool StartProject(Project p) { var w = CannotStartProject(p); if (w != null) { Say(w); return false; } S.cash -= Calc.Cost(p); p.projectId = S.companyId + "-G" + (S.projects.Count + 1); p.startDay = S.day;
   S.projects.Add(p); S.activeProject = S.projects.Count - 1; S.resting = false; Say(p.gameName + " is now in development."); return true; }
  public string CannotPublish() { var p = Active; if (p == null) return "No active project."; if (p.developmentProgress < 1 - 1e-5f) return "Can't publish before development is done (" + Mathf.FloorToInt(p.developmentProgress * 100) + "%)."; return null; }
  public bool Publish() {
   var w = CannotPublish(); if (w != null) { Say(w); return false; } var p = Active; var st = Stats();
   p.quality = D.C100(Calc.Quality(p, st) + (float)rng.NextDouble() * 6 - 3);
   // S10b: four critics with their own tastes; the review is their average, so a good game can still split the press
   var comp = new[] { Calc.Design(p, st), Calc.GraphicsQ(p, st), Calc.AudioQ(p, st), Calc.Market(p) };
   var earlier = S.projects.Where(x => x.isPublished && x != p).ToList();
   bool fresh = earlier.Count > 0 && !earlier.Any(x => x.genreId == p.genreId && x.topicId == p.topicId);
   bool repeat = earlier.Count > 0 && earlier[earlier.Count - 1].genreId == p.genreId && earlier[earlier.Count - 1].topicId == p.topicId;
   p.repeats = Balance.Repeats(S, p.genreId, p.topicId, p);
   p.trend = TrendHits(p); p.cut = S.dealCut; S.dealCut = 0;
   var orig = SequelSource(p); p.hype = orig == null ? 0 : .5f * orig.review / 100f + (orig.award ? .2f : 0);
   if (S.trailerFor == p.projectId) { p.hype += .25f; S.trailerFor = ""; Say("The trailer paid off: +25% launch sales."); }
   p.critics = Flavor.Scores(p, p.quality, comp, fresh, repeat, rng); p.review = D.C100((float)p.critics.Average());
   for (int ph = 0; ph < p.focus.Count && ph < 3; ph++) if (p.focus[ph] >= 0) { var key = Flavor.NoteKey(p.genreId, ph, p.focus[ph]) + ":" + Flavor.Taste(p.genreId, ph, p.focus[ph]); if (!S.notes.Contains(key)) S.notes.Add(key); } p.isPublished = true; p.popularity = 1; p.publishedDay = S.day; p.developmentDays = Mathf.Max(1, S.day - p.startDay + 1);
   S.publishedGames++; if (p.review >= 60) S.goodGames++; if (p.review >= 70) S.greatGames++; S.reputation += Calc.RepGain(p.review); S.activeProject = -1;
   { int weak = 0, best = 0, worst = 0; for (int i = 1; i < 4; i++) { if (comp[i] < comp[weak]) weak = i; if (p.critics[i] > p.critics[best]) best = i; if (p.critics[i] < p.critics[worst]) worst = i; }
     foreach (var m in Flavor.AfterRelease(p, weak, best, worst, S.publishedGames, rng)) { m.at = NowMs / 1000; S.mail.Insert(0, m); }
     if (S.mail.Count > 40) S.mail.RemoveRange(40, S.mail.Count - 40); }
   if (orig != null) { if (p.review < orig.review - 10) { p.hype *= .5f; Say("Fans of " + orig.gameName + " expected more. The hype cooled down."); } else Say("Sequel hype: " + p.gameName + " sells +" + Mathf.RoundToInt(p.hype * 100) + "%."); }
   if (p.trend > 0) Say(p.gameName + " rides the trend: +" + (p.trend * 30) + "% sales while it lasts.");
   GoalEvent("publish", 1); Say(p.gameName + " released! Score " + (p.review / 10).ToString("0.0", CultureInfo.InvariantCulture) + "/10"); AddXp(Mathf.RoundToInt(Calc.Xp(p) * (1 + Bonus(Fx.Xp)))); EvalCompany(); return true;
  }
  public string CannotUpdate(int i) { var p = i >= 0 && i < S.projects.Count ? S.projects[i] : null; if (p == null || !p.isPublished) return "Publish the game first."; if (p.updates >= D.MaxUpdates) return "Max 3 updates."; if (S.cash < Calc.UpdateCost(p)) return "An update costs $" + Calc.UpdateCost(p) + "."; if (D.UseEnergy && S.energy < D.UpdateEnergy) return "Not enough energy."; return null; }
  public bool UpdateGame(int i) { var w = CannotUpdate(i); if (w != null) { Say(w); return false; } var p = S.projects[i]; S.cash -= Calc.UpdateCost(p); if (D.UseEnergy) S.energy -= D.UpdateEnergy; p.updates++; GoalEvent("update", 1);
   p.quality = D.C100(p.quality + D.UpdateQuality); p.review = D.C100(p.review + D.UpdateQuality); p.popularity = Mathf.Min(1, p.popularity + D.UpdatePopularity); Say(p.gameName + " updated: quality and interest went up."); return true; }

  // ---- empire
  public static int CompanyLevelFor(int pub, double rev) { int l = 1; for (int i = 0; i < D.CompanyGames.Length; i++) { if (pub >= D.CompanyGames[i] && rev >= D.CompanyRev[i]) l = i + 2; else break; } return l; }
  public static string NextGoal(int l) => l >= D.CompanyGames.Length + 1 ? "Top company level" : "Company Lv. " + (l + 1) + ": " + D.CompanyGames[l - 1] + " games" + (D.CompanyRev[l - 1] > 0 ? " · " + D.Money(D.CompanyRev[l - 1]) + " game revenue" : "");
  Facts GetFacts() => new Facts { level = S.level, companyLevel = S.companyLevel, goodGames = S.goodGames, greatGames = S.greatGames, cash = S.cash, gameRevenue = S.gameRevenue, unlocked = S.unlockedSectors };
  static (int mask, string name) Evaluate(Facts f) { int mask = f.unlocked; string name = null; for (int i = 0; i < D.Sectors.Length; i++) { f.unlocked = mask; if ((mask & (1 << i)) == 0 && D.Sectors[i].met(f)) { mask |= 1 << i; name = D.Sectors[i].name; } } return (mask, name); }
  void EvalCompany() {
   int l = CompanyLevelFor(S.publishedGames, S.gameRevenue); if (l > S.companyLevel) { S.companyLevel = l; Say(S.companyName + " reached company level " + l + "!"); }
   var r = Evaluate(GetFacts()); if (r.mask != S.unlockedSectors) { S.unlockedSectors = r.mask; Say("New business unlocked: " + r.name + " (playable in a future update)"); }
  }

  // ---- simulation step
  public void Tick(float dt) {
   if (S.room.building && NowMs >= S.room.buntil) { FinishExpand(false); Save(S); }
   if (dt <= 0) return;
   if (S.trendGenre < 0) EnsureTrend();
   S.playSeconds += dt;
   if (!D.UseEnergy) { S.energy = D.MaxEnergy; S.resting = S.swimming = false; }
   S.energy = Mathf.Min(D.MaxEnergy, S.energy + Regen * dt);
   if (S.resting && S.energy >= D.MaxEnergy) { S.resting = false; Say("Energy full."); }
   if (S.swimming) { S.swimLeft -= dt; if (S.swimLeft <= 0) { S.swimming = false; S.energy = D.MaxEnergy; Say("Swim done: energy refilled."); } }
   var p = Active;
   if (p != null && Developing) {
    var st = Stats(); var size = Calc.Size(p); float per = D.EnergyPerWorkPoint * Mathf.Max(.4f, 1 - st.energySave);
    float pts = dt * (1 + st.speed); if (D.UseEnergy && pts * per > S.energy) pts = S.energy / per;
    if (InTutorial) TutorialFocus(p);
    if (Flavor.PendingPhase(p) >= 0) pts = 0; // waiting for the player's call on this phase
    if (pts > 0) { p.workDone = Mathf.Min(Mathf.Min(size.work, p.workDone + pts), PhaseCap(p)); p.developmentProgress = p.workDone / size.work; if (D.UseEnergy) S.energy -= pts * per; GoalEvent("develop", dt); }
    if (p.developmentProgress >= 1 - 1e-5f) Say(p.gameName + " is finished! You can publish it now.");
    else if (S.energy <= .01f && !lowWarned) { lowWarned = true; Say(TeamDevRate > 0 ? "Out of energy; your team keeps working. Rest or swim." : "Out of energy: rest or go for a swim."); }
   }
   if (p != null && TeamWorking && Flavor.PendingPhase(p) < 0) { var size = Calc.Size(p); float was = p.developmentProgress; p.workDone = Mathf.Min(Mathf.Min(size.work, p.workDone + dt * TeamDevRate), PhaseCap(p)); p.developmentProgress = p.workDone / size.work; if (!Developing) GoalEvent("develop", dt);
    if (was < 1 - 1e-5f && p.developmentProgress >= 1 - 1e-5f && !Developing) Say(p.gameName + " is finished! You can publish it now."); }
   achvClock += dt; if (achvClock >= 1) { achvClock = 0; CheckAchievements(); }
   GoalEvent("play", dt); if (S.boostLeft > 0) S.boostLeft = Mathf.Max(0, S.boostLeft - dt);
   if (S.energy > 20) lowWarned = false;
   float mkt = 1 + StaffSum("mkt", s => .08f * s);
   foreach (var g in S.projects) {
    if (!g.isPublished || g.popularity <= .001f) { g.salesRate = 0; continue; }
    float rate = Calc.Peak(g, S.reputation) * g.popularity * mkt * (S.boostLeft > 0 ? 2 : 1) * (1 + .3f * g.trend) * (1 + g.hype); g.salesRate = rate; g.salesFraction += rate * dt;
    int copies = Mathf.FloorToInt(g.salesFraction); g.salesFraction -= copies; g.popularity -= g.popularity * dt / Calc.Size(g).decay;
    if (copies > 0) { double net = copies * Calc.Net(g) * (1 + Bonus(Fx.Payout)) * (1 - g.cut); g.totalSales += copies; g.totalRevenue += net; S.cash += net; S.lifetimeEarned += net; S.gameRevenue += net; S.fans += copies * Calc.FansPerCopy(g); GoalEvent("earn", (float)net); }
   }
   if (CompanyLevelFor(S.publishedGames, S.gameRevenue) > S.companyLevel || Evaluate(GetFacts()).mask != S.unlockedSectors) EvalCompany();
   S.dayClock += dt;
   while (S.dayClock >= D.DaySeconds) { S.dayClock -= D.DaySeconds; S.day++; int r = D.Stages[S.stage].rent; if (r > 0) { S.cash -= r; Say("Rent paid: $" + r + "."); }
    int sal = S.staff.Sum(SalaryOf); if (sal > 0) { S.cash -= sal; Say("Salaries paid: $" + sal + "."); } EnsureCandidates(); MarketDay(); }
  }

  // ---- S16 achievements: checked once a second, each pays a little XP and celebrates
  public class Achv { public string id, name, desc; public Func<SaveData, bool> met; }
  static Achv A(string id, string n, string d, Func<SaveData, bool> m) => new Achv { id = id, name = n, desc = d, met = m };
  static IEnumerable<Project> Pub(SaveData s) => s.projects.Where(p => p.isPublished);
  public static readonly Achv[] Achievements = {
   A("first", "Hello, World", "Publish your first game.", s => s.publishedGames >= 1),
   A("three", "Hat Trick", "Publish 3 games.", s => s.publishedGames >= 3),
   A("ten", "Prolific", "Publish 10 games.", s => s.publishedGames >= 10),
   A("great", "Critics' Darling", "Get a review of 8.0 or more.", s => Pub(s).Any(p => p.review >= 80)),
   A("master", "Masterpiece", "Get a review of 9.0 or more.", s => Pub(s).Any(p => p.review >= 90)),
   A("flop", "Learning Experience", "Ship a game that scores under 4.0.", s => Pub(s).Any(p => p.review < 40)),
   A("trend", "Trendsetter", "Ship a game that hits both trends.", s => Pub(s).Any(p => p.trend >= 2)),
   A("fans1k", "Fan Club", "Reach 1,000 fans.", s => s.fans >= 1000),
   A("fans10k", "Cult Following", "Reach 10,000 fans.", s => s.fans >= 10000),
   A("rev10k", "Ramen Profitable", "Earn $10,000 from games.", s => s.gameRevenue >= 10000),
   A("rev100k", "Six Figures", "Earn $100,000 from games.", s => s.gameRevenue >= 100000),
   A("hire", "Not Alone Anymore", "Hire your first employee.", s => s.staff.Count >= 1),
   A("squad", "The Squad", "Have 4 people on the team.", s => s.staff.Count >= 4),
   A("room", "More Room", "Expand the office once.", s => s.room != null && (s.room.nx > D.RoomMin || s.room.ny > D.RoomMin)),
   A("patch", "Day-One Patch", "Release an update for a game.", s => Pub(s).Any(p => p.updates > 0)),
   A("deal", "Signed", "Ship a game with a publisher deal.", s => Pub(s).Any(p => p.cut > 0)),
   A("ads", "Mad Men", "Run an ad campaign.", s => s.mktDay != null && s.mktDay.Count > 3 && s.mktDay[3] >= 0),
   A("con", "Convention Circuit", "Book a booth at IndieCon.", s => s.mail.Any(m => m.offer == "conference" && m.state == 1)),
   A("lv5", "Seasoned", "Reach Founder Level 5.", s => s.level >= 5),
   A("sequel", "The Franchise", "Ship a sequel.", s => Pub(s).Any(p => !string.IsNullOrEmpty(p.sequelOf))),
   A("goty", "Game of the Year", "Win at the Indie Awards.", s => Pub(s).Any(p => p.award)),
  };
  float achvClock; public static Action<Achv> OnAchievement;
  public void CheckAchievements() {
   if (S.achv == null) S.achv = new List<string>();
   foreach (var a in Achievements) if (!S.achv.Contains(a.id) && a.met(S)) { S.achv.Add(a.id); Say("Achievement unlocked: " + a.name + "  (+50 XP)"); AddXp(50); OnAchievement?.Invoke(a); }
  }

  // ---- S16 living market: trends and studio events (offers in the Inbox)
  public int TrendHits(Project p) => (p.genreId == S.trendGenre ? 1 : 0) + (p.topicId == S.trendTopic ? 1 : 0);
  public int TrendDaysLeft => Math.Max(0, S.trendUntil - S.day);
  bool Reachable(Opt o) => o.minLevel <= S.level + 2;
  public void EnsureTrend() { if (S.trendGenre < 0 || S.trendTopic < 0 || S.day >= S.trendUntil) RollTrend(); }
  void RollTrend() {
   int pick(Opt[] opts, int not) { var c = Enumerable.Range(0, opts.Length).Where(i => Reachable(opts[i]) && i != not).ToList(); return c.Count == 0 ? 0 : c[rng.Next(c.Count)]; }
   bool first = S.trendGenre < 0; S.trendGenre = pick(D.Genres, S.trendGenre); S.trendTopic = pick(D.Topics, S.trendTopic); S.trendUntil = S.day + 6 + rng.Next(5);
   if (first && S.publishedGames == 0) return; // a new studio learns about trends from the planner, not a letter on day one
   Post(new Mail { from = "Market Watch", kind = "news", subject = "Trending: " + D.Genres[S.trendGenre].name + " & " + D.Topics[S.trendTopic].name,
    body = "Players can't get enough " + D.Topics[S.trendTopic].name.ToLowerInvariant() + " and " + D.Genres[S.trendGenre].name.ToLowerInvariant() + " games right now. Ship one in the next " + (S.trendUntil - S.day) + " days and it sells up to +60%." });
  }
  void Post(Mail m) { m.at = NowMs / 1000; S.mail.Insert(0, m); if (S.mail.Count > 40) S.mail.RemoveRange(40, S.mail.Count - 40); }
  public Mail OpenOffer => S.mail.FirstOrDefault(m => !string.IsNullOrEmpty(m.offer) && m.state == 0);
  void MarketDay() {
   EnsureTrend(); if (S.publishedGames > 0 || S.day > YearDays) Awards();
   foreach (var m in S.mail) if (!string.IsNullOrEmpty(m.offer) && m.state == 0 && S.day > m.until) { m.state = 2; if (m.offer == "bug") ResolveOffer(m, false, true); }
   if (InTutorial || S.publishedGames == 0 || OpenOffer != null || S.day - S.eventDay < 2 || rng.NextDouble() > .45) return;
   S.eventDay = S.day; var last = S.projects.LastOrDefault(x => x.isPublished); var opts = new List<string> { "jam" }; if (S.dealCut <= 0) opts.Add("publisher");
   if (last != null && last.popularity > .15f) { opts.Add("streamer"); opts.Add("bug"); }
   if (S.cash >= 400) opts.Add("conference");
   var k = opts[rng.Next(opts.Count)]; int lv = Math.Max(1, S.level);
   var o = new Mail { offer = k, until = S.day + 3, kind = "offer" };
   switch (k) {
    case "streamer": o.from = "Big streamer"; o.subject = "Can I play " + last.gameName + " live?"; o.body = "50k people watch my stream. Send me a key and I'll play it tonight. No promises I'll be nice."; o.yes = "Send a key"; o.no = "Not now"; break;
    case "publisher": o.amount = 400 * lv + 200; o.from = "Pixel Publishing"; o.subject = "Let's fund your next game"; o.body = "We pay " + D.Money(o.amount) + " today. In return we keep 25% of your next game's sales."; o.yes = "Take the deal"; o.no = "Stay indie"; break;
    case "jam": o.amount = 40 * lv + 40; o.from = "Game Jam Club"; o.subject = "48-hour game jam this weekend"; o.body = "Small prototype, big lessons. Costs nothing but sleep. Worth +" + o.amount + " XP."; o.yes = "Join the jam"; o.no = "Skip it"; break;
    case "bug": o.amount = 60 + 40 * lv; o.from = "Angry players"; o.subject = "Game-breaking bug in " + last.gameName; o.body = "Saves vanish after level 3. Patch it for " + D.Money(o.amount) + " or the reviews will suffer."; o.yes = "Patch it"; o.no = "Ignore it"; break;
    case "conference": o.amount = Math.Min(1500, 150 * lv + 150); o.from = "IndieCon"; o.subject = "A booth at IndieCon?"; o.body = "A booth costs " + D.Money(o.amount) + ". Thousands of players walk by: fans and a sales boost for all your games."; o.yes = "Book a booth"; o.no = "Too pricey"; break;
   }
   Post(o); Say("New offer in your Inbox: " + o.subject);
  }
  // ---- S17 marketing campaigns: spend cash for fans and sales boosts, each with a cooldown in studio days
  public class Campaign { public string id, name, desc, icon; public int cost, cool, minLevel; }
  public static readonly Campaign[] Campaigns = {
   new Campaign { id = "social", name = "Social media post", desc = "A devlog clip on social media. +fans.", icon = "ic_sparkles", cost = 80, cool = 1, minLevel = 1 },
   new Campaign { id = "trailer", name = "Launch trailer", desc = "Cut a trailer for the game in development: +25% sales at launch.", icon = "ic_play", cost = 300, cool = 0, minLevel = 1 },
   new Campaign { id = "influencer", name = "Influencer shout-out", desc = "A creator plays your latest game: 2x sales for 90 s and a popularity bump.", icon = "ic_users-round", cost = 600, cool = 2, minLevel = 2 },
   new Campaign { id = "ads", name = "Ad campaign", desc = "Banners and store ads: lots of fans and 2x sales for 3 minutes.", icon = "ic_zap", cost = 2000, cool = 3, minLevel = 3 },
  };
  public int CampaignCost(Campaign c) => c.id == "social" ? c.cost * Math.Max(1, S.level) : c.id == "ads" ? c.cost + 500 * Math.Max(0, S.level - 3) : c.cost;
  int CampaignIndex(Campaign c) => Array.IndexOf(Campaigns, c);
  public int CampaignReadyIn(Campaign c) { while (S.mktDay.Count < Campaigns.Length) S.mktDay.Add(-99); int i = CampaignIndex(c); return Math.Max(0, S.mktDay[i] + c.cool - S.day); }
  Project LastPublished => S.projects.LastOrDefault(x => x.isPublished);
  Project InDev => S.projects.LastOrDefault(x => !x.isPublished);
  public string CannotRun(Campaign c) {
   if (S.level < c.minLevel) return "Unlocks at Founder Lv " + c.minLevel + ".";
   if (S.cash < CampaignCost(c)) return "Costs " + D.Money(CampaignCost(c)) + ".";
   int wait = CampaignReadyIn(c); if (wait > 0) return "Ready in " + wait + (wait == 1 ? " day." : " days.");
   if (c.id == "trailer") { var p = InDev; if (p == null) return "Start a game first."; if (S.trailerFor == p.projectId) return "Trailer already out for " + p.gameName + "."; }
   if (c.id == "influencer" && LastPublished == null) return "Publish a game first.";
   return null;
  }
  public bool RunCampaign(Campaign c) {
   var why = CannotRun(c); if (why != null) { Say(why); return false; }
   int lv = Math.Max(1, S.level); S.cash -= CampaignCost(c); CampaignReadyIn(c); S.mktDay[CampaignIndex(c)] = S.day;
   switch (c.id) {
    case "social": { int f = 15 * lv + rng.Next(10 * lv); S.fans += f; Say("Your devlog got shared around: +" + f + " fans."); break; }
    case "trailer": S.trailerFor = InDev.projectId; Say("Trailer is live. " + InDev.gameName + " launches with +25% sales."); break;
    case "influencer": { S.boostLeft += 90; var l = LastPublished; l.popularity = Mathf.Min(1, l.popularity + .15f); S.fans += 40 * lv; Say("The stream went great: 2x sales for 90 s!"); break; }
    case "ads": { int f = 200 * lv; S.fans += f; S.boostLeft += 180; Say("Ad campaign running: +" + f + " fans and 2x sales for 3 minutes."); break; }
   }
   return true;
  }

  // ---- S16b sequels and the yearly Indie Awards (a studio year is 24 days)
  public const int YearDays = 24;
  public Project SequelSource(Project p) => string.IsNullOrEmpty(p.sequelOf) ? null : S.projects.FirstOrDefault(x => x.projectId == p.sequelOf && x.isPublished);
  public List<Project> SequelCandidates() => S.projects.Where(x => x.isPublished && x.review >= 65).OrderByDescending(x => x.review).Take(3).ToList();
  public void MakeSequel(Project draft, Project orig) {
   draft.sequelOf = orig.projectId; draft.genreId = orig.genreId; draft.topicId = orig.topicId;
   int n = 2; var baseName = orig.gameName; var m = System.Text.RegularExpressions.Regex.Match(baseName, @"^(.*) (\d+)$"); if (m.Success) { baseName = m.Groups[1].Value; n = int.Parse(m.Groups[2].Value) + 1; }
   draft.gameName = (baseName + " " + n); if (draft.gameName.Length > 30) draft.gameName = draft.gameName.Substring(0, 30);
  }
  public int Year => (S.day - 1) / YearDays + 1;
  void Awards() {
   int year = (S.day - 1) / YearDays; if (year <= S.awardYear) return; S.awardYear = year; // year N ended
   int from = (year - 1) * YearDays + 1, to = year * YearDays;
   var best = S.projects.Where(x => x.isPublished && x.publishedDay >= from && x.publishedDay <= to).OrderByDescending(x => x.review).FirstOrDefault();
   string rival = Flavor.GameName(rng.Next(D.Topics.Length), rng.Next(D.Genres.Length), rng);
   if (best != null && best.review >= 75) {
    best.award = true; int lv = Math.Max(1, S.level); int prize = 500 * lv; S.cash += prize; S.fans += 250 * lv; best.popularity = Mathf.Min(1, best.popularity + .3f);
    Post(new Mail { from = "Indie Awards", kind = "news", subject = "Game of the Year: " + best.gameName + "!", body = "The jury loved it. Prize: " + D.Money(prize) + ", a wave of new fans and fresh sales for " + best.gameName + "." });
    Say(best.gameName + " won Game of the Year!");
   } else if (best != null && best.review >= 62)
    Post(new Mail { from = "Indie Awards", kind = "news", subject = "Nominated: " + best.gameName, body = best.gameName + " made the shortlist, but " + rival + " took the trophy. Score 7.5+ next year to win." });
   else Post(new Mail { from = "Indie Awards", kind = "news", subject = "Year " + year + " awards are in", body = rival + " won Game of the Year. Ship a game scoring 7.5+ this year and the trophy could be yours." });
  }
  public string CannotTake(Mail m) => (m.offer == "bug" || m.offer == "conference") && S.cash < m.amount ? "You need " + D.Money(m.amount) + "." : null;
  public bool ResolveOffer(Mail m, bool take, bool silent = false) {
   if (m == null || m.state != 0 && !silent) return false; if (take && CannotTake(m) != null) { Say(CannotTake(m)); return false; }
   m.state = take ? 1 : 2; var last = S.projects.LastOrDefault(x => x.isPublished);
   switch (m.offer) {
    case "streamer": if (take) { S.boostLeft += 90; if (last != null) last.popularity = Mathf.Min(1, last.popularity + .2f); Say("The stream went great: sales doubled for a while!"); } break;
    case "publisher": if (take) { S.cash += m.amount; S.dealCut = .25f; Say("Deal signed: +" + D.Money(m.amount) + ". They take 25% of the next game."); } break;
    case "jam": if (take) { AddXp(m.amount); Say("Jam done. Tired, but +" + m.amount + " XP."); } break;
    case "bug": if (take) { S.cash -= m.amount; Say("Patched. Players noticed and calmed down."); } else if (last != null) { last.popularity *= .7f; last.review = D.C100(last.review - 3); Say("Ignored the bug: " + last.gameName + " lost players and review points."); } break;
    case "conference": if (take) { S.cash -= m.amount; S.fans += 60 * Math.Max(1, S.level); S.boostLeft += 60; Say("IndieCon was a hit: new fans and a sales boost!"); } break;
   }
   return true;
  }

  // ---- save / backup
  /// <summary>Editor "trial run": nothing is read from or written to the player's save slot.</summary>
  public static bool DryRun;
  public static void Save(SaveData s) { if (s == null || DryRun) return; var j = JsonUtility.ToJson(s); PlayerPrefs.SetString(SaveKey, j); PlayerPrefs.Save(); WriteFileBackup(j); }
  /// <summary>Second copy of the save as a file next to the player logs (players only), so a lost PlayerPrefs entry can be recovered.</summary>
  static string BackupFile => System.IO.Path.Combine(Application.persistentDataPath, "save_backup.json");
  static void WriteFileBackup(string j) { if (Application.isEditor) return; try { var tmp = BackupFile + ".tmp"; System.IO.File.WriteAllText(tmp, j); if (System.IO.File.Exists(BackupFile)) System.IO.File.Delete(BackupFile); System.IO.File.Move(tmp, BackupFile); } catch { } }
  public static void BackupTick() { if (DryRun) return; var cur = PlayerPrefs.GetString(SaveKey, ""); if (cur != "") PlayerPrefs.SetString(SaveKey + "_bak", cur); }
  static SaveData Normalize(SaveData d) {
   if (d == null || !d.created || d.look == null || d.version > 4) return null; bool olderThan3D = d.version < 3, olderThanV4 = d.version < 4;
   d.projects ??= new List<Project>(); foreach (var pr in d.projects) { pr.focus ??= new List<int>(); pr.critics ??= new List<int>(); } d.mail ??= new List<Mail>(); d.notes ??= new List<string>(); d.staff ??= new List<Employee>(); d.cand ??= new List<Employee>(); d.layout ??= new List<LayoutEntry>(); d.decor ??= new List<DecorEntry>(); d.room ??= new RoomCfg(); d.room.own ??= new List<string>(); if (d.room.nx < D.RoomMin || d.room.ny < D.RoomMin) { int sz = Mathf.Clamp(d.room.size < 8 ? 8 : d.room.size, D.RoomMin, D.RoomMax); d.room.nx = d.room.ny = sz; } d.room.nx = Mathf.Min(d.room.nx, D.RoomMax); d.room.ny = Mathf.Min(d.room.ny, D.RoomMax); d.room.own.RemoveAll(k => k.StartsWith("size:")); d.room.bdir ??= ""; if (string.IsNullOrEmpty(d.room.floor)) d.room.floor = "default"; if (string.IsNullOrEmpty(d.room.wall)) d.room.wall = "default"; if (string.IsNullOrEmpty(d.room.win)) d.room.win = "classic"; d.decor = d.decor.Where(e => e != null && D.DecorItem(e.id) != null).ToList(); d.seenDecor ??= new List<string>(); foreach (var e in d.decor) { var dd = D.DecorItem(e.id); e.wall ??= ""; if (dd.wall && e.wall == "") { e.wall = dd.side; e.u = 2.5f; } if (!dd.wall) e.wall = ""; } d.owned ??= new List<string>();
   if (d.boostLeft < 0) d.boostLeft = 0; if (string.IsNullOrEmpty(d.companyName)) d.companyName = DefaultCompany(d.look.name); d.owned = d.owned.Where(i => D.Item(i) != null).ToList();
   if (d.activeProject >= d.projects.Count || (d.activeProject >= 0 && d.projects[d.activeProject].isPublished)) d.activeProject = -1; FurnGrid.SetRoom(d.room.nx, d.room.ny); Furn3D.Normalize(d, olderThan3D, olderThanV4); d.version = 4; return d;
  }
  /// <summary>Parse + migrate a save JSON (used by Load, import and the S06 tests).</summary>
  public static SaveData FromJson(string j) => Normalize(JsonUtility.FromJson<SaveData>(j));
  public static SaveData Load() {
   if (DryRun) return null;
   { var d = LoadSlot(SaveKey); if (d != null) return d; }
   if (!Application.isEditor) try { if (System.IO.File.Exists(BackupFile)) { var d = Normalize(JsonUtility.FromJson<SaveData>(System.IO.File.ReadAllText(BackupFile))); if (d != null) return d; } } catch { }
   return null;
  }
  /// <summary>Reads one PlayerPrefs slot (then its _bak). An unreadable copy is kept under {slot}_corrupt, never deleted.</summary>
  public static SaveData LoadSlot(string key) {
   foreach (var k in new[] { key, key + "_bak" }) { var j = PlayerPrefs.GetString(k, ""); if (j == "") continue; SaveData d = null; try { d = Normalize(JsonUtility.FromJson<SaveData>(j)); } catch { } if (d != null) return d; KeepCorrupt(k, j); }
   return null;
  }
  /// <summary>S19 §13: a save that cannot be read is never silently reset: a copy is kept under {key}_corrupt for recovery.</summary>
  public static string CorruptNote;
  static void KeepCorrupt(string key, string json) { if (PlayerPrefs.GetString(key + "_corrupt", "") == json) return; PlayerPrefs.SetString(key + "_corrupt", json); PlayerPrefs.Save(); CorruptNote = "A damaged save was found and kept as a backup (" + key + "_corrupt)."; Debug.LogWarning("[Save] " + CorruptNote); }
  static string Fnv(string s) { uint h = 0x811c9dc5; foreach (char c in s) { h ^= c; h *= 0x01000193; } return h.ToString("x8"); }
  public static string ExportCode(SaveData s) { var body = Convert.ToBase64String(Encoding.UTF8.GetBytes(JsonUtility.ToJson(s))); return "IE1." + body + "." + Fnv(body); }
  public static (SaveData data, string err) ImportCode(string txt) {
   var s = System.Text.RegularExpressions.Regex.Replace(txt ?? "", @"\s+", "");
   var m = System.Text.RegularExpressions.Regex.Match(s, @"IE1\.([A-Za-z0-9+/=]+)\.([0-9a-f]{8})");
   if (!m.Success) return (null, s.Contains("IE1.") ? "The code was cut off at the end. Copy the whole code again, start to finish." : "This is not an Indie Founder backup code. Paste the full code starting with IE1.");
   if (Fnv(m.Groups[1].Value) != m.Groups[2].Value) return (null, "The code is incomplete or damaged. Copy it again, start to finish.");
   SaveData d = null; try { d = Normalize(JsonUtility.FromJson<SaveData>(Encoding.UTF8.GetString(Convert.FromBase64String(m.Groups[1].Value)))); } catch { }
   if (d == null) return (null, "The code could not be read, or it belongs to a newer version of the game.");
   return (d, null);
  }
 }
}
