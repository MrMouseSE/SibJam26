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

        public ShopViewMechanic(ShopViewComponent component, RunDescription run)
        {
            _component = component;
            _run = run;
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
        }

        public void Close() => _component.Container.Root.SetActive(false);
    }
}
