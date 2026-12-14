using System;
using System.Collections.Generic;
using System.Linq;
using DifficultyScripts;
using RunScripts;
using UnityEditor;
using UnityEngine;

namespace DifficultyCurve
{
    /// <summary>
    /// Bend the difficulty of the run (Docs/Difficulty.md): the overall curve by cafe, each lever's range and its own
    /// offset curve, a chart of every lever's level, the values per cafe, and a quick Fifo pass of the Balance Simulator
    /// drawn over the curve as days to buy out. Edits go straight to RunDescription.asset (with Undo).
    /// </summary>
    public class DifficultyCurveWindow : EditorWindow
    {
        private const string RunPath = "Assets/Descriptions/Run/RunDescription.asset";
        private const float MaxDays = 5f;

        private RunDescription _run;
        private Vector2 _scroll;
        private int _simRuns = 20;
        private float _fitDays = 4.6f;
        private float _fitFail = 0.1f;
        private int _fitPasses = 6;
        // the bot's days per cafe; null — not simulated yet. NonSerialized: Unity keeps private fields of an EditorWindow
        // over a domain reload and would bring back an empty array instead of null (the chart then indexed past its end)
        [System.NonSerialized] private float[] _days;
        private List<string> _errors = new();
        private readonly HashSet<DifficultyLever> _open = new();

        [MenuItem("SibJam26/Difficulty Curve")]
        public static void Open() => GetWindow<DifficultyCurveWindow>("Difficulty Curve");

        private void OnEnable()
        {
            _run = AssetDatabase.LoadAssetAtPath<RunDescription>(RunPath);
            Validate();
            Undo.undoRedoPerformed += Repaint;
        }

        private void OnDisable() => Undo.undoRedoPerformed -= Repaint;

        private void Validate() => _errors = _run == null ? new List<string>() :
            DataValidator.RunDataValidator.Validate(_run).Where(e => e.StartsWith("Difficulty")).ToList();

        private void OnGUI()
        {
            _run = (RunDescription)EditorGUILayout.ObjectField("Run", _run, typeof(RunDescription), false);
            if (_run == null) return;
            var s = _run.Difficulty;
            var last = Mathf.Max(2, _run.Places.Count);

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            var edits = new List<Action>();

            EditorGUILayout.LabelField("Общая кривая: x — кофейня 1…" + last + ", y — сложность 0…1", EditorStyles.boldLabel);
            EditorGUI.BeginChangeCheck();
            var overall = EditorGUILayout.CurveField(s.Overall, Color.white, new Rect(1f, 0f, last - 1f, 1f), GUILayout.Height(60));
            if (EditorGUI.EndChangeCheck()) edits.Add(() => s.Overall = overall);

            DrawChart(s, last);
            DrawLegend(s);

            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField("Рычаги: значение = Lerp(Легко, Трудно, общая + своя кривая)", EditorStyles.boldLabel);
            foreach (var lever in s.Levers.ToList()) DrawLever(s, lever, last, edits);
            DrawAddLever(s, edits);

            if (edits.Count > 0)
            {
                Undo.RecordObject(_run, "Difficulty curve");
                foreach (var edit in edits) edit();
                EditorUtility.SetDirty(_run);
                AssetDatabase.SaveAssetIfDirty(_run);
                Validate();
            }

            foreach (var e in _errors) EditorGUILayout.HelpBox(e, MessageType.Error);

            EditorGUILayout.Space(6);
            using (new EditorGUILayout.HorizontalScope())
            {
                _simRuns = EditorGUILayout.IntSlider("Забегов бота Fifo", _simRuns, 1, 100);
                if (GUILayout.Button("Прогнать симулятор", GUILayout.Width(150))) Simulate();
                if (_days != null && GUILayout.Button("Убрать", GUILayout.Width(60))) _days = null;
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                _fitDays = EditorGUILayout.Slider("Выкуп на день", _fitDays, 1f, _run.DaysPerWeek);
                _fitFail = EditorGUILayout.Slider("Провалов недель ≤", _fitFail, 0f, 0.5f);
                _fitPasses = EditorGUILayout.IntSlider("Проходов", _fitPasses, 1, 12);
            }
            if (GUILayout.Button("Подогнать выкуп под бота (впритык): цены → рычаг «Цена выкупа» и его кривая")) FitBuyout();
            EditorGUILayout.HelpBox("Подгонка: забеги бота Fifo × проходы, на каждом цена каждой кофейни сдвигается к цели, " +
                                    "сглаживается и не падает по забегу. Полный отчёт с колонками D и buyout — " +
                                    "SibJam26/Balance Simulator/Run Report.", MessageType.None);

            DrawTable();
            EditorGUILayout.EndScrollView();
        }

        private void DrawLever(DifficultySettings s, DifficultyLeverSettings lever, int last, List<Action> edits)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                var swatch = GUILayoutUtility.GetRect(12, 12, GUILayout.Width(12));
                EditorGUI.DrawRect(new Rect(swatch.x, swatch.y + 3, 12, 12), DifficultyPreview.ColorOf(lever.Lever));
                var open = EditorGUILayout.Foldout(_open.Contains(lever.Lever), DifficultyMechanic.Title(lever.Lever), true);
                if (open) _open.Add(lever.Lever); else _open.Remove(lever.Lever);
                var enabled = EditorGUILayout.ToggleLeft("вкл.", lever.Enabled, GUILayout.Width(50));
                if (enabled != lever.Enabled) edits.Add(() => lever.Enabled = enabled);
                GUILayout.Label($"{DifficultyMechanic.Format(lever.Lever, DifficultyMechanic.Value(s, lever, 0))} → " +
                                $"{DifficultyMechanic.Format(lever.Lever, DifficultyMechanic.Value(s, lever, last - 1))}",
                    EditorStyles.miniLabel, GUILayout.Width(110));
                if (GUILayout.Button("✕", EditorStyles.miniButton, GUILayout.Width(22))) edits.Add(() => s.Levers.Remove(lever));
            }
            if (!_open.Contains(lever.Lever)) return;

            EditorGUI.indentLevel++;
            var easy = EditorGUILayout.FloatField("Легко (уровень 0)", lever.Easy);
            var hard = EditorGUILayout.FloatField("Трудно (уровень 1)", lever.Hard);
            if (!Mathf.Approximately(easy, lever.Easy)) edits.Add(() => lever.Easy = easy);
            if (!Mathf.Approximately(hard, lever.Hard)) edits.Add(() => lever.Hard = hard);
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUI.BeginChangeCheck();
                var offset = EditorGUILayout.CurveField("Своя кривая (+ к общей)", lever.Offset,
                    DifficultyPreview.ColorOf(lever.Lever), new Rect(1f, -1f, last - 1f, 2f), GUILayout.Height(40));
                if (EditorGUI.EndChangeCheck()) edits.Add(() => lever.Offset = offset);
                if (GUILayout.Button("Обнулить", GUILayout.Width(70))) edits.Add(() => lever.Offset = new AnimationCurve());
            }
            EditorGUI.indentLevel--;
        }

        private static void DrawAddLever(DifficultySettings s, List<Action> edits)
        {
            var missing = Enum.GetValues(typeof(DifficultyLever)).Cast<DifficultyLever>()
                .Where(l => s.Levers.All(x => x.Lever != l)).ToList();
            if (missing.Count == 0) return;
            var labels = new[] { "Добавить рычаг…" }.Concat(missing.Select(DifficultyMechanic.Title)).ToArray();
            var pick = EditorGUILayout.Popup(0, labels);
            if (pick > 0)
                edits.Add(() => s.Levers.Add(new DifficultyLeverSettings
                    { Lever = missing[pick - 1], Easy = 1f, Hard = 1.2f, Offset = new AnimationCurve() }));
        }

        /// <summary>x — cafes, y — difficulty 0…1: the overall curve (white), every enabled lever (its color), days (orange, right axis).</summary>
        private void DrawChart(DifficultySettings s, int last)
        {
            var rect = GUILayoutUtility.GetRect(200, 220, GUILayout.ExpandWidth(true));
            rect = new Rect(rect.x + 30, rect.y + 8, rect.width - 64, rect.height - 26);
            EditorGUI.DrawRect(rect, new Color(0.13f, 0.13f, 0.13f));
            var count = _run.Places.Count;
            Vector3 P(int i, float y) => new(rect.x + rect.width * i / Mathf.Max(1, count - 1), rect.yMax - rect.height * y);

            Handles.color = new Color(1f, 1f, 1f, 0.08f);
            for (var g = 0; g <= 4; g++)
            {
                var y = rect.yMax - rect.height * g / 4f;
                Handles.DrawLine(new Vector3(rect.x, y), new Vector3(rect.xMax, y));
                GUI.Label(new Rect(rect.x - 30, y - 8, 28, 16), (g / 4f).ToString("0.##"), EditorStyles.miniLabel);
                if (_days != null) GUI.Label(new Rect(rect.xMax + 4, y - 8, 34, 16), $"{MaxDays * g / 4f:0.#} д", EditorStyles.miniLabel);
            }
            for (var i = 0; i < count; i++)
            {
                var x = P(i, 0).x;
                Handles.DrawLine(new Vector3(x, rect.y), new Vector3(x, rect.yMax));
                if (i == 0 || (i + 1) % 5 == 0) GUI.Label(new Rect(x - 10, rect.yMax + 2, 24, 16), (i + 1).ToString(), EditorStyles.miniLabel);
            }

            foreach (var lever in s.Levers.Where(l => l.Enabled))
            {
                Handles.color = DifficultyPreview.ColorOf(lever.Lever);
                Handles.DrawAAPolyLine(2f, Enumerable.Range(0, count).Select(i => P(i, DifficultyMechanic.Level(s, lever, i))).ToArray());
            }
            Handles.color = Color.white;
            Handles.DrawAAPolyLine(4f, Enumerable.Range(0, count).Select(i => P(i, DifficultyMechanic.Overall(s, i))).ToArray());

            if (_days == null) return;
            Handles.color = new Color(1f, 0.55f, 0.1f);
            var points = Enumerable.Range(0, count).Where(i => !float.IsNaN(_days[i]))
                .Select(i => P(i, Mathf.Clamp01(_days[i] / MaxDays))).ToArray();
            Handles.DrawAAPolyLine(3f, points);
            foreach (var p in points) Handles.DrawSolidDisc(p, Vector3.forward, 2.5f);
        }

        private void DrawLegend(DifficultySettings s)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                Swatch(Color.white, "общая");
                foreach (var lever in s.Levers.Where(l => l.Enabled)) Swatch(DifficultyPreview.ColorOf(lever.Lever), DifficultyMechanic.Title(lever.Lever));
                if (_days != null) Swatch(new Color(1f, 0.55f, 0.1f), "дней до выкупа (сим.)");
                GUILayout.FlexibleSpace();
            }
        }

        private static void Swatch(Color color, string label)
        {
            var r = GUILayoutUtility.GetRect(10, 10, GUILayout.Width(10));
            EditorGUI.DrawRect(new Rect(r.x, r.y + 4, 10, 10), color);
            GUILayout.Label(label, EditorStyles.miniLabel, GUILayout.ExpandWidth(false));
        }

        private void DrawTable()
        {
            var rows = DifficultyPreview.Table(_run);
            if (rows.Count == 0) return;
            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField("По кофейням", EditorStyles.boldLabel);
            const float w = 92f;
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Label("#", EditorStyles.miniBoldLabel, GUILayout.Width(22));
                GUILayout.Label("Кофейня", EditorStyles.miniBoldLabel, GUILayout.Width(130));
                GUILayout.Label("D", EditorStyles.miniBoldLabel, GUILayout.Width(36));
                foreach (var cell in rows[0].Levers) GUILayout.Label(DifficultyMechanic.Title(cell.Lever.Lever), EditorStyles.miniBoldLabel, GUILayout.Width(w));
                if (_days != null) GUILayout.Label("дней (сим.)", EditorStyles.miniBoldLabel, GUILayout.Width(70));
            }
            foreach (var row in rows)
                using (new EditorGUILayout.HorizontalScope())
                {
                    GUILayout.Label((row.Index + 1).ToString(), EditorStyles.miniLabel, GUILayout.Width(22));
                    GUILayout.Label(row.Name, EditorStyles.miniLabel, GUILayout.Width(130));
                    GUILayout.Label(row.Overall.ToString("0.00"), EditorStyles.miniLabel, GUILayout.Width(36));
                    foreach (var cell in row.Levers) GUILayout.Label($"{cell.Text}  ({cell.Level:0.00})", EditorStyles.miniLabel, GUILayout.Width(w));
                    if (_days != null)
                        GUILayout.Label(float.IsNaN(_days[row.Index]) ? "—" : _days[row.Index].ToString("0.00"), EditorStyles.miniLabel, GUILayout.Width(70));
                }
        }

        private void FitBuyout()
        {
            Undo.RecordObject(_run, "Fit buyout");
            try
            {
                DifficultyPreview.FitBuyout(_run, _fitDays, _fitFail, _simRuns, _fitPasses,
                    p => EditorUtility.DisplayProgressBar("Difficulty Curve", $"Подгонка выкупа: {p:P0}", p));
                _days = DifficultyPreview.SimulatedDays(_run, _simRuns, 1,
                    p => EditorUtility.DisplayProgressBar("Difficulty Curve", "Проверка", p));
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
            EditorUtility.SetDirty(_run);
            AssetDatabase.SaveAssetIfDirty(_run);
            Validate();
        }

        private void Simulate()
        {
            try
            {
                _days = DifficultyPreview.SimulatedDays(_run, _simRuns, 1,
                    p => EditorUtility.DisplayProgressBar("Difficulty Curve", $"Fifo: {Mathf.RoundToInt(p * _simRuns)} / {_simRuns}", p));
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }
    }
}
