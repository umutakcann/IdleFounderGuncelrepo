// Unity-only EditMode tests (need UnityEngine.UIElements). Not compiled by the DotnetHarness.
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;

namespace IndieFounder.UI01.Tests
{
    public class UI01ComponentTests
    {
        [Test]
        public void ResourceBar_HasExactlyFourChips_InOrder()
        {
            var bar = new IFResourceBar();
            var chips = bar.Query<IFResourceChip>().ToList();
            Assert.That(chips.Select(c => c.Resource), Is.EqualTo(HudPresenter.Order));
        }

        [Test]
        public void ResourceBar_ReflectsEconomyChanges()
        {
            var bar = new IFResourceBar(); var p = new HudPresenter(); bar.Bind(p);
            p.Push(new ResourceSnapshot(12500, 72, 14320, 3, 6));
            p.Push(new ResourceSnapshot(10500, 72, 14320, 4, 6));
            Assert.That(bar.Chips[HudResource.Cash].ValueText, Is.EqualTo("$10,500"));
            Assert.That(bar.Chips[HudResource.Team].ValueText, Is.EqualTo("4/6"));
            Assert.That(bar.Chips[HudResource.Reputation].ValueText, Is.EqualTo("72"));
        }

        [Test]
        public void ResourceBar_RebindsToExistingSnapshot_WithoutOldSourceUpdates()
        {
            var bar = new IFResourceBar();
            var old = new HudPresenter();
            old.Push(new ResourceSnapshot(10, 80, 3, 2, 2));
            bar.Bind(old);
            Assert.That(bar.Chips[HudResource.Team].ClassListContains("is-full"), Is.True);
            var current = new HudPresenter();
            current.Push(new ResourceSnapshot(50, null, 11, 1, 2));
            bar.Bind(current);
            old.Push(new ResourceSnapshot(100, 90, 4, 2, 2));
            Assert.That(bar.Chips[HudResource.Cash].ValueText, Is.EqualTo("$50"));
            Assert.That(bar.Chips[HudResource.Reputation].ValueText, Is.EqualTo("—"));
            Assert.That(bar.Chips[HudResource.Team].ClassListContains("is-full"), Is.False);
            Assert.That(bar.Chips[HudResource.Team].tooltip, Is.EqualTo("Team 1 of 2"));
            bar.Bind(null);
            current.Push(new ResourceSnapshot(60, 1, 1, 1, 2));
            Assert.That(bar.Chips.Values.All(c => c.ValueText == "—"), Is.True);
        }

        [Test]
        public void ResourceBar_ReducedMotionStopsCurrentAndFutureFlashes()
        {
            var bar = new IFResourceBar(); var p = new HudPresenter(); bar.Bind(p);
            var chip = bar.Chips[HudResource.Cash];
            p.Push(new ResourceSnapshot(10, 20, 30, 1, 2));
            p.Push(new ResourceSnapshot(20, 20, 30, 1, 2));
            Assert.That(chip.ClassListContains("is-up"), Is.True);
            bar.ReducedMotion = true;
            Assert.That(chip.ClassListContains("is-up"), Is.False);
            p.Push(new ResourceSnapshot(5, 20, 30, 1, 2));
            Assert.That(chip.ClassListContains("is-down"), Is.False);
            Assert.That(chip.ValueText, Is.EqualTo("$5"));
        }

        [Test]
        public void SafeArea_ResolvesTheCurrentViewAfterMenuToHudSwitch()
        {
            var root = new VisualElement();
            var menu = new IFMainMenu();
            root.Add(menu);
            Assert.That(IFSafeArea.ResolveContainer(root, "if-safe-area"), Is.SameAs(menu));
            root.Clear();
            root.Add(new IFMainHud());
            Assert.That(IFSafeArea.ResolveContainer(root, "if-safe-area").name, Is.EqualTo("if-safe-area"));
        }

        [Test]
        public void Gallery_ContainsNoEnergyMoodOrDayElements()
        {
            var root = new VisualElement();
            IFComponentGallery.Build(root);
            var names = root.Query<VisualElement>().ToList().Select(e => e.name)
                .Concat(root.Query<Label>().ToList().Select(l => l.text));
            Assert.That(RemovedHudPolicy.FindViolations(names), Is.Empty);
        }

        [Test]
        public void Gallery_ShowsCashOnlyInResourceBars()
        {
            var root = new VisualElement();
            IFComponentGallery.Build(root);
            var dock = root.Q<IFDock>();
            Assert.That(dock.Query<Label>().ToList().Any(l => l.text.Contains("$")), Is.False, "dock must not repeat Cash");
        }

        [Test]
        public void Dock_ToggleDoesNotRequireAListener_AndRebindingRetiresOldTiles()
        {
            var dock = new IFDock();
            var first = FounderNavigation.CreateDefault();
            dock.Bind(first);
            var old = dock.Tiles[FounderApp.Shop];
            old.Activate();
            Assert.That(first.OpenApp, Is.EqualTo(FounderApp.Shop));
            var second = FounderNavigation.CreateDefault();
            dock.Bind(second);
            old.Activate();
            Assert.That(first.OpenApp, Is.EqualTo(FounderApp.Shop));
            Assert.That(second.OpenApp, Is.Null);
            dock.Tiles[FounderApp.Shop].Activate();
            Assert.That(second.OpenApp, Is.EqualTo(FounderApp.Shop));
        }

        [Test]
        public void Dock_SelectedTileIsTheOpenApp()
        {
            var nav = FounderNavigation.CreateDefault(); var dock = new IFDock(); dock.Bind(nav);
            nav.Open(FounderApp.Shop);
            Assert.That(dock.Tiles[FounderApp.Shop].ClassListContains("is-selected"));
            Assert.That(dock.Tiles.Count(t => t.Value.ClassListContains("is-selected")), Is.EqualTo(1));
            nav.Open(FounderApp.Bank);
            Assert.That(dock.Tiles[FounderApp.Shop].ClassListContains("is-selected"), Is.False);
        }

        [Test]
        public void ButtonDisabledState_DisablesAndIsNotInteractable()
        {
            var b = new IFButton("Publish", ButtonVariant.Primary) { State = ControlState.Disabled };
            Assert.That(b.enabledSelf, Is.False);
            Assert.That(b.Interactable, Is.False);
            Assert.That(b.ClassListContains("is-disabled"));
            b.State = ControlState.Locked;
            Assert.That(b.enabledSelf, Is.True);
            Assert.That(b.Interactable, Is.False);
            Assert.That(b.text, Does.Contain("Locked"));
        }

        [Test]
        public void ThemeStylesheet_LoadsFromResources()
        {
            Assert.That(Resources.Load<StyleSheet>(IFTheme.ResourcePath), Is.Not.Null);
        }

        [Test]
        public void ProjectUxml_HasNoEnergyMoodOrDayCounterElements()
        {
            var files = Directory.Exists("Assets/IndieFounder") ? Directory.GetFiles("Assets/IndieFounder", "*.uxml", SearchOption.AllDirectories) : new string[0];
            var bad = files.SelectMany(f => RemovedHudPolicy.FindViolations(
                System.Text.RegularExpressions.Regex.Matches(File.ReadAllText(f), "(name|text)=\"([^\"]*)\"")
                    .Cast<System.Text.RegularExpressions.Match>().Select(m => m.Groups[2].Value)).Select(v => f + ": " + v)).ToList();
            Assert.That(bad, Is.Empty);
        }

        [Test]
        public void ToastHost_ReusesPooledElements()
        {
            var host = new IFToastHost { MaxVisible = 2 };
            var a = host.Show("a"); host.Show("b");
            var c = host.Show("c");            // over the limit: "a" is recycled and reused for "c"
            Assert.That(host.childCount, Is.EqualTo(2));
            Assert.That(c, Is.SameAs(a));
            Assert.That(host.PooledCount, Is.EqualTo(0));
        }
    }
}
