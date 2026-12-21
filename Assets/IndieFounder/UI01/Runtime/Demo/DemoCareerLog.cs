using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace IndieFounder.UI01.Demo
{
    /// <summary>
    /// UI-03 local save. Replays only accepted actions through their original validators,
    /// so inventory, the ledger and frozen in-flight bonuses agree after a restart.
    /// Bump the format if the starting balance, catalogue or economy rules change.
    /// </summary>
    public sealed class DemoCareerLog
    {
        const string Version = "IFC1";
        const int MaxLength = 240000, MaxEvents = 4096;
        readonly List<string> _actions = new List<string>();
        readonly bool _sample;
        bool _overflow;
        public DemoSession Session { get; }
        public event Action Changed;

        public DemoCareerLog(bool sample = false)
        {
            _sample = sample;
            Session = new DemoSession(sample, career: true);
            Session.Wallet.Record = Append;
            Session.Inbox.Record = Append;
        }

        void Append(string command)
        {
            if (_actions.Count >= MaxEvents) _overflow = true;
            else _actions.Add(command);
            Changed?.Invoke();
        }

        internal static string Start(GamePlanDraft d) => string.Join(":", "start", d.GenreId, d.TopicId,
            d.PlatformId, d.SizeId, d.Budget.ToString(CultureInfo.InvariantCulture),
            Convert.ToBase64String(Encoding.UTF8.GetBytes(d.Name.Trim())));

        // Corruption check only. A local demo is not an authority for multiplayer scores.
        static string Check(string text)
        {
            uint value = 2166136261;
            foreach (char c in text) value = unchecked((value ^ c) * 16777619);
            return value.ToString("X8", CultureInfo.InvariantCulture);
        }

        public string Encode()
        {
            if (_overflow) return null;
            var ide = Session.Ide;
            long ms = ide.HasActiveProject ? (long)Math.Ceiling(ide.Project.Value.SecondsRemaining * 1000) : -1;
            var body = string.Join("|", Version, _sample ? "1" : "0",
                ms.ToString(CultureInfo.InvariantCulture), Session.Wallet.Cash.ToString(CultureInfo.InvariantCulture),
                string.Join(";", _actions));
            return body.Length + 9 <= MaxLength ? Check(body) + "|" + body : null;
        }

        public static bool TryLoad(string raw, out DemoCareerLog loaded)
        {
            loaded = null;
            if (string.IsNullOrEmpty(raw) || raw.Length > MaxLength || raw.Length < 10 ||
                raw[8] != '|' || raw.Substring(0, 8) != Check(raw.Substring(9))) return false;
            var parts = raw.Substring(9).Split('|');
            if (parts.Length != 5 || parts[0] != Version || (parts[1] != "0" && parts[1] != "1") ||
                !int.TryParse(parts[2], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int ms)) return false;
            var replay = new DemoCareerLog(parts[1] == "1");
            if (parts[4].Length != 0)
            {
                var actions = parts[4].Split(';');
                if (actions.Length > MaxEvents) return false;
                foreach (var action in actions)
                {
                    if (action.Length > 192 || !replay.Apply(action)) return false;
                }
            }
            var s = replay.Session;
            if (s.Wallet.Cash.ToString(CultureInfo.InvariantCulture) != parts[3]) return false;
            if (s.Ide.HasActiveProject)
            {
                double initial = s.Ide.Project.Value.SecondsRemaining;
                if (ms < 0 || ms > Math.Ceiling(initial * 1000)) return false;
                if (ms < initial * 1000) s.Tick(initial - ms / 1000d);
            }
            else if (ms != -1) return false;
            loaded = replay;
            return true;
        }

        bool Apply(string command)
        {
            var a = command.Split(':');
            var s = Session;
            int before = _actions.Count;
            switch (a[0])
            {
                case "start" when a.Length == 7:
                    if (!long.TryParse(a[5], NumberStyles.None, CultureInfo.InvariantCulture, out long budget)) return false;
                    string title;
                    try { title = Encoding.UTF8.GetString(Convert.FromBase64String(a[6])); }
                    catch (FormatException) { return false; }
                    s.Ide.StartDevelopment(new GamePlanDraft { GenreId = a[1], TopicId = a[2], PlatformId = a[3],
                        SizeId = a[4], Budget = budget, Name = title });
                    break;
                case "publish" when a.Length == 1:
                    s.Tick(s.Ide.Effects.Seconds);
                    s.Publish();
                    break;
                case "buy" when a.Length == 2: s.Shop.Buy(a[1]); break;
                case "hire" when a.Length == 2: s.Talent.Hire(a[1]); break;
                case "read" when a.Length == 2: s.Inbox.MarkRead(a[1]); break;
                case "research" when a.Length == 2: s.Workshop.Research(a[1]); break;
                case "expand" when a.Length == 1: s.Workshop.Expand(); break;
                case "style" when a.Length == 2 && int.TryParse(a[1], out int style): s.Workshop.Decorate(style); break;
                case "store" when a.Length == 2 && int.TryParse(a[1], out int slot): s.Workshop.Store(slot); break;
                case "place" when a.Length == 3 && int.TryParse(a[1], out int item) && int.TryParse(a[2], out int spot):
                    s.Workshop.Place(item, spot); break;
                default: return false;
            }
            return _actions.Count == before + 1 && _actions[before] == command;
        }
    }

    /// <summary>Protect the last good checkpoint from stale sessions and damaged records.</summary>
    public sealed class DemoCareerSlot
    {
        public const string Key = "mighthawk.indiefounder.ui03.career.v1";
        public const string BackupKey = Key + ".previous";
        readonly Func<string, string> _read;
        readonly Action<string, string> _write;
        string _last;
        public DemoCareerLog Loaded { get; }
        public bool ReadOnly { get; private set; }

        public DemoCareerSlot(Func<string, string> read, Action<string, string> write)
        {
            _read = read;
            _write = write;
            try
            {
                _last = read(Key);
                if (DemoCareerLog.TryLoad(_last, out var current))
                {
                    Loaded = current;
                    return;
                }
                var backup = read(BackupKey);
                if (_last == null && backup == null) return;
                if (DemoCareerLog.TryLoad(backup, out var previous)) Loaded = previous;
                ReadOnly = true;
            }
            catch (Exception) { ReadOnly = true; }
        }

        public bool Write(DemoCareerLog log)
        {
            if (ReadOnly) return false;
            try
            {
                var next = log.Encode();
                if (next == null || _read(Key) != _last) { ReadOnly = true; return false; }
                if (_last == next) return true;
                if (_last != null) _write(BackupKey, _last);
                _write(Key, next);
                if (_read(Key) != next) { ReadOnly = true; return false; }
                _last = next;
                return true;
            }
            catch (Exception) { ReadOnly = true; return false; }
        }
    }
}
