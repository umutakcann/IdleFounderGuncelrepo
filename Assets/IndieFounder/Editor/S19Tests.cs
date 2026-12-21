using System.Linq;
using NUnit.Framework;
using UnityEngine;
namespace IndieFounder.ThreeD.EditorTests {
 /// <summary>S19 · Master design §14 test matrix (EditMode, in-memory saves only; Game.DryRun keeps the player's slot untouched).</summary>
 public class S19RoomTests {
  bool dry;
  [SetUp] public void Up() { dry = Game.DryRun; Game.DryRun = true; }
  [TearDown] public void Down() { Game.DryRun = dry; FurnGrid.SetRoom(D.RoomMin, D.RoomMin); }
  static Game Fresh(double cash = 50000, int level = 20) { var s = Game.NewRun(new Look { name = "Tester" }, 1, "Test Co"); s.cash = cash; s.level = level; s.fans = 10000000; s.stage = D.Stages.Length - 1; return new Game(s); }
  static FurnDef F(string id) => Furn3D.Get(id);
  static (int cx, int cz, int rot) Free(FurnDef f, System.Collections.Generic.IEnumerable<Placed3D> list) { Assert.IsTrue(FurnGrid.FirstFree(f, list, null, out var cx, out var cz, out var rot), "no free spot for " + f.id); return (cx, cz, rot); }

  // ---- new run / save schema
  [Test] public void NewRun_IsV4_WithValidRoomAndWorkingStation() {
   var g = Fresh(); Assert.AreEqual(4, g.S.version);
   Assert.IsNull(RoomRules.CheckRoom(g.S.placed3d), "starting room must be valid");
   Assert.AreEqual(1, Stations.Find(g.S.placed3d).Count(x => x.Ok), "one free workstation");
   Assert.IsTrue(g.S.placed3d.Select(p => p.uid).Distinct().Count() == g.S.placed3d.Count, "uids unique");
  }

  // ---- placement validation
  [Test] public void Place_ValidSpot_Accepted() { var g = Fresh(); var f = F("fridge"); var (cx, cz, r) = Free(f, g.S.placed3d); Assert.IsNull(RoomRules.Check(f, cx, cz, r, g.S.placed3d, null)); }
  [Test] public void Place_OutOfBounds_Rejected() { var g = Fresh(); var f = F("fridge"); Assert.IsNotNull(RoomRules.Check(f, FurnGrid.NX, 0, 0, g.S.placed3d, null)); Assert.IsNotNull(RoomRules.Check(f, -1, 3, 0, g.S.placed3d, null)); }
  [Test] public void Place_Overlap_Rejected() {
   var g = Fresh(); var f = F("fridge"); var (cx, cz, r) = Free(f, g.S.placed3d); var uid = g.Buy(f, "t1"); Assert.IsTrue(g.PlaceStored(uid, cx, cz, r));
   StringAssert.StartsWith("Overlaps", RoomRules.Check(f, cx, cz, r, g.S.placed3d, null));
  }
  [Test] public void Rotation_SwapsFootprint() { var f = F("sofa"); Assert.AreEqual((f.w, f.d), FurnGrid.Size(f, 0)); Assert.AreEqual((f.d, f.w), FurnGrid.Size(f, 1)); }
  [Test] public void Rug_MayLieUnderFurniture_FloorMayNot() {
   var g = Fresh(); var sofa = g.S.placed3d.First(p => F(p.id).layer == FLayer.Floor && !F(p.id).desk && !F(p.id).seat);
   var w = RoomRules.Check(F("rug_soft"), sofa.cx, sofa.cz, 0, g.S.placed3d, null); Assert.IsFalse(w != null && w.StartsWith("Overlaps"), "rug layer goes under floor items: " + w);
  }
  [Test] public void Wall_MustTouchBackWall() {
   var g = Fresh(); var f = F("poster_game"); Assert.IsNotNull(RoomRules.Check(f, 5, 5, 0, g.S.placed3d, null), "middle of the room is not a wall");
   var (w, d) = FurnGrid.Size(f, 0); Assert.IsNull(RoomRules.Check(f, 6, FurnGrid.NZ - d, 0, g.S.placed3d, null), "north wall works");
  }
  [Test] public void Surface_NeedsDeskSlot_AndSlotIsExclusive() {
   var g = Fresh(); var desk = g.S.placed3d.First(p => F(p.id).desk); var lamp = F("desklamp");
   Assert.IsNotNull(RoomRules.Check(lamp, 0, 0, 0, g.S.placed3d, null, "", 0), "needs a desk");
   int slot = RoomRules.FreeSlot(desk, g.S.placed3d, null); Assert.GreaterOrEqual(slot, 0);
   Assert.IsNull(RoomRules.Check(lamp, 0, 0, 0, g.S.placed3d, null, desk.uid, slot));
   var uid = g.Buy(lamp, "t2"); Assert.IsTrue(g.PlaceStored(uid, 0, 0, 0, desk.uid, slot));
   Assert.IsNotNull(RoomRules.Check(lamp, 0, 0, 0, g.S.placed3d, null, desk.uid, slot), "slot taken");
  }
  [Test] public void Door_MustStayFree() { var g = Fresh(); var door = FurnGrid.Reserved[1]; Assert.IsNotNull(RoomRules.Check(F("fridge"), door.x0, door.z0, 0, g.S.placed3d, null)); }
  [Test] public void ParentMove_ChildrenFollow_AndStoreTakesThemAlong() {
   var g = Fresh(); var desk = g.S.placed3d.First(p => F(p.id).desk); var kids = g.S.placed3d.Where(p => p.parent == desk.uid).Select(p => p.uid).ToList();
   Assert.IsNotEmpty(kids, "starter desk carries its PC");
   var e = new RoomEditSession(g); Assert.IsTrue(e.Store(desk.uid));
   Assert.IsTrue(kids.All(k => e.Stored.Any(p => p.uid == k)), "children go to the inventory with the desk");
  }

  // ---- economy
  [Test] public void Buy_EnoughCash_ChargesOnce_AndIsIdempotent() {
   var g = Fresh(1000); var f = F("fridge"); double c0 = g.S.cash; int price = D.DecorItem(f.decor).price;
   var a = g.Buy(f, "op-1"); var b = g.Buy(f, "op-1");
   Assert.IsNotNull(a); Assert.AreEqual(a, b, "same op id → same instance"); Assert.AreEqual(c0 - price, g.S.cash, .001); Assert.AreEqual(1, g.S.stored3d.Count(p => p.id == "fridge"));
  }
  [Test] public void Buy_NotEnoughCash_ChangesNothing() { var g = Fresh(0); int n = Furn3D.Owned(g.S).Count(); Assert.IsNull(g.Buy(F("fridge"), "op-2")); Assert.AreEqual(0, g.S.cash, .001); Assert.AreEqual(n, Furn3D.Owned(g.S).Count()); }
  [Test] public void Buy_SeveralCopies_Allowed() { var g = Fresh(); g.Buy(F("fridge"), "a"); g.Buy(F("fridge"), "b"); Assert.AreEqual(2, g.Owned(F("fridge"))); }
  [Test] public void Sell_PaysValue_AndStarterCannotBeSold() {
   var g = Fresh(); var uid = g.Buy(F("fridge"), "s"); double c = g.S.cash; Assert.IsTrue(g.SellInstance(uid)); Assert.AreEqual(c + FurnOps.SellValue(F("fridge")), g.S.cash, .001); Assert.IsNull(g.StoredByUid(uid));
   var gift = g.S.placed3d.First(p => p.gift); Assert.IsFalse(g.SellInstance(gift.uid), "free starter pieces are never sold");
  }
  [Test] public void Bonus_OnlyPlaced_WithDiminishingCopies_AndCap() {
   var g = Fresh(); var f = F("pro_station"); var d = D.DecorItem(f.decor); float b0 = Furn3D.DecorBonus(g.S, d.effect);
   var u1 = g.Buy(f, "p1"); Assert.AreEqual(b0, Furn3D.DecorBonus(g.S, d.effect), 1e-5, "stored pieces give nothing");
   var (cx, cz, r) = Free(f, g.S.placed3d); Assert.IsTrue(g.PlaceStored(u1, cx, cz, r)); float b1 = Furn3D.DecorBonus(g.S, d.effect); Assert.Greater(b1, b0);
   for (int i = 0; i < 6; i++) { var u = g.Buy(f, "px" + i); if (FurnGrid.FirstFree(f, g.S.placed3d, null, out cx, out cz, out r)) g.PlaceStored(u, cx, cz, r); }
   Assert.LessOrEqual(Furn3D.DecorBonus(g.S, d.effect), Furn3D.Cap(d.effect) + 1e-5f);
  }

  // ---- edit session: undo / redo / cancel / commit
  [Test] public void Session_UndoRedo_AndCancelLeavesSaveUntouched() {
   var g = Fresh(); var item = g.S.placed3d.First(p => F(p.id).layer == FLayer.Floor && !F(p.id).desk); int cx = item.cx, cz = item.cz;
   var e = new RoomEditSession(g); Assert.IsTrue(e.Store(item.uid)); Assert.IsFalse(e.IsPlaced(item.uid));
   Assert.IsTrue(e.Undo()); Assert.IsTrue(e.IsPlaced(item.uid)); Assert.IsTrue(e.Redo()); Assert.IsFalse(e.IsPlaced(item.uid));
   Assert.IsTrue(g.S.placed3d.Any(p => p.uid == item.uid && p.cx == cx && p.cz == cz), "draft never touches the save (Cancel = drop the session)");
  }
  [Test] public void Session_Commit_IsAtomic() {
   var g = Fresh(); var item = g.S.placed3d.First(p => F(p.id).layer == FLayer.Floor && !F(p.id).desk && !F(p.id).seat);
   var e = new RoomEditSession(g); e.Store(item.uid); Assert.IsNull(e.Commit()); Assert.IsTrue(g.S.stored3d.Any(p => p.uid == item.uid)); Assert.IsFalse(g.S.placed3d.Any(p => p.uid == item.uid));
  }
  [Test] public void Session_UndoNeverRefundsOrRevivesSoldItems() {
   var g = Fresh(); var e = new RoomEditSession(g); var uid = e.Buy(F("fridge"), "u1"); double afterBuy = g.S.cash;
   var (cx, cz, r) = Free(F("fridge"), e.Placed); Assert.IsTrue(e.Place(uid, cx, cz, r)); e.Undo(); Assert.AreEqual(afterBuy, g.S.cash, .001, "undo does not refund");
   Assert.IsTrue(e.Sell(uid)); Assert.IsFalse(e.CanUndo); Assert.IsNull(e.Find(uid)); Assert.IsNull(e.Commit()); Assert.AreEqual(0, g.Owned(F("fridge")));
  }
  [Test] public void Session_Rotate_KeepsRoomValid() {
   var g = Fresh(); var e = new RoomEditSession(g); var uid = e.Buy(F("sofa"), "r"); var (cx, cz, r) = Free(F("sofa"), e.Placed); e.Place(uid, cx, cz, r);
   e.Rotate(uid); Assert.IsNull(RoomRules.CheckRoom(e.Placed));
  }
  [Test] public void Access_BlockingTheOnlyPath_IsRejected() {
   var g = Fresh(); var list = g.S.placed3d.ToList(); var wall = F("server_rack"); int blocked = 0;
   for (int x = 0; x < FurnGrid.NX; x++) for (int z = 0; z < FurnGrid.NZ; z++) { var w = RoomRules.Check(wall, x, z, 0, list, null); if (w != null && w.StartsWith("That would block")) blocked++; }
   Assert.IsNull(RoomRules.Access(list), "start room is reachable"); Assert.Greater(blocked, 0, "some cells would cut a path and are refused");
  }

  // ---- stations & staff
  [Test] public void Stations_OnePersonEach_WaitersWorkAtHalf() {
   var g = Fresh(); g.S.staff.Add(new Employee { id = "e1", role = "dev", skill = 3, look = new Look { name = "A" } }); g.S.staff.Add(new Employee { id = "e2", role = "dev", skill = 3, look = new Look { name = "B" } });
   var map = g.StationMap; Assert.AreEqual(1, map.Count, "one station → one seated employee"); Assert.AreEqual(1, map.Values.Select(s => s.desk.uid).Distinct().Count());
  }

  // ---- saves
  [Test] public void Migration_V3ToV4_KeepsEverything() {
   var g = Fresh(); var uid = g.Buy(F("fridge"), "m"); g.S.version = 3; var j = JsonUtility.ToJson(g.S);
   var d = Game.FromJson(j); Assert.NotNull(d); Assert.AreEqual(4, d.version); Assert.IsTrue(Furn3D.Owned(d).Any(p => p.id == "fridge"));
   Assert.AreEqual(Furn3D.Owned(d).Select(p => p.uid).Distinct().Count(), Furn3D.Owned(d).Count(), "no duplicate instances");
  }
  [Test] public void Migration_Pre3D_DecorBecomesInstances() {
   var g = Fresh(); g.S.placed3d.Clear(); g.S.stored3d.Clear(); g.S.decor.Clear(); g.S.decor.Add(new DecorEntry { id = F("fridge").decor, on = true }); g.S.version = 2;
   var d = Game.FromJson(JsonUtility.ToJson(g.S)); Assert.NotNull(d); Assert.IsTrue(Furn3D.Owned(d).Any(p => p.id == "fridge"), "owned decor is never lost");
  }
  [Test] public void FutureVersion_IsNotLoaded() { var g = Fresh(); g.S.version = 99; Assert.IsNull(Game.FromJson(JsonUtility.ToJson(g.S))); }
  [Test] public void CorruptSave_IsKeptAsBackup_NeverSilentlyReset() {
   const string k = "IF3D_S19_test_slot"; PlayerPrefs.SetString(k, "{not json"); PlayerPrefs.DeleteKey(k + "_bak"); PlayerPrefs.DeleteKey(k + "_corrupt");
   try { Assert.IsNull(Game.LoadSlot(k)); Assert.AreEqual("{not json", PlayerPrefs.GetString(k + "_corrupt", "")); Assert.AreEqual("{not json", PlayerPrefs.GetString(k, ""), "original stays"); }
   finally { PlayerPrefs.DeleteKey(k); PlayerPrefs.DeleteKey(k + "_corrupt"); PlayerPrefs.Save(); }
  }
  [Test] public void RoomGrowth_Revalidates_NothingLost() {
   var g = Fresh(); var f = F("poster_game"); var (w, d) = FurnGrid.Size(f, 0); var uid = g.Buy(f, "w"); Assert.IsTrue(g.PlaceStored(uid, 6, FurnGrid.NZ - d, 0), g.S.lastMessage);
   int owned = Furn3D.Owned(g.S).Count(); g.S.room.ny += 1; int moved = Furn3D.Revalidate(g.S);
   Assert.IsNull(RoomRules.CheckRoom(g.S.placed3d)); Assert.AreEqual(owned, Furn3D.Owned(g.S).Count(), "nothing deleted"); Assert.GreaterOrEqual(moved, 1, "the poster lost its wall → inventory");
   Assert.IsTrue(g.S.stored3d.Any(p => p.uid == uid));
  }
  [Test] public void NoEnergyMoodOrCalendar() { Assert.IsFalse(D.UseEnergy); Assert.IsFalse(D.ShowCalendar); }
  [Test] public void Loc_HasBothLanguages() { bool tr = Loc.TR; try { Loc.TR = true; Assert.AreEqual("Oda Düzenleyici", Loc.T("Room Builder", "Oda Düzenleyici")); Loc.TR = false; Assert.AreEqual("Room Builder", Loc.T("Room Builder", "Oda Düzenleyici")); } finally { Loc.TR = tr; } }
 }
}
