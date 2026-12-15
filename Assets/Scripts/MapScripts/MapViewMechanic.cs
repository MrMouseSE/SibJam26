using System.Collections.Generic;
using RunScripts;
using UnityEngine;

namespace MapScripts
{
    /// <summary>Draws the city map of the run with placeholder art (Docs/MissingAssets.md): cafes, roads, the way forward.</summary>
    public class MapViewMechanic
    {
        private static readonly Color Passed = new(0.62f, 0.72f, 0.55f);
        private static readonly Color Here = new(0.95f, 0.78f, 0.3f);
        private static readonly Color Open = new(0.55f, 0.85f, 0.45f);
        private static readonly Color Ahead = new(0.88f, 0.84f, 0.74f);
        private static readonly Color RoadOn = new(0.35f, 0.25f, 0.15f);
        private static readonly Color RoadOff = new(0.35f, 0.25f, 0.15f, 0.3f);

        private readonly MapViewComponent _component;
        private readonly RunDescription _run;

        public MapViewMechanic(MapViewComponent component, RunDescription run)
        {
            _component = component;
            _run = run;
        }

        public void SetContainer(MapViewContainer c)
        {
            _component.Container = c;
            c.Root.SetActive(false);
        }

        public void Show(RunState run)
        {
            var c = _component.Container;
            var map = run.Map;
            var steps = MapMechanic.Steps(map);
            var next = MapMechanic.Next(run);
            var current = MapMechanic.Current(run);
            var positions = new List<Vector3>();
            for (var i = 0; i < c.Nodes.Length; i++)
            {
                var shown = i < map.Count;
                c.Nodes[i].gameObject.SetActive(shown);
                if (!shown) continue;
                var node = map[i];
                var x = steps == 1 ? 0f : Mathf.Lerp(-c.HalfSize.x, c.HalfSize.x, node.Step / (steps - 1f));
                var y = Mathf.Lerp(c.HalfSize.y, -c.HalfSize.y, node.Row / (MapSettings.MaxRows - 1f));
                var pos = c.Center + new Vector3(x, y, 0f);
                positions.Add(pos);
                c.Nodes[i].transform.localPosition = pos;
                c.Nodes[i].Index = i;
                c.NodeLabels[i].text = MapMechanic.Label(_run, node);
                c.NodeBacks[i].color = i == current ? Here : next.Contains(i) ? Open : run.Path.Contains(i) ? Passed : Ahead;
            }

            var road = 0;
            for (var i = 0; i < map.Count; i++)
                foreach (var to in map[i].Next)
                {
                    var bar = c.Roads[road++];
                    bar.gameObject.SetActive(true);
                    var a = positions[i];
                    var b = positions[to];
                    var d = b - a;
                    bar.transform.localPosition = (a + b) / 2f + new Vector3(0f, 0f, 0.005f);
                    bar.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
                    bar.transform.localScale = new Vector3(new Vector2(d.x, d.y).magnitude, c.RoadWidth, 1f);
                    var walked = run.Path.Contains(i) && (run.Path.Contains(to) || i == current);
                    bar.color = walked ? RoadOn : RoadOff;
                }
            for (; road < c.Roads.Length; road++) c.Roads[road].gameObject.SetActive(false);

            c.Title.text = MapMechanic.Title(run);
            c.Choices.text = MapMechanic.Choices(_run, run);
            c.Root.SetActive(true);
        }

        public void Hide() => _component.Container.Root.SetActive(false);
    }
}
