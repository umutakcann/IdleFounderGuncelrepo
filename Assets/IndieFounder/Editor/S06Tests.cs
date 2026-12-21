using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
namespace IndieFounder.ThreeD.EditorTools {
 /// <summary>S06 acceptance checks for furniture rules. Runs on in-memory saves only — never touches the player's PlayerPrefs slot.
 /// Menu: Indie Founder 3D > Run S06 Tests. Results go to the Console (one line per check, summary last).</summary>
 public static class S06Tests {
  static int pass, fail; static readonly List<string> lines = new List<string>();
  static void Check(string name, bool ok, string detail = "") { if (ok) pass++; else fail++; lines.Add((ok ? "PASS  " : "FAIL  ") + name + (ok || detail == "" ? "" : "  -> " + detail)); }
  static Game Fresh(double cash = 5000, int level = 10) { var s = Game.NewRun(new Look { name = "Tester" }, 1, "Test Co"); s.cash = cash; s.level = level; s.fans = 100000; return new Game(s); }
  static FurnDef F(string id) => Furn3D.Get(id);

  [MenuItem("Indie Founder 3D/Run S06 Tests")]
  public static void Run() {
   pass = fail = 0; lines.Clear();
   try { All(); } catch (Exception e) { fail++; lines.Add("FAIL  exception: " + e); }
   foreach (var l in lines) if (l.StartsWith("FAIL")) Debug.LogError("[S06] " + l); else Debug.Log("[S06] " + l);
   var sum = "[S06] TESTS: " + pass + " passed, " + fail + " failed (" + (pass + fail) + " total)";
   if (fail == 0) Debug.Log(sum); else Debug.LogError(sum);
  }

  static void All() {
   // 1. New run: 4 starter pieces, all valid, no overlap with each other or reserved zones.
   var g = Fresh(); var st = g.S.placed3d;
   Check("new run has 4 starter pieces + the free workstation (S19)", st.Count(p => F(p.id).Starter) == 4 && st.Count(p => p.gift) == 3, "count=" + st.Count);
   Check("starter pieces are all on valid cells", st.All(p => RoomRules.Check(F(p.id), p.cx, p.cz, p.rot, st, p.uid, p.parent, p.slot) == null));
   Check("starter layout keeps S05 positions", g.PlacedById("st_sofa")?.cx == 7 && g.PlacedById("st_sofa")?.cz == 9 && g.PlacedById("st_shelf")?.cx == 0);

   // 2. Economy regression: starters carry no bonus (S05 numbers unchanged).
   float speedWith = g.Stats().speed; var bare = Fresh(); bare.S.placed3d.Clear(); float speedBare = bare.Stats().speed;
   Check("starter pieces do not change dev speed", Mathf.Approximately(speedWith, speedBare), speedWith + " vs " + speedBare);

   // 3. Valid buy charges exact price, item placed and owned.
   g = Fresh(1000); double cash0 = g.S.cash; var fridge = F("fridge"); int price = D.DecorItem("fridge").price;
   bool ok = g.Buy3D(fridge, 10, 4, 0);
   Check("valid buy succeeds", ok, g.S.lastMessage);
   Check("buy charges exact price once", Math.Abs(g.S.cash - (cash0 - price)) < .001, "cash=" + g.S.cash);
   Check("bought item is owned and on", g.DecorOwned("fridge")?.on == true && g.PlacedById("fridge") != null);
   Check("buying same item twice is refused", !g.Buy3D(fridge, 11, 4, 0) && g.S.placed3d.Count(p => p.id == "fridge") == 1);

   // 4. Invalid spots: outside, overlapping starter, founder zone, staff zone. Cash untouched on refusal.
   g = Fresh(1000); cash0 = g.S.cash; var bean = F("beanbag");
   Check("outside room refused", !g.Buy3D(bean, 11, 5, 0) && g.S.lastMessage.Contains("Outside"), g.S.lastMessage);
   Check("negative cell refused", !g.Buy3D(bean, -1, 5, 0));
   Check("overlap with starter sofa refused", !g.Buy3D(bean, 8, 9, 0) && g.S.lastMessage.Contains("Overlaps"), g.S.lastMessage);
   Check("founder desk zone refused", !g.Buy3D(bean, 3, 6, 0) && g.S.lastMessage.Contains("founder"), g.S.lastMessage);
   Check("door zone refused (S19: replaces the staff-desk zone)", !g.Buy3D(bean, 0, FurnGrid.NZ - 2, 0) && g.S.lastMessage.Contains("door"), g.S.lastMessage);
   Check("refusals cost nothing", Math.Abs(g.S.cash - cash0) < .001 && g.DecorOwned("beanbag") == null);

   // 5. Not enough money / level lock.
   g = Fresh(10); Check("insufficient cash refused", !g.Buy3D(fridge, 10, 4, 0) && g.S.cash == 10 && g.S.lastMessage.Contains("money"), g.S.lastMessage);
   g = Fresh(99999, 1); Check("level lock refused (sofa needs Lv 3)", !g.Buy3D(F("sofa"), 0, 0, 0) && g.S.lastMessage.Contains("Level"), g.S.lastMessage);

   // 6. Rotation swaps the footprint and is validated.
   g = Fresh(5000); var shelf = F("c_shelf"); // 2x1
   Check("rot0 footprint 2x1, rot1 1x2", FurnGrid.Size(shelf, 0) == (2, 1) && FurnGrid.Size(shelf, 1) == (1, 2));
   Check("rotated item fits along east wall", g.Buy3D(shelf, 11, 2, 1), g.S.lastMessage);
   Check("same spot unrotated is outside", FurnGrid.Check(shelf, 11, 2, 0, new List<Placed3D>(), null) != null);
   var sh = g.PlacedById("c_shelf"); Check("rotate in place near wall is refused when it would leave the room", !g.Rotate3D(sh.uid) && g.PlacedById("c_shelf").rot == 1, g.S.lastMessage);

   // 7. Move valid / invalid keeps old spot.
   g = Fresh(5000); g.Buy3D(fridge, 10, 4, 0); var fr = g.PlacedById("fridge");
   Check("move to free cell works", g.Move3D(fr.uid, 11, 6, 0) && fr.cx == 11 && fr.cz == 6);
   Check("move onto sofa refused, position kept", !g.Move3D(fr.uid, 8, 9, 0) && fr.cx == 11 && fr.cz == 6, g.S.lastMessage);
   var sofa = g.PlacedById("st_sofa"); Check("starter can move", g.Move3D(sofa.uid, 6, 9, 0) && sofa.cx == 6, g.S.lastMessage);

   // 8. Store removes the bonus; place from storage restores it.
   g = Fresh(5000); float s0 = g.Stats().speed; g.Buy3D(fridge, 10, 4, 0); float s1 = g.Stats().speed; fr = g.PlacedById("fridge");
   Check("placed fridge raises dev speed", s1 > s0 + .0001f, s0 + " -> " + s1);
   Check("store works", g.Store3D(fr.uid) && g.PlacedById("fridge") == null && g.InStorage(fridge));
   Check("stored item gives no bonus", Mathf.Approximately(g.Stats().speed, s0));
   Check("place from storage works", g.PlaceFromStorage(fridge, 10, 4, 0) && g.DecorOwned("fridge").on && Mathf.Approximately(g.Stats().speed, s1));
   var plant = g.PlacedById("st_plant"); int pcx = plant.cx, pcz = plant.cz;
   Check("starter can be stored and placed back (S19: nothing is ever lost)", g.Store3D(plant.uid) && g.PlacedById("st_plant") == null && g.PlaceFromStorage(F("st_plant"), pcx, pcz, 0) && g.PlacedById("st_plant") != null, g.S.lastMessage);

   // 9. Sell: half price back, item gone; starters not sellable.
   g = Fresh(5000); g.Buy3D(fridge, 10, 4, 0); cash0 = g.S.cash;
   Check("sell gives 50% back", g.Sell3D(fridge) && Math.Abs(g.S.cash - (cash0 + price / 2)) < .001 && g.DecorOwned("fridge") == null && g.PlacedById("fridge") == null, "cash=" + g.S.cash);
   Check("starter cannot be sold", !g.Sell3D(F("st_sofa")) && g.PlacedById("st_sofa") != null);

   // 10. Save round trip keeps placements.
   g = Fresh(5000); g.Buy3D(F("c_armchair"), 10, 7, 1); var json = JsonUtility.ToJson(g.S); var back = Game.FromJson(json);
   var a = back?.placed3d.FirstOrDefault(p => p.id == "c_armchair");
   Check("save round trip keeps furniture", back != null && back.version == 4 && a != null && a.cx == 10 && a.cz == 7 && a.rot == 1 && back.placed3d.Count == g.S.placed3d.Count && back.placed3d.Select(p => p.uid).OrderBy(u => u).SequenceEqual(g.S.placed3d.Select(p => p.uid).OrderBy(u => u)));

   // 11. Old v2 save (S05 / 2D) migrates: starters added, 2D 'on' decor goes to storage, nothing lost, cash same.
   var old = Game.NewRun(new Look { name = "Old" }, 1, "Old Co"); old.placed3d.Clear(); old.version = 2; old.cash = 777;
   old.decor.Add(new DecorEntry { id = "fridge", on = true, x = 3, y = 3 }); old.decor.Add(new DecorEntry { id = "whiteboard", on = true, wall = "L", u = 2 });
   var mig = Game.FromJson(JsonUtility.ToJson(old));
   Check("v2 save loads", mig != null);
   Check("v2 -> v4 adds starters + workstation", mig != null && mig.version == 4 && mig.placed3d.Count(p => F(p.id).Starter) == 4 && Stations.Find(mig.placed3d).Count(x => x.Ok) == 1);
   Check("v2 decor kept as inventory instances", mig != null && mig.stored3d.Any(p => p.id == "fridge") && mig.stored3d.Any(p => p.id == "whiteboard") && mig.decor.Where(e => e.id == "fridge" || e.id == "whiteboard").All(e => !e.on));
   Check("v2 cash unchanged", mig != null && Math.Abs(mig.cash - 777) < .001);

   // 12. Corrupt / hostile placements are cleaned on load.
   var bad = Game.NewRun(new Look { name = "Bad" }, 1, "Bad Co");
   bad.placed3d.Add(new Placed3D { uid = "x1", id = "fridge", cx = 4, cz = 4 });          // not owned
   bad.placed3d.Add(new Placed3D { uid = "x2", id = "nope", cx = 1, cz = 1 });            // unknown id
   bad.decor.Add(new DecorEntry { id = "beanbag", on = true }); bad.placed3d.Add(new Placed3D { uid = "x3", id = "beanbag", cx = 3, cz = 6 }); // owned, but in founder zone
   var clean = Game.FromJson(JsonUtility.ToJson(bad));
   Check("unowned/unknown/invalid placements dropped", clean != null && !clean.placed3d.Any(p => p.uid == "x1" || p.uid == "x2" || p.uid == "x3") && clean.placed3d.All(p => Furn3D.Get(p.id).Starter || p.gift));
   Check("dropped owned item returns to storage", clean != null && clean.decor.Any(e => e.id == "beanbag" && !e.on));

   // 13. Saves from a newer version are rejected (no silent data loss).
   var newer = Game.NewRun(new Look { name = "N" }, 1, "N Co"); newer.version = 5;
   Check("newer save version rejected", Game.FromJson(JsonUtility.ToJson(newer)) == null);

   // 14. Every shop item has a visual footprint and a real shop entry; the room can still fit the whole shop's 1x1s.
   Check("every 3D shop item maps to a DecorDef", Furn3D.All.Where(f => !f.Starter).All(f => D.DecorItem(f.decor) != null));
   g = Fresh(99999, 10); Check("office-stage lock still applies (arcade needs Small studio)", !g.Buy3D(F("arcade"), 10, 7, 0) && g.S.lastMessage.Contains("Requires"), g.S.lastMessage);
   Check("cell maths round-trips", Furn3D.All.All(f => { for (int r = 0; r < 4; r++) { var (x, z) = FurnGrid.Center(f, 3, 2, r); var (cx, cz) = FurnGrid.CellFor(f, r, x, z); if (cx != 3 || cz != 2) return false; } return true; }));
  }
 }
}
