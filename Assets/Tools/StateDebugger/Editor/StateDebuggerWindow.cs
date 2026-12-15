using System.Linq;
using System.Reflection;
using EquipmentScripts;
using GameFlowScripts;
using GameStartupScripts;
using UnityEditor;
using UnityEngine;

namespace StateDebugger
{
    /// <summary>Live view of the game pass: stage, history, run, day and the queue.</summary>
    public class StateDebuggerWindow : EditorWindow
    {
        private static readonly FieldInfo ContextField =
            typeof(LoadGameComponent).GetField("_context", BindingFlags.NonPublic | BindingFlags.Instance);
        private static readonly FieldInfo FlowField =
            typeof(LoadGameComponent).GetField("_flow", BindingFlags.NonPublic | BindingFlags.Instance);

        private LoadGameComponent _runner;
        private Vector2 _scroll;

        [MenuItem("SibJam26/State Debugger")]
        public static void Open() => GetWindow<StateDebuggerWindow>("State Debugger");

        private void Update()
        {
            if (Application.isPlaying) Repaint();
        }

        private void OnGUI()
        {
            if (!Application.isPlaying)
            {
                EditorGUILayout.HelpBox("Enter play mode to see the game state.", MessageType.Info);
                return;
            }

            if (_runner == null) _runner = Object.FindAnyObjectByType<LoadGameComponent>();
            var context = _runner == null ? null : (GameContext)ContextField.GetValue(_runner);
            var flow = _runner == null ? null : (CoffeeGameFlow)FlowField.GetValue(_runner);
            if (context == null || flow == null)
            {
                EditorGUILayout.HelpBox("Game runner is not ready yet.", MessageType.Info);
                return;
            }

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            EditorGUILayout.LabelField("Stage", $"{flow.Stages.CurrentStage} ({Time.realtimeSinceStartup - flow.Stages.StageStartTime:F1}s)");
            foreach (var note in flow.Stages.Notes.Lines()) EditorGUILayout.LabelField("   " + note);
            EditorGUILayout.LabelField("History");
            foreach (var h in flow.Stages.History.Reverse().Take(15)) EditorGUILayout.LabelField("   " + h);

            var place = context.RunMechanic.Place;
            if (place != null)
            {
                var info = context.Run.Places[place.PlaceIndex];
                var day = context.ActionClock.Day;
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Place", $"{place.PlaceIndex}: {info.Name}");
                var path = context.RunMechanic.Run;
                EditorGUILayout.LabelField("Path", $"cafe {path.Path.Count} of {MapScripts.MapMechanic.Steps(path.Map)} (run seed {path.Seed}), " +
                    $"bought out {path.BoughtOut}: " + string.Join(" → ", path.Path.Select(n => context.Run.Places[path.Map[n].Place].Name)));
                var next = path.Map[MapScripts.MapMechanic.Current(path)].Next;
                EditorGUILayout.LabelField("Roads forward", next.Count == 0 ? "— (the final)"
                    : string.Join(", ", next.Select(n => context.Run.Places[path.Map[n].Place].Name)));
                EditorGUILayout.LabelField("Day", $"{place.Day + 1} / {context.Run.DaysPerWeek}");
                EditorGUILayout.LabelField("Wallet / buyout", $"{place.Wallet} / {place.BuyoutPrice}");
                var diff = place.Difficulty;
                EditorGUILayout.LabelField("Difficulty", $"D {diff.Overall:0.00}: flow ×{diff.GuestFlow:0.00}, patience ×{diff.Patience:0.00}, " +
                    $"expectation ×{diff.Expectation:0.00}, windows {diff.WindowEase:+0.00;-0.00;0}" +
                    (diff.TopTierEquipmentWeight == null ? "" : $", top tier weight {diff.TopTierEquipmentWeight:0.###}"));
                var signature = RecipeScripts.RecipeMechanic.Signature(context.Run, place.PlaceIndex);
                EditorGUILayout.LabelField("Menu", string.Join(", ", RecipeScripts.RecipeMechanic.Open(context.Run, context.RunMechanic.Run).Select(m => m.Name)) +
                    (signature < 0 ? "" : $" (signature: {context.Run.Menu[signature].Name})"));
                EditorGUILayout.LabelField("Hype", $"{place.Hype:F1} ({context.Hype.Band(place.Hype).Name})");
                EditorGUILayout.LabelField("Week seed", place.WeekSeed.ToString());
                var stock = place.Stock;
                EditorGUILayout.LabelField("Coffee", string.Join("  ",
                    context.Run.Pantry.Jars.Select((j, i) => $"{j.Name} ×{stock.Jars[i]}")));
                EditorGUILayout.LabelField("Milk", string.Join("  ",
                    context.Run.Pantry.Milks.Select((m, i) => $"{m.Name} ×{stock.Milks[i]}")));
                EditorGUILayout.LabelField("Cookies / chocolates", $"{stock.Cookies} / {stock.Chocolates}");
                EditorGUILayout.LabelField("Additives", string.Join("  ",
                    context.Run.Additives.Items.Select((a, i) => $"{a.Name} ×{stock.Additives[i]}")));
                if (day != null && day.Refused > 0) EditorGUILayout.LabelField("Refused today", day.Refused.ToString());
                EditorGUILayout.LabelField("Equipment", place.Equipment.Count == 0 ? "the cafe's own"
                    : string.Join(", ", place.Equipment.OrderBy(kv => kv.Key).Select(kv => context.Run.Equipment.Items[kv.Value].Name)));
                var run = context.RunMechanic.Run;
                EditorGUILayout.LabelField("Card file", $"{run.Cards.Count} cards + {run.BlankCards} blank / {run.RegularsCap}");
                foreach (var card in run.Cards)
                    EditorGUILayout.LabelField("  regular", RegularsScripts.RegularsMechanic.Describe(card));
                if (day != null)
                    EditorGUILayout.LabelField("Invitations left", RegularsScripts.RegularsMechanic.InvitesLeft(context.Run, day).ToString());
                if (day != null && day.RegularsComing.Count > 0)
                    EditorGUILayout.LabelField("Coming today", string.Join(", ", RegularsScripts.RegularsMechanic.Coming(day)));
                if (day != null)
                {
                    EditorGUILayout.LabelField("Ticks left", day.TicksLeft.ToString());
                    EditorGUILayout.LabelField("Served / satisfied / left", $"{day.CustomersServed} / {day.Satisfied} / {day.GuestsLeft}");
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("Queue", $"{day.Queue.Count} guests");
                    foreach (var g in day.Queue)
                        EditorGUILayout.LabelField($"   {g.Type.Name}", $"{g.Order.Name}  patience {g.Patience}  expects {g.Expectation:F1}");
                }
            }

            EditorGUILayout.Space();
            if (GUILayout.Button("Auto-play")) context.EnableAutoPlay();
            EditorGUILayout.EndScrollView();
        }
    }
}
