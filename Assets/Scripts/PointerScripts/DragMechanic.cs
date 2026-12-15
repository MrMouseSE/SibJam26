using System.Collections.Generic;
using System.Linq;
using GameSystemsScripts.CameraSystem;
using UnityEngine;

namespace PointerScripts
{
    /// <summary>Picks up, carries and drops counter items with the mouse; view motion only.</summary>
    public class DragMechanic
    {
        private const float LiftScale = 1.08f;
        private const int LiftOrder = 100;

        public DragComponent Component;
        private readonly PointerComponent _pointer;
        private readonly GameCameraComponent _camera;

        public DragMechanic(DragComponent component, PointerComponent pointer, GameCameraComponent camera)
        {
            Component = component;
            _pointer = pointer;
            _camera = camera;
        }

        public void Register(IEnumerable<DragItem> items)
        {
            foreach (var item in items)
            {
                item.Home = item.transform.position;
                item.HomeOrder = item.Renderer.sortingOrder;
            }
        }

        /// <summary>Changes the sprite of an item and keeps its visual center at the item origin.</summary>
        public static void SetSprite(DragItem item, Sprite sprite)
        {
            item.Renderer.sprite = sprite;
            item.Renderer.transform.localPosition = -sprite.bounds.center;
        }

        /// <summary>Neither animated by a station nor out of stock.</summary>
        public static bool CanGrab(DragItem item) => !item.Locked && !item.Empty;

        /// <summary>What the running station waits for (diagnostics only); null — nothing.</summary>
        public void Expect(DragItemKind? kind, ControlId slot = default)
        {
            Component.ExpectedKind = kind;
            Component.ExpectedSlot = slot;
        }

        /// <summary>The game accepted the drop: the item is locked for a station animation.</summary>
        public void Claim()
        {
            Component.Claimed = Component.Drop.Item;
            Component.Drop.Item.Locked = true;
            Component.Drop = null;
        }

        /// <summary>After a station's animation: the item goes home.</summary>
        public void Release(DragItem item)
        {
            item.Locked = false;
            Component.Returning.Add(item);
        }

        /// <summary>An unclaimed drop of the previous frame sends its item home.</summary>
        public void TickDrops()
        {
            if (Component.Drop == null) return;
            Component.Returning.Add(Component.Drop.Item);
            Component.Drop = null;
        }

        public void Tick()
        {
            TickDrops();
            var dt = Time.deltaTime;
            var c = Component;
            var ray = _camera.CurrentCamera.CameraObject.ViewportPointToRay(_pointer.Viewport);

            if (_pointer.Held && !c.WasHeld)
            {
                var hit = Physics.RaycastAll(ray, 100f).OrderBy(h => h.distance)
                    .Select(h => h.collider.GetComponent<DragItem>())
                    .FirstOrDefault(i => i != null && CanGrab(i));
                if (hit != null)
                {
                    c.Grabbed = hit;
                    c.Returning.Remove(hit);
                    c.GrabOffset = hit.transform.position - PointerWorld(ray, hit);
                    c.GrabbedOrder = hit.Renderer.sortingOrder;
                    hit.Renderer.sortingOrder = c.GrabbedOrder + LiftOrder;
                    hit.transform.localScale *= LiftScale;
                }
            }

            if (_pointer.Held && c.Grabbed != null)
            {
                var item = c.Grabbed;
                var before = item.transform.position;
                var target = PointerWorld(ray, item) + c.GrabOffset;
                item.transform.position = Follow(before, target, dt);
                var speed = dt > 0f ? (item.transform.position.x - before.x) / dt : 0f;
                c.Tilt = Mathf.Lerp(c.Tilt, Mathf.Clamp(-speed * 3f, -15f, 15f), 1f - Mathf.Exp(-12f * dt));
                item.transform.rotation = Quaternion.Euler(0f, 0f, c.Tilt);
            }

            if (!_pointer.Held && c.WasHeld && c.Grabbed != null)
            {
                var item = c.Grabbed;
                var hits = Physics.RaycastAll(ray, 100f).OrderBy(h => h.distance).ToList();
                var target = hits
                    .Where(h => h.collider.GetComponent<DragItem>() == null)
                    .Select(h => h.collider.GetComponent<ClickTarget>())
                    .FirstOrDefault(t => t != null);
                var onItem = hits.Select(h => h.collider.GetComponent<DragItem>()).FirstOrDefault(i => i != null && i != item);
                c.Drop = new ItemDrop { Item = item, Target = target, OnItem = onItem, Point = PointerWorld(ray, item) + c.GrabOffset };
                c.Grabbed = null;
                c.Tilt = 0f;
                item.Renderer.sortingOrder = c.GrabbedOrder;
                item.transform.localScale /= LiftScale;
                item.transform.rotation = Quaternion.identity;
            }

            for (var i = c.Returning.Count - 1; i >= 0; i--)
            {
                var item = c.Returning[i];
                var k = 1f - Mathf.Exp(-12f * dt);
                item.transform.position = Vector3.Lerp(item.transform.position, item.Home, k);
                item.transform.rotation = Quaternion.Slerp(item.transform.rotation, Quaternion.identity, k);
                if ((item.transform.position - item.Home).sqrMagnitude < 0.01f * 0.01f)
                {
                    item.transform.position = item.Home;
                    item.transform.rotation = Quaternion.identity;
                    c.Returning.RemoveAt(i);
                }
            }

            c.WasHeld = _pointer.Held;
        }

        /// <summary>
        /// One frame of the carried item catching up with the cursor: view motion only. A fast hand leaves the sprite
        /// behind by about speed / 25, so scoring reads ItemDrop.Point, not the sprite (audit 2026-12-15 § 4).
        /// </summary>
        public static Vector3 Follow(Vector3 item, Vector3 target, float dt) =>
            Vector3.Lerp(item, target, 1f - Mathf.Exp(-25f * dt));

        private static Vector3 PointerWorld(Ray ray, DragItem item)
        {
            new Plane(Vector3.forward, item.Home).Raycast(ray, out var distance);
            return ray.GetPoint(distance);
        }
    }
}
