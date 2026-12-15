using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using PointerScripts;
using UnityEngine;

namespace StationScripts.ServeScripts
{
    /// <summary>Draws the serving panel: the tray, the saucer with the persistent cup, spoon and compliment, the flight to the guest.</summary>
    public class ServeViewMechanic : IServeView
    {
        private const int CupOrder = 101;
        private const int SpoonOrder = 102;
        private const int ComplimentOrder = 103;
        private const int AdditiveOrder = 104;

        private readonly ServeViewComponent _component;
        private readonly FrameClock _clock;
        private DragItem[] _items;

        public ServeViewMechanic(ServeViewComponent component, FrameClock clock)
        {
            _component = component;
            _clock = clock;
        }

        public Vector3 TrayPoint => _component.Container.TrayCenter.position;
        public float SaucerReach => _component.Container.Reach;

        /// <summary>The items of the panel, to register in the DragMechanic.</summary>
        public DragItem[] Items => _items;

        public void SetContainer(ServeViewContainer c)
        {
            _component.Container = c;
            var items = new List<DragItem> { c.Saucer, c.Cup, c.Spoon, c.Cookie, c.Chocolate };
            items.AddRange(c.Additives);
            _items = items.ToArray();
            foreach (var item in _items)
            {
                var t = item.transform;
                _component.Origins[item] = new ItemOrigin
                {
                    Parent = t.parent,
                    Home = t.position,
                    LocalPosition = t.localPosition,
                    Rotation = t.rotation,
                    Scale = t.localScale,
                    Order = item.Renderer.sortingOrder
                };
            }

            c.Root.SetActive(false);
        }

        public void Open(DrinkRecipe recipe, int cookies, int chocolates, IReadOnlyList<int> additives)
        {
            var c = _component.Container;
            c.Root.SetActive(true);
            for (var i = 0; i < c.Additives.Count; i++)
            {
                c.Additives[i].gameObject.SetActive(additives[i] > 0);
                c.AdditiveCounts[i].gameObject.SetActive(additives[i] > 0);
                c.AdditiveCounts[i].text = $"×{additives[i]}";
            }

            c.Cookie.gameObject.SetActive(cookies > 0);
            c.Chocolate.gameObject.SetActive(chocolates > 0);
            c.CookieCount.gameObject.SetActive(cookies > 0);
            c.ChocolateCount.gameObject.SetActive(chocolates > 0);
            c.CookieCount.text = $"×{cookies}";
            c.ChocolateCount.text = $"×{chocolates}";
        }

        public void BringCup(Sprite sprite)
        {
            var c = _component.Container;
            var cup = c.Cup;
            cup.transform.position = c.CupSpot.position;
            cup.Home = c.CupSpot.position;
            DragMechanic.SetSprite(cup, sprite);
            cup.Locked = false;
        }

        public void PlaceSaucer(DragItem saucer)
        {
            saucer.Home = TrayPoint;
        }

        public void PlaceCup(DragItem cup, Vector3 at)
        {
            var saucer = _component.Container.Saucer;
            cup.transform.position = new Vector3(at.x, at.y, cup.transform.position.z);
            cup.transform.SetParent(saucer.transform, true);
            cup.Renderer.sortingOrder = saucer.HomeOrder + CupOrder;
        }

        public void PlaceSpoon(DragItem spoon)
        {
            Attach(spoon, _component.Container.SpoonOffset, SpoonOrder);
        }

        public void PlaceCompliment(DragItem item)
        {
            Attach(item, _component.Container.ComplimentOffset, ComplimentOrder);
        }

        public void PlaceAdditive(DragItem item)
        {
            Attach(item, _component.Container.AdditiveOffset, AdditiveOrder);
        }

        public void ShowHint(string text) => _component.Container.Hint.text = text;

        public async UniTask HandOver(DragItem saucer, ServeSettings s, CancellationToken ct)
        {
            var t = saucer.transform;
            var from = t.position;
            var to = _component.Container.GuestPoint.position;
            var scaleFrom = t.localScale;
            var elapsed = 0f;
            while (elapsed < s.FlySeconds)
            {
                elapsed += await _clock.NextFrame(ct);
                var k = Mathf.SmoothStep(0f, 1f, elapsed / s.FlySeconds);
                t.position = Vector3.Lerp(from, to, k);
                t.localScale = Vector3.Lerp(scaleFrom, scaleFrom * 0.5f, k);
            }

            saucer.gameObject.SetActive(false);
        }

        public void Close()
        {
            var c = _component.Container;
            var saucer = c.Saucer;
            saucer.gameObject.SetActive(true);
            foreach (var item in _items)
            {
                var o = _component.Origins[item];
                var t = item.transform;
                t.SetParent(o.Parent, false);
                t.localPosition = o.LocalPosition;
                t.rotation = o.Rotation;
                t.localScale = o.Scale;
                item.Renderer.sortingOrder = o.Order;
                item.Home = o.Home;
                item.Locked = false;
                item.gameObject.SetActive(true);
            }

            c.Hint.text = "";
            c.Root.SetActive(false);
        }

        private void Attach(DragItem item, Vector3 localOffset, int order)
        {
            var saucer = _component.Container.Saucer;
            item.transform.SetParent(saucer.transform, true);
            item.transform.localPosition = localOffset;
            item.transform.localRotation = Quaternion.identity;
            item.Renderer.sortingOrder = saucer.HomeOrder + order;
        }
    }
}
