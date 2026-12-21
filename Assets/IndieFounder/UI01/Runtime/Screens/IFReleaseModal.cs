// "Game Released!" modal (reference image 1). Every number comes from ReleaseResult supplied by the game.
using System;
using UnityEngine.UIElements;

namespace IndieFounder.UI01
{
    public sealed class IFReleaseModal : IFModal
    {
        readonly Label _game = new Label(), _score = new Label(), _stars = new Label(), _mentor = new Label();
        readonly Label _sales = new Label(), _revenue = new Label(), _fans = new Label(), _rep = new Label();
        public readonly IFButton ContinueButton = new IFButton("Continue", ButtonVariant.Primary);
        public event Action Continued;

        public IFReleaseModal()
        {
            DismissOnScrim = false;
            AddToClassList("if-release");
            Title = "Game Released!";
            _game.AddToClassList("if-release__ribbon");

            var body = new VisualElement(); body.AddToClassList("if-release__body");
            var scoreCard = new VisualElement(); scoreCard.AddToClassList("if-card"); scoreCard.AddToClassList("if-release__score");
            var sl = new Label("Review Score"); sl.AddToClassList("if-text-caption");
            _score.AddToClassList("if-release__score-value"); _score.AddToClassList("if-text-mono");
            _stars.AddToClassList("if-release__stars");
            scoreCard.Add(sl); scoreCard.Add(_score); scoreCard.Add(_stars);

            var stats = new VisualElement(); stats.AddToClassList("if-card"); stats.AddToClassList("if-release__stats");
            stats.Add(Stat("First 24h Sales", _sales)); stats.Add(Stat("Revenue", _revenue));
            stats.Add(Stat("New Fans", _fans)); stats.Add(Stat("Reputation", _rep));
            body.Add(scoreCard); body.Add(stats);

            var mentor = new VisualElement(); mentor.AddToClassList("if-mentor__bubble"); mentor.AddToClassList("if-release__mentor");
            _mentor.AddToClassList("if-text-body"); _mentor.style.whiteSpace = WhiteSpace.Normal;
            mentor.Add(_mentor);

            ContinueButton.AddToClassList("if-release__continue");
            ContinueButton.Activated += () => { Hide(); Continued?.Invoke(); };
            Content.Add(_game); Content.Add(body); Content.Add(mentor); Content.Add(ContinueButton);
        }

        static VisualElement Stat(string label, Label value)
        {
            var r = new VisualElement(); r.AddToClassList("if-row"); r.AddToClassList("if-release__stat");
            var l = new Label(label); l.AddToClassList("if-text-body-small"); l.style.flexGrow = 1;
            value.AddToClassList("if-text-body"); value.AddToClassList("if-text-mono");
            r.Add(l); r.Add(value); return r;
        }

        public void Set(ReleaseResult r, long? net = null, int research = 0)
        {
            _game.text = r.GameName;
            _score.text = r.ReviewText + " / 10";
            int full = (int)Math.Floor(r.Stars); bool half = r.Stars - full >= 0.5f;
            _stars.text = new string('★', full) + (half ? "½" : "") + new string('☆', 5 - full - (half ? 1 : 0));
            _stars.tooltip = r.Stars.ToString("0.#") + " of 5 stars";
            _sales.text = r.SalesText; _revenue.text = r.RevenueText; _fans.text = r.FansText; _rep.text = r.ReputationText;
            _mentor.text = net.HasValue
                ? "Net " + UiFormat.SignedCash(net.Value) + "   /   +" + research + " RP   ·   " + MentorLines.ForRelease(r)
                : MentorLines.ForRelease(r);
        }
    }
}
