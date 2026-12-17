using System;

namespace IndieFounder.UI01
{
    /// <summary>Simple adapter: wire it from game code with lambdas, e.g. new DelegateHudSource(() => game.S.cash, ...).
    /// Pass null for a system the game does not have yet; the HUD then shows "—" instead of a fake value.</summary>
    public sealed class DelegateHudSource : IHudDataSource
    {
        readonly Func<long> _cash; readonly Func<int?> _rep; readonly Func<long?> _fans; readonly Func<int> _team, _cap;
        public event Action Changed;
        public DelegateHudSource(Func<long> cash, Func<int?> reputation, Func<long?> fans, Func<int> teamCount, Func<int> teamCapacity)
        { _cash = cash; _rep = reputation; _fans = fans; _team = teamCount; _cap = teamCapacity; }
        public ResourceSnapshot Read() => new ResourceSnapshot(_cash(), _rep?.Invoke(), _fans?.Invoke(), _team?.Invoke() ?? 1, _cap?.Invoke() ?? 1);
        /// <summary>Call from the economy when values change (purchase, payout, hire, release).</summary>
        public void NotifyChanged() => Changed?.Invoke();
    }

    public interface ICompanySource { CompanyOverview Read(); }
}
