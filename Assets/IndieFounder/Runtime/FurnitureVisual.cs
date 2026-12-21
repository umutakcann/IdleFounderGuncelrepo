using UnityEngine;
namespace IndieFounder.ThreeD {
 /// <summary>Procedural low-poly stand-ins for the S06 catalog. Local space: centre of the footprint at rotation 0, front facing -Z.</summary>
 public static class FurnitureVisual {
  static Color C(float r, float g, float b) => OfficeVisual.C(r, g, b);
  static void B(Transform t, string n, float x, float y, float z, float w, float h, float d, Color c) => OfficeVisual.B(t, n, x, y, z, w, h, d, c);
  static void Cyl(Transform t, string n, float x, float y, float z, float dia, float h, Color c) => OfficeVisual.Part(t, n, new Vector3(x, y, z), new Vector3(dia, h * .5f, dia), c, PrimitiveType.Cylinder);
  static void Ball(Transform t, string n, float x, float y, float z, float w, float h, float d, Color c) => OfficeVisual.Part(t, n, new Vector3(x, y, z), new Vector3(w, h, d), c, PrimitiveType.Sphere);
  static readonly Color oak = C(.54f, .36f, .22f), dark = C(.12f, .16f, .19f), metal = C(.28f, .32f, .35f), teal = C(.16f, .34f, .35f), cream = C(.85f, .83f, .77f),
   white = C(.91f, .92f, .89f), card = C(.66f, .50f, .32f), leaf = C(.18f, .42f, .23f), gray = C(.48f, .52f, .52f);
  static void Legs4(Transform t, float hx, float hz, float h, float s, Color c) { foreach (float x in new[] { -hx, hx }) foreach (float z in new[] { -hz, hz }) B(t, "Leg", x, h * .5f, z, s, h, s, c); }

  public static void Build(Transform t, string id) {
   switch (id) {
    case "st_sofa": case "sofa": {
     var body = id == "sofa" ? C(.30f, .33f, .38f) : gray; var trim = id == "sofa" ? C(.20f, .22f, .27f) : teal;
     B(t, "Sofa base", 0, .28f, 0, 1.8f, .4f, .78f, body); B(t, "Sofa back", 0, .65f, .32f, 1.8f, .55f, .16f, trim);
     foreach (float x in new[] { -.83f, .83f }) B(t, "Sofa arm", x, .48f, 0, .15f, .38f, .78f, trim);
     if (id == "sofa") foreach (float x in new[] { -.42f, .42f }) B(t, "Cushion", x, .52f, -.04f, .74f, .1f, .6f, C(.36f, .4f, .46f));
     break; }
    case "st_table":
     B(t, "Table top", 0, .43f, 0, .9f, .07f, .45f, oak); Legs4(t, .38f, .17f, .4f, .045f, metal); break;
    case "st_shelf":
     B(t, "Shelf back", -.2f, .95f, 0, .08f, 1.9f, 1.2f, oak);
     for (int i = 0; i < 4; i++) B(t, "Shelf", 0, .12f + i * .52f, 0, .44f, .055f, 1.2f, oak);
     for (int i = 0; i < 8; i++) B(t, "Book", .01f, .28f + (i / 4) * .52f, -.4f + (i % 4) * .19f, .27f, .26f, .14f, C(.25f + i * .05f, .32f, .42f));
     break;
    case "st_plant": case "monstera": {
     bool big = id == "monstera";
     Cyl(t, "Planter", 0, .2f, 0, big ? .34f : .36f, big ? .36f : .44f, big ? white : cream);
     int n = big ? 7 : 5; for (int i = 0; i < n; i++) { float a = i * 6.283f / n; Ball(t, "Leaf", Mathf.Cos(a) * (big ? .16f : .12f), (big ? .72f : .62f) + (i % 2) * .12f, Mathf.Sin(a) * (big ? .16f : .12f), big ? .26f : .2f, big ? .55f : .46f, big ? .26f : .2f, leaf); }
     break; }
    case "boxes":
     B(t, "Box", 0, .14f, 0, .4f, .28f, .36f, card); B(t, "Box", .02f, .4f, .01f, .32f, .24f, .3f, C(.72f, .56f, .36f)); B(t, "Box", -.03f, .6f, -.02f, .24f, .16f, .22f, card); B(t, "Tape", 0, .285f, 0, .06f, .005f, .37f, C(.8f, .75f, .6f)); break;
    case "pizza":
     for (int i = 0; i < 3; i++) B(t, "Pizza box", (i - 1) * .015f, .03f + i * .055f, (i % 2) * .02f, .36f, .05f, .36f, i == 1 ? white : card);
     B(t, "Logo", 0, .19f, 0, .12f, .005f, .12f, C(.75f, .2f, .18f)); break;
    case "fchair":
     B(t, "Seat", 0, .45f, 0, .4f, .04f, .38f, metal); B(t, "Back", 0, .72f, .17f, .4f, .34f, .04f, metal); Legs4(t, .17f, .16f, .44f, .03f, dark); break;
    case "c_stool":
     Cyl(t, "Stool seat", 0, .45f, 0, .36f, .05f, oak); Legs4(t, .11f, .11f, .43f, .04f, oak); B(t, "Rung", 0, .18f, 0, .26f, .025f, .025f, oak); break;
    case "cans":
     B(t, "Crate", 0, .15f, 0, .38f, .3f, .38f, card);
     for (int i = 0; i < 6; i++) Cyl(t, "Can", -.11f + (i % 3) * .11f, .37f, i < 3 ? -.07f : .07f, .08f, .14f, i % 2 == 0 ? C(.2f, .62f, .3f) : C(.1f, .3f, .7f));
     break;
    case "router":
     B(t, "Side table", 0, .25f, 0, .32f, .5f, .32f, oak); B(t, "Router", 0, .53f, 0, .22f, .05f, .15f, dark);
     foreach (float x in new[] { -.08f, .08f }) B(t, "Antenna", x, .65f, .06f, .015f, .2f, .015f, dark);
     B(t, "LED", .06f, .54f, -.076f, .02f, .015f, .005f, C(.3f, .9f, .4f)); break;
    case "fridge":
     B(t, "Fridge body", 0, .75f, 0, .45f, 1.5f, .45f, white); B(t, "Door gap", 0, .98f, -.227f, .43f, .012f, .01f, dark);
     B(t, "Handle", .16f, .8f, -.24f, .03f, .28f, .03f, metal); B(t, "Handle", .16f, 1.2f, -.24f, .03f, .18f, .03f, metal);
     B(t, "Sticker", -.08f, 1.25f, -.227f, .08f, .08f, .005f, C(.9f, .4f, .2f)); B(t, "Sticker", .02f, .55f, -.227f, .1f, .06f, .005f, C(.3f, .5f, .9f)); break;
    case "beanbag":
     Ball(t, "Beanbag", 0, .24f, 0, .82f, .48f, .82f, C(.72f, .22f, .2f)); Ball(t, "Beanbag back", 0, .42f, .16f, .62f, .42f, .44f, C(.66f, .2f, .18f)); break;
    case "c_coffeetbl":
     Cyl(t, "Round top", 0, .4f, 0, .76f, .04f, oak); Cyl(t, "Pedestal", 0, .2f, 0, .08f, .38f, dark); Cyl(t, "Foot", 0, .01f, 0, .42f, .02f, dark);
     Cyl(t, "Mug", .15f, .46f, .05f, .07f, .09f, white); break;
    case "trestle":
     B(t, "Table top", 0, .74f, 0, 1.4f, .05f, .8f, oak);
     foreach (float x in new[] { -.58f, .58f }) { B(t, "Trestle", x, .36f, 0, .05f, .72f, .62f, metal); B(t, "Foot", x, .02f, 0, .08f, .04f, .7f, dark); }
     B(t, "Laptop", -.2f, .78f, -.05f, .34f, .02f, .24f, dark); B(t, "Laptop screen", -.2f, .9f, .07f, .34f, .22f, .015f, dark); B(t, "Notebook", .35f, .775f, .05f, .2f, .015f, .26f, C(.9f, .8f, .3f)); break;
    case "c_shelf":
     foreach (float x in new[] { -.45f, .45f }) B(t, "Side", x, .6f, 0, .04f, 1.2f, .4f, oak);
     for (int i = 0; i < 4; i++) B(t, "Board", 0, .04f + i * .38f, 0, .9f, .04f, .4f, oak);
     B(t, "Jar", -.25f, .5f, 0, .14f, .2f, .14f, C(.5f, .7f, .8f)); B(t, "Box", .2f, .9f, 0, .3f, .22f, .3f, C(.85f, .6f, .4f)); Ball(t, "Ball", .25f, .5f, 0, .18f, .18f, .18f, C(.9f, .5f, .2f)); break;
    case "c_armchair": {
     var blue = C(.22f, .36f, .62f);
     B(t, "Seat", 0, .3f, -.02f, .8f, .3f, .74f, blue); B(t, "Back", 0, .66f, .3f, .8f, .55f, .16f, blue);
     foreach (float x in new[] { -.36f, .36f }) B(t, "Arm", x, .52f, -.02f, .12f, .2f, .74f, C(.18f, .3f, .54f));
     B(t, "Cushion", 0, .48f, -.06f, .56f, .07f, .54f, C(.3f, .45f, .72f)); break; }
    case "retropc":
     B(t, "Desk top", 0, .7f, 0, .9f, .05f, .44f, oak); Legs4(t, .4f, .18f, .68f, .04f, oak);
     B(t, "CRT", 0, .93f, .05f, .38f, .34f, .34f, cream); B(t, "CRT screen", 0, .94f, -.125f, .3f, .24f, .01f, C(.18f, .45f, .3f));
     B(t, "Keyboard", 0, .735f, -.14f, .36f, .02f, .12f, cream); break;
    case "flamp":
     Cyl(t, "Lamp base", 0, .015f, 0, .28f, .03f, dark); Cyl(t, "Pole", 0, .76f, 0, .035f, 1.46f, metal); Cyl(t, "Shade", 0, 1.5f, 0, .34f, .22f, C(.95f, .88f, .7f)); break;
    case "arcade": {
     var body = C(.32f, .2f, .52f);
     B(t, "Cabinet", 0, .85f, .1f, .66f, 1.7f, .56f, body); B(t, "Screen", 0, 1.25f, -.185f, .5f, .4f, .02f, C(.2f, .8f, .85f));
     B(t, "Control panel", 0, .95f, -.27f, .66f, .06f, .26f, dark); B(t, "Joystick", -.15f, 1.02f, -.3f, .04f, .1f, .04f, C(.9f, .2f, .2f));
     foreach (float x in new[] { .08f, .18f }) Cyl(t, "Button", x, .99f, -.3f, .05f, .02f, C(.95f, .8f, .2f));
     B(t, "Marquee", 0, 1.6f, -.19f, .6f, .14f, .02f, C(.95f, .75f, .2f)); break; }
    default:
     if (!BuildS19(t, id)) B(t, "Crate", 0, .25f, 0, .45f, .5f, .45f, card); break;
   }
  }

  // ---- S19 catalog (Master design §08): desks top out at RoomRules.DeskTop so monitors / lamps sit on them; wall pieces hang
  // on the +Z side of their footprint (the wall), ceiling pieces hang from 2.7 m.
  static void Desk(Transform t, float w, float d, Color top, Color leg, bool drawers) {
   float h = RoomRules.DeskTop; B(t, "Desk top", 0, h - .025f, 0, w, .05f, d, top);
   if (drawers) { B(t, "Drawers", w * .5f - .22f, h * .5f - .02f, 0, .4f, h - .06f, d - .06f, leg); foreach (float y in new[] { .2f, .45f }) B(t, "Handle", w * .5f - .22f, y, -d * .5f + .02f, .14f, .02f, .02f, metal); Legs2(t, -w * .5f + .05f, d, h, leg); }
   else Legs4(t, w * .5f - .05f, d * .5f - .05f, h - .05f, .05f, leg);
  }
  static void Legs2(Transform t, float x, float d, float h, Color c) { foreach (float z in new[] { -d * .5f + .05f, d * .5f - .05f }) B(t, "Leg", x, h * .5f, z, .05f, h - .05f, .05f, c); }
  static void Monitor(Transform t, float x, float z, float w, Color screen, float y = -1) { if (y < 0) y = RoomRules.DeskTop; B(t, "Stand", x, y + .08f, z + .04f, .05f, .16f, .05f, dark); B(t, "Screen", x, y + .27f, z, w, .26f, .03f, dark); B(t, "Display", x, y + .27f, z - .017f, w - .03f, .22f, .005f, screen); }
  static void Chair(Transform t, Color seat, bool gaming) {
   Cyl(t, "Base", 0, .04f, 0, .5f, .04f, dark); Cyl(t, "Column", 0, .24f, 0, .05f, .36f, metal);
   B(t, "Seat", 0, .46f, 0, .46f, .08f, .44f, seat); B(t, "Back", 0, gaming ? .9f : .78f, .2f, .44f, gaming ? .7f : .5f, .07f, seat);
   if (gaming) B(t, "Stripe", 0, .95f, .165f, .1f, .55f, .005f, C(.95f, .6f, .2f));
   foreach (float x in new[] { -.24f, .24f }) B(t, "Arm", x, .6f, .0f, .04f, .04f, .3f, dark);
  }
  static void Sofa(Transform t, float w, float d, Color body, Color trim) {
   B(t, "Base", 0, .26f, 0, w - .1f, .36f, d - .12f, body); B(t, "Back", 0, .62f, d * .5f - .14f, w - .1f, .5f, .16f, trim);
   foreach (float x in new[] { -w * .5f + .12f, w * .5f - .12f }) B(t, "Arm", x, .46f, 0, .14f, .34f, d - .12f, trim);
   int n = Mathf.Max(1, Mathf.RoundToInt(w / .8f)); for (int i = 0; i < n; i++) B(t, "Cushion", (i + .5f) / n * (w - .4f) - (w - .4f) * .5f, .48f, -.04f, (w - .4f) / n - .04f, .09f, d - .4f, body * 1.1f);
  }
  static void Cabinet(Transform t, float w, float h, float d, Color c, int doors) {
   B(t, "Body", 0, h * .5f, 0, w, h, d, c); for (int i = 0; i < doors; i++) { float x = (i + .5f) / doors * w - w * .5f; B(t, "Door line", x + w / doors * .5f - .01f, h * .5f, -d * .5f - .003f, .01f, h - .06f, .005f, c * .7f); B(t, "Knob", x + w / doors * .3f, h * .5f, -d * .5f - .01f, .03f, .03f, .02f, metal); }
  }
  static void Frame(Transform t, float w, float h, float y, Color frame, Color art) { B(t, "Frame", 0, y, .22f, w, h, .04f, frame); B(t, "Art", 0, y, .195f, w - .08f, h - .08f, .01f, art); }
  static void Plant(Transform t, float pot, float h, Color leafC, int leaves) {
   Cyl(t, "Pot", 0, pot * .5f, 0, pot, pot, cream); for (int i = 0; i < leaves; i++) { float a = i * 6.283f / leaves; Ball(t, "Leaf", Mathf.Cos(a) * pot * .4f, pot + h * (.35f + (i % 3) * .12f), Mathf.Sin(a) * pot * .4f, h * .35f, h * .6f, h * .35f, leafC); }
  }
  static bool BuildS19(Transform t, string id) {
   switch (id) {
    case "desk_wood": Desk(t, 1.4f, .8f, C(.62f, .44f, .28f), C(.5f, .35f, .22f), true); return true;
    case "wdesk": Desk(t, 1.4f, .8f, C(.46f, .30f, .18f), C(.38f, .25f, .15f), true); return true;
    case "c_standdesk": Desk(t, 1.4f, .75f, C(.92f, .9f, .86f), dark, false); B(t, "Crossbar", 0, .3f, 0, 1.2f, .04f, .04f, dark); return true;
    case "c_longtable": Desk(t, 1.45f, .9f, C(.28f, .2f, .14f), C(.2f, .14f, .1f), false); return true;
    case "dualdesk": Desk(t, 1.4f, .8f, oak, dark, false); Monitor(t, -.27f, .18f, .5f, C(.25f, .5f, .9f)); Monitor(t, .27f, .18f, .5f, C(.3f, .75f, .5f)); B(t, "Keyboard", 0, .765f, -.12f, .44f, .02f, .14f, dark); return true;
    case "tridesk": Desk(t, 1.9f, .85f, C(.2f, .2f, .24f), dark, false); for (int i = -1; i <= 1; i++) Monitor(t, i * .52f, .2f, .5f, C(.3f + i * .1f, .5f, .9f)); B(t, "Keyboard", 0, .765f, -.15f, .44f, .02f, .14f, dark); return true;
    case "pro_station": Desk(t, 1.45f, .85f, C(.16f, .16f, .2f), C(.35f, .25f, .6f), true); Monitor(t, 0, .22f, .8f, C(.55f, .4f, .95f)); B(t, "RGB", 0, .72f, -.42f, 1.4f, .015f, .01f, C(.6f, .4f, 1f)); B(t, "Tower", -.55f, .92f, .2f, .2f, .34f, .4f, dark); return true;
    case "c_pc": Desk(t, .95f, .85f, C(.95f, .85f, .88f), C(.85f, .7f, .78f), false); Monitor(t, 0, .2f, .55f, C(.6f, .8f, .95f)); B(t, "Keyboard", 0, .765f, -.15f, .4f, .02f, .12f, white); return true;
    case "chair_office": Chair(t, C(.18f, .2f, .26f), false); return true;
    case "c_pcchair": Chair(t, C(.92f, .6f, .72f), false); return true;
    case "gchair": Chair(t, C(.12f, .12f, .16f), true); return true;
    case "ergo": Chair(t, C(.3f, .34f, .4f), false); B(t, "Headrest", 0, 1.12f, .22f, .26f, .12f, .05f, dark); return true;
    case "pc_starter": B(t, "Tower", -.12f, .2f, .02f, .16f, .38f, .34f, dark); B(t, "Power LED", -.12f, .32f, -.152f, .03f, .01f, .005f, C(.3f, .9f, .5f)); Monitor(t, .12f, 0, .44f, C(.3f, .55f, .9f), 0); return true;
    case "monitor_dual": Monitor(t, -.24f, 0, .44f, C(.3f, .55f, .9f), 0); Monitor(t, .24f, 0, .44f, C(.35f, .8f, .55f), 0); return true;
    case "desklamp": B(t, "Lamp base", 0, .015f, 0, .14f, .03f, .14f, dark); B(t, "Arm", 0, .17f, .03f, .025f, .3f, .025f, metal); B(t, "Head", 0, .32f, -.04f, .14f, .07f, .1f, C(.95f, .78f, .3f)); return true;
    case "lava": Cyl(t, "Base", 0, .04f, 0, .12f, .08f, metal); Cyl(t, "Glass", 0, .2f, 0, .1f, .24f, C(.95f, .4f, .6f)); return true;
    case "c_books": for (int i = 0; i < 5; i++) B(t, "Book", -.12f + i * .06f, .11f, 0, .05f, .22f, .16f, C(.3f + i * .12f, .35f, .55f - i * .06f)); return true;
    case "c_couch": Sofa(t, 1.9f, .85f, C(.22f, .36f, .62f), C(.18f, .3f, .54f)); return true;
    case "c_loveseat": Sofa(t, 1.4f, .85f, C(.9f, .58f, .66f), C(.8f, .48f, .56f)); return true;
    case "c_recliner": Sofa(t, .95f, .9f, C(.62f, .2f, .2f), C(.5f, .16f, .16f)); return true;
    case "meeting_table": case "glassdesk": {
     bool glass = id == "glassdesk"; B(t, "Table top", 0, .74f, 0, 1.85f, .05f, 1.2f, glass ? C(.7f, .85f, .9f) : oak);
     foreach (float x in new[] { -.7f, .7f }) B(t, "Pedestal", x, .37f, 0, .1f, .72f, .6f, dark);
     for (int i = 0; i < 3; i++) foreach (float z in new[] { -.75f, .75f }) { B(t, "Chair", -.6f + i * .6f, .45f, z, .38f, .06f, .36f, metal); B(t, "Chair back", -.6f + i * .6f, .66f, z + Mathf.Sign(z) * .17f, .38f, .36f, .04f, metal); }
     return true; }
    case "books": Cabinet(t, .95f, 1.8f, .4f, oak, 0); for (int r = 0; r < 4; r++) for (int i = 0; i < 6; i++) B(t, "Book", -.36f + i * .14f, .25f + r * .43f, -.04f, .1f, .3f, .28f, C(.25f + ((i + r) % 4) * .15f, .32f, .5f)); return true;
    case "c_wardrobe": Cabinet(t, .9f, 1.8f, .45f, C(.2f, .55f, .55f), 2); return true;
    case "c_cabinet": Cabinet(t, .9f, .9f, .42f, C(.95f, .7f, .55f), 2); return true;
    case "c_nightstand": Cabinet(t, .42f, .5f, .38f, oak, 1); return true;
    case "kitchen": Cabinet(t, 1.9f, .9f, .45f, white, 4); B(t, "Counter", 0, .92f, 0, 1.94f, .05f, .5f, C(.3f, .3f, .32f)); B(t, "Kettle", .5f, 1.02f, 0, .14f, .16f, .14f, metal); B(t, "Microwave", -.5f, 1.08f, .05f, .42f, .26f, .32f, dark); return true;
    case "foosball": B(t, "Table", 0, .7f, 0, 1.3f, .22f, .75f, C(.2f, .45f, .25f)); Legs4(t, .58f, .3f, .6f, .07f, dark); for (int i = 0; i < 6; i++) B(t, "Rod", -.5f + i * .2f, .8f, 0, .02f, .02f, 1.0f, metal); return true;
    case "c_bike": B(t, "Frame", 0, .45f, 0, .2f, .1f, .8f, C(.2f, .2f, .22f)); B(t, "Flywheel", 0, .3f, .3f, .06f, .4f, .4f, dark); B(t, "Seat", 0, .9f, -.15f, .2f, .06f, .28f, dark); B(t, "Bars", 0, 1.05f, .3f, .45f, .04f, .04f, metal); return true;
    case "trophy": B(t, "Cabinet", 0, .8f, 0, .45f, 1.6f, .4f, C(.25f, .18f, .12f)); B(t, "Glass", 0, 1.0f, -.205f, .38f, 1.1f, .01f, C(.75f, .9f, .95f)); for (int i = 0; i < 3; i++) B(t, "Trophy", 0, .6f + i * .35f, 0, .12f, .2f, .12f, C(.95f, .78f, .25f)); return true;
    case "coffee_maker": case "espresso": B(t, "Stand", 0, .4f, 0, .45f, .8f, .42f, id == "espresso" ? dark : oak); B(t, "Machine", 0, .98f, .04f, .32f, .36f, .3f, id == "espresso" ? metal : dark); Cyl(t, "Cup", .06f, .85f, -.12f, .07f, .08f, white); return true;
    case "server_rack": B(t, "Rack", 0, .95f, 0, .48f, 1.9f, .9f, C(.12f, .13f, .16f)); for (int i = 0; i < 8; i++) { B(t, "Unit", 0, .25f + i * .2f, -.452f, .42f, .12f, .005f, C(.2f, .22f, .26f)); B(t, "LED", .15f, .25f + i * .2f, -.456f, .03f, .02f, .004f, i % 3 == 0 ? C(.9f, .6f, .2f) : C(.3f, .9f, .5f)); } return true;
    case "nas": B(t, "Table", 0, .25f, 0, .4f, .5f, .4f, oak); B(t, "NAS", 0, .64f, 0, .22f, .28f, .3f, dark); for (int i = 0; i < 3; i++) B(t, "LED", -.06f + i * .06f, .7f, -.152f, .02f, .02f, .004f, C(.3f, .9f, .5f)); return true;
    case "c_fridge": B(t, "Fridge", 0, .8f, 0, .45f, 1.6f, .45f, C(.7f, .88f, .85f)); B(t, "Handle", .16f, 1.0f, -.24f, .03f, .3f, .03f, metal); return true;
    case "vending": B(t, "Vending", -.2f, .95f, 0, .55f, 1.9f, .45f, C(.85f, .25f, .25f)); B(t, "Window", -.25f, 1.15f, -.226f, .38f, .9f, .01f, C(.75f, .9f, 1f)); B(t, "Aquarium", .3f, .85f, 0, .4f, .4f, .35f, C(.3f, .6f, .9f)); B(t, "Stand", .3f, .32f, 0, .42f, .64f, .36f, dark); return true;
    case "console": B(t, "TV stand", 0, .25f, .1f, 1.3f, .5f, .4f, dark); B(t, "TV", 0, .85f, .15f, 1.1f, .62f, .05f, dark); B(t, "Display", 0, .85f, .122f, 1.04f, .56f, .005f, C(.4f, .3f, .9f)); Ball(t, "Beanbag", 0, .22f, -.45f, .6f, .4f, .5f, C(.4f, .3f, .8f)); return true;
    case "rug_soft": B(t, "Rug", 0, .008f, 0, 1.9f, .012f, 1.9f, C(.6f, .5f, .78f)); B(t, "Border", 0, .01f, 0, 1.6f, .012f, 1.6f, C(.68f, .58f, .86f)); return true;
    case "c_plant": Plant(t, .3f, .7f, leaf, 6); return true;
    case "c_palm": Plant(t, .34f, 1.3f, C(.22f, .5f, .26f), 8); return true;
    case "c_flower": Plant(t, .24f, .4f, C(.95f, .95f, .85f), 5); return true;
    case "catbasket": Cyl(t, "Basket", 0, .1f, 0, .8f, .2f, C(.7f, .5f, .3f)); Ball(t, "Cushion", 0, .18f, 0, .65f, .12f, .65f, C(.85f, .4f, .4f)); Ball(t, "Cat", .05f, .3f, 0, .35f, .2f, .26f, C(.95f, .6f, .25f)); return true;
    case "vinyl": Cabinet(t, .9f, .6f, .4f, oak, 2); B(t, "Player", 0, .65f, 0, .4f, .08f, .32f, dark); Cyl(t, "Record", 0, .7f, 0, .28f, .01f, C(.1f, .1f, .1f)); return true;
    case "c_guitar": B(t, "Stand", 0, .2f, 0, .3f, .04f, .3f, dark); Ball(t, "Body", 0, .45f, 0, .36f, .48f, .12f, C(.78f, .5f, .25f)); B(t, "Neck", 0, .9f, 0, .06f, .6f, .04f, C(.35f, .22f, .12f)); return true;
    case "c_clock": B(t, "Clock", 0, .95f, 0, .42f, 1.9f, .3f, C(.35f, .22f, .12f)); Cyl(t, "Face", 0, 1.55f, -.16f, .26f, .01f, cream); return true;
    case "c_rccar": B(t, "Car", 0, .08f, 0, .3f, .1f, .18f, C(.9f, .2f, .2f)); foreach (float x in new[] { -.1f, .1f }) foreach (float z in new[] { -.1f, .1f }) Cyl(t, "Wheel", x, .05f, z, .08f, .04f, dark); return true;
    case "c_lamp": foreach (float a in new[] { 0f, 2.1f, 4.2f }) B(t, "Leg", Mathf.Cos(a) * .12f, .7f, Mathf.Sin(a) * .12f, .03f, 1.4f, .03f, oak); B(t, "Shade", 0, 1.48f, 0, .36f, .26f, .36f, C(.95f, .88f, .7f)); return true;
    case "ceil_lamp": Cyl(t, "Cord", 0, 2.45f, 0, .015f, .5f, dark); Cyl(t, "Shade", 0, 2.12f, 0, .42f, .2f, C(.95f, .74f, .3f)); Ball(t, "Bulb", 0, 2.02f, 0, .12f, .12f, .12f, C(1f, .95f, .8f)); return true;
    case "poster_game": Frame(t, .9f, .6f, 1.55f, dark, C(.45f, .35f, .9f)); return true;
    case "whiteboard": Frame(t, 1.4f, .85f, 1.45f, metal, C(.96f, .96f, .95f)); B(t, "Doodle", -.2f, 1.5f, .185f, .5f, .02f, .005f, C(.3f, .4f, .9f)); return true;
    case "cork": Frame(t, .9f, .65f, 1.5f, oak, C(.75f, .58f, .38f)); for (int i = 0; i < 4; i++) B(t, "Note", -.25f + i * .17f, 1.5f + (i % 2) * .12f, .185f, .12f, .12f, .005f, C(.95f, .85f, .3f)); return true;
    case "neon": Frame(t, .9f, .5f, 1.7f, C(.08f, .08f, .12f), C(.12f, .1f, .2f)); B(t, "Neon", 0, 1.7f, .18f, .6f, .06f, .02f, C(.9f, .3f, .95f)); B(t, "Neon", 0, 1.6f, .18f, .3f, .06f, .02f, C(.3f, .9f, .95f)); return true;
    case "rgb_strip": B(t, "Strip", 0, 2.35f, .22f, 1.4f, .04f, .03f, C(.6f, .4f, 1f)); B(t, "Glow", 0, 2.3f, .2f, 1.4f, .02f, .02f, C(.95f, .45f, .9f)); return true;
    case "tvwall": B(t, "TV", 0, 1.55f, .2f, 1.4f, .8f, .06f, dark); B(t, "Display", 0, 1.55f, .165f, 1.32f, .72f, .005f, C(.3f, .55f, .95f)); return true;
    case "c_pic_flower": Frame(t, .7f, .9f, 1.55f, white, C(.95f, .7f, .75f)); return true;
    case "c_pic_orbit": Frame(t, .8f, .8f, 1.55f, dark, C(.3f, .35f, .7f)); return true;
    case "c_pic_prism": Frame(t, .7f, .9f, 1.55f, oak, C(.4f, .8f, .8f)); return true;
   }
   return false;
  }
 }

}
