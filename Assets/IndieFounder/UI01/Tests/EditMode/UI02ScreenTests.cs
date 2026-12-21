// Unity-only EditMode tests for UI-02 screens (need UnityEngine.UIElements). Not compiled by the DotnetHarness.
using System.Linq;
using NUnit.Framework;
using UnityEngine.UIElements;
using IndieFounder.UI01.Demo;

namespace IndieFounder.UI01.Tests
{
    public class UI02ScreenTests
    {
        [Test]
        public void MainHud_HasFourResourcesAndNoEnergyMoodDay()
        {
            var root = new VisualElement();
            var hud = UI02DemoScreen.Build(root);
            Assert.That(hud.ResourceBar.Query<IFResourceChip>().ToList().Count, Is.EqualTo(4));
            var texts = root.Query<VisualElement>().ToList().Select(e => e.name).Concat(root.Query<TextElement>().ToList().Select(t => t.text));
            Assert.That(RemovedHudPolicy.FindViolations(texts), Is.Empty);
            Assert.That(hud.Dock.Query<Label>().ToList().Any(l => l.text.Contains("$")), Is.False, "Cash must not repeat in the dock");
        }

        [Test]
        public void CareerHudRegistersOfficeAndResearchAndBuildsTheirLivePanels()
        {
            var hud = UI02DemoScreen.Build(new VisualElement());
            Assert.AreEqual(OpenResult.Opened, hud.Navigation.Open(FounderApp.Office));
            Assert.IsNotNull(hud.WindowLayer.Q("station-camera"));
            Assert.IsNotNull(hud.WindowLayer.Q("station-server"));
            Assert.AreEqual(OpenResult.Opened, hud.Navigation.Open(FounderApp.Research));
            Assert.IsNotNull(hud.WindowLayer.Q("tech-global"));
            Assert.AreEqual(2, hud.WindowLayer.Query<IFWorkshopWindow>().ToList().Count);
            Assert.AreEqual(OpenResult.Opened, hud.Navigation.Open(FounderApp.Office));
            Assert.AreEqual(2, hud.WindowLayer.Query<IFWorkshopWindow>().ToList().Count);
            Assert.That(hud.Dock.Query<IFVectorIcon>().ToList().Count, Is.EqualTo(8));
        }

        [Test]
        public void NewResearchPointsEnableTheFirstBranchWhenReopened()
        {
            var session = new DemoSession(resumeExample: true, career: true);
            var research = new IFWorkshopWindow(session, new IFMainHud(), true);
            research.Rebuild();
            Assert.IsFalse(research.Q("tech-ci").Q<IFButton>().Interactable);
            Assert.IsTrue(session.Tick(30));
            Assert.IsTrue(session.Publish().HasValue);
            research.Rebuild();
            Assert.IsTrue(research.Q("tech-ci").Q<IFButton>().Interactable);
            Assert.IsFalse(research.Q("tech-qa").Q<IFButton>().Interactable);
        }

        [Test]
        public void UnregisteredApps_AreComingSoon_RegisteredOpenLazily()
        {
            var hud = new IFMainHud();
            Assert.That(hud.Navigation.Get(FounderApp.Research).Availability, Is.EqualTo(AppAvailability.ComingSoon));
            int built = 0;
            hud.RegisterApp(FounderApp.Bank, () => { built++; return new IFWindow("Bank", ""); });
            Assert.That(built, Is.EqualTo(0));
            hud.Navigation.Open(FounderApp.Bank); hud.Navigation.Close(); hud.Navigation.Open(FounderApp.Bank);
            Assert.That(built, Is.EqualTo(1), "window is built once and reused");
            Assert.That(hud.WindowLayer.childCount, Is.EqualTo(1));
        }

        [Test]
        public void Planner_StartDisabledUntilValid_ThenStartsAndSpendsBudget()
        {
            var w = new DemoWallet(); var svc = new DemoStudioIdeService(w);
            var win = new IFStudioIdeWindow(svc);
            Assert.That(win.CurrentIssue, Is.EqualTo(PlanIssue.NameMissing));
            Assert.That(win.StartButton.Interactable, Is.False);
            win.SetName("Cyber Workshop");   // TextField.value only dispatches ChangeEvent on a live panel
            Assert.That(win.CurrentIssue, Is.EqualTo(PlanIssue.None));
            Assert.That(win.StartButton.Interactable, Is.True);
            long before = w.Cash; long budget = win.Draft.Budget;
            Assert.That(svc.StartDevelopment(win.Draft), Is.Null);
            Assert.That(w.Cash, Is.EqualTo(before - budget));
        }

        [Test]
        public void Shop_TierFilterAndAvailabilityStates()
        {
            var w = new DemoWallet { Cash = 5000, Level = 7 }; var shop = new IFShopWindow(new DemoShopService(w));
            shop.SetFilter("Desks", ItemTier.Premium, ShopSort.Recommended);
            Assert.That(shop.VisibleCards.Select(c => c.Item.Id), Is.EqualTo(new[] { "pro-station", "exec" }));
            Assert.That(shop.VisibleCards[0].ClassListContains("is-unaffordable"));
            Assert.That(shop.VisibleCards[1].ClassListContains("is-locked"));
            Assert.That(shop.BuyButton.Interactable, Is.False);
            shop.SetFilter("Desks", ItemTier.Basic, ShopSort.Recommended);
            Assert.That(shop.BuyButton.Interactable, Is.True);
            Assert.That(shop.BuyButton.text, Does.StartWith("Buy for $"));
        }

        [Test]
        public void ReleaseModal_ShowsResultNumbers()
        {
            var m = new IFReleaseModal();
            m.Set(new ReleaseResult("Pixel Valley", 8.6f, 5240, 20960, 3420, 66, 78));
            var texts = m.Query<Label>().ToList().Select(l => l.text).ToList();
            CollectionAssert.IsSubsetOf(new[] { "Pixel Valley", "8.6 / 10", "5,240 copies", "$20,960", "+3,420", "+12 (66 → 78)" }, texts);
            Assert.That(m.ContinueButton.Variant, Is.EqualTo(ButtonVariant.Primary));
        }
    }
}
