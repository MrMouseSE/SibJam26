using PointerScripts;
using RunScripts;
using UnityEngine;

namespace ShopScripts
{
    /// <summary>Draws the evening panel with placeholder art (Docs/MissingAssets.md): report, wallet, lots.</summary>
    public class ShopViewMechanic : IShopView
    {
        private static readonly Color SlotBack = new(0.95f, 0.9f, 0.8f);
        private static readonly Color SlotSold = new(0.45f, 0.45f, 0.45f, 0.6f);
        private static readonly Color PriceOk = new(0.15f, 0.1f, 0.05f);
        private static readonly Color PriceTooDear = new(0.8f, 0.15f, 0.1f);

        private readonly ShopViewComponent _component;
        private readonly RunDescription _run;
        private readonly PointerMechanic _pointer;

        // tonight's shop, kept by Show for the tooltip
        private ShopOffer _offer;
        private RunState _state;
        private PlaceState _place;

        private int _tooltipLot = -1; // the lot the tooltip is about; -1 — folding away or hidden
        private float _unfold;        // 0 folded .. 1 unfolded

        public ShopViewMechanic(ShopViewComponent component, RunDescription run, PointerMechanic pointer)
        {
            _component = component;
            _run = run;
            _pointer = pointer;
        }

        public void SetContainer(ShopViewContainer c)
        {
            _component.Container = c;
            c.Root.SetActive(false);
        }

        public void Open(ShopOffer offer, DayReport report, RunState run, PlaceState place)
        {
            var c = _component.Container;
            c.Root.SetActive(true);
            c.Report.text = $"День {place.Day} закончен, выручка {report.Income}\n" +
                            $"Обслужено {report.Served}, довольны {report.Satisfied}, вода {report.Water}, ушли {report.Left}" +
                            (report.Refused > 0 ? $", отказано {report.Refused}" : "");
            Show(offer, run, place);
        }

        public void Show(ShopOffer offer, RunState run, PlaceState place)
        {
            _offer = offer;
            _state = run;
            _place = place;
            var c = _component.Container;
            c.Wallet.text = $"Касса {place.Wallet} / выкуп {place.BuyoutPrice} · картотека {run.Cards.Count + run.BlankCards}/{run.RegularsCap}" +
                            (run.BlankCards > 0 ? $", бланков {run.BlankCards}" : "");
            for (var i = 0; i < c.Slots.Count; i++)
            {
                var slot = c.Slots[i];
                var has = i < offer.Lots.Count;
                slot.gameObject.SetActive(has);
                if (!has) continue;
                var pos = slot.transform.localPosition;
                slot.transform.localPosition = new Vector3((i - (offer.Lots.Count - 1) / 2f) * c.SlotStep, pos.y, pos.z);
                var lot = offer.Lots[i];
                var sold = offer.Bought[i];
                slot.Icon.sprite = lot.Sprite;
                // fit into the IconSize square, centered on the icon's parent anchor
                var b = lot.Sprite.bounds;
                var scale = Mathf.Min(c.IconSize / b.size.x, c.IconSize / b.size.y);
                slot.Icon.transform.localScale = new Vector3(scale, scale, 1f);
                slot.Icon.transform.localPosition = -b.center * scale;
                slot.Icon.color = sold ? SlotSold : Color.white;
                slot.Back.color = sold ? SlotSold : SlotBack;
                var price = ShopMechanic.Price(lot, run);
                var room = ShopMechanic.HasRoomFor(_run, run, place, lot);
                slot.Name.text = lot.Portions > 0 ? $"{lot.Name} ×{lot.Portions}" : lot.Name;
                slot.Price.text = sold ? "куплено" : room ? price.ToString() : ShopMechanic.NoRoomText(lot);
                slot.Price.color = sold || room && place.Wallet >= price ? PriceOk : PriceTooDear;
            }

            if (_tooltipLot != -1) ShowTooltipText();
        }

        public void Close()
        {
            _component.Container.Root.SetActive(false);
            _tooltipLot = -1;
            _unfold = 0f;
            _component.Container.Tooltip.gameObject.SetActive(false);
        }

        /// <summary>
        /// Every frame (the runner's interface step): while the shop is open, the tooltip of the lot under the pointer
        /// unfolds upwards from the slot; moving to another lot unfolds it again, leaving the lots folds it away.
        /// </summary>
        public void Tick(float deltaTime)
        {
            var c = _component.Container;
            if (!c.Root.activeSelf) return;
            var hovered = HoveredLot();
            if (hovered != -1 && hovered != _tooltipLot)
            {
                _tooltipLot = hovered;
                _unfold = 0f;
                ShowTooltipText();
                var slot = c.Slots[hovered].transform.localPosition;
                c.Tooltip.localPosition = new Vector3(Mathf.Clamp(slot.x, -c.TooltipMaxX, c.TooltipMaxX), c.TooltipY, c.Tooltip.localPosition.z);
            }
            else if (hovered == -1)
            {
                _tooltipLot = -1;
            }

            var unfolding = _tooltipLot != -1;
            _unfold = Mathf.MoveTowards(_unfold, unfolding ? 1f : 0f,
                deltaTime / c.TooltipUnfoldSeconds * (unfolding ? 1f : 2f));
            c.Tooltip.gameObject.SetActive(_unfold > 0f);
            c.Tooltip.localScale = new Vector3(1f, Unfolded(_unfold), 1f);
        }

        /// <summary>Ease-out with a slight overshoot: the paper unrolls and settles.</summary>
        public static float Unfolded(float t)
        {
            const float back = 1.4f;
            var u = t - 1f;
            return 1f + (back + 1f) * u * u * u + back * u * u;
        }

        private int HoveredLot()
        {
            var target = _pointer.HoveredTarget();
            if (target == null || target.Kind != ClickTargetKind.Control) return -1;
            var index = ShopMechanic.LotIndex(target.Control);
            return index >= 0 && index < _offer.Lots.Count ? index : -1;
        }

        private void ShowTooltipText() =>
            _component.Container.TooltipText.text = ShopTooltip.Text(_run, _state, _place, _offer.Lots[_tooltipLot]);
    }
}
