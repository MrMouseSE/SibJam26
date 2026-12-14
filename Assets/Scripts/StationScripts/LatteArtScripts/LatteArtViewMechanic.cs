using System.Collections.Generic;
using GameSystemsScripts.CameraSystem;
using PointerScripts;
using UnityEngine;

namespace StationScripts.LatteArtScripts
{
    /// <summary>Draws the latte art overlay: cup, guide dots, pour marker and result art.</summary>
    public class LatteArtViewMechanic : ILatteArtView
    {
        private const float PitcherTilt = -25f;

        private readonly LatteArtViewComponent _component;
        private readonly GameCameraComponent _camera;
        private readonly List<SpriteRenderer> _dots = new();
        private readonly List<bool> _lit = new();
        private DragItem _cup;

        public LatteArtViewMechanic(LatteArtViewComponent component, GameCameraComponent camera)
        {
            _component = component;
            _camera = camera;
        }

        public void SetContainer(LatteArtViewContainer c)
        {
            _component.Container = c;
            c.Root.SetActive(false);
        }

        /// <summary>The ingredients of the close-up, to register in the DragMechanic.</summary>
        public IEnumerable<DragItem> Items => _component.Container.Ingredients;

        public void Open(LatteArtSettings s)
        {
            var c = _component.Container;
            c.Root.SetActive(true);
            c.Buttons.SetActive(false);
            c.Art.gameObject.SetActive(false);
            c.Marker.gameObject.SetActive(false);
            ClearDots();
            c.Hint.text = "";
            c.Result.text = "";
            c.Title.text = "Латте-арт";
            c.FillGauge.SetActive(false);
            ShowIngredients(c, null);
        }

        public void OpenPour(Vector2 target)
        {
            var c = _component.Container;
            c.Root.SetActive(true);
            c.Buttons.SetActive(false);
            c.Art.gameObject.SetActive(false);
            c.Marker.gameObject.SetActive(false);
            ClearDots();
            c.Title.text = "Влить молоко";
            c.FillGauge.SetActive(true);
            SetBar(c.FillBand, target.x, target.y - target.x, c.FillHeight);
            SetBar(c.FillLevel, 0f, 0f, c.FillHeight);
            c.Hint.text = "";
            c.Result.text = "";
            ShowIngredients(c, null);
        }

        public void OpenAdd(string ingredient, Vector2 target, IReadOnlyList<int> portions)
        {
            OpenPour(target);
            var c = _component.Container;
            c.Title.text = $"Добавить в чашку: {ingredient}";
            ShowIngredients(c, portions);
        }

        public void PlaceIngredient(DragItem item)
        {
            item.transform.position = _component.Container.PitcherPourSlot.position;
        }

        /// <summary>The ingredients with portions left and their "×N"; null hides them all (latte art, milk pour).</summary>
        private static void ShowIngredients(LatteArtViewContainer c, IReadOnlyList<int> portions)
        {
            for (var i = 0; i < c.Ingredients.Count; i++)
            {
                var shown = portions != null && portions[i] > 0;
                c.Ingredients[i].gameObject.SetActive(shown);
                c.IngredientCounts[i].gameObject.SetActive(shown);
                if (shown) c.IngredientCounts[i].text = $"×{portions[i]}";
            }
        }

        public void ShowFill(float fill)
        {
            var c = _component.Container;
            var shown = Mathf.Min(fill, 1.1f);
            SetBar(c.FillLevel, 0f, shown, c.FillHeight);
            c.FillLevel.GetComponent<SpriteRenderer>().color = fill >= 1f ? Color.red : Color.white;
        }

        public void ShowPourResult(string text)
        {
            var c = _component.Container;
            c.Result.text = text;
            c.Hint.text = "";
        }

        public void PlacePitcher(DragItem pitcher)
        {
            var c = _component.Container;
            pitcher.transform.position = c.PitcherPourSlot.position;
            pitcher.transform.rotation = Quaternion.Euler(0f, 0f, PitcherTilt);
        }

        public void ShowPatternChoice()
        {
            var c = _component.Container;
            c.Buttons.SetActive(true);
            c.Hint.text = "Выберите узор или «Без узора»";
        }

        public void ShowHint(string text)
        {
            _component.Container.Hint.text = text;
        }

        public void PlaceCup(DragItem cup)
        {
            _cup = cup;
            cup.transform.position = _component.Container.LatteCupSlot.position;
        }

        public void FinishCup(Sprite sprite)
        {
            DragMechanic.SetSprite(_cup, sprite);
        }

        public void ReleaseCup()
        {
            _cup.Home = _component.Container.LatteCupSlot.position;
            _cup.Locked = false;
        }

        public void ShowPattern(IReadOnlyList<Vector2> dots)
        {
            var c = _component.Container;
            c.Buttons.SetActive(false);
            ClearDots();
            foreach (var dot in dots)
            {
                var clone = Object.Instantiate(c.DotPrefab, c.DotsRoot);
                clone.transform.localPosition = ToLocal(c, dot);
                clone.color = c.DotDim;
                clone.gameObject.SetActive(true);
                _dots.Add(clone);
                _lit.Add(false);
            }

            c.Hint.text = "Зажмите и ведите мышью по точкам";
        }

        public Vector2 CupPoint(Vector2 viewport)
        {
            var c = _component.Container;
            var cam = _camera.CurrentCamera.CameraObject;
            var ray = cam.ViewportPointToRay(viewport);
            var plane = new Plane(Vector3.forward, c.Root.transform.position);
            plane.Raycast(ray, out var distance);
            var local = (Vector2)c.Root.transform.InverseTransformPoint(ray.GetPoint(distance));
            return (local - c.CupCenter) / c.CupRadius;
        }

        public void ShowPour(Vector2 cupPoint, IReadOnlyList<bool> reached)
        {
            var c = _component.Container;
            c.Marker.gameObject.SetActive(true);
            c.Marker.localPosition = ToLocal(c, cupPoint);
            for (var i = 0; i < _dots.Count; i++)
            {
                if (reached[i] == _lit[i]) continue;
                _lit[i] = reached[i];
                _dots[i].color = reached[i] ? c.DotLit : c.DotDim;
            }
        }

        public void ShowResult(string text, LattePattern p, LatteTier tier)
        {
            var c = _component.Container;
            c.Marker.gameObject.SetActive(false);
            ClearDots();
            var sprites = p switch
            {
                LattePattern.Heart => c.HeartArt,
                LattePattern.Tulip => c.TulipArt,
                _ => c.RosettaArt
            };
            c.Art.sprite = sprites[(int)tier];
            c.Art.gameObject.SetActive(true);
            c.Result.text = text;
            c.Hint.text = "";
        }

        public void Close()
        {
            var c = _component.Container;
            c.Hint.text = "";
            c.Result.text = "";
            c.Marker.gameObject.SetActive(false);
            c.Art.gameObject.SetActive(false);
            ClearDots();
            c.Root.SetActive(false);
        }

        /// <summary>Sets a center-pivot bar under the gauge root (its origin is the gauge bottom): start and length are shares of the height.</summary>
        private static void SetBar(Transform bar, float start, float length, float height)
        {
            var p = bar.localPosition;
            bar.localPosition = new Vector3(p.x, (start + length / 2f) * height, p.z);
            var s = bar.localScale;
            bar.localScale = new Vector3(s.x, length * height, s.z);
        }

        private static Vector3 ToLocal(LatteArtViewContainer c, Vector2 cupPoint)
        {
            var local = c.CupCenter + cupPoint * c.CupRadius;
            return new Vector3(local.x, local.y, c.DotsRoot.localPosition.z);
        }

        private void ClearDots()
        {
            foreach (var dot in _dots) Object.Destroy(dot.gameObject);
            _dots.Clear();
            _lit.Clear();
        }
    }
}
