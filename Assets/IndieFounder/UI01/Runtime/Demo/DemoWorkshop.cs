using System;
using System.Collections.Generic;
using System.Linq;

namespace IndieFounder.UI01.Demo
{
    /// <summary>Career progress belongs to this session. The demo never writes into the player's save.</summary>
    public sealed class DemoWorkshop
    {
        public sealed class Technology
        {
            public readonly string Id, Title, Benefit;
            public readonly int Cost;
            public readonly IReadOnlyList<string> Parents;
            public Technology(string id, string title, string benefit, int cost, params string[] parents)
            { Id = id; Title = title; Benefit = benefit; Cost = cost; Parents = Array.AsReadOnly(parents); }
        }

        public static readonly IReadOnlyList<Technology> Tree = Array.AsReadOnly(new[] {
            new Technology("ci", "Build automation", "20% shorter development", 2),
            new Technology("community", "Creator network", "25% more fans per launch", 2),
            new Technology("scale", "Modular levels", "Unlock Large games early", 3, "ci"),
            new Technology("story", "Story engine", "Unlock RPGs early", 3, "community"),
            new Technology("qa", "Playtest lab", "+0.4 review score", 4, "ci", "community"),
            new Technology("global", "Global publishing", "20% more sales", 5, "scale", "story")
        });

        public const int ExpansionCost = 5200;
        public const int PointsPerRelease = 2;
        public const int MinimumCapital = 1000;
        readonly DemoWallet _wallet;
        readonly DemoShopService _shop;
        readonly DemoBank _bank;
        readonly HashSet<string> _known = new HashSet<string>();
        readonly int[] _slots = { -1, -1, -1 };
        readonly ShopItem[] _equipment;
        public int[] Slots => (int[])_slots.Clone();
        public int Capacity => Expansion == 0 ? 2 : 3;
        public int Expansion { get; private set; }
        public int Style { get; private set; }
        public int Insight { get; private set; }
        public int Count => _known.Count;
        public int Installed => _slots.Count(i => i >= 0);
        public IReadOnlyList<ShopItem> Equipment => _equipment;

        public DemoWorkshop(DemoWallet wallet, DemoShopService shop, DemoBank bank)
        {
            _wallet = wallet;
            _shop = shop;
            _bank = bank;
            _equipment = new[] { "arcade", "camera", "server" }
                .Select(id => shop.Items.Single(item => item.Id == id)).ToArray();
        }

        string _lastGenre, _lastTopic;
        internal void OnRelease(string genre, string topic)
        {
            Insight += PointsPerRelease;
            _lastGenre = genre;
            _lastTopic = topic;
        }
        public bool Has(string id) => _known.Contains(id);

        public string ResearchBlock(Technology tech)
        {
            if (Has(tech.Id)) return "Unlocked";
            var missing = tech.Parents.Where(id => !Has(id)).Select(id => Tree.Single(t => t.Id == id).Title).ToList();
            if (missing.Count != 0) return "Requires " + string.Join(" + ", missing);
            return Insight < tech.Cost ? "Earn " + (tech.Cost - Insight) + " more RP" : null;
        }

        public string Research(string id)
        {
            var tech = Tree.FirstOrDefault(t => t.Id == id);
            if (tech == null) return "Unknown technology.";
            var reason = ResearchBlock(tech);
            if (reason != null) return reason;
            Insight -= tech.Cost;
            _known.Add(id);
            _wallet.Record?.Invoke("research:" + id);
            _wallet.Changed();
            return null;
        }

        public string Expand()
        {
            if (Expansion != 0) return "The east wing is already open.";
            if (_wallet.Level < 5) return "Release two games first.";
            if (_wallet.Cash < ExpansionCost + MinimumCapital) return "Keep $1,000 for a new game.";
            Expansion = 1;
            _wallet.Cash -= ExpansionCost;
            _wallet.TeamCapacity++;
            _bank.Add("East wing", "Office", -ExpansionCost);
            _wallet.Record?.Invoke("expand");
            _wallet.Changed();
            return null;
        }

        public string Decorate(int style)
        {
            if (style < 0 || style > 2) return "Choose a valid palette.";
            Style = style;
            _wallet.Record?.Invoke("style:" + style);
            _wallet.Changed();
            return null;
        }

        public string Place(int item, int slot)
        {
            if (item < 0 || item >= _equipment.Length || slot < 0 || slot >= Capacity)
                return "Choose an unlocked location.";
            if (!_equipment[item].Owned) return "Buy the equipment before placing it.";
            int previous = Array.IndexOf(_slots, item);
            if (previous == slot) return "Already here.";
            if (previous < 0 && _slots[slot] >= 0) return "Choose a free spot or store the current item.";
            if (previous >= 0) _slots[previous] = _slots[slot];
            _slots[slot] = item;
            _wallet.Record?.Invoke("place:" + item + ":" + slot);
            _wallet.Changed();
            return null;
        }

        public string Store(int slot)
        {
            if (slot < 0 || slot >= Capacity || _slots[slot] < 0) return "Nothing to store.";
            _slots[slot] = -1;
            _wallet.Record?.Invoke("store:" + slot);
            _wallet.Changed();
            return null;
        }

        // Freeze benefits at project start. Moving equipment mid-build only affects the next game.
        public readonly struct Effects
        {
            public readonly double Seconds;
            public readonly long Sales, Fans;
            public readonly float Score;
            public readonly bool Trending, Repeat;
            public Effects(double seconds, long sales, long fans, float score, bool trending, bool repeat)
            { Seconds = seconds; Sales = sales; Fans = fans; Score = score; Trending = trending; Repeat = repeat; }
        }

        public Effects Forecast(GamePlanDraft draft)
        {
            int seconds = draft.SizeId == "l" ? 60 : draft.SizeId == "m" ? 36 : 20;
            var items = _shop.Items.Where(x => x.Owned).SelectMany(i => i.Bonuses).ToList();
            double speed = items.Where(b => b.Label == "Dev Speed").Sum(b => b.Value);
            double appeal = items.Where(b => b.Label == "Studio Appeal").Sum(b => b.Value);
            double duration = seconds * (Has("ci") ? .8 : 1) * (_slots.Contains(2) ? .75 : 1) / (1 + speed / 100);
            float score = (_slots.Contains(0) ? .5f : 0) + (Has("qa") ? .4f : 0)
                + .15f * (_wallet.Team - 3) + Math.Min(.4f, (float)speed / 100);
            double sales = (Has("global") ? 1.2 : 1) * (draft.SizeId == "l" ? 1.4 : draft.SizeId == "m" ? 1.18 : 1);
            double fans = (Has("community") ? 1.25 : 1) * (_slots.Contains(1) ? 1.35 : 1) * (1 + appeal / 100);
            if (draft.PlatformId == "pc") { sales *= draft.GenreId == "puzzle" ? .93 : 1.12; fans *= .88; }
            if (draft.PlatformId == "mobile") { sales *= draft.GenreId == "puzzle" ? 1.1 : .91; fans *= 1.25; }
            bool repeat = _lastGenre == draft.GenreId && _lastTopic == draft.TopicId;
            bool trending = (draft.GenreId == "sim" && draft.TopicId == "farm") ||
                (draft.GenreId == "puzzle" && draft.TopicId == "space") ||
                (draft.GenreId == "rpg" && draft.TopicId == "studio");
            float review = Math.Min(10, 6.5f + draft.Budget / 5000f + score + (trending ? .4f : 0) - (repeat ? .5f : 0));
            review = (float)Math.Round(review, 1, MidpointRounding.AwayFromZero);
            // Existing fans help discovery up to a cap. Repeating a pitch reduces demand.
            long units = (long)Math.Round((700 + draft.Budget * .20 + Math.Min(1400, _wallet.Fans * .025))
                * (review / 8) * (trending ? 1.35 : 1) * sales * (repeat ? .62 : 1));
            return new Effects(Math.Ceiling(duration), units, (long)Math.Round(units * .5 * fans),
                review, trending, repeat);
        }

        public string MarketReadout(GamePlanDraft draft)
        {
            var e = Forecast(draft);
            string demand = e.Repeat ? "Repeat pitch\nLower demand" :
                e.Trending ? "Market fit\n+35% sales" : "Standard demand";
            return demand + "\nNet " + UiFormat.SignedCash(4 * e.Sales - draft.Budget)
                + "\n" + UiFormat.Signed(e.Fans) + " fans";
        }
    }
}
