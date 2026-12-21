// DEMO ONLY. In-memory services that let the UI-02 demo scene run without the game. The numbers mirror the design
// references and are NOT game balance. Never register these in the real game scene.
using System.Collections.Generic;
using System.Linq;

namespace IndieFounder.UI01.Demo
{
    public sealed class DemoWallet
    {
        public long Cash = 12500; public int Reputation = 72; public long Fans = 14320; public int Team = 3, TeamCapacity = 6; public int Level = 7;
        public readonly DelegateHudSource Hud;
        public DemoWallet() { Hud = new DelegateHudSource(() => Cash, () => Reputation, () => Fans, () => Team, () => TeamCapacity); }
        public void Changed() => Hud.NotifyChanged();
    }

    public sealed class DemoStudioIdeService : IStudioIdeService
    {
        readonly DemoWallet _w;
        public DemoStudioIdeService(DemoWallet w) { _w = w; }
        public IReadOnlyList<Option> Genres { get; } = new[] { new Option("sim", "Simulation"), new Option("puzzle", "Puzzle"), new Option("rpg", "RPG", true, "Lv. 10") };
        public IReadOnlyList<Option> Topics { get; } = new[] { new Option("studio", "Gaming Studio"), new Option("farm", "Farming"), new Option("space", "Space") };
        public IReadOnlyList<Option> Platforms { get; } = new[] { new Option("pcm", "PC & Mobile"), new Option("pc", "PC"), new Option("mobile", "Mobile") };
        public IReadOnlyList<Option> Sizes { get; } = new[] { new Option("s", "Small"), new Option("m", "Medium"), new Option("l", "Large", true, "Lv. 8") };
        public long BudgetMin => 1000; public long BudgetMax => 10000; public long BudgetStep => 500;
        public long Cash => _w.Cash;
        public bool HasActiveProject { get; set; }
        public PlanEstimate? Estimate(GamePlanDraft d) => d.SizeId == null ? (PlanEstimate?)null
            : new PlanEstimate(d.SizeId == "s" ? 86400 : 259200, 6.5f + d.Budget / 5000f, 7.5f + d.Budget / 5000f);
        public string StartDevelopment(GamePlanDraft d) { _w.Cash -= d.Budget; HasActiveProject = true; _w.Changed(); return null; }
    }

    public sealed class DemoShopService : IShopService
    {
        readonly DemoWallet _w;
        readonly List<ShopItem> _items;
        public DemoShopService(DemoWallet w)
        {
            _w = w;
            int o = 0;
            ShopItem I(string id, string name, string cat, ItemTier t, long price, int lvl, string desc, params StatBonus[] b) =>
                new ShopItem { Id = id, Name = name, Category = cat, Tier = t, Price = price, RequiredLevel = lvl, Description = desc, SortOrder = o++, Bonuses = b.ToList() };
            _items = new List<ShopItem>
            {
                I("dev-desk", "Dev Desk", "Desks", ItemTier.Basic, 2000, 1, "A solid desk for daily work.", new StatBonus("Dev Speed", 5, true), new StatBonus("Comfort", 2, false)),
                I("studio-desk", "Studio Desk", "Desks", ItemTier.Good, 4500, 1, "Room for two monitors.", new StatBonus("Dev Speed", 10, true), new StatBonus("Comfort", 4, false)),
                I("pro-station", "Pro Dev Station", "Desks", ItemTier.Premium, 9000, 1, "A complete workstation for serious developers.", new StatBonus("Dev Speed", 20, true), new StatBonus("Focus", 10, false)),
                I("compact", "Compact Desk", "Desks", ItemTier.Basic, 1200, 1, "Small but practical.", new StatBonus("Dev Speed", 3, true), new StatBonus("Cost", -5, true)),
                I("exec", "Executive Desk", "Desks", ItemTier.Premium, 15000, 12, "For the CEO's corner.", new StatBonus("Dev Speed", 30, true), new StatBonus("Prestige", 15, false)),
                I("chair", "Gaming Chair", "Chairs", ItemTier.Good, 2400, 1, "Comfortable and ergonomic.", new StatBonus("Dev Speed", 10, true)),
                I("sofa", "Studio Sofa", "Sofas", ItemTier.Good, 1600, 1, "Rest, think, create.", new StatBonus("Team Morale", 8, true)),
                I("plant", "Office Plant", "Decorations", ItemTier.Basic, 300, 1, "A little green.", new StatBonus("Studio Appeal", 2, false)),
                I("arcade", "Arcade Machine", "Decorations", ItemTier.Premium, 6000, 5, "A classic for your studio.", new StatBonus("Studio Appeal", 12, false)),
            };
        }
        public IReadOnlyList<string> Categories { get; } = new[] { "Desks", "Chairs", "Sofas", "Decorations" };
        public IReadOnlyList<ShopItem> Items => _items;
        public long Cash => _w.Cash;
        public int Level => _w.Level;
        public string Buy(string id)
        {
            var it = _items.FirstOrDefault(i => i.Id == id);
            if (it == null) return "Item not found.";
            var a = ShopCatalog.Availability(it, _w.Cash, _w.Level);
            if (a != ItemAvailability.Buyable) return ShopCatalog.Reason(it, a, _w.Cash);
            _w.Cash -= it.Price; it.Owned = true; _w.Changed();
            return null;
        }
    }
}
