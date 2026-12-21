// Shop / Office Store (reference images 6/7/8): categories, tier filter, sort, item grid, detail pane.
// Purchases go through IShopService.Buy after an explicit confirmation; prices come from the game.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace IndieFounder.UI01
{
    public sealed class IFShopItemCard : VisualElement
    {
        public readonly ShopItem Item;
        public event Action<IFShopItemCard> Selected;
        readonly Label _price = new Label(), _lock = new Label();

        public IFShopItemCard(ShopItem item)
        {
            Item = item; name = "shop-item-" + item.Id;
            AddToClassList("if-card"); AddToClassList("if-shop-card"); focusable = true;
            var thumb = new VisualElement(); thumb.AddToClassList("if-shop-card__thumb");
            IFVectorIcon.Attach(thumb, IFVectorIcon.FromKey(item.Id), 74);
            var title = new Label(item.Name); title.AddToClassList("if-text-body"); title.AddToClassList("if-shop-card__name");
            var stars = new Label(item.Stars); stars.AddToClassList("if-shop-card__stars"); stars.AddToClassList("if-tier-" + (int)item.Tier);
            stars.tooltip = item.Tier.ToString();
            var bonus = new VisualElement(); bonus.AddToClassList("if-shop-card__bonuses");
            foreach (var b in item.Bonuses.Take(2))
            {
                var r = new VisualElement(); r.AddToClassList("if-row");
                var l = new Label(b.Label); l.AddToClassList("if-text-caption"); l.style.flexGrow = 1;
                var v = new Label(b.ValueText); v.AddToClassList("if-text-caption"); v.AddToClassList(b.IsPositive ? "if-bonus--up" : "if-bonus--down");
                r.Add(l); r.Add(v); bonus.Add(r);
            }
            _price.AddToClassList("if-shop-card__price"); _price.AddToClassList("if-text-mono");
            _lock.AddToClassList("if-shop-card__lock");
            Add(thumb); Add(title); Add(stars); Add(bonus); Add(_price); Add(_lock);
            RegisterCallback<ClickEvent>(_ => Selected?.Invoke(this));
            RegisterCallback<NavigationSubmitEvent>(_ => Selected?.Invoke(this));
        }

        public void Refresh(ItemAvailability a, bool selected)
        {
            EnableInClassList("is-selected", selected);
            EnableInClassList("is-locked", a == ItemAvailability.LevelLocked);
            EnableInClassList("is-unaffordable", a == ItemAvailability.TooExpensive);
            EnableInClassList("is-owned", a == ItemAvailability.Owned);
            _price.text = a == ItemAvailability.Owned ? "Owned" : HudFormat.Cash(Item.Price);
            _lock.text = a == ItemAvailability.LevelLocked ? "Lv. " + Item.RequiredLevel : "";
            _lock.style.display = _lock.text.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }

    public sealed class IFShopWindow : IFWindow
    {
        readonly IShopService _svc;
        readonly VisualElement _categories = new VisualElement(), _grid;
        readonly ScrollView _scroll = new ScrollView(ScrollViewMode.Vertical);
        readonly Dictionary<int, IFButton> _tierButtons = new Dictionary<int, IFButton>();   // 0 = All (Dictionary rejects null keys)
        readonly DropdownField _sort;
        readonly List<IFShopItemCard> _cards = new List<IFShopItemCard>();
        // detail
        readonly Label _dName = new Label(), _dTier = new Label(), _dDesc = new Label(), _dReason = new Label();
        readonly VisualElement _dBonuses = new VisualElement(), _dThumb = new VisualElement();
        public readonly IFButton BuyButton = new IFButton("Buy", ButtonVariant.Primary);
        readonly IFConfirmationDialog _confirm = new IFConfirmationDialog();

        string _category; ItemTier? _tier; ShopSort _sortMode = ShopSort.Recommended; ShopItem _selected;
        public Func<VisualElement> ModalHost;          // where to show the confirmation (main HUD modal layer)
        public event Action<ShopItem> Purchased;
        public event Action<string> Failed;
        public IReadOnlyList<IFShopItemCard> VisibleCards => _cards;
        public ShopItem SelectedItem => _selected;

        public IFShopWindow(IShopService svc) : base("Shop", "Furnish and upgrade your studio.", "cart")
        {
            _svc = svc ?? throw new ArgumentNullException(nameof(svc));
            AddToClassList("if-shop");
            var split = new VisualElement(); split.AddToClassList("if-shop__split");

            _categories.AddToClassList("if-shop__categories");
            _category = svc.Categories?.FirstOrDefault();

            var main = new VisualElement(); main.AddToClassList("if-shop__main");
            var filters = new VisualElement(); filters.AddToClassList("if-row"); filters.AddToClassList("if-shop__filters");
            foreach (var t in new ItemTier?[] { null, ItemTier.Basic, ItemTier.Good, ItemTier.Premium })
            {
                var b = new IFButton(t.HasValue ? new string('★', (int)t.Value) + " " + t.Value : "All", ButtonVariant.Tertiary);
                var captured = t; b.Activated += () => { _tier = captured; Rebuild(); };
                _tierButtons[t.HasValue ? (int)t.Value : 0] = b; filters.Add(b);
            }
            var sortNames = new List<string> { "Recommended", "Price: low to high", "Price: high to low", "Name" };
            _sort = new DropdownField("Sort", sortNames, 0); _sort.AddToClassList("if-field");
            _sort.RegisterValueChangedCallback(_ => { _sortMode = (ShopSort)Math.Max(0, _sort.index); Rebuild(); });
            filters.Add(_sort);
            _grid = _scroll.contentContainer; _grid.AddToClassList("if-shop__grid");
            _scroll.style.flexGrow = 1;
            main.Add(filters); main.Add(_scroll);

            var detail = new VisualElement(); detail.AddToClassList("if-card"); detail.AddToClassList("if-shop__detail");
            _dThumb.AddToClassList("if-shop__detail-thumb");
            _dName.AddToClassList("if-text-h2"); _dTier.AddToClassList("if-shop-card__stars");
            _dDesc.AddToClassList("if-text-body-small"); _dDesc.AddToClassList("if-text-secondary"); _dDesc.style.whiteSpace = WhiteSpace.Normal;
            _dBonuses.AddToClassList("if-shop__detail-bonuses");
            _dReason.AddToClassList("if-text-caption"); _dReason.AddToClassList("if-ide__issue");
            BuyButton.Activated += AskBuy;
            detail.Add(_dThumb); detail.Add(_dName); detail.Add(_dTier); detail.Add(_dDesc); detail.Add(_dBonuses); detail.Add(_dReason); detail.Add(BuyButton);

            split.Add(_categories); split.Add(main); split.Add(detail);
            Body.Add(split);

            _confirm.Answered += ok => { if (ok) DoBuy(); };
            BuildCategories();
            Rebuild();
        }

        void BuildCategories()
        {
            _categories.Clear();
            foreach (var c in _svc.Categories ?? Array.Empty<string>())
            {
                var b = new IFButton(c, c == _category ? ButtonVariant.Secondary : ButtonVariant.Tertiary);
                if (c == _category) b.State = ControlState.Selected;
                var captured = c; b.Activated += () => { _category = captured; BuildCategories(); Rebuild(); };
                _categories.Add(b);
            }
        }

        public void SetFilter(string category, ItemTier? tier, ShopSort sort) { _category = category; _tier = tier; _sortMode = sort; BuildCategories(); Rebuild(); }

        public void Rebuild()
        {
            foreach (var kv in _tierButtons) kv.Value.State = kv.Key == (_tier.HasValue ? (int)_tier.Value : 0) ? ControlState.Selected : ControlState.Default;
            _grid.Clear(); _cards.Clear();
            var items = ShopCatalog.Filter(_svc.Items, _category, _tier, _sortMode);
            if (_selected == null || !items.Contains(_selected)) _selected = items.FirstOrDefault();
            foreach (var it in items)
            {
                var card = new IFShopItemCard(it);
                card.Selected += c => { _selected = c.Item; RefreshSelection(); };
                _cards.Add(card); _grid.Add(card);
            }
            if (items.Count == 0) { var empty = new Label("Nothing here yet."); empty.AddToClassList("if-text-secondary"); _grid.Add(empty); }
            RefreshSelection();
        }

        public void RefreshSelection()
        {
            long cash = _svc.Cash; int lvl = _svc.Level;
            _dThumb.Clear();
            if (_selected != null) IFVectorIcon.Attach(_dThumb, IFVectorIcon.FromKey(_selected.Id), 112);
            foreach (var c in _cards) c.Refresh(ShopCatalog.Availability(c.Item, cash, lvl), c.Item == _selected);
            if (_selected == null) { BuyButton.style.display = DisplayStyle.None; _dName.text = ""; _dDesc.text = ""; _dTier.text = ""; _dBonuses.Clear(); _dReason.text = ""; return; }
            var a = ShopCatalog.Availability(_selected, cash, lvl);
            _dName.text = _selected.Name; _dTier.text = _selected.Stars + "  " + _selected.Tier; _dDesc.text = _selected.Description ?? "";
            _dBonuses.Clear();
            foreach (var b in _selected.Bonuses)
            {
                var r = new VisualElement(); r.AddToClassList("if-row");
                var l = new Label(b.Label); l.style.flexGrow = 1; l.AddToClassList("if-text-body-small");
                var v = new Label(b.ValueText); v.AddToClassList("if-text-body-small"); v.AddToClassList(b.IsPositive ? "if-bonus--up" : "if-bonus--down");
                r.Add(l); r.Add(v); _dBonuses.Add(r);
            }
            _dReason.text = ShopCatalog.Reason(_selected, a, cash);
            BuyButton.style.display = DisplayStyle.Flex;
            BuyButton.Label = ShopCatalog.CtaLabel(_selected, a);
            BuyButton.State = a == ItemAvailability.Buyable ? ControlState.Default : a == ItemAvailability.LevelLocked ? ControlState.Locked : ControlState.Disabled;
        }

        void AskBuy()
        {
            if (_selected == null) return;
            var bonusText = string.Join(", ", _selected.Bonuses.Select(b => b.Label + " " + b.ValueText));
            _confirm.Setup("Buy " + _selected.Name + "?", "This spends " + HudFormat.Cash(_selected.Price) + "." + (bonusText.Length > 0 ? " " + bonusText + "." : ""), "Purchase");
            _confirm.Show(ModalHost?.Invoke() ?? this);
        }

        void DoBuy()
        {
            var item = _selected; if (item == null) return;
            var err = _svc.Buy(item.Id);
            if (err != null) { Failed?.Invoke(err); _dReason.text = err; }
            else Purchased?.Invoke(item);
            RefreshSelection();
        }
    }
}
