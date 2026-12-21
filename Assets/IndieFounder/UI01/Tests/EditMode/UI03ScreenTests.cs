// Unity-only EditMode tests for UI-03 windows. Not compiled by the DotnetHarness.
using System.Linq;
using NUnit.Framework;
using UnityEngine.UIElements;
using IndieFounder.UI01.Demo;

namespace IndieFounder.UI01.Tests
{
    public class UI03ScreenTests
    {
        [Test]
        public void Talent_TeamCountMatchesHud_AndHireDisabledWhenFull()
        {
            var w = new DemoWallet(); var talent = new DemoTalentService(w, new DemoBank(w));
            Assert.That(w.Hud.Read().TeamCount, Is.EqualTo(talent.Employees.Count));
            w.TeamCapacity = talent.Employees.Count;   // full
            var win = new IFTalentWindow(talent);
            var hires = win.Query<IFButton>().ToList().Where(b => b.name.StartsWith("hire-")).ToList();
            Assert.That(hires, Is.Not.Empty);
            Assert.That(hires.All(b => !b.Interactable));
            Assert.That(win.Query<Label>().ToList().Any(l => l.text.StartsWith("Team is full")));
        }

        [Test]
        public void Talent_HireSpendsCashAndUpdatesHudTeam()
        {
            var w = new DemoWallet(); var talent = new DemoTalentService(w, new DemoBank(w));
            long cash = w.Cash; int team = w.Team;
            Assert.That(talent.Hire("mert"), Is.Null);
            Assert.That(w.Cash, Is.EqualTo(cash - 2500));
            Assert.That(w.Hud.Read().TeamCount, Is.EqualTo(team + 1));
        }

        [Test]
        public void Inbox_OpeningMarksReadAndBadgeFollows()
        {
            var hud = new IFMainHud(); var inbox = new DemoInbox();
            hud.RegisterApp(FounderApp.Inbox, () => new IFInboxWindow(inbox));
            hud.BindInboxBadge(inbox);
            Assert.That(hud.Navigation.Get(FounderApp.Inbox).Badge, Is.EqualTo(2));
            var win = new IFInboxWindow(inbox);
            win.Open("m3");
            Assert.That(hud.Navigation.Get(FounderApp.Inbox).Badge, Is.EqualTo(1));
            Assert.That(hud.Dock.Tiles[FounderApp.Inbox].Badge.Count, Is.EqualTo(1));
        }

        [Test]
        public void Bank_ShowsSummaryFromLedger()
        {
            var w = new DemoWallet(); var bank = new DemoBank(w);
            var win = new IFBankWindow(bank);
            var texts = win.Query<Label>().ToList().Select(l => l.text).ToList();
            Assert.That(texts, Does.Contain(Ledger.Summarize(bank.Entries).NetText));
            Assert.That(texts, Does.Contain(HudFormat.Cash(w.Cash)));
        }

        [Test]
        public void SettingsGear_OpensSettingsWindow_NotInDock()
        {
            var hud = new IFMainHud();
            hud.RegisterApp(FounderApp.Settings, () => new IFSettingsWindow());
            Assert.That(hud.Dock.Tiles.ContainsKey(FounderApp.Settings), Is.False);
            hud.Navigation.Toggle(FounderApp.Settings);
            Assert.That(hud.WindowLayer.Q<IFSettingsWindow>(), Is.Not.Null);
        }

        [Test]
        public void MainMenu_NewCompanyIsPrimary_ContinueHasNoDayCounter()
        {
            var root = new VisualElement();
            var menu = UI03MainMenuDemo.Build(root);
            Assert.That(menu.NewCompanyButton.Variant, Is.EqualTo(ButtonVariant.Primary));
            Assert.That(menu.SettingsButton.Variant, Is.EqualTo(ButtonVariant.Tertiary));
            var texts = menu.Query<Label>().ToList().Select(l => l.text);
            Assert.That(RemovedHudPolicy.FindViolations(texts), Is.Empty);
            Assert.That(texts, Does.Contain("Lv. 3 · $12,500"));
            Assert.That(texts, Does.Contain("Try sample career"));
            menu.SetSave(new SaveSummary("Indie", 7500, 4));
            Assert.That(menu.Query<Label>().ToList().Select(l => l.text), Does.Contain("Continue"));
        }
    }
}
