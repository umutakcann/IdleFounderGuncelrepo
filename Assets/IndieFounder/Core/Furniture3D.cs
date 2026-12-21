// S06 → S19 (Master design v1.0 §06–§09, §12–§13): furniture catalog, layered grid rules, unique owned instances,
// inventory, idempotent purchases, selling, save migration. Pure rules: no scene objects, so the same code runs in
// Play Mode, in editor tests and headless.
using System;
using System.Collections.Generic;
using System.Linq;

namespace IndieFounder {
 /// <summary>Placement layer (§07). Items only collide with items on the same layer.</summary>
 public enum FLayer { Floor, Rug, Wall, Ceiling, Surface }

 /// <summary>FurnitureInstance (§12). One owned piece. Cells are 0.5 m; (cx, cz) is the south-west cell of the footprint.
 /// In <c>SaveData.placed3d</c> it stands in the room; in <c>SaveData.stored3d</c> it waits in the inventory (position ignored).
 /// Surface items (monitor, lamp…) keep <c>parent</c> = desk uid and <c>slot</c>; they move with the desk. uid is never reused.</summary>
 [Serializable] public class Placed3D {
  public string uid = "", id = ""; public int cx, cz, rot;
  public int style; public string parent = ""; public int slot; public bool gift; // S19: colour variant, desk it stands on, free starter piece (sells for $0)
  public Placed3D Copy() => (Placed3D)MemberwiseClone();
 }

 /// <summary>FurnitureDefinition (§12). <c>decor</c> points at the shop item (price, level, effect) in D.Decor; starter and scene pieces have none.</summary>
 public class FurnDef {
  public string id, decor, starterName; public int w, d;
  public FLayer layer = FLayer.Floor; public string cat = "Furniture";
  public int slots;                 // surface slots on a desk (monitor, PC, lamp)
  public bool desk, seat, pc;       // workstation parts: desk + PC (built-in or on a slot) + seat next to it
  public bool blocks = true;        // floor pieces that people cannot walk through
  public string role = "";          // research, coffee, server, meeting, trophy (shown in the Office app)
  public string scene;              // S19: hand-made scene object adopted as this piece (S05 room); moved instead of spawned
  public bool Starter => decor == null;
  public bool Sellable => !Starter;
  public string Name => Starter ? starterName : (D.DecorItem(decor)?.name ?? id);
  public int Rotations => layer == FLayer.Wall ? 2 : 4;
 }

 public static class Furn3D {
  static FurnDef F(string id, int w, int d, string cat, FLayer layer = FLayer.Floor) => new FurnDef { id = id, decor = id, w = w, d = d, cat = cat, layer = layer, blocks = layer == FLayer.Floor };
  static FurnDef Desk(string id, int w, int d, string cat, int slots, bool pc = false) { var f = F(id, w, d, cat); f.desk = true; f.slots = slots; f.pc = pc; return f; }
  static FurnDef Seat(string id) { var f = F(id, 1, 1, "Chairs"); f.seat = true; f.blocks = false; return f; }
  static FurnDef Role(FurnDef f, string role) { f.role = role; return f; }
  static FurnDef PcItem(string id) { var f = F(id, 1, 1, "Computers", FLayer.Surface); f.pc = true; return f; }
  static FurnDef SurfaceItem(string id, string cat) => F(id, 1, 1, cat, FLayer.Surface);
  static FurnDef Scene(string id, string name, string obj, int w, int d, FLayer layer = FLayer.Floor, string role = "") => new FurnDef { id = id, starterName = name, scene = obj, w = w, d = d, layer = layer, blocks = layer == FLayer.Floor, role = role, cat = layer == FLayer.Rug ? "Decor" : "Furniture" };

  // Footprints in cells (w along x, d along z) at rotation 0. Front of every model faces -Z.
  public static readonly FurnDef[] All = {
   // starter set of the code-built room (removed when a hand-made scene is used)
   new FurnDef { id = "st_sofa", starterName = "Starter sofa", w = 4, d = 2 },
   new FurnDef { id = "st_table", starterName = "Coffee table", w = 2, d = 1 },
   new FurnDef { id = "st_shelf", starterName = "Bookshelf", w = 1, d = 3, role = "research" },
   new FurnDef { id = "st_plant", starterName = "Potted plant", w = 1, d = 1, cat = "Decor" },
   // S19: pieces of the hand-made S05 room, now movable like any furniture (not sellable)
   Scene("sc_couch", "Blue sofa", "Couch_08", 5, 2),
   Scene("sc_table", "White coffee table", "Office/Founder Seat", 3, 2),
   Scene("sc_shelf1", "Metal bookshelf", "(Prb)Shelves1", 3, 1, FLayer.Floor, "research"),
   Scene("sc_shelf2", "Wall shelf", "(Prb)Shelves2", 2, 1),
   Scene("sc_rug", "Teal rug", "Office/Rug", 4, 5, FLayer.Rug),
   // workstation parts (§09)
   Desk("desk_wood", 3, 2, "Desks", 2), Seat("chair_office"), PcItem("pc_starter"), SurfaceItem("monitor_dual", "Computers"), SurfaceItem("desklamp", "Lighting"),
   Desk("trestle", 3, 2, "Desks", 2), Desk("wdesk", 3, 2, "Desks", 2), Desk("c_standdesk", 3, 2, "Desks", 2), Desk("c_longtable", 3, 2, "Desks", 2),
   Desk("retropc", 2, 1, "Computers", 0, true), Desk("c_pc", 2, 2, "Computers", 0, true), Desk("dualdesk", 3, 2, "Computers", 1, true),
   Desk("tridesk", 4, 2, "Premium", 1, true), Desk("pro_station", 3, 2, "Premium", 2, true),
   Seat("fchair"), Seat("c_stool"), Seat("c_pcchair"), Seat("gchair"), Seat("ergo"),
   // furniture
   F("sofa", 4, 2, "Furniture"), F("c_couch", 4, 2, "Furniture"), F("c_loveseat", 3, 2, "Furniture"), F("c_recliner", 2, 2, "Furniture"),
   F("c_armchair", 2, 2, "Furniture"), F("beanbag", 2, 2, "Furniture"), F("c_coffeetbl", 2, 2, "Furniture"), Role(F("meeting_table", 4, 3, "Furniture"), "meeting"), Role(F("glassdesk", 4, 3, "Furniture"), "meeting"),
   Role(F("c_shelf", 2, 1, "Furniture"), "research"), Role(F("books", 2, 1, "Furniture"), "research"), F("c_wardrobe", 2, 1, "Furniture"), F("c_cabinet", 2, 1, "Furniture"), F("c_nightstand", 1, 1, "Furniture"),
   F("kitchen", 4, 1, "Furniture"), F("foosball", 3, 2, "Furniture"), F("c_bike", 2, 1, "Furniture"), Role(F("trophy", 1, 1, "Furniture"), "trophy"),
   // technology
   Role(F("coffee_maker", 1, 1, "Technology"), "coffee"), Role(F("espresso", 1, 1, "Technology"), "coffee"), Role(F("server_rack", 1, 2, "Technology"), "server"), Role(F("nas", 1, 1, "Technology"), "server"),
   F("router", 1, 1, "Technology"), F("fridge", 1, 1, "Technology"), F("c_fridge", 1, 1, "Technology"), F("vending", 2, 1, "Technology"), F("console", 3, 2, "Technology"), F("arcade", 2, 2, "Premium"),
   // decor
   F("rug_soft", 4, 4, "Decor", FLayer.Rug), F("monstera", 1, 1, "Decor"), F("c_plant", 1, 1, "Decor"), F("c_palm", 1, 1, "Decor"), F("c_flower", 1, 1, "Decor"), F("catbasket", 2, 2, "Decor"),
   F("vinyl", 2, 1, "Decor"), F("c_guitar", 1, 1, "Decor"), F("c_clock", 1, 1, "Decor"), F("c_rccar", 1, 1, "Decor"), F("boxes", 1, 1, "Decor"), F("pizza", 1, 1, "Decor"), F("cans", 1, 1, "Decor"),
   SurfaceItem("c_books", "Decor"), SurfaceItem("lava", "Lighting"),
   // lighting
   F("flamp", 1, 1, "Lighting"), F("c_lamp", 1, 1, "Lighting"), F("ceil_lamp", 1, 1, "Lighting", FLayer.Ceiling),
   // wall items (north or east wall)
   F("poster_game", 2, 1, "Wall Items", FLayer.Wall), F("whiteboard", 3, 1, "Wall Items", FLayer.Wall), F("cork", 2, 1, "Wall Items", FLayer.Wall), F("neon", 2, 1, "Lighting", FLayer.Wall),
   F("rgb_strip", 3, 1, "Lighting", FLayer.Wall), F("tvwall", 3, 1, "Technology", FLayer.Wall),
   F("c_pic_flower", 2, 1, "Wall Items", FLayer.Wall), F("c_pic_orbit", 2, 1, "Wall Items", FLayer.Wall), F("c_pic_prism", 2, 1, "Wall Items", FLayer.Wall),
  };

  static Dictionary<string, FurnDef> byId;
  public static FurnDef Get(string id) {
   if (id == null) return null;
   if (byId == null) { var m = new Dictionary<string, FurnDef>(); foreach (var f in All) if (!m.ContainsKey(f.id)) m[f.id] = f; byId = m; }
   return byId.TryGetValue(id, out var r) ? r : null;
  }
  public static FurnDef ForDecor(string decorId) { foreach (var f in All) if (f.decor == decorId) return f; return null; }
  /// <summary>Everything the store sells: shop pieces with a price entry.</summary>
  public static IEnumerable<FurnDef> Shop => All.Where(f => !f.Starter && D.DecorItem(f.decor) != null).OrderBy(f => D.DecorItem(f.decor).lvl).ThenBy(f => D.DecorItem(f.decor).price);

  // Starter layout of the code-built room.
  public static readonly Placed3D[] StarterLayout = {
   new Placed3D { uid = "st1", id = "st_sofa", cx = 7, cz = 9 },
   new Placed3D { uid = "st2", id = "st_table", cx = 7, cz = 7 },
   new Placed3D { uid = "st3", id = "st_shelf", cx = 0, cz = 1 },
   new Placed3D { uid = "st4", id = "st_plant", cx = 10, cz = 1 },
  };
  /// <summary>Home cells of the S05 scene pieces (measured from the hand-made scene). Visual offsets are taken from the scene at runtime.</summary>
  public static readonly Placed3D[] SceneLayout = {
   new Placed3D { uid = "sc1", id = "sc_couch", cx = 10, cz = 1, rot = 1 },
   new Placed3D { uid = "sc2", id = "sc_table", cx = 8, cz = 2, rot = 1 },
   new Placed3D { uid = "sc3", id = "sc_shelf1", cx = 9, cz = 11 },
   new Placed3D { uid = "sc4", id = "sc_shelf2", cx = 11, cz = 6, rot = 1 },
   new Placed3D { uid = "sc5", id = "sc_rug", cx = 6, cz = 1 },
  };
  /// <summary>Free starter workstation for the first employee (desk on the west side, chair beside it, PC on the desk).</summary>
  public static Placed3D[] StarterStation(string desk, string chair, string pc) => new[] {
   new Placed3D { uid = desk, id = "desk_wood", cx = 0, cz = 0, rot = 3, gift = true },
   new Placed3D { uid = chair, id = "chair_office", cx = 2, cz = 1, rot = 3, gift = true },
   new Placed3D { uid = pc, id = "pc_starter", parent = desk, slot = 0, gift = true },
  };

  public static void AddStarters(SaveData s) {
   foreach (var p in StarterLayout) {
    if (s.placed3d.Any(o => o.id == p.id) || s.stored3d.Any(o => o.id == p.id)) continue;
    var copy = p.Copy(); var f = Get(p.id);
    if (RoomRules.Check(f, copy.cx, copy.cz, copy.rot, s.placed3d, null) == null) s.placed3d.Add(copy);
    else if (FurnGrid.FirstFree(f, s.placed3d, null, out int x, out int z, out int r)) { copy.cx = x; copy.cz = z; copy.rot = r; s.placed3d.Add(copy); }
    else s.stored3d.Add(copy);
   }
  }
  /// <summary>S19: adopt the hand-made room pieces as owned starter furniture (once).</summary>
  public static void AddScenePieces(SaveData s) {
   foreach (var p in SceneLayout) {
    if (s.placed3d.Any(o => o.id == p.id) || s.stored3d.Any(o => o.id == p.id)) continue;
    var copy = p.Copy(); if (RoomRules.Check(Get(p.id), copy.cx, copy.cz, copy.rot, s.placed3d, null) == null) s.placed3d.Add(copy); else s.stored3d.Add(copy);
   }
  }
  /// <summary>S19: free workstations (desk + chair + PC), so stations never take production away from older saves.</summary>
  public static void GiveStations(SaveData s, int count) {
   for (int i = 0; i < count; i++) {
    string a = NewUid(s), b = NewUid(s), c = NewUid(s); var set = StarterStation(a, b, c);
    if (!TryPlaceStation(s, set[0], set[1], set[2])) foreach (var p in set) { p.parent = ""; s.stored3d.Add(p); }
   }
  }
  /// <summary>Puts a desk + seat (+ PC on the desk) into the room: the default spot first, then the first free spot with the seat beside the desk.</summary>
  public static bool TryPlaceStation(SaveData s, Placed3D desk, Placed3D seat, Placed3D pc) {
   var df = Get(desk.id); var sf = Get(seat.id);
   bool Try(int dx, int dz, int dr, int sx, int sz) {
    if (RoomRules.Check(df, dx, dz, dr, s.placed3d, desk.uid) != null) return false;
    var tmp = s.placed3d.Where(p => p.uid != desk.uid && p.uid != seat.uid).ToList(); var d2 = desk.Copy(); d2.cx = dx; d2.cz = dz; d2.rot = dr; tmp.Add(d2);
    int sr = (dr + 2) % 4; if (RoomRules.Check(sf, sx, sz, sr, tmp, seat.uid) != null) return false;
    s.placed3d.RemoveAll(p => p.uid == desk.uid || p.uid == seat.uid || p.uid == pc?.uid); s.stored3d.RemoveAll(p => p.uid == desk.uid || p.uid == seat.uid || p.uid == pc?.uid);
    desk.cx = dx; desk.cz = dz; desk.rot = dr; desk.parent = ""; seat.cx = sx; seat.cz = sz; seat.rot = sr; seat.parent = ""; s.placed3d.Add(desk); s.placed3d.Add(seat);
    if (pc != null) { pc.parent = desk.uid; pc.slot = 0; s.placed3d.Add(pc); }
    return true;
   }
   if (Try(0, 0, 3, 2, 1)) return true;
   for (int r = 0; r < 4; r++) for (int z = 0; z < FurnGrid.NZ; z++) for (int x = 0; x < FurnGrid.NX; x++) {
    var (w, d) = FurnGrid.Size(df, r);
    // seat in front of the desk's long side (front = -Z at rot 0)
    int sx = r == 0 ? x + w / 2 : r == 2 ? x + w / 2 : r == 1 ? x - 1 : x + w, sz = r == 0 ? z - 1 : r == 2 ? z + d : z + d / 2;
    if (Try(x, z, r, sx, sz)) return true;
   }
   return false;
  }
  /// <summary>S19: gift workstations waiting in the inventory are put into the room when there is space (new hand-made room, migration).</summary>
  /// <summary>S19 §11: after the room grows or the company moves, every placement is checked again; anything that no longer
  /// fits (the door area moved, a wall piece lost its wall) goes to the inventory with its children. Nothing is ever deleted.
  /// Returns how many pieces were moved to the inventory.</summary>
  public static int Revalidate(SaveData s) {
   if (s.room != null) FurnGrid.SetRoom(s.room.nx, s.room.ny); int moved = 0;
   foreach (var p in s.placed3d.OrderBy(x => Get(x.id)?.layer == FLayer.Surface ? 1 : 0).ToList()) {
    if (!s.placed3d.Contains(p)) continue; var f = Get(p.id); if (f == null) continue;
    var why = RoomRules.Check(f, p.cx, p.cz, p.rot, s.placed3d, p.uid, p.parent, p.slot); if (why == null) continue;
    foreach (var c in s.placed3d.Where(o => o.parent == p.uid).ToList()) { s.placed3d.Remove(c); c.parent = ""; s.stored3d.Add(c); moved++; }
    s.placed3d.Remove(p); p.parent = ""; s.stored3d.Add(p); moved++;
   }
   if (moved > 0) SyncDecor(s); return moved;
  }
  public static void PlaceStoredStations(SaveData s) {
   foreach (var desk in s.stored3d.Where(p => p.gift && p.id == "desk_wood").ToList()) {
    var seat = s.stored3d.FirstOrDefault(p => p.gift && p.id == "chair_office"); if (seat == null) break;
    var pc = s.stored3d.FirstOrDefault(p => p.gift && p.id == "pc_starter");
    if (!TryPlaceStation(s, desk, seat, pc)) break;
   }
   SyncDecor(s);
  }

  /// <summary>Save migration to v4. Every owned shop piece becomes a unique instance; pieces that no longer fit are moved to
  /// the inventory (never deleted). Placed-but-unowned pieces of a corrupt v3 save are dropped.</summary>
  public static void Normalize(SaveData d, bool fromBefore3D, bool fromBeforeV4) {
   d.placed3d ??= new List<Placed3D>(); d.stored3d ??= new List<Placed3D>(); d.ops ??= new List<string>(); d.decor ??= new List<DecorEntry>();
   foreach (var p in d.placed3d.Concat(d.stored3d)) if (p != null && p.uid != null && p.uid.StartsWith("f") && int.TryParse(p.uid.Substring(1), out int n) && n > d.nextUid) d.nextUid = n;
   if (fromBeforeV4) {
    var owned = d.decor.Where(e => e != null).Select(e => e.id).Distinct().ToList();
    d.placed3d.RemoveAll(p => p == null || Get(p.id) == null || (!Get(p.id).Starter && !owned.Contains(Get(p.id).decor)));
    // v3 allowed one of each: keep the first placed copy, put owned-but-not-placed pieces in the inventory
    var dup = new HashSet<string>(); d.placed3d.RemoveAll(p => !dup.Add(p.id));
    foreach (var id in owned) { var f = ForDecor(id); if (f != null && !d.placed3d.Any(p => p.id == f.id) && !d.stored3d.Any(p => p.id == f.id)) d.stored3d.Add(new Placed3D { uid = NewUid(d), id = f.id }); }
   }
   var keep = new List<Placed3D>(); var seen = new HashSet<string>();
   // floor/wall/ceiling pieces first, surface pieces after their desks
   foreach (var p in d.placed3d.Where(x => x != null).OrderBy(x => Get(x.id)?.layer == FLayer.Surface ? 1 : 0).ToList()) {
    var f = Get(p.id); if (f == null) continue;
    if (string.IsNullOrEmpty(p.uid) || seen.Contains(p.uid)) p.uid = NewUid(d);
    p.parent ??= ""; p.rot = ((p.rot % 4) + 4) % 4; seen.Add(p.uid);
    if (RoomRules.Check(f, p.cx, p.cz, p.rot, keep, null, p.parent, p.slot) != null) { p.parent = ""; d.stored3d.Add(p); continue; } // does not fit any more: inventory
    keep.Add(p);
   }
   d.placed3d = keep;
   var inv = new List<Placed3D>();
   foreach (var p in d.stored3d) { if (p == null || Get(p.id) == null) continue; if (string.IsNullOrEmpty(p.uid) || seen.Contains(p.uid)) p.uid = NewUid(d); seen.Add(p.uid); p.parent = ""; inv.Add(p); }
   d.stored3d = inv;
   if (fromBefore3D) AddStarters(d);
   if (fromBeforeV4) GiveStations(d, Math.Max(1, d.staff?.Count ?? 0));
   SyncDecor(d);
  }

  /// <summary>New unique instance id. Ids are never reused, even after a sale.</summary>
  public static string NewUid(SaveData s) {
   var used = new HashSet<string>(s.placed3d.Concat(s.stored3d).Select(t => t.uid));
   string id; do { s.nextUid++; id = "f" + s.nextUid; } while (used.Contains(id)); return id;
  }
  public static IEnumerable<Placed3D> Owned(SaveData s) => s.placed3d.Concat(s.stored3d);
  public static int CountOwned(SaveData s, string id) => s.placed3d.Count(p => p.id == id) + s.stored3d.Count(p => p.id == id);

  /// <summary>Keeps the legacy S.decor list (2D era, old UI) in step: one entry per owned 3D shop piece, on = in the room.</summary>
  public static void SyncDecor(SaveData s) {
   s.decor ??= new List<DecorEntry>();
   s.decor.RemoveAll(e => e == null || ForDecor(e.id) != null);
   foreach (var p in s.placed3d) { var f = Get(p.id); if (f != null && !f.Starter) s.decor.Add(new DecorEntry { id = f.decor, on = true }); }
   foreach (var p in s.stored3d) { var f = Get(p.id); if (f != null && !f.Starter) s.decor.Add(new DecorEntry { id = f.decor, on = false }); }
  }

  /// <summary>Decor bonus for one effect (§09): only placed pieces count. The 2nd copy of the same item gives 50%, the 3rd 25%…,
  /// and each effect has a ceiling, so decoration never turns into a pay wall.</summary>
  public static float DecorBonus(SaveData s, Fx e) {
   float v = 0; var copies = new Dictionary<string, int>();
   foreach (var p in s.placed3d) {
    var f = Get(p.id); if (f == null || f.Starter || p.gift) continue; var dd = D.DecorItem(f.decor); if (dd == null || dd.effect != e) continue; // the free workstation keeps the S05 economy
    copies.TryGetValue(f.id, out int k); copies[f.id] = k + 1; v += dd.value * (float)Math.Pow(.5, k);
   }
   foreach (var de in s.decor) if (de.on && ForDecor(de.id) == null) { var dd = D.DecorItem(de.id); if (dd != null && dd.effect == e) v += dd.value; } // 2D-only pieces
   return Math.Min(v, Cap(e));
  }
  public static float Cap(Fx e) => e == Fx.Speed ? .35f : e == Fx.Xp ? .25f : e == Fx.Payout ? .15f : e == Fx.Regen ? 1.2f : 1f;
 }

 /// <summary>Store categories (§08), quality stars (1-10, from the price), rarity and unlock requirements.</summary>
 public static class ShopCat {
  public static readonly string[] Names = { "Computers", "Desks", "Chairs", "Furniture", "Decor", "Lighting", "Technology", "Wall Items", "Premium" };
  public static readonly string[] Icons = { "ic_monitor", "ic_lamp-desk", "ic_armchair", "ic_sofa", "ic_sparkles", "ic_lightbulb", "ic_zap", "ic_layers", "ic_trophy" };
  public static readonly string[] Tiers = { "Common", "Rare", "Epic", "Legendary" };
  public static int Of(FurnDef f) { if (f == null) return 3; int i = Array.IndexOf(Names, f.cat); return i < 0 ? 3 : i; }
  public static int Stars(DecorDef d) { if (d == null) return 1; float baseP = d.price / Math.Max(.1f, Balance.B.decorPriceMult); return Math.Max(1, Math.Min(10, (int)Math.Round(Math.Log(Math.Max(1f, baseP) / 10f, 2)))); }
  public static int Tier(int stars) => stars <= 3 ? 0 : stars <= 6 ? 1 : stars <= 9 ? 2 : 3;
  public static string Req(DecorDef d) {
   int fans = Balance.FansFor(d.lvl); int st = D.DecorPackStage[d.pack];
   return "Lv " + d.lvl + (fans > 0 ? " · " + fans.ToString("#,0", System.Globalization.CultureInfo.InvariantCulture) + " fans" : "") + (st > 0 ? " · " + D.Stages[st].name : "");
  }
  public static bool Unlocked(Game g, DecorDef d) => d != null && g.S.level >= d.lvl && g.S.fans >= Balance.FansFor(d.lvl) && g.S.stage >= D.DecorPackStage[d.pack];
  public static int Rank(DecorDef d) => D.DecorPackStage[d.pack] * 100 + d.lvl;
  public static float SizeM(FurnDef f, bool w) => (w ? f.w : f.d) * FurnGrid.Cell;
 }

 public static class FurnGrid {
  public const int N = 12; public const float Cell = .5f, Origin = -3f;
  /// <summary>The room grows toward +x (east wall) and +z (north wall), 1 m = 2 cells per expansion step. Origin stays put.</summary>
  public static int NX = N, NZ = N;
  public static void SetRoom(int nx, int ny) { NX = N + Math.Max(0, nx - D.RoomMin) * 2; NZ = N + Math.Max(0, ny - D.RoomMin) * 2; }
  /// <summary>Areas that must stay free of floor furniture: the founder's desk + chair, and the door on the north wall. [x0, x1) × [z0, z1).</summary>
  public static (int x0, int z0, int x1, int z1, string name)[] Reserved => new[] { (2, 4, 6, 11, "founder desk"), (0, NZ - 4, 3, NZ, "door") };
  public static (int w, int d) Size(FurnDef f, int rot) => rot % 2 == 0 ? (f.w, f.d) : (f.d, f.w);
  public static bool Overlap(int ax, int az, int aw, int ad, int bx, int bz, int bw, int bd) => ax < bx + bw && bx < ax + aw && az < bz + bd && bz < az + ad;
  /// <summary>Null when the spot is valid, otherwise a short player-facing reason (kept for S06 callers).</summary>
  public static string Check(FurnDef f, int cx, int cz, int rot, IEnumerable<Placed3D> others, string ignoreUid) => RoomRules.Check(f, cx, cz, rot, others, ignoreUid);
  public static bool FirstFree(FurnDef f, IEnumerable<Placed3D> others, string ignoreUid, out int cx, out int cz, out int rot) {
   var list = others.ToList();
   for (int r0 = 0; r0 < 4; r0++) for (cz = 0; cz < NZ; cz++) for (cx = 0; cx < NX; cx++) {
    int r = f.layer == FLayer.Wall ? RoomRules.WallRot(f, cx, cz, r0) : r0; if (r < 0) continue;
    if (RoomRules.Check(f, cx, cz, r, list, ignoreUid) == null) { rot = r; return true; }
   }
   cx = cz = rot = 0; return false;
  }
  public static (float x, float z) Center(FurnDef f, int cx, int cz, int rot) { var (w, d) = Size(f, rot); return (Origin + (cx + w * .5f) * Cell, Origin + (cz + d * .5f) * Cell); }
  public static (int cx, int cz) CellFor(FurnDef f, int rot, float wx, float wz) {
   var (w, d) = Size(f, rot);
   return ((int)Math.Floor((wx - Origin) / Cell - w * .5f + .5f), (int)Math.Floor((wz - Origin) / Cell - d * .5f + .5f));
  }
 }

 /// <summary>PlacementValidator (§07). Order: layer → rotation → footprint inside the room → reserved areas / same-layer overlap
 /// → parent + slot (surface) → door and workstation access. The moved piece's old footprint is ignored (ignoreUid).</summary>
 public static class RoomRules {
  public const float DeskTop = .75f;
  public static FurnDef Def(Placed3D p) => Furn3D.Get(p.id);
  /// <summary>Wall pieces face into the room: rot 0 on the north wall (z max), rot 1 on the east wall (x max). -1 = not on a wall.</summary>
  public static int WallRot(FurnDef f, int cx, int cz, int wantRot) {
   var (_, d0) = FurnGrid.Size(f, 0); var (w1, _) = FurnGrid.Size(f, 1);
   bool north = cz + d0 == FurnGrid.NZ, east = cx + w1 == FurnGrid.NX;
   if (wantRot % 2 == 0 && north) return 0; if (wantRot % 2 == 1 && east) return 1; if (north) return 0; if (east) return 1; return -1;
  }
  public static string Check(FurnDef f, int cx, int cz, int rot, IEnumerable<Placed3D> others, string ignoreUid, string parent = "", int slot = 0) {
   if (f == null) return "Unknown item.";
   var list = others as IList<Placed3D> ?? others.ToList();
   if (f.layer == FLayer.Surface) return CheckSurface(f, parent, slot, list, ignoreUid);
   if (rot < 0 || rot > 3) return "That rotation is not supported.";
   if (f.layer == FLayer.Wall && rot > 1) return "Wall pieces hang flat on a wall.";
   var (w, d) = FurnGrid.Size(f, rot);
   if (cx < 0 || cz < 0 || cx + w > FurnGrid.NX || cz + d > FurnGrid.NZ) return "Outside the room.";
   if (f.layer == FLayer.Wall && !(rot == 0 ? cz + d == FurnGrid.NZ : cx + w == FurnGrid.NX)) return "Wall pieces go on the back walls.";
   if (f.layer == FLayer.Floor) foreach (var r in FurnGrid.Reserved) if (FurnGrid.Overlap(cx, cz, w, d, r.x0, r.z0, r.x1 - r.x0, r.z1 - r.z0)) return "Keep the " + r.name + " area free.";
   foreach (var o in list) {
    if (o.uid == ignoreUid) continue; var of = Def(o); if (of == null || of.layer != f.layer) continue;
    if (f.layer == FLayer.Wall && o.rot != rot) continue;
    var (ow, od) = FurnGrid.Size(of, o.rot); if (FurnGrid.Overlap(cx, cz, w, d, o.cx, o.cz, ow, od)) return "Overlaps " + of.Name + ".";
   }
   if (f.layer == FLayer.Floor) {
    var tmp = list.Where(o => o.uid != ignoreUid).ToList(); tmp.Add(new Placed3D { uid = "?probe", id = f.id, cx = cx, cz = cz, rot = rot });
    var why = Access(tmp); if (why != null) return why;
   }
   return null;
  }
  static string CheckSurface(FurnDef f, string parent, int slot, IList<Placed3D> list, string ignoreUid) {
   if (string.IsNullOrEmpty(parent)) return "Put it on a desk.";
   if (parent == ignoreUid) return "An item cannot stand on itself.";
   var desk = list.FirstOrDefault(o => o.uid == parent); if (desk == null) return "Put it on a desk.";
   var df = Def(desk); if (df == null || !df.desk || df.layer != FLayer.Floor) return "Put it on a desk.";
   if (df.slots <= 0) return df.Name + " has no free space on top.";
   if (slot < 0 || slot >= df.slots) return "No such spot on the desk.";
   if (list.Any(o => o.uid != ignoreUid && o.parent == parent && o.slot == slot && Def(o)?.layer == FLayer.Surface)) return "That spot on the desk is taken.";
   return null;
  }
  public static int FreeSlot(Placed3D desk, IEnumerable<Placed3D> list, string ignoreUid) {
   var df = Def(desk); if (df == null || !df.desk) return -1;
   for (int s = 0; s < df.slots; s++) if (!list.Any(o => o.uid != ignoreUid && o.parent == desk.uid && o.slot == s)) return s; return -1;
  }

  /// <summary>Door and workstation access: the founder's desk and every seat must be reachable on foot from the door.</summary>
  public static string Access(IList<Placed3D> list) {
   int nx = FurnGrid.NX, nz = FurnGrid.NZ; var blocked = new bool[nx, nz];
   foreach (var o in list) { var f = Def(o); if (f == null || f.layer != FLayer.Floor || !f.blocks) continue; var (w, d) = FurnGrid.Size(f, o.rot); for (int x = o.cx; x < o.cx + w; x++) for (int z = o.cz; z < o.cz + d; z++) if (x >= 0 && z >= 0 && x < nx && z < nz) blocked[x, z] = true; }
   var seen = new bool[nx, nz]; var q = new Queue<(int, int)>();
   var door = FurnGrid.Reserved[1]; for (int x = door.x0; x < door.x1; x++) for (int z = door.z0; z < door.z1; z++) if (!blocked[x, z]) { seen[x, z] = true; q.Enqueue((x, z)); }
   var steps = new[] { (1, 0), (-1, 0), (0, 1), (0, -1) };
   while (q.Count > 0) { var (x, z) = q.Dequeue(); foreach (var (dx, dz) in steps) { int a = x + dx, b = z + dz; if (a < 0 || b < 0 || a >= nx || b >= nz || seen[a, b] || blocked[a, b]) continue; seen[a, b] = true; q.Enqueue((a, b)); } }
   foreach (var o in list) {
    var f = Def(o); if (f == null || !f.seat || f.layer != FLayer.Floor) continue;
    var (w, d) = FurnGrid.Size(f, o.rot); bool ok = false; for (int x = o.cx; x < o.cx + w && !ok; x++) for (int z = o.cz; z < o.cz + d && !ok; z++) if (x >= 0 && z >= 0 && x < nx && z < nz && seen[x, z]) ok = true;
    if (!ok) return "That would block the way to " + f.Name + ".";
   }
   var fz = FurnGrid.Reserved[0]; if (!seen[fz.x0 + 1, fz.z0]) return "That would block the way to your desk.";
   return null;
  }
  /// <summary>Full-room check used by commit: every placed piece valid against the others.</summary>
  public static string CheckRoom(IList<Placed3D> list) {
   foreach (var p in list) { var why = Check(Def(p), p.cx, p.cz, p.rot, list, p.uid, p.parent, p.slot); if (why != null) return (Def(p)?.Name ?? p.id) + ": " + why; }
   return null;
  }
 }

 /// <summary>WorkstationManager (§09): a desk with a PC (built in or on its top) plus a seat right next to it is one workstation.
 /// One person per station. Staff without a station keep working at half speed from a laptop (never fired).</summary>
 public static class Stations {
  public class Station { public Placed3D desk, seat; public bool hasPc; public bool Ok => hasPc && seat != null; }
  public static List<Station> Find(IList<Placed3D> list) {
   var res = new List<Station>(); var usedSeats = new HashSet<string>();
   foreach (var d in list.Where(p => Furn3D.Get(p.id)?.desk == true && Furn3D.Get(p.id).layer == FLayer.Floor).OrderBy(p => p.uid, StringComparer.Ordinal)) {
    var df = Furn3D.Get(d.id); var st = new Station { desk = d, hasPc = df.pc || list.Any(o => o.parent == d.uid && Furn3D.Get(o.id)?.pc == true) };
    var (dw, dd) = FurnGrid.Size(df, d.rot);
    foreach (var s in list) {
     var sf = Furn3D.Get(s.id); if (sf == null || !sf.seat || sf.layer != FLayer.Floor || usedSeats.Contains(s.uid)) continue;
     var (sw, sd) = FurnGrid.Size(sf, s.rot);
     int gx = Math.Max(0, Math.Max(s.cx - (d.cx + dw), d.cx - (s.cx + sw))), gz = Math.Max(0, Math.Max(s.cz - (d.cz + dd), d.cz - (s.cz + sd)));
     if (gx + gz <= 1) { st.seat = s; usedSeats.Add(s.uid); break; }
    }
    res.Add(st);
   }
   return res;
  }
  public static int Count(IList<Placed3D> list) => Find(list).Count(s => s.Ok);
  /// <summary>Employee id → station (in hire order). Missing key = waiting for a station.</summary>
  public static Dictionary<string, Station> Assign(SaveData s) {
   var map = new Dictionary<string, Station>(); var ok = Find(s.placed3d).Where(x => x.Ok).ToList(); int i = 0;
   foreach (var e in s.staff) { if (i >= ok.Count) break; map[e.id] = ok[i++]; }
   return map;
  }
 }

 /// <summary>Inventory / Shop / Economy service (§08, §13). Each call returns false (or null) and says why when it refuses; nothing changes on refusal.</summary>
 public static class FurnOps {
  public const float SellRate = .5f;
  public static int SellValue(FurnDef f) => f == null || f.Starter ? 0 : (int)Math.Floor(D.DecorItem(f.decor).price * SellRate);
  public static int SellValue(Placed3D p) => p == null || p.gift ? 0 : SellValue(Furn3D.Get(p.id));
  public static Placed3D PlacedById(this Game g, string id) => g.S.placed3d.FirstOrDefault(p => p.id == id);
  public static Placed3D PlacedByUid(this Game g, string uid) => g.S.placed3d.FirstOrDefault(p => p.uid == uid);
  public static Placed3D StoredByUid(this Game g, string uid) => g.S.stored3d.FirstOrDefault(p => p.uid == uid);
  public static bool InStorage(this Game g, FurnDef f) => f != null && g.S.stored3d.Any(p => p.id == f.id);
  public static int Owned(this Game g, FurnDef f) => f == null ? 0 : Furn3D.CountOwned(g.S, f.id);

  public static string CannotBuy3D(this Game g, FurnDef f) {
   if (f == null) return "Unknown item."; if (f.Starter) return "Starter items are not sold.";
   var d = D.DecorItem(f.decor); if (d == null) return "Unknown item."; if (g.S.level < d.lvl) return "Requires Level " + d.lvl + ".";
   int needFans = Balance.FansFor(d.lvl); if (g.S.fans < needFans) return "Requires " + needFans.ToString("#,0", System.Globalization.CultureInfo.InvariantCulture) + " fans.";
   int st = D.DecorPackStage[d.pack]; if (g.S.stage < st) return "Requires " + D.Stages[st].name + "."; if (g.S.cash < d.price) return "Not enough money."; return null;
  }

  /// <summary>Purchase (§08): money and the new instance change together; the piece lands in the inventory. The same
  /// <paramref name="opId"/> is processed once only (double tap / repeated request): a repeat returns the first result.</summary>
  public static string Buy(this Game g, FurnDef f, string opId) {
   if (!string.IsNullOrEmpty(opId)) { var done = g.S.ops.FirstOrDefault(o => o.StartsWith(opId + "=", StringComparison.Ordinal)); if (done != null) return done.Substring(opId.Length + 1); }
   var why = g.CannotBuy3D(f); if (why != null) { g.Say(why); return null; }
   var dd = D.DecorItem(f.decor); var inst = new Placed3D { uid = Furn3D.NewUid(g.S), id = f.id };
   g.S.cash -= dd.price; g.S.stored3d.Add(inst);
   if (!string.IsNullOrEmpty(opId)) { g.S.ops.Add(opId + "=" + inst.uid); while (g.S.ops.Count > 64) g.S.ops.RemoveAt(0); }
   if (!g.S.seenDecor.Contains(f.decor)) g.S.seenDecor.Add(f.decor);
   Furn3D.SyncDecor(g.S); g.GoalEvent("buy", 1); g.Say(f.Name + " bought — it's in your inventory."); return inst.uid;
  }

  /// <summary>Move an inventory piece into the room (floor/wall/ceiling at cx,cz,rot; surface pieces on <paramref name="parent"/>'s slot).</summary>
  public static bool PlaceStored(this Game g, string uid, int cx, int cz, int rot, string parent = "", int slot = 0) {
   var p = g.StoredByUid(uid); if (p == null) { g.Say("That item is not in your inventory."); return false; }
   var f = Furn3D.Get(p.id); var why = RoomRules.Check(f, cx, cz, rot, g.S.placed3d, null, parent, slot); if (why != null) { g.Say(why); return false; }
   g.S.stored3d.Remove(p); p.cx = cx; p.cz = cz; p.rot = rot; p.parent = f.layer == FLayer.Surface ? parent : ""; p.slot = slot; g.S.placed3d.Add(p);
   Furn3D.SyncDecor(g.S); g.Say(f.Name + " placed."); return true;
  }

  // ---- S06 compatible calls (buy-and-place, place by type, sell by type)
  public static bool Buy3D(this Game g, FurnDef f, int cx, int cz, int rot) {
   var why = g.CannotBuy3D(f) ?? RoomRules.Check(f, cx, cz, rot, g.S.placed3d, null); if (why != null) { g.Say(why); return false; }
   var uid = g.Buy(f, null); return uid != null && g.PlaceStored(uid, cx, cz, rot);
  }
  public static bool PlaceFromStorage(this Game g, FurnDef f, int cx, int cz, int rot) {
   var p = f == null ? null : g.S.stored3d.FirstOrDefault(x => x.id == f.id); if (p == null) { g.Say("That item is not in storage."); return false; }
   return g.PlaceStored(p.uid, cx, cz, rot);
  }
  public static bool Move3D(this Game g, string uid, int cx, int cz, int rot) {
   var p = g.PlacedByUid(uid); if (p == null) { g.Say("Nothing selected."); return false; }
   var f = Furn3D.Get(p.id); rot = ((rot % 4) + 4) % 4;
   var why = RoomRules.Check(f, cx, cz, rot, g.S.placed3d, uid, p.parent, p.slot); if (why != null) { g.Say(why); return false; }
   p.cx = cx; p.cz = cz; p.rot = rot; return true; // surface children follow their desk (their position is relative)
  }
  /// <summary>Rotate in place by 90°, keeping the footprint centre where possible.</summary>
  public static bool Rotate3D(this Game g, string uid) {
   var p = g.PlacedByUid(uid); if (p == null) return false; var f = Furn3D.Get(p.id); if (f.layer == FLayer.Surface) return false;
   var (x, z) = FurnGrid.Center(f, p.cx, p.cz, p.rot); int nr = (p.rot + 1) % f.Rotations; var (cx, cz) = FurnGrid.CellFor(f, nr, x, z);
   return g.Move3D(uid, cx, cz, nr);
  }
  /// <summary>Back to the inventory. A desk takes the pieces standing on it along (they never fall on the floor).</summary>
  public static bool Store3D(this Game g, string uid) {
   var p = g.PlacedByUid(uid); if (p == null) return false; var f = Furn3D.Get(p.id);
   foreach (var c in g.S.placed3d.Where(o => o.parent == uid).ToList()) { g.S.placed3d.Remove(c); c.parent = ""; g.S.stored3d.Add(c); }
   g.S.placed3d.Remove(p); p.parent = ""; g.S.stored3d.Add(p); Furn3D.SyncDecor(g.S);
   g.Say(f.Name + " moved to your inventory."); return true;
  }
  /// <summary>Sale (§06): a separate, confirmed operation. Ownership and cash change together; room pieces cannot be sold.</summary>
  public static bool SellInstance(this Game g, string uid) {
   var p = g.PlacedByUid(uid) ?? g.StoredByUid(uid); if (p == null) { g.Say("You don't own this."); return false; }
   var f = Furn3D.Get(p.id); if (f == null || !f.Sellable) { g.Say("Room pieces can't be sold — store or move them instead."); return false; }
   if (p.gift) { g.Say("Free starter pieces can't be sold — store them instead."); return false; }
   foreach (var c in g.S.placed3d.Where(o => o.parent == uid).ToList()) { g.S.placed3d.Remove(c); c.parent = ""; g.S.stored3d.Add(c); }
   int v = SellValue(p); g.S.placed3d.Remove(p); g.S.stored3d.Remove(p); g.S.cash += v; Furn3D.SyncDecor(g.S);
   g.Say(f.Name + " sold for $" + v + "."); return true;
  }
  public static bool Sell3D(this Game g, FurnDef f) {
   if (f == null || !f.Sellable) { g.Say("Starter items can't be sold."); return false; }
   var p = g.S.stored3d.FirstOrDefault(x => x.id == f.id) ?? g.S.placed3d.FirstOrDefault(x => x.id == f.id); if (p == null) { g.Say("You don't own this."); return false; }
   return g.SellInstance(p.uid);
  }
 }

 /// <summary>RoomEditSession + UndoRedoService (§06, §13). Works on a draft copy; Done validates the whole room and replaces
 /// the saved layout in one step, Cancel throws the draft away. Buying stays a separate, permanent operation: a piece bought
 /// during the session stays in the inventory after Cancel, and Undo never gives money back.</summary>
 public class RoomEditSession {
  readonly Game g;
  public List<Placed3D> Placed { get; private set; } public List<Placed3D> Stored { get; private set; }
  readonly Stack<(List<Placed3D>, List<Placed3D>)> undo = new Stack<(List<Placed3D>, List<Placed3D>)>(), redo = new Stack<(List<Placed3D>, List<Placed3D>)>();
  public string Selected; public string LastError { get; private set; }
  public bool CanUndo => undo.Count > 0; public bool CanRedo => redo.Count > 0; public bool Dirty { get; private set; }
  public int Revision { get; private set; }
  public RoomEditSession(Game game) { g = game; Placed = Clone(g.S.placed3d); Stored = Clone(g.S.stored3d); }
  static List<Placed3D> Clone(IEnumerable<Placed3D> l) => l.Select(p => p.Copy()).ToList();
  public Placed3D Find(string uid) => Placed.FirstOrDefault(p => p.uid == uid) ?? Stored.FirstOrDefault(p => p.uid == uid);
  public bool IsPlaced(string uid) => Placed.Any(p => p.uid == uid);
  void Push() { undo.Push((Clone(Placed), Clone(Stored))); redo.Clear(); Dirty = true; Revision++; }
  bool Fail(string why) { LastError = why; return false; }
  bool Ok() { LastError = null; return true; }
  public string Why(FurnDef f, int cx, int cz, int rot, string ignoreUid, string parent = "", int slot = 0) => RoomRules.Check(f, cx, cz, rot, Placed, ignoreUid, parent, slot);

  public bool Move(string uid, int cx, int cz, int rot) {
   var p = Placed.FirstOrDefault(x => x.uid == uid); if (p == null) return Fail("Nothing selected.");
   var f = Furn3D.Get(p.id); rot = ((rot % 4) + 4) % 4; if (p.cx == cx && p.cz == cz && p.rot == rot) return Ok();
   var why = Why(f, cx, cz, rot, uid, p.parent, p.slot); if (why != null) return Fail(why);
   Push(); p = Placed.First(x => x.uid == uid); p.cx = cx; p.cz = cz; p.rot = rot; return Ok();
  }
  public bool Rotate(string uid) {
   var p = Placed.FirstOrDefault(x => x.uid == uid); if (p == null) return Fail("Nothing selected."); var f = Furn3D.Get(p.id);
   if (f.layer == FLayer.Surface) return Fail("It turns with its desk.");
   var (x, z) = FurnGrid.Center(f, p.cx, p.cz, p.rot);
   for (int k = 1; k < 4; k++) {
    int nr = (p.rot + k) % 4; var (cx, cz) = FurnGrid.CellFor(f, nr, x, z);
    if (f.layer == FLayer.Wall) { nr = RoomRules.WallRot(f, cx, cz, nr); if (nr < 0 || nr == p.rot) continue; }
    if (Why(f, cx, cz, nr, uid) == null) return Move(uid, cx, cz, nr);
   }
   return Fail("No room to turn it here.");
  }
  /// <summary>Surface piece onto a desk slot.</summary>
  public bool MoveOnto(string uid, string deskUid, int slot) {
   var p = Placed.FirstOrDefault(x => x.uid == uid); if (p == null) return Fail("Nothing selected.");
   var why = Why(Furn3D.Get(p.id), 0, 0, 0, uid, deskUid, slot); if (why != null) return Fail(why);
   Push(); p = Placed.First(x => x.uid == uid); p.parent = deskUid; p.slot = slot; return Ok();
  }
  public bool Store(string uid) {
   if (!Placed.Any(x => x.uid == uid)) return Fail("Nothing selected.");
   Push(); var p = Placed.First(x => x.uid == uid);
   foreach (var c in Placed.Where(o => o.parent == uid).ToList()) { Placed.Remove(c); c.parent = ""; Stored.Add(c); }
   Placed.Remove(p); p.parent = ""; Stored.Add(p); if (Selected == uid) Selected = null; return Ok();
  }
  public bool Place(string uid, int cx, int cz, int rot, string parent = "", int slot = 0) {
   var p = Stored.FirstOrDefault(x => x.uid == uid); if (p == null) return Fail("That item is not in your inventory.");
   var f = Furn3D.Get(p.id); var why = Why(f, cx, cz, rot, null, parent, slot); if (why != null) return Fail(why);
   Push(); p = Stored.First(x => x.uid == uid); Stored.Remove(p); p.cx = cx; p.cz = cz; p.rot = rot; p.parent = f.layer == FLayer.Surface ? parent : ""; p.slot = slot; Placed.Add(p); Selected = uid; return Ok();
  }
  /// <summary>Colour / material variant (§06 Style). Four variants per piece.</summary>
  public bool Style(string uid) { if (!Placed.Any(x => x.uid == uid)) return Fail("Nothing selected."); Push(); var p = Placed.First(x => x.uid == uid); p.style = (p.style + 1) % 4; return Ok(); }
  public bool Undo() { if (undo.Count == 0) return false; redo.Push((Clone(Placed), Clone(Stored))); var (a, b) = undo.Pop(); Placed = a; Stored = b; Fix(); return true; }
  public bool Redo() { if (redo.Count == 0) return false; undo.Push((Clone(Placed), Clone(Stored))); var (a, b) = redo.Pop(); Placed = a; Stored = b; Fix(); return true; }
  void Fix() { Dirty = true; Revision++; LastError = null; if (Selected != null && Find(Selected) == null) Selected = null; }

  /// <summary>Purchase from inside the editor: permanent at once (real save), then the new piece shows up in the draft inventory.</summary>
  public string Buy(FurnDef f, string opId) {
   var uid = g.Buy(f, opId); if (uid == null) { LastError = g.S.lastMessage; return null; }
   if (Find(uid) == null) { var real = g.StoredByUid(uid) ?? g.PlacedByUid(uid); if (real != null) { var c = real.Copy(); c.parent = ""; Stored.Add(c); Revision++; } }
   return uid;
  }
  /// <summary>Sale from inside the editor: permanent at once; the piece also leaves the draft and the history is cleared (undo must never bring a sold piece back).</summary>
  public bool Sell(string uid) {
   if (!g.SellInstance(uid)) return Fail(g.S.lastMessage);
   foreach (var c in Placed.Where(o => o.parent == uid).ToList()) { Placed.Remove(c); c.parent = ""; Stored.Add(c); }
   Placed.RemoveAll(p => p.uid == uid); Stored.RemoveAll(p => p.uid == uid); undo.Clear(); redo.Clear(); Revision++; if (Selected == uid) Selected = null; return Ok();
  }

  /// <summary>Done: validate the whole room; on success the saved layout is replaced in one step. On failure nothing changes.</summary>
  public string Commit() {
   var why = RoomRules.CheckRoom(Placed); if (why != null) { LastError = why; return why; }
   var real = new HashSet<string>(Furn3D.Owned(g.S).Select(p => p.uid)); // the real save is the authority on ownership
   var placed = Placed.Where(p => real.Contains(p.uid)).Select(p => p.Copy()).ToList();
   var stored = Stored.Where(p => real.Contains(p.uid)).Select(p => p.Copy()).ToList();
   foreach (var p in Furn3D.Owned(g.S).ToList()) if (!placed.Any(x => x.uid == p.uid) && !stored.Any(x => x.uid == p.uid)) { var c = p.Copy(); c.parent = ""; stored.Add(c); }
   g.S.placed3d = placed; g.S.stored3d = stored; Furn3D.SyncDecor(g.S); Dirty = false; undo.Clear(); redo.Clear(); LastError = null; return null;
  }
 }
}
