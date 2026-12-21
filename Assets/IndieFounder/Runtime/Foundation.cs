using System.Linq;
using UnityEngine;
using IndieFounder.ThreeD.OS;
namespace IndieFounder.ThreeD {
 /// <summary>World + game loop. S07: all UI moved to Founder OS (UI Toolkit); this class owns the Game, the 3D room, camera and pointer routing.</summary>
 public class Foundation : MonoBehaviour {
  public Game Game { get; private set; }
  public bool Paused { get; set; }
  /// <summary>S10 speed buttons (1x / 2x / 3x). The plan's pacing targets are measured at 1x.</summary>
  public int Speed { get; set; } = 1;
  /// <summary>S10 tutorial step 4: set once the player has dragged the camera / tapped the founder.</summary>
  public bool CameraMoved { get; set; } public bool CharacterTapped { get; set; }
  public void ZoomPunch(float amount = .9f) { zoomPunchTarget = amount; }
  /// <summary>Fixed camera (user note: "kamera dönmesin sabit kalsın"): the view keeps the office's own angle; players can still zoom.
  /// Untick to bring back drag / Q-E orbiting and the Settings angle slider.</summary>
  [Tooltip("Keep the camera at the office angle. Untick to allow orbiting again.")] public bool fixedCamera = true;
  float defaultYaw = 45;
  public float Yaw { get; set; } = 45; public float Zoom { get; set; } = 5.2f;
  public FurniturePanel Furniture { get; } = new FurniturePanel();
  public string FounderStatus => founder != null ? founder.Status : (Game != null && Game.Developing ? "Coding" : "Idle");
  // S08: start screen, main character, life layer
  public bool InTitle { get; private set; }
  public SaveData PendingSave { get; private set; }
  public Transform MainCharacter { get; private set; }
  public Camera Cam => cam;
  RoomLife life; float zoomPunch, zoomPunchTarget; int lastPublished = -1;
  OfficeRoot office; FounderVisual founder; Camera cam; Transform room, wallpaper; float saveClock; int navSig = int.MinValue; FounderOS os;
  readonly StaffPanel staff = new StaffPanel();
  public readonly RoomExpander Expander = new RoomExpander(); Vector3 camCenter; float camGrow, yawVel;
  public readonly WallCutaway Cutaway = new WallCutaway();

  void Start() { Balance.Apply();
   cam = Camera.main; os = new GameObject("Founder OS").AddComponent<FounderOS>(); os.Init(this);
   Build(); PendingSave = Game.Load(); InTitle = true;
   life = gameObject.AddComponent<RoomLife>(); life.Init(this);
   gameObject.AddComponent<Neighborhood>().Init(this); if (office != null) WestWall.Attach(this, room); // S20 street outside + the missing left wall (scene objects, see the bake menu)
   GraphicsProfile.Apply();
  }
  /// <summary>Starts or loads a company. Called by the setup wizard and on load.</summary>
  public void Attach(SaveData s, bool save) {
   if (office != null && office.removeStarterFurniture) { s.placed3d.RemoveAll(p => p.id.StartsWith("st_")); s.stored3d.RemoveAll(p => p.id.StartsWith("st_")); } // the hand-made scene replaces the starter set
   if (office != null && office.sceneIsFinal) AdoptScene(s);
   // S08 tutorial: new companies start it; an old save that never saw it but already has projects skips it.
   if (save) { s.tut3d = 0; s.intro3d = 0; } else if (s.tut3d < 0) s.tut3d = s.projects.Count == 0 && s.publishedGames == 0 ? 0 : OS.Tutorial.Done;
   Game = new Game(s); Game.Msg = m => os.Toast(m); if (founder != null) founder.ApplyLook(s.look); lastPublished = s.publishedGames; InTitle = false;
   if (save) Game.Save(Game.S); os.Toast((save ? "Welcome to " : "Welcome back to ") + s.companyName);
  }
  /// <summary>S19: the hand-made room's sofa, shelves, table and rug become owned, movable pieces (once per save); the free
  /// workstation then gets a spot that does not clash with them.</summary>
  static void AdoptScene(SaveData s) {
   bool first = !s.placed3d.Any(p => p.id.StartsWith("sc_")) && !s.stored3d.Any(p => p.id.StartsWith("sc_"));
   if (first) foreach (var p in s.placed3d.Where(p => p.gift).ToList()) { s.placed3d.Remove(p); p.parent = ""; s.stored3d.Add(p); }
   Furn3D.AddScenePieces(s); Furn3D.PlaceStoredStations(s); Furn3D.SyncDecor(s);
  }
  /// <summary>Start screen → continue the saved company.</summary>
  public void ContinueGame() { if (PendingSave != null) Attach(PendingSave, false); else NewCompany(); InTitle = false; }
  /// <summary>Start screen → new company. The previous save is copied to a backup key first; the setup wizard then creates the new one.</summary>
  public void NewCompany() {
   var cur = PlayerPrefs.GetString(Game.SaveKey, ""); if (cur != "" && !Game.DryRun) { PlayerPrefs.SetString(Game.SaveKey + "_prev", cur); PlayerPrefs.Save(); }
   InTitle = false; Game = null;
  }
  /// <summary>S13 settings → back to the start screen. Saves first; the title shows the Continue card for this company.</summary>
  public void BackToTitle() {
   if (Game != null) { Game.Save(Game.S); PendingSave = Game.S; }
   if (Furniture.Editing) Furniture.EndEdit(Game, false);
   os.CloseAll(); staff.Clear(); Game = null; InTitle = true; Yaw = defaultYaw;
  }
  public void Celebrate() { if (life != null) life.Celebrate(); }
  public void Say(string line) { os.Say(line); }
  void FindMainCharacter() {
   if (office != null && office.mainCharacter != null) { MainCharacter = office.mainCharacter; return; }
   foreach (var a in FindObjectsByType<Animator>(FindObjectsSortMode.None)) {
    if (a.GetComponentInParent<FounderVisual>() != null) continue;
    if (a.GetComponentInChildren<SkinnedMeshRenderer>() == null) continue;
    MainCharacter = a.transform; return;
   }
  }
  /// <summary>Screen-space hit test against the character's renderers (it has no collider).</summary>
  bool TapsCharacter(Vector2 tap) {
   if (MainCharacter == null || cam == null) return false;
   var rs = MainCharacter.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) return false; var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
   Vector2 lo = new Vector2(float.MaxValue, float.MaxValue), hi = new Vector2(float.MinValue, float.MinValue);
   for (int i = 0; i < 8; i++) { var c = b.center + Vector3.Scale(b.extents, new Vector3((i & 1) * 2 - 1, (i >> 1 & 1) * 2 - 1, (i >> 2 & 1) * 2 - 1)); Vector2 sp = cam.WorldToScreenPoint(c); lo = Vector2.Min(lo, sp); hi = Vector2.Max(hi, sp); }
   return tap.x >= lo.x && tap.x <= hi.x && tap.y >= lo.y && tap.y <= hi.y;
  }
  public Vector3? CharacterHead() {
   if (MainCharacter == null) return null; var rs = MainCharacter.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) return null;
   var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return new Vector3(b.center.x, b.max.y, b.center.z);
  }
  void Build() {
   // S07.1: the room is a real scene object (editable in the Scene view); build it in code only if the scene has none.
   var placed = FindFirstObjectByType<OfficeRoot>();
   office = placed; if (placed != null) Yaw = placed.cameraYaw; defaultYaw = Yaw;
   if (placed != null) { StaffPanel.BuildDesk = placed.buildStaffDesk; StaffPanel.Seat = placed.StaffSeat; StaffPanel.SeatRot = placed.StaffSeatRot; StaffPanel.HasSeat = placed.buildStaffDesk || placed.staffSeat != null; }
   if (placed != null) room = placed.transform; else { room = new GameObject("Office S05").transform; OfficeVisual.Build(room); }
   if (office == null || !office.sceneIsFinal) { founder = new GameObject("Founder").AddComponent<FounderVisual>(); founder.Init(); }
   if (founder != null) if (office != null && office.HasFounderSeat) founder.ConfigureDesk(office.FounderSeat, office.FounderSeatRot);
   FindMainCharacter();
   if (placed != null) { Expander.Capture(room); Cutaway.Capture(room); }
   if (cam != null) { cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.11f, .14f, .30f); wallpaper = Wallpaper.Create(cam.transform); }
  }

  void Update() {
   float dt = Mathf.Min(Time.unscaledDeltaTime, .1f);
   if (cam != null && !InTitle && Game != null && os != null && !(Furniture.Editing && editDrag)) {
    // S13: free 360° orbit with a little momentum after a flick; walls the camera moves behind are cut away (WallCutaway)
    float y = Yaw, z = Zoom; float before = y; CameraGestures.Step(ref y, ref z, defaultYaw, 5.2f, p => os.IsOverUI(p) || Furniture.Editing && (Furniture.Ghost != FurniturePanel.GhostKind.None || Furniture.Pick(cam, p) != null));
    if (fixedCamera) { y = before = defaultYaw; yawVel = 0; }
    float turned = Mathf.DeltaAngle(before, y);
    if (CameraGestures.Dragging || CameraGestures.KeyTurning) yawVel = Mathf.Lerp(yawVel, turned / Mathf.Max(dt, .001f), .5f);
    else { if (Mathf.Abs(turned) > 30) yawVel = 0; /* reset */ y += yawVel * dt; yawVel *= Mathf.Exp(-6f * dt); if (Mathf.Abs(yawVel) < 2) yawVel = 0; }
    y = Mathf.Repeat(y + 180, 360) - 180;
    if (Mathf.Abs(Mathf.DeltaAngle(Yaw, y)) > .5f || Mathf.Abs(Zoom - z) > .05f) CameraMoved = true; Yaw = y; Zoom = z;
   }
   if (cam != null) {
    // S08: slow drift on the start screen; a short zoom-in "punch" on big moments
    float yaw = InTitle && !fixedCamera ? Yaw + Mathf.Sin(Time.unscaledTime * .12f) * 10 : Yaw;
    zoomPunch = Mathf.Lerp(zoomPunch, zoomPunchTarget, dt * 3); zoomPunchTarget = Mathf.MoveTowards(zoomPunchTarget, 0, dt * .35f);
    // S12: a bigger room moves the camera target to the new floor centre and zooms out a little
    var room3 = Game != null ? Game.S.room : null; int rnx = room3 != null ? room3.nx : D.RoomMin, rny = room3 != null ? room3.ny : D.RoomMin;
    if (Expander.Apply(rnx, rny)) { OfficeNav.FloorCenter = Expander.Center; OfficeNav.FloorSize = Expander.Size; navSig = int.MinValue; FurnGrid.SetRoom(rnx, rny); }
    Expander.Construction(room3 != null && room3.building, room3 != null ? room3.bdir : "");
    camCenter = Vector3.Lerp(camCenter, Expander.Center, dt * 2.5f); camGrow = Mathf.Lerp(camGrow, Mathf.Max(Expander.Ex, Expander.Ez) * .55f, dt * 2.5f);
    cam.orthographic = true; cam.orthographicSize = (InTitle ? Zoom * .92f : Zoom) + camGrow - zoomPunch; var look = camCenter + new Vector3(0, .7f, 0); cam.transform.position = look + Quaternion.Euler(0, yaw, 0) * new Vector3(0, 9, -11); cam.transform.LookAt(look);
    Cutaway.Step(cam.transform.position - look, !InTitle);
    if (wallpaper != null) Wallpaper.Fit(wallpaper, cam);
   }
   if (founder != null) founder.Step(Game != null && Game.Developing, Paused || Furniture.Editing, dt);
   if (Game == null) return;
   Furniture.Sync(Game); // S19: also in the hand-made scene (bought pieces are drawn, scene pieces are movable)
   bool editing = Furniture.Editing;
   if (editing) EditorInput();
   else if (PointerDown(out Vector2 tap) && !os.IsOverUI(tap)) {
    pressAt = tap; pressTime = Time.unscaledTime; pressing = true; pressUid = Furniture.Pick(cam, tap);
    if (TapsCharacter(tap)) { os.Say(CharacterLine()); CharacterTapped = true; pressing = false; }
    else if (pressUid != null) { Inspect = pressUid; os.Open("office"); } // tap = item details (§10)
    else {
     Inspect = null;
     if (!Game.Developing && !Paused && founder != null && cam != null) { var ray = cam.ScreenPointToRay(tap); var plane = new Plane(Vector3.up, Vector3.zero); if (plane.Raycast(ray, out float distance)) founder.WalkTo(ray.GetPoint(distance)); }
    }
   }
   // long press on the room (not on UI, finger still) opens the Room Builder (§10)
   if (!editing && pressing) {
    if (!PointerHeld(out var hp) || (hp - pressAt).magnitude > 12) pressing = false;
    else if (Time.unscaledTime - pressTime > .6f) { pressing = false; BeginEdit(); if (pressUid != null) Furniture.Select(pressUid); }
   }
   staff.Sync(Game, Paused, dt, editing);
   // Walkable area: rebuilt whenever the saved furniture or staff change (never per frame, not while editing).
   if (!editing) { int rs = Game.S.room.nx * 1000 + Game.S.room.ny * 10 + Game.S.stage; if (rs != roomSig) { bool first = roomSig == int.MinValue; roomSig = rs; int moved = Furn3D.Revalidate(Game.S); if (moved > 0) { Game.Save(Game.S); if (!first) os.Toast(moved + Loc.T(" piece(s) no longer fit and went to your inventory.", " eşya artık sığmadığı için envantere taşındı.")); } } }
   if (!editing) { int sig = Game.S.staff.Count * 7919; foreach (var p in Game.S.placed3d) sig = sig * 31 + (p.uid + p.cx + "," + p.cz + "," + p.rot).GetHashCode(); if (sig != navSig) { navSig = sig; OfficeNav.Rebuild(); } }
   if (!Paused) Game.Tick(dt * Mathf.Clamp(Speed, 1, 3));
   // S08 publish moment: zoom punch + confetti; S10: the release score card replaces the banner
   if (lastPublished >= 0 && Game.S.publishedGames > lastPublished) { var p = Game.S.projects.FindLast(x => x.isPublished); zoomPunchTarget = .9f; Celebrate(); Sfx.Success(); if (p != null) os.ShowRelease(p); os.Say(p != null && p.review >= 60 ? "People love it! Check the reviews!" : "It's out there. Next one will be better."); }
   lastPublished = Game.S.publishedGames;
   saveClock += Time.unscaledDeltaTime; if (saveClock >= 10) { saveClock = 0; Game.BackupTick(); Game.Save(Game.S); }
  }

  // S13d: every line points at something in the game (fans, cash, the next game, upgrades) — no small talk
  static readonly string[] IdleLines = { "One day this garage will be a museum.", "Next game: bigger, better, fewer bugs. Hopefully.", "More games, more fans. Simple math.", "That shop furniture isn't going to buy itself.", "My next game is calling. I can hear it." };
  static readonly string[] CodeLines = { "Don't talk to me, I'm in the zone.", "This bug is personal now.", "It works on my machine!", "Adding one more feature... said every late game ever.", "Fans are waiting. No pressure. Lots of pressure." };
  string CharacterLine() {
   var g = Game; if (g == null) return "Hi!";
   if (g.CannotPublish() == null) return "It's ready! Ship it, ship it, ship it!";
   if (g.Developing) return CodeLines[Random.Range(0, CodeLines.Length)];
   var s = g.S; float r = Random.value;
   if (s.publishedGames == 0) return r < .5f ? "Zero games shipped. Let's fix that. Projects!" : "Zero fans. Even my mom hasn't played it yet.";
   if (s.cash < 300 && r < .6f) return "Wallet status: crying. We need a hit.";
   if (s.fans < 100 && r < .4f) return s.fans + " fans. That's a party, not a fanbase. Yet.";
   if (r < .3f) return "Fans want game #" + (s.publishedGames + 1) + ". Let's not keep them waiting.";
   return IdleLines[Random.Range(0, IdleLines.Length)];
  }
  // ---------------- S19 Room Builder input (§06, §10): tap = select / move the ghost, drag a piece = move it,
  // drag empty floor = orbit camera, R rotate, Del store, Ctrl+Z / Ctrl+Y undo / redo, Esc back, Enter place.
  /// <summary>Piece the player tapped outside the editor (shown in the Office app).</summary>
  public string Inspect { get; set; }
  int roomSig = int.MinValue;
  Vector2 pressAt; float pressTime; bool pressing, editDrag; string pressUid;
  public void BeginEdit() { if (Game == null) return; os.CloseAll(); Furniture.BeginEdit(Game); Inspect = null; }
  /// <summary>Done / Cancel. Returns the refusal reason when Done cannot be saved (the editor stays open).</summary>
  public string EndEdit(bool commit) { if (Game == null) return null; var why = Furniture.EndEdit(Game, commit); if (why == null && commit) { navSig = int.MinValue; Sfx.Success(); } return why; }
  public void ResetCamera() { Yaw = defaultYaw; Zoom = 5.2f; yawVel = 0; }
  public void ZoomBy(float k) { Zoom = Mathf.Clamp(Zoom * k, CameraGestures.MinZoom, CameraGestures.MaxZoom); }
  void EditorInput() {
   var F = Furniture; var S = F.Session;
   bool ghostFree = F.Ghost != FurniturePanel.GhostKind.None && !editDrag; // a piece follows the pointer (inventory, store preview or the Move button)
   if (ghostFree && PointerPos(out var hov) && !os.IsOverUI(hov) && !PointerHeld(out _)) F.Hover(Game, cam, hov);
   if (PointerDown(out var p) && !os.IsOverUI(p)) {
    pressAt = p; pressing = true; editDrag = false; pressUid = ghostFree ? null : F.Pick(cam, p);
    if (pressUid != null && !S.IsPlaced(pressUid)) pressUid = null;
    if (pressUid != null) S.Selected = pressUid;
    if (ghostFree) F.Hover(Game, cam, p);
   }
   if (pressing && PointerHeld(out var hp)) {
    if (!editDrag && pressUid != null && (hp - pressAt).magnitude > 8) { editDrag = true; F.BeginDrag(Game, pressUid); }
    if (editDrag) F.Hover(Game, cam, hp);
   } else if (pressing) {
    pressing = false;
    if (editDrag) { editDrag = false; var why = F.ConfirmGhost(Game, null); if (why != null) { os.Toast(Loc.Why(why)); F.EndGhost(); } else Sfx.Click(); }
    else if (pressUid == null && !ghostFree && !CameraGestures.Dragging) S.Selected = null;
    else if (ghostFree && F.Ghost != FurniturePanel.GhostKind.Preview && Mouse() && !CameraGestures.Dragging) { var why = F.ConfirmGhost(Game, null); if (why != null) os.Toast(Loc.Why(why)); } // mouse click places (touch and purchases use the Place button)
   }
#if ENABLE_INPUT_SYSTEM
   var k = UnityEngine.InputSystem.Keyboard.current; if (k == null) return;
   bool ctrl = k.leftCtrlKey.isPressed || k.rightCtrlKey.isPressed;
   if (k.rKey.wasPressedThisFrame) { if (F.Ghost != FurniturePanel.GhostKind.None) F.RotateGhost(Game); else if (S.Selected != null && !S.Rotate(S.Selected)) os.Toast(Loc.Why(S.LastError)); }
   else if (ctrl && k.zKey.wasPressedThisFrame) S.Undo();
   else if (ctrl && k.yKey.wasPressedThisFrame) S.Redo();
   else if ((k.deleteKey.wasPressedThisFrame || k.backspaceKey.wasPressedThisFrame) && S.Selected != null && F.Ghost == FurniturePanel.GhostKind.None) S.Store(S.Selected);
   else if (k.escapeKey.wasPressedThisFrame) { if (F.Ghost != FurniturePanel.GhostKind.None) F.EndGhost(); else S.Selected = null; }
   else if ((k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame) && F.Ghost != FurniturePanel.GhostKind.None) { var why = F.ConfirmGhost(Game, System.Guid.NewGuid().ToString("N")); if (why != null) os.Toast(Loc.Why(why)); }
#endif
  }
  static bool Mouse() {
#if ENABLE_INPUT_SYSTEM
   return UnityEngine.InputSystem.Touchscreen.current == null || !UnityEngine.InputSystem.Touchscreen.current.primaryTouch.press.isPressed && UnityEngine.InputSystem.Mouse.current != null;
#else
   return true;
#endif
  }
  static bool PointerHeld(out Vector2 pos) {
#if ENABLE_INPUT_SYSTEM
   var ts = UnityEngine.InputSystem.Touchscreen.current;
   if (ts != null && ts.primaryTouch.press.isPressed) { pos = ts.primaryTouch.position.ReadValue(); return true; }
   var m = UnityEngine.InputSystem.Mouse.current; if (m != null && m.leftButton.isPressed) { pos = m.position.ReadValue(); return true; }
   pos = default; return false;
#else
   pos = Input.mousePosition; return Input.GetMouseButton(0);
#endif
  }
  // Works with both the new Input System (default in Unity 6 URP template) and the legacy Input Manager.
  static bool PointerDown(out Vector2 pos) {
#if ENABLE_INPUT_SYSTEM
   var ts = UnityEngine.InputSystem.Touchscreen.current;
   if (ts != null && ts.primaryTouch.press.wasPressedThisFrame) { pos = ts.primaryTouch.position.ReadValue(); return true; }
   var m = UnityEngine.InputSystem.Mouse.current;
   if (m != null && m.leftButton.wasPressedThisFrame) { pos = m.position.ReadValue(); return true; }
   pos = default; return false;
#else
   pos = Input.mousePosition; return Input.GetMouseButtonDown(0);
#endif
  }
  /// <summary>Hover position (mouse only; touch has no hover).</summary>
  static bool PointerPos(out Vector2 pos) {
#if ENABLE_INPUT_SYSTEM
   var m = UnityEngine.InputSystem.Mouse.current; if (m != null) { pos = m.position.ReadValue(); return true; }
   pos = default; return false;
#else
   pos = Input.mousePosition; return true;
#endif
  }

  void OnApplicationPause(bool p) { if (p && Game != null) Game.Save(Game.S); }
  void OnApplicationQuit() { if (Game != null) Game.Save(Game.S); }
 }

 /// <summary>Founder OS wallpaper: a gradient quad parented to the camera, far behind the room (navy → violet → coral, as in the concept).</summary>
 public static class Wallpaper {
  public static Transform Create(Transform cam) {
   var q = GameObject.CreatePrimitive(PrimitiveType.Quad); q.name = "Wallpaper"; Object.Destroy(q.GetComponent<Collider>());
   q.transform.SetParent(cam, false); q.transform.localPosition = new Vector3(0, 0, 60); q.transform.localRotation = Quaternion.identity;
   var r = q.GetComponent<Renderer>(); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
   int n = 64; var tex = new Texture2D(n, n, TextureFormat.RGB24, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
   Color a = new Color(.11f, .17f, .39f), b = new Color(.23f, .18f, .44f), c = new Color(.97f, .53f, .36f);
   for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) {
    float t = Mathf.Clamp01((x / (float)n) * .55f + (1 - y / (float)n) * .45f); // top-left navy → bottom-right coral
    var col = t < .6f ? Color.Lerp(a, b, t / .6f) : Color.Lerp(b, c, Mathf.Pow((t - .6f) / .4f, 1.6f) * .55f);
    tex.SetPixel(x, y, col);
   }
   tex.Apply();
   // Builds strip URP/Unlit when no material asset uses it; Sprites/Default is always included (GraphicsSettings).
   var sh = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Texture");
   if (sh == null) { Object.Destroy(q); return null; } // no wallpaper rather than no game: the camera's solid colour stays behind the room
   var m = new Material(sh); if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", tex); m.mainTexture = tex; if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", Color.white);
   r.sharedMaterial = m; return q.transform;
  }
  public static void Fit(Transform q, Camera cam) { float h = cam.orthographicSize * 2.2f; q.localScale = new Vector3(h * cam.aspect, h, 1); }
 }
}