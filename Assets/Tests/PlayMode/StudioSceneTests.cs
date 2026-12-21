using System.Collections;
using System.Linq;
using IndieFounder.UI01;
using IndieFounder.UI01.Demo;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Mighthawk.IndieFounder.Tests
{
    public class StudioSceneTests
    {
        [UnityTest]
        public IEnumerator OfficeSurvivesMenuToHudAndFitsLandscapeCamera()
        {
            // A disposable host keeps this test out of the PlayerPrefs career slot.
            var existing = Camera.main;
            var host = new GameObject("Test studio");
            var camera = existing;
            if (camera == null)
            {
                var go = new GameObject("Test camera") { tag = "MainCamera" };
                camera = go.AddComponent<Camera>();
            }
            var originalAspect = camera.aspect;
            var originalPosition = camera.transform.position;
            var originalOrtho = camera.orthographic;
            try
            {
                var room = IFOfficeView.Mount(host);
                Assert.IsNotNull(room, "Check the MainCamera tag and the default lit shader.");
                room.SetMenuPreview(true);
                room.Refresh(0, 0, 3, null);
                yield return null;
                AssertOffice(host, camera);

                var hud = UI02DemoScreen.Build(new VisualElement(), host);
                Assert.AreSame(room, host.GetComponent<IFOfficeView>());
                Assert.AreEqual(OpenResult.Opened, hud.Navigation.Open(FounderApp.Office));
                Assert.AreEqual(OpenResult.Opened, hud.Navigation.Open(FounderApp.Research));
                foreach (var aspect in new[] { 1920f / 1080, 2532f / 1170 })
                {
                    camera.aspect = aspect;
                    room.Refresh(1, 2, 5, new[] { 0, 1, 2 });
                    yield return null;
                    AssertOffice(host, camera);
                }
                room.enabled = false;
                Assert.AreEqual(originalOrtho, camera.orthographic);
                Assert.AreEqual(originalPosition, camera.transform.position);
            }
            finally
            {
                Object.Destroy(host);
                if (existing == null) Object.Destroy(camera.gameObject);
                else camera.aspect = originalAspect;
            }
        }

        static void AssertOffice(GameObject host, Camera camera)
        {
            Assert.IsTrue(camera.orthographic);
            var renderers = host.GetComponentsInChildren<MeshRenderer>();
            Assert.AreEqual(2, renderers.Length);
            var planes = GeometryUtility.CalculateFrustumPlanes(camera);
            foreach (var renderer in renderers)
            {
                Assert.IsTrue(renderer.enabled && renderer.sharedMaterial.shader.isSupported);
                Assert.IsTrue(GeometryUtility.TestPlanesAABB(planes, renderer.bounds));
                var mesh = renderer.GetComponent<MeshFilter>().sharedMesh;
                Assert.Greater(mesh.vertexCount, 100);
                Assert.IsTrue(mesh.vertices.All(v =>
                {
                    var p = camera.WorldToViewportPoint(renderer.transform.TransformPoint(v));
                    return p.z > 0 && p.x >= 0 && p.x <= 1 && p.y >= 0 && p.y <= 1;
                }), "Part of the office was outside the camera.");
            }
        }
    }
}
