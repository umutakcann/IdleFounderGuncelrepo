using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace IndieFounder.UI01.Demo
{
    /// <summary>Play-mode scenery for the isolated UI demo. No scene assets or save data are modified.</summary>
    [DisallowMultipleComponent]
    public sealed class IFOfficeView : MonoBehaviour
    {
        // One atlas and two meshes. Keep UI objects out of the geometry hierarchy.
        const int AtlasSize = 16;
        const int Ink = 0x232638, Metal = 0x363D53, Steel = 0x656C80, Walnut = 0x70412E;
        const int Oak = 0xCA8856, Sand = 0xF6D7A0, Paper = 0xFFF1CF, InkBlue = 0x22253E;
        const int Gold = 0xFFB347, Violet = 0x8169F7, Mint = 0x6CE3C4, Rose = 0xF27C71;
        int accent, fabric, plaster, expansion, style, team;
        int slotA = -2, slotB, slotC;
        GameObject world;
        Camera view;
        bool savedOrtho, menuPreview;
        CameraClearFlags savedClear;
        Color savedBackground;
        float savedSize, lastAspect;
        Vector3 savedPosition;
        Quaternion savedRotation;
        readonly List<Light> previousSun = new List<Light>();
        Texture2D palette;
        Material finish, luminous;
        readonly Dictionary<int, Vector2> swatches = new Dictionary<int, Vector2>();
        readonly Batch furniture = new Batch(), lights = new Batch();
        Vector3 anchor;
        Quaternion facing;
        readonly Stack<Pose> frames = new Stack<Pose>();

        public static IFOfficeView Mount(GameObject host)
        {
            if (!Application.isPlaying || host == null) return null;
            var old = host.GetComponent<IFOfficeView>();
            if (old != null) return old;
            var camera = Camera.main;
            if (camera == null || camera.gameObject.scene != host.scene)
            {
                Debug.LogWarning("[Indie Founder] Office demo requires an active Main Camera in the demo scene.");
                return null;
            }
            var pipeline = GraphicsSettings.currentRenderPipeline;
            var lit = pipeline != null && pipeline.defaultMaterial != null
                ? pipeline.defaultMaterial.shader : Shader.Find("Standard");
            if (lit == null || !lit.isSupported)
            {
                Debug.LogWarning("[Indie Founder] No supported default lit shader for the office.");
                return null;
            }
            var office = host.AddComponent<IFOfficeView>();
            office.Create(camera, lit, pipeline != null);
            return office;
        }

        static Color32 Tint(int c) => new Color32((byte)(c >> 16), (byte)(c >> 8), (byte)c, 255);

        Material Surface(Shader shader, bool glow)
        {
            var mat = new Material(shader) { name = glow ? "Studio luminous" : "Studio satin" };
            foreach (var tex in new[] { "_BaseMap", "_MainTex", "_BaseColorMap" })
                if (mat.HasProperty(tex)) mat.SetTexture(tex, palette);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", glow ? 0 : .22f);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", glow ? 0 : .22f);
            if (glow && mat.HasProperty("_EmissionMap") && mat.HasProperty("_EmissionColor"))
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetTexture("_EmissionMap", palette);
                mat.SetColor("_EmissionColor", Color.white * .65f);
            }
            return mat;
        }

        GameObject Child(string label)
        {
            var child = new GameObject(label);
            child.transform.SetParent(world.transform, false);
            return child;
        }

        void Create(Camera camera, Shader shader, bool srp)
        {
            view = camera;
            savedPosition = view.transform.position;
            savedRotation = view.transform.rotation;
            savedOrtho = view.orthographic;
            savedSize = view.orthographicSize;
            savedClear = view.clearFlags;
            savedBackground = view.backgroundColor;
            world = new GameObject("Mighthawk • Studio loft");
            world.transform.SetParent(transform, true);
            palette = new Texture2D(AtlasSize, AtlasSize, TextureFormat.RGBA32, false)
                { name = "Loft palette", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            finish = Surface(shader, false);
            var plain = Shader.Find(srp ? "Universal Render Pipeline/Unlit" : "Unlit/Texture");
            luminous = Surface(plain != null && plain.isSupported ? plain : shader, true);
            furniture.Init(Child("Furniture"), finish, ShadowCastingMode.On);
            lights.Init(Child("Lightboxes"), luminous, ShadowCastingMode.Off);

            foreach (var light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
                if (light.gameObject.scene == gameObject.scene && light.isActiveAndEnabled && light.type == LightType.Directional)
                    previousSun.Add(light);
            Sun("Apricot sunlight", new Vector3(1.2f, -1.85f, .6f), 0xFFE1BD, 1.2f, true);
            Sun("Window bounce", new Vector3(-.85f, -.7f, 1.1f), 0xC9DBFF, .62f, false);
            var lamp = Child("Warm desk pool").AddComponent<Light>();
            lamp.transform.localPosition = new Vector3(0, 2.35f, .45f);
            lamp.type = LightType.Point;
            lamp.color = Tint(0xFFC16C);
            lamp.range = 3.8f;
            lamp.intensity = 1.45f;
            ApplyView();
        }

        void Sun(string label, Vector3 direction, int rgb, float power, bool shadows)
        {
            var sun = Child(label).AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.transform.rotation = Quaternion.LookRotation(direction);
            sun.color = Tint(rgb);
            sun.intensity = power;
            sun.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            sun.shadowStrength = .65f;
            sun.shadowBias = .035f;
            sun.shadowNormalBias = .19f;
        }

        void ApplyView()
        {
            foreach (var light in previousSun) if (light != null) light.enabled = false;
            world.SetActive(true);
            view.orthographic = true;
            view.clearFlags = CameraClearFlags.SolidColor;
            Frame();
        }

        public void SetMenuPreview(bool preview)
        {
            if (menuPreview == preview) return;
            menuPreview = preview;
            if (view != null) Frame();
        }

        void Frame()
        {
            // Leave the top and bottom for the resource bar and dock. Center slightly to the right of goals.
            lastAspect = Mathf.Max(.1f, view.aspect);
            float wide = expansion * 2.25f, width = 8.45f + wide, depth = 6.6f;
            const float pitch = 27, yaw = -41;
            float sn = Mathf.Sin(-yaw * Mathf.Deg2Rad), cs = Mathf.Cos(-yaw * Mathf.Deg2Rad);
            float height = (width * sn + depth * cs) * Mathf.Sin(pitch * Mathf.Deg2Rad)
                + 3.98f * Mathf.Cos(pitch * Mathf.Deg2Rad);
            // Reserve the left third for the menu. Return to the wider HUD framing in game.
            float widthFactor = menuPreview ? 1.15f : 1.45f;
            float offset = menuPreview ? lastAspect * .36f : .23f;
            float size = Mathf.Max(height / 1.55f, (width * cs + depth * sn) / (lastAspect * widthFactor));
            var angle = Quaternion.Euler(pitch, yaw, 0);
            var target = new Vector3(wide * .5f, 1.48f, 0);
            view.orthographicSize = size;
            view.transform.SetPositionAndRotation(target + angle * new Vector3(-size * offset, 0, -21), angle);
            view.backgroundColor = Tint(style == 1 ? 0x29203C : style == 2 ? 0x142F3B : 0x1D2238);
        }

        void LateUpdate()
        {
            if (view != null && !Mathf.Approximately(lastAspect, view.aspect)) Frame();
        }

        void OnEnable()
        {
            if (world != null && view != null) ApplyView();
        }

        void OnDisable()
        {
            if (world != null) world.SetActive(false);
            foreach (var light in previousSun) if (light != null) light.enabled = true;
            if (view == null) return;
            view.transform.SetPositionAndRotation(savedPosition, savedRotation);
            view.orthographic = savedOrtho;
            view.orthographicSize = savedSize;
            view.backgroundColor = savedBackground;
            view.clearFlags = savedClear;
        }

        void OnDestroy()
        {
            Destroy(furniture.mesh);
            Destroy(lights.mesh);
            Destroy(finish);
            Destroy(luminous);
            Destroy(palette);
            Destroy(world);
        }

        static int Slot(int[] slots, int i) => slots != null && i < slots.Length ? slots[i] : -1;

        public void Refresh(int expansion, int style, int team, int[] slots)
        {
            if (world == null || view == null) return;
            expansion = Mathf.Clamp(expansion, 0, 1);
            style = Mathf.Clamp(style, 0, 2);
            team = Mathf.Clamp(team, 1, 6);
            int a = Slot(slots, 0), b = Slot(slots, 1), c = Slot(slots, 2);
            if (slotA == a && slotB == b && slotC == c &&
                this.expansion == expansion && this.style == style && this.team == team) return;
            this.expansion = expansion;
            this.style = style;
            this.team = team;
            slotA = a; slotB = b; slotC = c;
            accent = style == 1 ? 0xAF8AFF : style == 2 ? 0x62D7D3 : Gold;
            fabric = style == 1 ? 0x7856B5 : style == 2 ? 0x217785 : 0xB66039;
            plaster = style == 1 ? 0x60527E : style == 2 ? 0x396D7D : 0x79605B;
            anchor = Vector3.zero;
            facing = Quaternion.identity;
            furniture.Clear();
            lights.Clear();
            swatches.Clear();
            Room();
            FitOut();
            Equipment(a, -2.45f);
            Equipment(b, 0);
            if (expansion > 0) Equipment(c, 2.45f);
            palette.Apply(false, false);
            furniture.Upload();
            lights.Upload();
            if (isActiveAndEnabled) Frame();
        }

        sealed class Batch
        {
            public Mesh mesh;
            readonly List<Vector3> vertices = new List<Vector3>(), normals = new List<Vector3>();
            readonly List<Vector2> uv = new List<Vector2>();
            readonly List<int> indices = new List<int>();

            public void Init(GameObject go, Material mat, ShadowCastingMode mode)
            {
                mesh = new Mesh { name = go.name };
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = go.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = mat;
                renderer.shadowCastingMode = mode;
            }

            public void Clear() { vertices.Clear(); normals.Clear(); uv.Clear(); indices.Clear(); }

            public void Upload()
            {
                mesh.Clear();
                mesh.indexFormat = vertices.Count >= 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16;
                mesh.SetVertices(vertices);
                mesh.SetNormals(normals);
                mesh.SetUVs(0, uv);
                mesh.SetTriangles(indices, 0);
            }

            public int Point(Vector3 p, Vector3 n, Vector2 t)
            {
                vertices.Add(p); normals.Add(n); uv.Add(t);
                return vertices.Count - 1;
            }

            public void Triangle(int i, int j, int k)
            {
                indices.Add(i); indices.Add(j); indices.Add(k);
            }
        }

        Vector2 Paint(int color)
        {
            if (swatches.TryGetValue(color, out Vector2 uv)) return uv;
            int index = swatches.Count, x = index % AtlasSize, y = index / AtlasSize;
            palette.SetPixel(x, y, Tint(color));
            uv = new Vector2((x + .5f) / AtlasSize, (y + .5f) / AtlasSize);
            swatches.Add(color, uv);
            return uv;
        }

        void Group(float x, float y, float z, float yaw = 0, float pitch = 0, float roll = 0)
        {
            frames.Push(new Pose(anchor, facing));
            anchor += facing * new Vector3(x, y, z);
            facing *= Quaternion.Euler(pitch, yaw, roll);
        }

        void End()
        {
            var pose = frames.Pop();
            anchor = pose.position;
            facing = pose.rotation;
        }

        static readonly Vector3[] Axis = { Vector3.right, Vector3.up, Vector3.forward };
        static float Step(int i, float h, float r) => i == 0 ? -h : i == 1 ? -h + r : i == 2 ? h - r : h;

        // Rounded edges use a 4 × 4 grid per face projected onto a smaller box plus a sphere radius.
        void Box(int color, float x, float y, float z, float w, float h, float d, float bevel = 0, bool glow = false)
        {
            var batch = glow ? lights : furniture;
            var center = anchor + facing * new Vector3(x, y, z);
            var half = new Vector3(w, h, d) * .5f;
            var uv = Paint(color);
            float r = Mathf.Min(bevel, .88f * Mathf.Min(half.x, Mathf.Min(half.y, half.z)));
            int stride = r > 0 ? 4 : 2;
            for (int axis = 0; axis < 3; axis++)
            for (int sign = -1; sign <= 1; sign += 2)
            {
                int u = (axis + 1) % 3, v = (axis + 2) % 3;
                Vector3 n = Axis[axis] * sign, a = Axis[u] * sign, b = Axis[v];
                for (int j = 0; j < stride; j++)
                for (int i = 0; i < stride; i++)
                {
                    float s = Step(stride == 4 ? i : i * 3, half[u], r);
                    float t = Step(stride == 4 ? j : j * 3, half[v], r);
                    var p = n * half[axis] + a * s + b * t;
                    var normal = n;
                    if (r > 0)
                    {
                        var core = n * (half[axis] - r)
                            + a * Mathf.Clamp(s, -half[u] + r, half[u] - r)
                            + b * Mathf.Clamp(t, -half[v] + r, half[v] - r);
                        normal = (p - core).normalized;
                        p = core + normal * r;
                    }
                    int k = batch.Point(center + facing * p, facing * normal, uv);
                    if (i == 0 || j == 0) continue;
                    batch.Triangle(k - stride - 1, k - stride, k);
                    batch.Triangle(k - stride - 1, k, k - 1);
                }
            }
        }

        void Disc(int color, float x, float y, float z, float radius, float height,
                  float top = -1, bool glow = false, int sides = 16)
        {
            if (top < 0) top = radius;
            var batch = glow ? lights : furniture;
            Vector2 uv = Paint(color);
            Vector3 up = facing * Vector3.up;
            Vector3 lo = anchor + facing * new Vector3(x, y - height * .5f, z), hi = lo + up * height;
            int bottom = batch.Point(lo, -up, uv), cap = batch.Point(hi, up, uv);
            for (int i = 0; i <= sides; i++)
            {
                float t = 2 * Mathf.PI * i / sides;
                var a = facing * new Vector3(Mathf.Cos(t), 0, Mathf.Sin(t));
                var dir = (a * height + up * (radius - top)).normalized;
                int k = batch.Point(lo + a * radius, dir, uv);
                batch.Point(hi + a * top, dir, uv);
                batch.Point(lo + a * radius, -up, uv);
                batch.Point(hi + a * top, up, uv);
                if (i == 0) continue;
                batch.Triangle(k - 4, k - 3, k + 1);
                batch.Triangle(k - 4, k + 1, k);
                batch.Triangle(bottom, k - 2, k + 2);
                batch.Triangle(cap, k + 3, k - 1);
            }
        }

        void Room()
        {
            float extra = expansion * 2.25f, w = 8.2f + extra, cx = extra / 2;
            // Suspended diorama plinth with a brass reveal around the full floor.
            Box(0x131728, cx, -.47f, 0, w - .33f, .17f, 6.02f, .08f);
            Box(0x353345, cx, -.30f, 0, w + .11f, .30f, 6.4f, .11f);
            Box(accent, cx, -.18f, 0, w + .13f, .028f, 6.42f, .012f, true);
            Box(Walnut, cx, -.10f, 0, w + .1f, .11f, 6.38f, .04f);
            int[] boards = { 0xC99164, 0xCF9564, 0xC1885E, 0xCD9161, 0xBD815A };
            for (int j = 0; j < 21; j++)
            {
                float x = -4.1f;
                for (int i = 0; x < 4.09f + extra; i++)
                {
                    float length = Mathf.Min(i == 0 ? .8f + j % 4 * .55f : 2.65f, 4.1f + extra - x);
                    Box(boards[(j * 7 + i * 3) % boards.Length], x + length * .5f, -.03f, (j - 10) * .3f,
                        length - .007f, .06f, .293f);
                    x += length;
                }
            }

            Box(plaster, cx, 1.62f, 3.06f, w, 3.26f, .18f, .032f);
            Box(0x402F36, cx, 3.27f, 3.06f, w + .05f, .13f, .29f, .025f);
            Box(0x462F30, cx, .1f, 2.93f, w, .19f, .12f, .016f);
            Box(Sand, cx, .20f, 2.9f, w, .022f, .1f);
            Group(-4.01f, 0, 0, -90);
            WindowWall();
            End();
            Box(Walnut, -3.88f, 1.63f, 2.91f, .16f, 3.26f, .17f, .023f);
            Box(Walnut, 4.03f + extra, 1.63f, 2.99f, .15f, 3.26f, .23f, .023f);
            // Ribbed oak panel with the studio's original geometric wing sign.
            Box(0x472E2C, -.33f, 1.74f, 2.94f, 3.12f, 2.99f, .12f);
            for (int i = 0; i < 23; i++)
                Box(i % 3 == 0 ? 0xA56848 : 0xAC704C, -1.824f + i * .136f, 1.74f, 2.845f, .096f, 2.98f, .082f, .01f);
            Box(0xFFDC97, -.33f, 3.14f, 2.782f, 3.09f, .038f, .06f, 0, true);
            Group(-.33f, 2.34f, 2.70f);
            for (int side = -1; side <= 1; side += 2)
            {
                Group(side * .38f, 0, 0, 0, 0, side * 27);
                Box(accent, 0, .102f, 0, .78f, .124f, .066f, .03f, true);
                Box(0xFFF6CA, -side * .055f, -.092f, 0, .505f, .105f, .066f, .03f, true);
                Box(accent, -side * .122f, -.27f, 0, .213f, .081f, .066f, .03f, true);
                End();
            }
            End();
            Picture(-2.81f, 1.99f, 2.83f);
            Shelf(2.59f, 2.71f);
            if (expansion > 0)
            {
                Box(Metal, 5.12f, 1.92f, 2.86f, 1.95f, 1.42f, .105f, .045f);
                Box(Paper, 5.12f, 1.92f, 2.79f, 1.85f, 1.32f, .045f);
                for (int i = 0; i < 3; i++)
                {
                    Box(Steel, 4.56f + i * .55f, 2.39f, 2.75f, .41f, .043f, .024f);
                    for (int j = 0; j < 3 - i; j++)
                        Box(i == 0 ? Gold : i == 1 ? Rose : Mint, 4.55f + i * .55f, 2.18f - j * .26f,
                            2.745f, .33f, .21f, .03f);
                }
            }
        }

        void WindowWall()
        {
            const float width = 6.22f;
            int paint = 0xF4CE9A;
            Box(paint, 0, .4f, 0, width, .8f, .19f);
            Box(paint, 0, 3.06f, 0, width, .39f, .19f);
            for (int i = -1; i <= 1; i += 2)
            {
                Box(paint, 2.72f * i, 1.83f, 0, .78f, 2.07f, .19f);
                Box(Walnut, 3.04f * i, 1.625f, -.034f, .145f, 3.25f, .25f, .02f);
                Box(Ink, 2.33f * i, 1.84f, -.097f, .105f, 2.18f, .17f, .014f);
            }
            Box(0x47312F, 0, 3.275f, 0, width + .045f, .13f, .29f, .022f);
            Box(Walnut, 0, .09f, -.13f, width, .18f, .11f, .015f);
            Box(0xF9CA87, 0, .77f, -.152f, 4.97f, .13f, .43f, .034f);
            // Sky and distant neighborhood sit within the window recess.
            int[] sky = { 0xFFA06E, 0xFFBD83, 0xFFD894, 0xFFE0A5, 0xFFE6C2, 0xFBD8CA, 0xD4C4DA, 0xAFADCF };
            for (int i = 0; i < sky.Length; i++)
                Box(sky[i], 0, .915f + i * .26f, .026f, 4.69f, .261f, .04f, 0, true);
            Group(-.58f, 1.99f, 0, 0, 90);
            Disc(0xFFFADF, 0, 0, 0, .342f, .016f, -1, true, 32);
            End();
            for (int i = 0; i < 23; i++)
            {
                float x = -2.21f + .201f * i;
                float h = .37f + ((i * 67 + i * i * 7) % 13) * .044f;
                Box(i % 3 == 0 ? 0xB2797F : 0xCE8B83, x, .79f + h * .5f, -.027f, .207f, h, .023f, 0, true);
                if (i % 4 == 1) Box(0xB2797F, x, .82f + h, -.03f, .022f, .21f, .017f, 0, true);
                for (int j = 0; j < 2; j++)
                    Box(0xFFE292, x + j * .083f - .045f, .67f + h, -.045f, .044f, .061f, .01f, 0, true);
                float f = .15f + (i * 7 % 9) * .047f;
                Box(i % 2 == 0 ? 0x835B72 : 0x775769, x, .78f + f * .5f, -.058f, .206f, f, .021f, 0, true);
            }
            for (int i = -2; i <= 2; i++)
                Box(Ink, 1.158f * i, 1.84f, -.105f, .056f, 2.13f, .1f);
            Box(Ink, 0, 2.43f, -.127f, 4.69f, .062f, .12f);
            Box(Ink, 0, 2.87f, -.127f, 4.76f, .094f, .15f);
            Box(Ink, 0, .87f, -.103f, 4.74f, .073f, .098f);
            for (int i = 0; i < 3; i++)
                Box(Oak, 0, 2.98f - i * .1f, -.207f, 4.88f, .068f, .15f, .012f);
            Plant(1.93f, .84f, -.26f, .52f);
            Plant(1.56f, .84f, -.26f, .36f);
        }

        void Picture(float x, float y, float z)
        {
            Group(x, y, z);
            Box(Ink, 0, 0, 0, 1.27f, 1.64f, .086f, .026f);
            Box(Paper, 0, 0, -.06f, 1.18f, 1.55f, .05f);
            Box(0x353369, 0, 0, -.093f, 1.055f, 1.42f, .024f);
            Group(0, .15f, -.12f, 0, 90);
            Disc(0xFF9459, 0, 0, 0, .394f, .023f, -1, true, 32);
            End();
            for (int i = 0; i < 20; i++)
            {
                float h = .21f + Mathf.Abs(Mathf.Sin(i * .316f)) * .34f;
                Box(0x7966CB, -.493f + .052f * i, -.695f + h / 2, -.142f, .055f, h, .026f);
                float near = .13f + .18f * Mathf.Abs(Mathf.Cos(i * .226f));
                Box(InkBlue, -.493f + .052f * i, -.695f + near / 2, -.171f, .055f, near, .02f);
            }
            End();
        }

        void Books(float x, float y, float z, int count)
        {
            int[] colors = { Rose, Sand, Mint, Steel, Violet, accent, Paper };
            for (int i = 0; i < count; i++)
            {
                float h = .29f + (i * 7 % 5) * .037f;
                float px = x + i * .112f;
                Box(colors[i % colors.Length], px, y + h / 2, z, .105f, h, .281f);
                Box(Ink, px, y + h - .091f, z - .146f, .069f, .028f, .013f);
            }
        }

        void Shelf(float x, float z)
        {
            Group(x, 0, z);
            for (int i = -1; i <= 1; i += 2)
                Box(Ink, i * 1.005f, 1.62f, 0, .052f, 2.1f, .348f);
            for (int i = 0; i <= 3; i++)
                Box(Oak, 0, .66f + i * .625f, 0, 2.17f, .073f, .421f, .012f);
            Books(-.876f, 1.947f, 0, 7);
            Books(.13f, 1.322f, 0, 7);
            Box(fabric, -.46f, 1.524f, 0, .75f, .39f, .35f, .025f);
            Box(Paper, -.46f, 1.55f, -.19f, .29f, .092f, .016f);
            Box(Ink, .453f, 2.184f, 0, .65f, .45f, .302f, .02f);
            Box(accent, .453f, 2.186f, -.161f, .57f, .36f, .02f, 0, true);
            // Tiny pixel landscape in the framed print.
            for (int j = 0; j < 9; j++)
            {
                float hill = .071f + Mathf.Abs(Mathf.Sin(j * .722f)) * .137f;
                Box(Violet, .2f + .063f * j, 2.005f + hill / 2, -.178f, .064f, hill, .023f);
            }
            Box(Paper, .465f, 2.278f, -.181f, .092f, .086f, .02f, 0, true);
            Plant(.658f, 2.576f, 0, .63f);
            // The team shelf fills with award totems as the studio grows.
            for (int i = 0; i < 6; i++)
            {
                float px = -.805f + .321f * i;
                Box(Metal, px, .748f, 0, .239f, .105f, .22f, .022f);
                if (i >= team) continue;
                Disc(Gold, px, .91f, 0, .079f, .2f, .045f);
                Disc(Sand, px, 1.055f, 0, .063f, .16f, .133f);
                Disc(accent, px, 1.14f, 0, .14f, .023f, -1, true);
            }
            End();
        }

        void Plant(float x, float y, float z, float size)
        {
            Group(x, y, z);
            Disc(0xB85940, 0, .19f * size, 0, size * .168f, size * .38f, size * .229f);
            Disc(Paper, 0, .36f * size, 0, .245f * size, .093f * size);
            Disc(Walnut, 0, .41f * size, 0, .21f * size, .02f * size);
            int[] leaves = { 0x297653, 0x569747, 0x98B544, 0x398667 };
            for (int i = 0; i < 12; i++)
            {
                float h = size * (.38f + i * .032f);
                Group(0, .39f * size, 0, 137.5f * i, 64 - i * 5);
                Disc(leaves[i % 4], 0, h * .46f, 0, .019f * size, h * .6f, .092f * size, false, 5);
                Disc(leaves[i % 4], 0, h * .88f, 0, .092f * size, h * .3f, .008f * size, false, 5);
                End();
            }
            End();
        }

        void FitOut()
        {
            // Rug and the main programming bay.
            Box(0x3A3241, -.24f, .013f, .24f, 4.03f, .027f, 2.96f, .012f);
            Box(accent, -.24f, .03f, .24f, 3.97f, .011f, 2.9f);
            Box(fabric, -.24f, .04f, .24f, 3.86f, .012f, 2.78f);
            for (int i = 0; i < 8; i++)
                Box(0xE9B88C, 1.34f - i * .42f, .049f, -.951f, .18f, .009f, .04f);
            Group(-.32f, .047f, 1.12f);
            Desk(true, true);
            End();
            Group(-3.2f, 0, .01f, -90);
            Desk(false, team > 1);
            End();
            Plant(-3.18f, 0, 2.17f, 1.37f);
            Plant(-3.53f, 0, -2.67f, .89f);

            // Arched pendant anchored to the wall, with a brass shade and emissive diffuser.
            Group(.875f, 0, 0);
            Box(Ink, 1.18f, 3.112f, 2.14f, .071f, .073f, 1.63f);
            Disc(Ink, 1.18f, 2.83f, 1.346f, .02f, .6f);
            Disc(Gold, 1.18f, 2.5f, 1.346f, .09f, .195f);
            Disc(fabric, 1.18f, 2.32f, 1.346f, .35f, .23f, .099f);
            Disc(0xFFEDAE, 1.18f, 2.198f, 1.346f, .34f, .035f, -1, true);
            End();
            if (expansion == 0)
            {
                Group(3.05f, 0, .52f, 90);
                Lounge();
                End();
                Plant(3.44f, 0, -1.16f, .75f);
                return;
            }

            Group(2.83f, 0, 1.24f);
            Desk(false, team > 2);
            End();
            Group(5.44f, 0, 1.38f, 0);
            Desk(false, team > 3);
            End();
            Group(5.38f, 0, -1.75f, 90);
            Lounge();
            End();
            Plant(5.87f, 0, 2.385f, .873f);
            Disc(Ink, 4.04f, .236f, -1.615f, .11f, .449f);
            Disc(Sand, 4.04f, .49f, -1.615f, .463f, .07f);
            Plant(4.04f, .53f, -1.615f, .366f);
        }

        void Lounge()
        {
            for (int i = -1; i <= 1; i += 2)
            {
                Box(Walnut, i * .93f, .12f, 0, .112f, .25f, .79f, .03f);
                Box(fabric, i * 1.07f, .468f, 0, .239f, .546f, 1.065f, .098f);
                Box(fabric, i * .47f, .412f, -.091f, .954f, .262f, .826f, .112f);
                Group(i * .472f, .672f, .322f, 0, 9);
                Box(fabric, 0, 0, 0, .97f, .841f, .27f, .11f);
                Box(accent, 0, .235f, .137f, .82f, .018f, .012f);
                for (int j = -1; j <= 1; j++)
                    Box(0x8D634F, j * .25f, 0, .137f, .035f, .035f, .012f);
                End();
                Group(i * .65f, .739f, .048f, 0, 10, i * 15);
                Box(i == -1 ? Sand : accent, 0, 0, 0, .429f, .434f, .164f, .077f);
                End();
            }
            Box(Ink, 0, .244f, 0, 2.316f, .188f, .98f, .066f);
            Box(Walnut, 0, .356f, .449f, 2.317f, .117f, .119f, .015f);
        }

        void Desk(bool main, bool occupied)
        {
            float w = main ? 2.9f : 2.02f;
            // Twin T-legs, rolled edge desk, LED strip, desk mat.
            for (int i = -1; i <= 1; i += 2)
            {
                float lx = i * (w / 2 - .173f);
                Box(Metal, lx, .053f, 0, .161f, .106f, .9f, .036f);
                Box(Ink, lx, .411f, 0, .112f, .704f, .216f, .02f);
                Box(Steel, lx, .59f, 0, .141f, .29f, .247f, .014f);
            }
            Box(Ink, 0, .711f, .099f, w - .11f, .12f, .5f, .031f);
            Box(0xDFA468, 0, .792f, 0, w, .127f, 1.105f, .043f);
            Box(occupied ? accent : Steel, 0, .757f, -.549f, w - .115f, .023f, .013f, 0, true);
            Box(InkBlue, -.037f, .869f, -.213f, w * .617f, .026f, .51f, .012f);
            if (!occupied)
            {
                Books(-.831f, .86f, .278f, 5);
                Box(Steel, .12f, .916f, -.171f, .87f, .06f, .508f, .027f);
                Box(Paper, .12f, .949f, -.171f, .221f, .018f, .093f);
                Plant(.715f, .858f, .21f, .412f);
                return;
            }
            if (main)
            {
                Group(-.413f, .863f, .201f, -11);
                Monitor(true);
                End();
                Group(.62f, .863f, .127f, 22);
                Monitor(false);
                End();
                Group(1.105f, 0, .047f);
                Box(Ink, 0, .35f, 0, .368f, .708f, .735f, .047f);
                for (int i = 0; i < 2; i++)
                {
                    Group(0, .207f + i * .295f, -.376f, 0, 90);
                    Disc(i == 0 ? Violet : accent, 0, 0, 0, .123f, .024f, -1, true);
                    Disc(Metal, 0, -.023f, 0, .099f, .029f);
                    End();
                }
                End();
                Plant(-1.191f, .86f, .177f, .447f);
                Box(Walnut, 1.199f, .92f, .206f, .236f, .113f, .22f, .012f);
            }
            else
            {
                Group(.071f, .866f, .18f);
                Monitor(true);
                End();
                Plant(.727f, .86f, .223f, .351f);
            }
            Box(Steel, -.097f, .903f, -.248f, .77f, .048f, .25f, .018f);
            for (int i = 0; i < 4; i++)
            for (int j = 0; j < 10; j++)
                Box(j == 9 ? accent : i == 2 && j == 4 ? Violet : Paper,
                    -.423f + j * .073f, .936f, -.338f + i * .061f, .063f, .016f, .046f);
            Box(Paper, .436f, .92f, -.233f, .132f, .077f, .19f, .033f);
            float cup = main ? -.98f : -.704f;
            Disc(0xE35C39, cup, .978f, -.235f, .091f, .231f, .12f);
            Disc(Walnut, cup, 1.097f, -.235f, .1f, .013f);
            Box(0xE35C39, cup + .105f, .975f, -.235f, .13f, .103f, .038f, .018f);

            Group(-.122f, 0, -.98f, main ? 23 : -15);
            for (int i = 0; i < 5; i++)
            {
                Group(0, 0, 0, 72 * i);
                Box(Metal, 0, .115f, .21f, .071f, .061f, .46f, .023f);
                Disc(Ink, 0, .044f, .391f, .07f, .086f);
                End();
            }
            Disc(Steel, 0, .248f, 0, .073f, .39f);
            Box(Metal, 0, .47f, 0, .712f, .161f, .691f, .074f);
            Group(0, .941f, -.319f, 0, -10);
            Box(Ink, 0, 0, 0, .708f, 1.07f, .222f, .099f);
            Box(accent, 0, .17f, -.108f, .432f, .078f, .029f, .011f);
            Box(fabric, 0, .414f, .094f, .59f, .24f, .13f, .052f);
            End();
            for (int i = -1; i <= 1; i += 2)
            {
                Box(Steel, i * .386f, .599f, -.011f, .061f, .28f, .079f, .02f);
                Box(Ink, i * .386f, .741f, -.012f, .124f, .095f, .415f, .041f);
            }
            End();
        }

        void Monitor(bool code)
        {
            float w = code ? 1.054f : .83f;
            Box(Ink, 0, .033f, 0, .393f, .057f, .256f, .021f);
            Box(Steel, 0, .229f, .016f, .105f, .382f, .091f, .023f);
            Box(Ink, 0, .525f, 0, w + .074f, .714f, .105f, .036f);
            Box(code ? 0x1A2040 : 0x6861BF, 0, .525f, -.061f, w, .637f, .024f, 0, true);
            if (code)
            {
                Box(0x373969, -.456f, .528f, -.084f, .115f, .609f, .024f, 0, true);
                int[] syntax = { Mint, Gold, Violet, Rose, 0xB5CDFB };
                for (int i = 0; i < 9; i++)
                {
                    float length = .183f + (i * 3 % 7) * .067f;
                    Box(syntax[i % 5], -.354f + (i % 3) * .077f + length / 2,
                        .778f - i * .063f, -.084f, length, .026f, .022f, 0, true);
                }
                return;
            }
            Group(.125f, .596f, -.083f, 0, 90);
            Disc(0xFFD486, 0, 0, 0, .132f, .019f, -1, true);
            End();
            for (int i = 0; i < 12; i++)
            {
                float h = .13f + Mathf.Abs(Mathf.Sin(i * .533f)) * .147f;
                Box(InkBlue, -.377f + i * .068f, .213f + h / 2, -.102f, .073f, h, .029f, 0, true);
            }
        }

        void Equipment(int id, float x)
        {
            Group(x, 0, -2.23f);
            // Brass inlays mark unlocked positions before equipment purchase.
            Box(0x764B39, 0, .014f, 0, 1.27f, .028f, 1.23f, .013f);
            Box(id < 0 ? 0xD9AC7B : accent, 0, .037f, 0, 1.209f, .022f, 1.17f, .01f);
            Box(id < 0 ? 0xAC724B : Metal, 0, .05f, 0, 1.135f, .012f, 1.10f);
            Group(0, .061f, 0, -41);
            if (id == 0)
            {
                Box(Violet, 0, .612f, .068f, .819f, 1.215f, .591f, .062f);
                Box(Ink, 0, .46f, -.225f, .636f, .641f, .052f);
                Box(accent, 0, .672f, -.26f, .153f, .078f, .014f, 0, true);
                Box(Metal, 0, .941f, -.292f, .844f, .139f, .377f, .044f);
                Disc(Rose, -.218f, 1.071f, -.29f, .052f, .166f);
                for (int i = 0; i < 3; i++)
                    Disc(i == 0 ? Mint : Gold, .028f + i * .099f, 1.033f, -.291f, .038f, .06f);
                Group(0, 1.299f, .015f, 0, 9);
                Box(Ink, 0, 0, 0, .788f, .575f, .461f, .052f);
                Box(0x292560, 0, 0, -.251f, .684f, .454f, .04f, 0, true);
                for (int i = 0; i < 4; i++)
                    Box(i == 0 ? Gold : Mint, -.232f + i * .144f, .074f, -.278f, .083f, .082f, .02f, 0, true);
                Box(Paper, -.088f, -.124f, -.278f, .151f, .047f, .02f, 0, true);
                End();
                Box(Violet, 0, 1.623f, .019f, .845f, .218f, .664f, .045f);
                Box(accent, 0, 1.63f, -.328f, .701f, .106f, .043f, .012f, true);
                Box(InkBlue, 0, .337f, -.267f, .317f, .224f, .036f, .017f);
                Box(Metal, 0, .32f, -.287f, .26f, .132f, .022f);
                for (int i = -1; i <= 1; i += 2)
                    Box(Rose, i * .065f, .33f, -.304f, .04f, .084f, .022f, 0, true);
            }
            else if (id == 1)
            {
                for (int i = 0; i < 3; i++)
                {
                    Group(0, .961f, 0, 120 * i, 26);
                    Box(Metal, 0, -.52f, 0, .054f, 1.06f, .062f);
                    End();
                }
                Box(Ink, 0, 1.156f, 0, .444f, .274f, .219f, .041f);
                Box(Steel, .104f, 1.316f, 0, .149f, .077f, .133f, .022f);
                Group(0, 1.15f, -.126f, 0, -90);
                Disc(Steel, 0, .077f, 0, .116f, .202f);
                Disc(Violet, 0, .187f, 0, .094f, .039f, -1, true);
                for (int i = 0; i < 24; i++)
                {
                    Group(0, -.109f, 0, 15 * i);
                    Box(0xFFF1BC, .399f, 0, 0, .051f, .052f, .111f, .009f, true);
                    End();
                }
                End();
            }
            else if (id == 2)
            {
                Box(Ink, 0, .651f, 0, .832f, 1.296f, .713f, .046f);
                for (int i = 0; i < 6; i++)
                {
                    float y = .155f + i * .196f;
                    Box(Steel, 0, y, -.368f, .72f, .173f, .041f, .017f);
                    Box(Metal, -.063f, y, -.398f, .472f, .104f, .033f);
                    Box(i == 1 ? Gold : Mint, .258f, y, -.396f, .059f, .056f, .038f, 0, true);
                }
                Box(Mint, 0, 1.30f, 0, .547f, .021f, .046f, 0, true);
            }
            End();
            End();
        }
    }
}
