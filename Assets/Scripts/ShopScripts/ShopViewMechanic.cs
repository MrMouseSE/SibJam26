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

        public ShopViewMechanic(ShopViewComponent component)
        {
            _component = component;
        }

        public void SetContainer(ShopViewContainer c)
        {
            _component.Container = c;
            c.Root.SetActive(false);
        }

        public void Open(ShopOffer offer, DayReport report, PlaceState place)
        {
            var c = _component.Container;
            c.Root.SetActive(true);
            c.Report.text = $"День {place.Day} закончен, выручка {report.Income}\n" +
                            $"Обслужено {report.Served}, довольны {report.Satisfied}, вода {report.Water}, ушли {report.Left}";
            Show(offer, place);
        }

        public void Show(ShopOffer offer, PlaceState place)
        {
            var c = _component.Container;
            c.Wallet.text = $"Касса {place.Wallet} / выкуп {place.BuyoutPrice}";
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
                slot.Name.text = $"{lot.Name} ×{lot.Portions}";
                slot.Price.text = sold ? "куплено" : lot.Price.ToString();
                slot.Price.color = sold || place.Wallet >= lot.Price ? PriceOk : PriceTooDear;
            }
        }

        public void Close() => _component.Container.Root.SetActive(false);
    }
}
