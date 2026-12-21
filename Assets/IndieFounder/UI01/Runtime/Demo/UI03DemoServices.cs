// DEMO ONLY (UI-03). Sample people/messages/transactions for previewing screens. Not game balance; never use in the game scene.
using System;
using System.Collections.Generic;
using System.Linq;

namespace IndieFounder.UI01.Demo
{
    public sealed class DemoTalentService : ITalentService
    {
        readonly DemoWallet _w; readonly DemoBank _bank;
        readonly List<Candidate> _candidates = new List<Candidate>
        {
            new Candidate { Id = "ayse", Name = "Ayşe K.", Role = "Programmer", Skill = 72, HireCost = 3000, Salary = 1400 },
            new Candidate { Id = "mert", Name = "Mert D.", Role = "Artist", Skill = 64, HireCost = 2500, Salary = 1200 },
            new Candidate { Id = "lena", Name = "Lena S.", Role = "Designer", Skill = 81, HireCost = 4200, Salary = 1800 },
            new Candidate { Id = "omar", Name = "Omar F.", Role = "Sound", Skill = 55, HireCost = 1800, Salary = 1000 },
        };
        readonly List<Employee> _employees = new List<Employee>
        {
            new Employee { Id = "founder", Name = "You", Role = "Founder", Skill = 70 },
            new Employee { Id = "e1", Name = "Deniz A.", Role = "Programmer", Skill = 58 },
            new Employee { Id = "e2", Name = "Sam R.", Role = "Artist", Skill = 61 },
        };
        public DemoTalentService(DemoWallet w, DemoBank bank) { _w = w; _bank = bank; _w.Team = _employees.Count; }
        public IReadOnlyList<Candidate> Candidates => _candidates;
        public IReadOnlyList<Employee> Employees => _employees;
        public int TeamCapacity => _w.TeamCapacity;   // same numbers as the HUD Team chip (founder included)
        public long Cash => _w.Cash;
        public string Hire(string id)
        {
            var c = _candidates.FirstOrDefault(x => x.Id == id);
            if (c == null) return "Candidate not found.";
            var b = TalentRules.CanHire(c, _employees.Count, TeamCapacity, _w.Cash);
            if (b != HireBlock.None) return TalentRules.Reason(b, c, _w.Cash);
            _w.Cash -= c.HireCost; _candidates.Remove(c);
            _employees.Add(new Employee { Id = c.Id, Name = c.Name, Role = c.Role, Skill = c.Skill });
            _w.Team = _employees.Count; _bank.Add("Hired " + c.Name, "Team", -c.HireCost); _w.Changed();
            return null;
        }
    }

    public sealed class DemoBank : IBankSource
    {
        readonly DemoWallet _w; readonly List<LedgerEntry> _entries = new List<LedgerEntry>(); long _n;
        public DemoBank(DemoWallet w)
        {
            _w = w;
            Add("Starting capital", "Investment", 15000);
            Add("Dev Desk", "Office", -2000);
            Add("Office Plant", "Office", -300);
            Add("Salaries", "Team", -2400);
            Add("Pixel Valley pre-orders", "Sales", 2200);
        }
        public void Add(string label, string cat, long amount) => _entries.Add(new LedgerEntry(++_n, label, cat, amount));
        public long Cash => _w.Cash;
        public IReadOnlyList<LedgerEntry> Entries => _entries;
    }

    public sealed class DemoInbox : IInboxService
    {
        readonly List<InboxMessage> _ms = new List<InboxMessage>
        {
            new InboxMessage { Id = "m1", From = "Mentor", Subject = "Welcome to Founder OS", Body = "Open the Studio IDE to plan your first game. The Shop has furniture that speeds up development.", Order = 1, Kind = MessageKind.Info, Read = true },
            new InboxMessage { Id = "m2", From = "GameZine", Subject = "Review request: Pixel Valley", Body = "We'd love to review Pixel Valley once it is released. Send us a build when it's ready!", Order = 2, Kind = MessageKind.Review },
            new InboxMessage { Id = "m3", From = "Landlord", Subject = "Bigger office available", Body = "The room next door is free. Expanding your office lets you hire more people.", Order = 3, Kind = MessageKind.Offer },
        };
        public IReadOnlyList<InboxMessage> Messages => _ms;
        public event Action Changed;
        public void MarkRead(string id) { var m = _ms.FirstOrDefault(x => x.Id == id); if (m != null && !m.Read) { m.Read = true; Changed?.Invoke(); } }
    }

    public sealed class DemoCompany : ICompanySource
    {
        readonly DemoWallet _w;
        public DemoCompany(DemoWallet w) { _w = w; }
        public int GamesReleased; public float? BestReview; public long LifetimeRevenue;
        public CompanyOverview Read() => new CompanyOverview("Mighthawk Studios (Demo)", 4, GamesReleased, BestReview, LifetimeRevenue, _w.Hud.Read());
    }
}
