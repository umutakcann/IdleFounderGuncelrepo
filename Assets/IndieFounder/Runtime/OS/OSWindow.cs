using System;
using UnityEngine;
using UnityEngine.UIElements;
namespace IndieFounder.ThreeD.OS {
 /// <summary>A Founder OS window (S10, approved screens): app icon tile, title + subtitle, minimise/close on the right; draggable by its header, body in a scroll view.</summary>
 public class OSWindow : VisualElement {
  public readonly string Id; public readonly VisualElement Body; readonly Label title, side, sub; readonly ScrollView scroll;
  public Action Closed; public Action Focused;
  bool dragging; Vector2 dragStart, posStart;

  public OSWindow(string id, string titleText, float width, float maxHeight, string icon = null, Color? tile = null, string subtitle = null) {
   Id = id; AddToClassList("win"); style.width = width; style.maxHeight = maxHeight; pickingMode = PickingMode.Position;
   var accent = new VisualElement(); accent.AddToClassList("win-accent"); if (tile.HasValue) accent.style.backgroundColor = tile.Value; accent.pickingMode = PickingMode.Ignore; Add(accent); // S17: each app's colour on top
   var bar = new VisualElement(); bar.AddToClassList("win-bar"); Add(bar);
   var t = new VisualElement(); t.AddToClassList("win-tile"); if (tile.HasValue) t.style.backgroundColor = tile.Value; bar.Add(t);
   var ico = new VisualElement(); ico.AddToClassList("win-tile-ico"); var tex = icon != null ? Resources.Load<Texture2D>("FounderOS/Icons/" + icon) : null;
   if (tex != null) ico.style.backgroundImage = new StyleBackground(tex); t.Add(ico);
   var col = new VisualElement(); col.AddToClassList("win-titles"); bar.Add(col);
   title = new Label(titleText); title.AddToClassList("win-title"); col.Add(title); FounderOS.Black(title);
   sub = new Label(subtitle ?? ""); sub.AddToClassList("win-sub"); sub.style.display = string.IsNullOrEmpty(subtitle) ? DisplayStyle.None : DisplayStyle.Flex; col.Add(sub);
   side = new Label(""); side.AddToClassList("win-side"); FounderOS.Mono(side); bar.Add(side);
   var close = WinButton(bar, "ic_x");
   // Close on press: the header captures the pointer for dragging, so a click would never reach the button.
   close.RegisterCallback<PointerDownEvent>(e => { e.StopPropagation(); Closed?.Invoke(); });
   scroll = new ScrollView(ScrollViewMode.Vertical); scroll.AddToClassList("win-scroll"); Add(scroll);
   Body = new VisualElement(); Body.AddToClassList("win-body"); scroll.Add(Body);
   scroll.touchScrollBehavior = ScrollView.TouchScrollBehavior.Clamped;
   // Raise on release, one frame later: reordering during a press would cancel the click on whatever was pressed.
   RegisterCallback<PointerUpEvent>(_ => schedule.Execute(() => Focused?.Invoke()), TrickleDown.TrickleDown);
   bar.RegisterCallback<PointerDownEvent>(e => { dragging = true; dragStart = e.position; posStart = new Vector2(resolvedStyle.left, resolvedStyle.top); bar.CapturePointer(e.pointerId); });
   bar.RegisterCallback<PointerMoveEvent>(e => {
    if (!dragging || parent == null) return; var p = posStart + ((Vector2)e.position - dragStart);
    var pw = parent.resolvedStyle.width; var ph = parent.resolvedStyle.height;
    style.left = Mathf.Clamp(p.x, -resolvedStyle.width + 80, pw - 80); style.top = Mathf.Clamp(p.y, 0, ph - 60);
   });
   bar.RegisterCallback<PointerUpEvent>(e => { dragging = false; bar.ReleasePointer(e.pointerId); });
  }
  static VisualElement WinButton(VisualElement bar, string icon) {
   var b = new VisualElement(); b.AddToClassList("win-btn"); bar.Add(b);
   var i = new VisualElement(); i.AddToClassList("win-btn-ico"); var tex = Resources.Load<Texture2D>("FounderOS/Icons/" + icon); if (tex != null) i.style.backgroundImage = new StyleBackground(tex); i.pickingMode = PickingMode.Ignore; b.Add(i);
   return b;
  }
  public void SetTitle(string t) { if (title.text != t) title.text = t; }
  public void SetSide(string t) { if (side.text != t) side.text = t; }
  public void Place(float x, float y) { style.left = x; style.top = y; }
  public void ScrollTop() { scroll.scrollOffset = Vector2.zero; }
 }
}
