// UI-01 EditMode tests for engine-independent logic. Runs in Unity Test Runner and in the
// DotnetHarness (dotnet test) so they can be checked without the editor.
using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace IndieFounder.UI01.Tests
{
    public class ContrastTests
    {
        // §7 table: the brief's ratios, rounded to 2 decimals.
        [TestCase(ColorTokens.PrimaryCta, ColorTokens.Background, 10.74)]
        [TestCase(ColorTokens.BrandPurple, ColorTokens.White, 4.86)]
        [TestCase(ColorTokens.Neutral, ColorTokens.White, 10.35)]
        [TestCase(ColorTokens.Success, ColorTokens.Background, 5.81)]
        [TestCase(ColorTokens.Warning, ColorTokens.Background, 8.91)]
        [TestCase(ColorTokens.Danger, ColorTokens.White, 6.47)]
        [TestCase(ColorTokens.Gold, ColorTokens.Background, 12.49)]
        public void SpecifiedPairs_MatchBriefAndPassAA(string bg, string fg, double expected)
        {
            double r = ColorMath.Contrast(bg, fg);
            Assert.That(r, Is.EqualTo(expected).Within(0.01));
            Assert.That(r, Is.GreaterThanOrEqualTo(ColorMath.AaNormal));
        }

        [Test]
        public void EveryButtonVariant_TextPassesAA()
        {
            foreach (var v in ButtonStyles.AllVariants)
            {
                var p = ButtonStyles.For(v);
                Assert.That(ColorMath.Contrast(p.Background, p.Text), Is.GreaterThanOrEqualTo(4.5), v.ToString());
            }
        }

        [Test]
        public void DisabledButton_TextSecondaryOnSurfaceSecondary_PassesAA()
        {
            Assert.That(ColorMath.Contrast(ColorTokens.TextSecondary, ColorTokens.SurfaceSecondary), Is.GreaterThanOrEqualTo(4.5));
        }

        [Test]
        public void WhiteOnOldGreenAndLightRed_Fails_SoItIsNotUsed()
        {
            Assert.That(ColorMath.Contrast(ColorTokens.Success, ColorTokens.White), Is.LessThan(4.5));
            Assert.That(ColorMath.Contrast(ColorTokens.ErrorIndicator, ColorTokens.White), Is.LessThan(4.5));
            Assert.That(ButtonStyles.For(ButtonVariant.Success).Text, Is.EqualTo(ColorTokens.Background));
        }

        [Test]
        public void TextOnTranslucentGlass_OverBrightestBackdrop_PassesAA()
        {
            // Glass panels are rgba(42,51,82,0.82). Worst case backdrop for light text = the warm lamp highlight
            // in the office art, approximated by the CTA orange.
            var glass = Rgba.FromHex(ColorTokens.Glass).WithAlpha(0.82f);
            foreach (var backdrop in new[] { ColorTokens.Background, ColorTokens.PrimaryCta, "#FFFFFF" })
            {
                var eff = ColorMath.Over(glass, Rgba.FromHex(backdrop));
                Assert.That(ColorMath.Contrast(Rgba.FromHex(ColorTokens.TextPrimary), eff), Is.GreaterThanOrEqualTo(4.5), "primary on glass over " + backdrop);
                Assert.That(ColorMath.Contrast(Rgba.FromHex(ColorTokens.TextSecondary), eff), Is.GreaterThanOrEqualTo(4.5), "secondary on glass over " + backdrop);
            }
        }

        [Test]
        public void HexParsing_RoundTripsAndRejectsGarbage()
        {
            Assert.That(Rgba.FromHex("#6C5CE7").ToHex(), Is.EqualTo("#6C5CE7"));
            Assert.Throws<ArgumentException>(() => Rgba.FromHex("#12"));
        }
    }

    public class DesignTokenTests
    {
        static string FindRepoFile(string rel)
        {
            var dir = new DirectoryInfo(Directory.GetCurrentDirectory());
            while (dir != null)
            {
                var p = Path.Combine(dir.FullName, rel);
                if (File.Exists(p)) return p;
                dir = dir.Parent;
            }
            Assert.Fail("not found: " + rel);
            return null;
        }

        [Test]
        public void XpTrackAndShopStars_UseContrastingTokens()
        {
            var theme = File.ReadAllText(FindRepoFile("Assets/IndieFounder/UI01/Resources/UI01/IFTheme.uss"));
            var screens = File.ReadAllText(FindRepoFile("Assets/IndieFounder/UI01/Resources/UI01/IFScreens.uss"));
            Assert.That(theme, Does.Match(@"\.if-progress--xp\s*\{[^}]*background-color:\s*var\(--if-color-surface\)"));
            Assert.That(theme, Does.Match(@"\.if-progress--xp\s+\.if-progress__fill\s*\{[^}]*background-color:\s*var\(--if-color-brand-purple\)"));
            Assert.That(ColorMath.Contrast(ColorTokens.BrandPurple, ColorTokens.Surface), Is.GreaterThanOrEqualTo(3.0));
            Assert.That(screens, Does.Match(@"\.if-shop-card__stars\s*\{[^}]*color:\s*var\(--if-color-gold\)"));
            Assert.That(screens, Does.Not.Contain(".if-shop-card__stars.if-tier-3"));
            Assert.That(ColorMath.Contrast(ColorTokens.Gold, ColorTokens.Panel), Is.GreaterThanOrEqualTo(4.5));
        }

        [Test]
        public void UssVariables_MatchCSharpTokens()
        {
            var uss = File.ReadAllText(FindRepoFile("Assets/IndieFounder/UI01/Resources/UI01/IFTheme.uss"));
            foreach (var (name, hex) in ColorTokens.All)
            {
                var m = Regex.Match(uss, @"--if-color-" + Regex.Escape(name) + @":\s*(#[0-9A-Fa-f]{6})\s*;");
                Assert.That(m.Success, "missing --if-color-" + name);
                Assert.That(m.Groups[1].Value.ToUpperInvariant(), Is.EqualTo(hex), name);
            }
        }

        [Test]
        public void Uss_HasNoRawHexOutsideRoot()
        {
            var uss = File.ReadAllText(FindRepoFile("Assets/IndieFounder/UI01/Resources/UI01/IFTheme.uss"));
            uss = Regex.Replace(uss, @"/\*.*?\*/", "", RegexOptions.Singleline);
            int rootEnd = uss.IndexOf('}', uss.IndexOf(":root", StringComparison.Ordinal));
            var rest = uss.Substring(rootEnd + 1);
            var raw = Regex.Matches(rest, @"#[0-9A-Fa-f]{6}\b").Cast<Match>().Select(m => m.Value).ToList();
            Assert.That(raw, Is.Empty, "components must use var(--if-color-*)");
        }

        [Test]
        public void ScreensUss_UsesOnlyThemeVariables()
        {
            var uss = Regex.Replace(File.ReadAllText(FindRepoFile("Assets/IndieFounder/UI01/Resources/UI01/IFScreens.uss")), @"/\*.*?\*/", "", RegexOptions.Singleline);
            Assert.That(Regex.IsMatch(uss, @"#[0-9A-Fa-f]{3,8}\b|rgba?\("), Is.False, "no raw colours in screens");
            var theme = File.ReadAllText(FindRepoFile("Assets/IndieFounder/UI01/Resources/UI01/IFTheme.uss"));
            foreach (Match m in Regex.Matches(uss, @"var\((--if-[a-z0-9-]+)\)"))
                Assert.That(theme.Contains(m.Groups[1].Value + ":"), m.Groups[1].Value + " is not defined in IFTheme.uss");
        }

        [Test]
        public void TypographyAndShape_MatchSpec()
        {
            Assert.That(TypographyTokens.All.Select(t => t.Size), Is.EqualTo(new[] { 48, 36, 28, 22, 20, 18, 24 }));
            Assert.That(TypographyTokens.ResourceNumber.Mono, Is.True);
            Assert.That(ShapeTokens.Spacing, Is.EqualTo(new[] { 4, 8, 12, 16, 20, 24, 32, 40 }));
            Assert.That(ShapeTokens.MinTouchTarget, Is.EqualTo(48));
        }
    }

    public class ResourceFormatTests
    {
        [TestCase(12500, "$12,500")]
        [TestCase(0, "$0")]
        [TestCase(-300, "-$300")]
        [TestCase(999999, "$999,999")]
        [TestCase(1250000, "$1.25M")]
        [TestCase(1259999, "$1.25M")]   // truncates, never shows more than owned
        [TestCase(12500000, "$12.5M")]
        [TestCase(3400000000, "$3.4B")]
        [TestCase(1_129_999L, "$1.12M")]
        [TestCase(1_130_000L, "$1.13M")]
        [TestCase(2_010_000_000L, "$2.01B")]
        [TestCase(long.MinValue, "-$9223372036B")]
        [TestCase(long.MaxValue, "$9223372036B")]
        public void Cash(long v, string expected) => Assert.That(HudFormat.Cash(v), Is.EqualTo(expected));

        [Test]
        public void SignedAmounts_HandleLowestLongAndZero()
        {
            Assert.That(UiFormat.Signed(long.MinValue), Is.EqualTo("-9,223,372,036,854,775,808"));
            Assert.That(UiFormat.SignedCash(long.MinValue), Is.EqualTo("-$9,223,372,036,854,775,808"));
            Assert.That(UiFormat.SignedCash(0), Is.EqualTo("$0"));
            Assert.That(UiFormat.Signed(0), Is.EqualTo("0"));
        }

        [Test]
        public void Fans_FormatsAndHandlesMissingSystem()
        {
            Assert.That(HudFormat.Fans(14320), Is.EqualTo("14,320"));
            Assert.That(HudFormat.Fans(null), Is.EqualTo(HudFormat.Unavailable));
        }

        [TestCase(-5, 0)]
        [TestCase(0, 0)]
        [TestCase(72, 72)]
        [TestCase(100, 100)]
        [TestCase(140, 100)]
        public void Reputation_IsClampedTo0_100(int raw, int shown)
        {
            Assert.That(new ResourceSnapshot(0, raw, 0, 0, 1).Reputation, Is.EqualTo(shown));
            Assert.That(HudFormat.Reputation(raw), Is.EqualTo(shown.ToString()));
        }

        [Test]
        public void Team_ShowsCountOverCapacity_AndGuardsBadInput()
        {
            Assert.That(HudFormat.Team(3, 6), Is.EqualTo("3/6"));
            var s = new ResourceSnapshot(0, null, null, -1, 0);
            Assert.That(HudFormat.Format(HudResource.Team, s), Is.EqualTo("0/1"));
            Assert.That(HudFormat.AccessibleLabel(HudResource.Team, new ResourceSnapshot(0, 0, 0, 3, 6)), Is.EqualTo("Team 3 of 6"));
        }

        [Test]
        public void ReputationIsNotXp_AccessibleLabelSaysOf100()
        {
            Assert.That(HudFormat.AccessibleLabel(HudResource.Reputation, new ResourceSnapshot(0, 72, 0, 0, 1)), Is.EqualTo("Reputation 72 of 100"));
        }
    }

    public class HudPresenterTests
    {
        [Test]
        public void ExactlyFourResources_InSpecOrder()
        {
            Assert.That(HudPresenter.Order, Is.EqualTo(new[] { HudResource.Cash, HudResource.Reputation, HudResource.Fans, HudResource.Team }));
            Assert.That(Enum.GetValues(typeof(HudResource)).Length, Is.EqualTo(4));
        }

        [Test]
        public void FirstPush_ReportsAll_SamePush_ReportsNothing()
        {
            var p = new HudPresenter(); int events = 0; p.ResourceChanged += _ => events++;
            var s = new ResourceSnapshot(12500, 72, 14320, 3, 6);
            Assert.That(p.Push(s), Is.EqualTo(4));
            Assert.That(p.Push(s), Is.EqualTo(0));
            Assert.That(events, Is.EqualTo(4));
        }

        [Test]
        public void FirstSnapshotAndExtremeCashChanges_AreDetectable()
        {
            var p = new HudPresenter();
            Assert.That(p.HasSnapshot, Is.False);
            p.Push(new ResourceSnapshot(long.MinValue, null, null, 1, 1));
            Assert.That(p.HasSnapshot, Is.True);
            double delta = 0;
            p.ResourceChanged += c => delta = c.Delta;
            Assert.That(p.Push(new ResourceSnapshot(long.MaxValue, null, null, 1, 1)), Is.EqualTo(1));
            Assert.That(delta, Is.GreaterThan(0));
            Assert.That(p.Push(new ResourceSnapshot(long.MaxValue - 1, null, null, 1, 1)), Is.EqualTo(1));
            Assert.That(delta, Is.EqualTo(-1));
        }

        [Test]
        public void EconomyChange_ReachesHud_WithDelta_OnlyForChangedResource()
        {
            var p = new HudPresenter();
            p.Push(new ResourceSnapshot(12500, 72, 14320, 3, 6));
            var got = new System.Collections.Generic.List<ResourceChange>();
            p.ResourceChanged += got.Add;
            p.Push(new ResourceSnapshot(4000, 72, 14320, 3, 6)); // bought a desk
            Assert.That(got.Count, Is.EqualTo(1));
            Assert.That(got[0].Resource, Is.EqualTo(HudResource.Cash));
            Assert.That(got[0].Text, Is.EqualTo("$4,000"));
            Assert.That(got[0].Delta, Is.EqualTo(-8500));
        }

        [Test]
        public void TeamCapacityChange_IsReported()
        {
            var p = new HudPresenter(); p.Push(new ResourceSnapshot(0, 0, 0, 3, 6));
            ResourceChange? c = null; p.ResourceChanged += x => c = x;
            p.Push(new ResourceSnapshot(0, 0, 0, 3, 8));
            Assert.That(c.HasValue && c.Value.Resource == HudResource.Team && c.Value.Text == "3/8");
        }

        [Test]
        public void Listeners_SeeNewSnapshotAsCurrent()
        {
            var p = new HudPresenter(); p.Push(new ResourceSnapshot(0, 0, 0, 5, 6));
            int seenTeam = -1; p.ResourceChanged += _ => seenTeam = p.Current.TeamCount;
            p.Push(new ResourceSnapshot(0, 0, 0, 6, 6));
            Assert.That(seenTeam, Is.EqualTo(6));
        }

        [Test]
        public void MissingFansSystem_IsReportedUnavailable_NotZero()
        {
            var p = new HudPresenter(); ResourceChange fans = default;
            p.ResourceChanged += x => { if (x.Resource == HudResource.Fans) fans = x; };
            p.Push(new ResourceSnapshot(100, null, null, 1, 1));
            Assert.That(fans.Available, Is.False);
            Assert.That(fans.Text, Is.EqualTo("—"));
        }
    }

    public class RemovedHudPolicyTests
    {
        [Test]
        public void FlagsEnergyMoodAndDayCounter()
        {
            var bad = RemovedHudPolicy.FindViolations(new[] { "EnergyBar", "mood-icon", "Day 12", "Gün 4", "day-counter", "CashChip", "Dock", "Today", "Daily goal" });
            Assert.That(bad, Is.EquivalentTo(new[] { "EnergyBar", "mood-icon", "Day 12", "Gün 4", "day-counter" }));
        }

        [Test]
        public void HudResourceSet_HasNoEnergyOrMood()
        {
            var names = Enum.GetNames(typeof(HudResource));
            Assert.That(RemovedHudPolicy.FindViolations(names), Is.Empty);
        }
    }

    public class NavigationTests
    {
        [Test]
        public void OpeningApp_SelectsIt_AndOnlyOneWindowIsOpen()
        {
            var n = FounderNavigation.CreateDefault();
            Assert.That(n.Open(FounderApp.Shop), Is.EqualTo(OpenResult.Opened));
            Assert.That(n.IsSelected(FounderApp.Shop));
            n.Open(FounderApp.Office);
            Assert.That(n.OpenApp, Is.EqualTo(FounderApp.Office));
            Assert.That(n.IsSelected(FounderApp.Shop), Is.False);
        }

        [Test]
        public void Toggle_ClosesOpenApp()
        {
            var n = FounderNavigation.CreateDefault();
            n.Toggle(FounderApp.Bank);
            Assert.That(n.Toggle(FounderApp.Bank), Is.EqualTo(OpenResult.Closed));
            Assert.That(n.OpenApp, Is.Null);
        }

        [Test]
        public void LockedAndComingSoon_DoNotOpen_AndLockingClosesOpenApp()
        {
            var n = FounderNavigation.CreateDefault();
            n.SetAvailability(FounderApp.Research, AppAvailability.ComingSoon);
            n.SetAvailability(FounderApp.Company, AppAvailability.Locked, "Lv. 5");
            Assert.That(n.Open(FounderApp.Research), Is.EqualTo(OpenResult.ComingSoon));
            Assert.That(n.Open(FounderApp.Company), Is.EqualTo(OpenResult.Locked));
            n.Open(FounderApp.Inbox);
            n.SetAvailability(FounderApp.Inbox, AppAvailability.Locked);
            Assert.That(n.OpenApp, Is.Null);
        }

        [Test]
        public void Dock_HasEightAppsWithLabels_SettingsSeparate()
        {
            var dock = FounderNavigation.CreateDefault().DockApps.ToList();
            Assert.That(dock.Select(d => d.Label), Is.EqualTo(new[] { "Studio IDE", "Talent", "Office", "Shop", "Research", "Bank", "Inbox", "Company" }));
            Assert.That(dock.All(d => !string.IsNullOrEmpty(d.IconKey)));
        }
    }

    public class ButtonStateTests
    {
        [Test]
        public void DisabledLockedLoading_AreNotInteractable()
        {
            Assert.That(ButtonStyles.IsInteractable(ControlState.Default));
            Assert.That(ButtonStyles.IsInteractable(ControlState.Hover | ControlState.Focused));
            Assert.That(ButtonStyles.IsInteractable(ControlState.Disabled), Is.False);
            Assert.That(ButtonStyles.IsInteractable(ControlState.Locked), Is.False);
            Assert.That(ButtonStyles.IsInteractable(ControlState.Loading), Is.False);
        }

        [Test]
        public void PrimaryIsOrange_SecondaryIsPurple_TertiaryIsNeutral()
        {
            Assert.That(ButtonStyles.For(ButtonVariant.Primary).Background, Is.EqualTo("#FFB347"));
            Assert.That(ButtonStyles.For(ButtonVariant.Secondary).Background, Is.EqualTo("#6C5CE7"));
            Assert.That(ButtonStyles.For(ButtonVariant.Tertiary).Background, Is.EqualTo("#334155"));
        }

        [Test]
        public void EveryState_HasAUssClass()
        {
            foreach (var s in ButtonStyles.SingleStates) Assert.That(ButtonStyles.StateClass(s), Is.Not.Null, s.ToString());
        }
    }

    public class SafeAreaTests
    {
        [Test]
        public void IPhone11Landscape_NotchOnLeft()
        {
            // 1792x828, notch side inset 88 px, home indicator 42 px (iOS reports these for landscape-left).
            var i = SafeAreaMath.Compute(1792, 828, 88, 42, 1792 - 176, 828 - 42);
            Assert.That(i.Left, Is.EqualTo(88)); Assert.That(i.Right, Is.EqualTo(88));
            Assert.That(i.Bottom, Is.EqualTo(42)); Assert.That(i.Top, Is.EqualTo(0));
        }

        [Test]
        public void Pc_FullScreen_NoInsets_AndScaleConvertsToPanelUnits()
        {
            var i = SafeAreaMath.Compute(1920, 1080, 0, 0, 1920, 1080);
            Assert.That(i.Left + i.Right + i.Top + i.Bottom, Is.EqualTo(0));
            var j = SafeAreaMath.Compute(2532, 1170, 132, 63, 2532 - 264, 1170 - 63, 2f);
            Assert.That(j.Left, Is.EqualTo(66)); Assert.That(j.Bottom, Is.EqualTo(31.5f));
        }

        [Test]
        public void ScaleWithScreenSize_PcUsesUnityToolkitLinearMatch()
        {
            float w = 1920f / 2532, h = 1080f / 1170;
            Assert.That(SafeAreaMath.ScaleWithScreenSize(1920, 1080, 2532, 1170, 0.5f), Is.EqualTo((w + h) / 2).Within(1e-6));
            Assert.That(SafeAreaMath.ScaleWithScreenSize(1920, 1080, 2532, 1170, -1), Is.EqualTo(w).Within(1e-6));
            Assert.That(SafeAreaMath.ScaleWithScreenSize(1920, 1080, 2532, 1170, 2), Is.EqualTo(h).Within(1e-6));
            Assert.That(SafeAreaMath.ScaleWithScreenSize(1920, 1080, 0, 0, 0.5f), Is.EqualTo(1f));
        }

        [Test]
        public void ScaleWithScreenSize_AtReference_IsOne()
        {
            Assert.That(SafeAreaMath.ScaleWithScreenSize(2532, 1170, 2532, 1170, 0.5f), Is.EqualTo(1f).Within(1e-5));
            Assert.That(SafeAreaMath.ScaleWithScreenSize(1266, 585, 2532, 1170, 0.5f), Is.EqualTo(0.5f).Within(1e-5));
        }
    }
}
