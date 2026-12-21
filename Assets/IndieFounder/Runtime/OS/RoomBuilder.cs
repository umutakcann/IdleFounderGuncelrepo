using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
namespace IndieFounder.ThreeD.OS {
 /// <summary>S19 Room Builder overlay (Master design §06, wireframe 11). Top: title, Cancel, Done. Right: the selected piece
 /// (name, layer, status / reason, bonus, sell value). Bottom: command bar (Move, Rotate, Store, Style, Sell, Undo, Redo) and the
 /// inventory strip (×counts). While a piece follows the pointer the command bar becomes Rotate · Place · Back.
 /// Every edit is a draft: Done saves atomically, Cancel restores the room. Selling is real and separate (confirmed).</summary>
 public class RoomBuilderBar {
  public readonly VisualElement Root; readonly FounderOS os;
  readonly Label title, hint, selName, selInfo, selWhy, ghostName, ghostWhy; readonly VisualElement selPanel, cmdBar, ghostBar, inv;
  readonly Button done, undo, redo, sell, place, style; string invSig = "", sellUid; float sellAt;
  FurniturePanel F => os.Host.Furniture;
  public RoomBuilderBar(FounderOS os) {
   this.os = os; Root = new VisualElement(); Root.AddToClassList("rb"); Root.pickingMode = PickingMode.Ignore;
   // ---- top bar
   var top = UI.E(Root, "rb-top");
   var tl = UI.E(top, "rb-title-col"); title = UI.L(tl, "", "rb-title"); FounderOS.Black(title); hint = UI.L(tl, "", "rb-hint");
   UI.E(top, "grow").pickingMode = PickingMode.Ignore;
   Btn(top, "ic_x", () => Loc.T("Cancel", "İptal"), () => { os.Host.EndEdit(false); os.Toast(Loc.T("Changes discarded.", "Değişiklikler geri alındı.")); }, "ifb ifb--ghost");
   done = Btn(top, "ic_check", () => Loc.T("Done", "Bitti"), () => { var why = os.Host.EndEdit(true); if (why != null) os.Toast(Loc.Why(why)); else os.Toast(Loc.T("Room saved.", "Oda kaydedildi.")); }, "ifb ifb--primary");
   // ---- selected info
   selPanel = UI.E(Root, "rb-sel"); selName = UI.L(selPanel, "", "rb-sel-name"); FounderOS.Black(selName); selInfo = UI.L(selPanel, "", "rb-sel-info"); selWhy = UI.L(selPanel, "", "rb-sel-why");
   // ---- bottom: command bar / ghost bar + inventory
   var bottom = UI.E(Root, "rb-bottom");
   cmdBar = UI.E(bottom, "rb-cmds");
   Cmd(cmdBar, "ic_move", () => Loc.T("Move", "Taşı"), () => { if (S.Selected != null) F.BeginDrag(os.Host.Game, S.Selected); });
   Cmd(cmdBar, "ic_rotate-cw", () => Loc.T("Rotate", "Döndür"), () => { if (S.Selected != null && !S.Rotate(S.Selected)) os.Toast(Loc.Why(S.LastError)); });
   Cmd(cmdBar, "ic_box", () => Loc.T("Store", "Depola"), () => { if (S.Selected != null && !S.Store(S.Selected)) os.Toast(Loc.Why(S.LastError)); });
   style = Cmd(cmdBar, "ic_palette", () => Loc.T("Style", "Stil"), () => { if (S.Selected != null) S.Style(S.Selected); });
   sell = Cmd(cmdBar, "ic_banknote_w", () => sellUid != null && sellUid == S?.Selected ? Loc.T("Confirm sale", "Satışı onayla") : Loc.T("Sell", "Sat"), Sell, "ifb--danger");
   UI.E(cmdBar, "rb-sep").pickingMode = PickingMode.Ignore;
   undo = Cmd(cmdBar, "ic_undo-2", () => Loc.T("Undo", "Geri al"), () => S.Undo());
   redo = Cmd(cmdBar, "ic_redo-2", () => Loc.T("Redo", "Yinele"), () => S.Redo());
   ghostBar = UI.E(bottom, "rb-ghost");
   var gcol = UI.E(ghostBar, "rb-ghost-col"); ghostName = UI.L(gcol, "", "rb-sel-name"); FounderOS.Bold(ghostName); ghostWhy = UI.L(gcol, "", "rb-sel-why");
   Cmd(ghostBar, "ic_rotate-cw", () => Loc.T("Rotate", "Döndür"), () => F.RotateGhost(os.Host.Game));
   place = Cmd(ghostBar, "ic_check", () => F.Ghost == FurniturePanel.GhostKind.Preview ? Loc.T("Buy & place", "Satın al ve yerleştir") : Loc.T("Place", "Yerleştir"), Place, "ifb--primary");
   Cmd(ghostBar, "ic_x", () => Loc.T("Back", "Vazgeç"), () => F.EndGhost());
   inv = UI.E(bottom, "rb-inv");
  }
  RoomEditSession S => F.Session;
  void Place() { var why = F.ConfirmGhost(os.Host.Game, Guid.NewGuid().ToString("N")); if (why != null) os.Toast(Loc.Why(why)); }
  void Sell() {
   var uid = S?.Selected; if (uid == null) return; var p = S.Find(uid); var f = Furn3D.Get(p.id);
   if (!f.Sellable || p.gift) { os.Toast(Loc.T("Starter pieces can be stored, not sold.", "Başlangıç eşyaları satılamaz, depolanabilir.")); return; }
   if (sellUid != uid || Time.unscaledTime - sellAt > 4) { sellUid = uid; sellAt = Time.unscaledTime; return; } // second tap confirms
   sellUid = null; if (S.Sell(uid)) { Game.Save(os.Host.Game.S); Sfx.Coin(); os.Toast(Loc.T("Sold for ", "Satıldı: ") + D.Money(FurnOps.SellValue(f))); } else os.Toast(Loc.Why(S.LastError));
  }
  // ---- labels are functions so a language switch shows at once
  readonly System.Collections.Generic.List<(Button b, Func<string> t)> labels = new System.Collections.Generic.List<(Button, Func<string>)>();
  // Actions run on the next panel update: a command that hides its own bar (Back, Place) must not do it inside the pointer-up
  // that is still being dispatched, or the panel keeps a stale "under pointer" element and drops the next clicks elsewhere.
  Button Btn(VisualElement p, string icon, Func<string> text, Action click, string cls) { Button b = null; b = UI.IconButton(p, icon, text(), () => b.schedule.Execute(click), cls); labels.Add((b, text)); return b; }
  Button Cmd(VisualElement p, string icon, Func<string> text, Action click, string extra = "") => Btn(p, icon, text, click, "ifb ifb--cmd " + extra);
  public void Live(Game g) {
   if (S == null) return;
   foreach (var (b, t) in labels) { var l = b.Q<Label>(className: "ib-text") ?? b.Q<Label>(); var s = t(); if (l != null) { if (l.text != s) l.text = s; } else if (b.text != s) b.text = s; }
   Set(title, Loc.T("Room Builder", "Oda Düzenleyici"));
   bool ghost = F.Ghost != FurniturePanel.GhostKind.None;
   Set(hint, ghost ? Loc.T("Drag or tap the floor to position · R rotate · Enter place", "Konumlamak için zemine dokun ya da sürükle · R döndür · Enter yerleştir")
                   : Loc.T("Tap a piece to select · drag it to move · long-press the floor to look around", "Seçmek için eşyaya dokun · taşımak için sürükle"));
   cmdBar.style.display = ghost ? DisplayStyle.None : DisplayStyle.Flex; ghostBar.style.display = ghost ? DisplayStyle.Flex : DisplayStyle.None;
   undo.SetEnabled(S.CanUndo); redo.SetEnabled(S.CanRedo); done.EnableInClassList("ifb--pulse", S.Dirty);
   var sel = S.Selected != null ? S.Placed.FirstOrDefault(p => p.uid == S.Selected) : null;
   foreach (var b in cmdBar.Query<Button>().ToList()) if (b != undo && b != redo) b.SetEnabled(sel != null);
   if (sel != null) { var sf = Furn3D.Get(sel.id); sell.SetEnabled(sf.Sellable && !sel.gift); style.SetEnabled(true); }
   if (sellUid != null && (sel == null || sel.uid != sellUid || Time.unscaledTime - sellAt > 4)) sellUid = null;
   sell.EnableInClassList("ifb--confirm", sellUid != null);
   if (ghost) {
    var f = F.GhostDef; var price = F.Ghost == FurniturePanel.GhostKind.Preview ? "  ·  " + D.Money(D.DecorItem(f.decor)?.price ?? 0) : "";
    Set(ghostName, f.Name + price); Set(ghostWhy, F.Why == null ? Loc.T("✓ This spot works.", "✓ Burası uygun.") : "✕ " + Loc.Why(F.Why));
    ghostWhy.EnableInClassList("good", F.Why == null); ghostWhy.EnableInClassList("bad", F.Why != null); place.SetEnabled(F.Why == null);
   }
   selPanel.style.display = sel != null && !ghost ? DisplayStyle.Flex : DisplayStyle.None;
   if (sel != null) {
    var f = Furn3D.Get(sel.id); Set(selName, f.Name);
    var d = D.DecorItem(f.decor); string fx = d == null || d.effect == Fx.None ? Loc.T("Decor", "Dekor") : D.EffectLabel(d.effect, d.value);
    string info = Loc.Layer(f.layer) + " · " + f.w * FurnGrid.Cell + "×" + f.d * FurnGrid.Cell + " m · " + fx + " · " + FurniturePanel.StyleNames[sel.style % 4];
    if (f.desk) info += "\n" + Loc.T("Workstation desk: add a chair in front", "İstasyon masası: önüne sandalye koy") + (f.pc ? "" : Loc.T(" and a PC on top.", " ve üstüne bilgisayar."));
    if (f.Sellable && !sel.gift) info += "\n" + Loc.T("Sells for ", "Satış değeri: ") + D.Money(FurnOps.SellValue(f)); else info += "\n" + Loc.T("Starter piece: cannot be sold.", "Başlangıç eşyası: satılamaz.");
    Set(selInfo, info);
    int st = Stations.Find(S.Placed).Count(x => x.Ok && (x.desk.uid == sel.uid || x.seat.uid == sel.uid));
    Set(selWhy, f.desk || f.seat ? (st > 0 ? Loc.T("✓ Part of a working station.", "✓ Çalışan bir istasyonun parçası.") : Loc.T("Not a station yet.", "Henüz istasyon değil.")) : "");
   }
   // ---- inventory strip
   var groups = S.Stored.GroupBy(p => p.id).Select(gr => (id: gr.Key, n: gr.Count(), uid: gr.First().uid)).OrderBy(x => x.id).ToList();
   var sig = string.Join(",", groups.Select(x => x.id + x.n)) + Loc.TR;
   if (sig != invSig) {
    invSig = sig; inv.Clear();
    var head = UI.L(inv, Loc.T("Inventory", "Envanter") + (groups.Count == 0 ? " · " + Loc.T("empty — buy more in the Store", "boş — Mağaza'dan satın al") : ""), "rb-inv-head"); FounderOS.Bold(head);
    foreach (var it in groups) {
     var f = Furn3D.Get(it.id); var c = UI.E(inv, "rb-inv-item"); FounderOS.Ico(c, ShopCat.Icons[ShopCat.Of(f)], "rb-inv-ico", Color.white);
     var n = UI.L(c, f.Name, "rb-inv-name"); FounderOS.Bold(n); if (it.n > 1) { var x = UI.L(c, "×" + it.n, "rb-inv-count"); FounderOS.Black(x); }
     string id = it.id; c.AddManipulator(new Clickable(() => { var p = S.Stored.FirstOrDefault(q => q.id == id); if (p != null) F.BeginInventory(os.Host.Game, p.uid); }));
     foreach (var e in c.Query<VisualElement>().ToList()) if (e != c) e.pickingMode = PickingMode.Ignore;
    }
   }
  }
  static void Set(Label l, string t) { if (l.text != t) l.text = t; }
 }
}
