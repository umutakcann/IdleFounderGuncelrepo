using System;
using UnityEngine;

namespace IndieFounder.UI01
{
    /// <summary>Coalesces source changes into one HUD update per frame.
    /// A fallback interval of zero turns off polling.</summary>
    public sealed class HudBinder : MonoBehaviour
    {
        [Tooltip("Seconds between fallback reads when the source has no events. 0 = events only.")]
        public float fallbackInterval = 0.25f;

        readonly HudPresenter _presenter = new HudPresenter();
        IHudDataSource _source;
        IFResourceBar _bar;
        float _next;
        bool _dirty;
        public HudPresenter Presenter => _presenter;

        public void Bind(IHudDataSource source, IFResourceBar bar)
        {
            if (bar == null) throw new ArgumentNullException(nameof(bar));
            Unbind();
            _source = source;
            _bar = bar;
            if (_source == null) { bar.Bind(null); return; }
            if (isActiveAndEnabled) _source.Changed += MarkDirty;
            // Read before binding so an unchanged snapshot also fills a newly built bar.
            Refresh();
            _bar.ReducedMotion = IFQuality.ReducedMotion;
            _bar.Bind(_presenter);
        }

        public void Unbind()
        {
            if (_source != null) _source.Changed -= MarkDirty;
            _bar?.Unbind(_presenter);
            _source = null;
            _bar = null;
            _dirty = false;
        }

        void OnEnable()
        {
            if (_source == null) return;
            _source.Changed += MarkDirty;
            Refresh();
        }

        void OnDisable() { if (_source != null) _source.Changed -= MarkDirty; }
        void OnDestroy() => Unbind();
        void MarkDirty() => _dirty = true;

        public void Refresh()
        {
            _dirty = false;
            if (_source == null) return;
            _presenter.Push(_source.Read());
            _next = Time.unscaledTime + fallbackInterval;
        }

        void LateUpdate()
        {
            if (_source != null && (_dirty || (fallbackInterval > 0 && Time.unscaledTime >= _next)))
                Refresh();
        }
    }
}
