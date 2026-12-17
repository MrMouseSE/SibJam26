using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using GameScripts;
using GameStartupScripts;
using PointerScripts;
using StationScripts;
using StationScripts.AdditiveScripts;
using UnityEditor;
using UnityEngine;

namespace PlaytestHand
{
    /// <summary>
    /// The counter input of the game with the drink it works on made visible: the flow keeps the drink local, the hand
    /// needs it to know what the order still lacks. Plays nothing itself.
    /// </summary>
    public class WatchedCounterInput : ICounterInput
    {
        public readonly ICounterInput Inner;
        public DrinkInProgress Drink;

        /// <summary>The flow waits for the next action at the counter (no station is running).</summary>
        public bool Waiting;

        public WatchedCounterInput(ICounterInput inner) => Inner = inner;

        public async UniTask<IStation> NextAction(DrinkInProgress drink, CancellationToken ct)
        {
            Drink = drink;
            Waiting = true;
            try
            {
                return await Inner.NextAction(drink, ct);
            }
            finally
            {
                Waiting = false;
            }
        }
    }

    /// <summary>The click shop with the offer of the evening made visible (the flow keeps it local).</summary>
    public class WatchedShopInput : ShopScripts.IShopInput
    {
        public readonly ShopScripts.IShopInput Inner;
        public ShopScripts.ShopOffer Offer;

        public WatchedShopInput(ShopScripts.IShopInput inner) => Inner = inner;

        public UniTask<int> NextChoice(ShopScripts.ShopOffer offer, RunScripts.RunState run, RunScripts.PlaceState place, CancellationToken ct)
        {
            Offer = offer;
            return Inner.NextChoice(offer, run, place, ct);
        }
    }

    /// <summary>
    /// A scripted hand for Play Mode smoke runs (plan task 20): a scenario is an iterator stepped once per game frame,
    /// and every action goes through the injected pointer (PointerMechanic.Inject*) — the same path as the mouse, with
    /// the holds released by what the screen shows (the gauge marker, the needle, the bubble), not by the game's state.
    /// Editor only; nothing of it reaches the build.
    /// </summary>
    public static class Hand
    {
        private static readonly FieldInfo ContextField =
            typeof(LoadGameComponent).GetField("_context", BindingFlags.NonPublic | BindingFlags.Instance);

        private static readonly FieldInfo FlowField =
            typeof(LoadGameComponent).GetField("_flow", BindingFlags.NonPublic | BindingFlags.Instance);

        private static readonly FieldInfo CounterField =
            typeof(GameContext).GetField("<Counter>k__BackingField", BindingFlags.NonPublic | BindingFlags.Instance);

        public static readonly StringBuilder Log = new();

        /// <summary>Mistakes on purpose: the grinder left at this setting instead of the jar's (null: the jar's).</summary>
        public static float? DialAt;

        /// <summary>Mistakes on purpose: the shot is held to the end of the gauge (burnt).</summary>
        public static bool Burn;
        private static readonly Stack<IEnumerator> Stack = new();
        private static int _lastFrame = -1;

        /// <summary>The exception that stopped the last scenario, or null.</summary>
        public static string Error { get; private set; }

        public static bool Running => Stack.Count > 0;

        public static GameContext Ctx => (GameContext)ContextField.GetValue(Runner);
        public static CoffeeGameFlow Flow => (CoffeeGameFlow)FlowField.GetValue(Runner);
        private static LoadGameComponent Runner => UnityEngine.Object.FindAnyObjectByType<LoadGameComponent>();
        public static GameStates Stage => Flow.Stages.CurrentStage;

        public static WatchedCounterInput Counter
        {
            get
            {
                if (Ctx.Counter is WatchedCounterInput w) return w;
                w = new WatchedCounterInput(Ctx.Counter);
                CounterField.SetValue(Ctx, w);
                return w;
            }
        }

        public static DrinkInProgress Drink => Counter.Drink;

        public static WatchedShopInput Shop => (WatchedShopInput)Ctx.ShopInput;

        /// <summary>Every guest at the counter so far: (day, card name or null for a stranger, order).</summary>
        public static readonly List<(int Day, string Card, string Order)> Visits = new();
        private static QueueScripts.Guest _atCounter;

        private static void SetInput(string property, object value) =>
            typeof(GameContext).GetField($"<{property}>k__BackingField", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(Ctx, value);

        /// <summary>
        /// The shifts play themselves (GameContext.EnableAutoPlay: stub stations, the bot takes guests), while the
        /// shop, the card panels, the screens between weeks and the map wait for clicks — the transitions are checked
        /// through the pointer, the drinks were checked by hand in the scenarios before.
        /// </summary>
        public static void AutoShifts()
        {
            var c = Ctx;
            c.EnableAutoPlay();
            SetInput("ShopInput", new WatchedShopInput(new ShopScripts.ClickShopInput(c.Pointer, c.Clock, c.Run)));
            SetInput("CardInput", new RegularsScripts.ClickCardInput(c.Pointer, c.Clock));
            SetInput("RunScreenInput", new RunScreenScripts.ClickRunScreenInput(c.Pointer, c.Clock));
            SetInput("MapInput", new MapScripts.ClickMapInput(c.Pointer, c.Clock));
            // the flow already waits on the click order station: one click lets it reach the bot's
            if (Stage == GameStates.TakeOrder && c.ActionClock.Day.Queue.Count > 0) c.PointerMechanic.InjectClick(Customer(0));
            Note("auto shifts: the shop, cards, screens and map by clicks");
        }

        /// <summary>Starts a scenario; the result is read later with Log / Error / Running.</summary>
        public static void Run(IEnumerator scenario)
        {
            Log.Clear();
            Visits.Clear();
            _atCounter = null;
            Error = null;
            Stack.Clear();
            Stack.Push(scenario);
            _ = Counter; // installed before the first action
            EditorApplication.update -= Tick;
            EditorApplication.update += Tick;
        }

        public static void Stop(string error)
        {
            Error = error;
            if (error != null) Note("STOPPED: " + error);
            Stack.Clear();
            EditorApplication.update -= Tick;
            if (!EditorApplication.isPlaying) return;
            Ctx.PointerMechanic.InjectHold(null);
            Ctx.PointerMechanic.InjectViewport(null);
        }

        public static string Report() => (Running ? "[running]\n" : Error != null ? "[failed]\n" : "[done]\n") + Log;

        private static void Tick()
        {
            if (!EditorApplication.isPlaying)
            {
                Stop("play mode ended");
                return;
            }

            if (Time.frameCount == _lastFrame) return;
            _lastFrame = Time.frameCount;
            var day = Ctx.ActionClock.Day;
            if (day != null && day.AtCounter != _atCounter)
            {
                _atCounter = day.AtCounter;
                if (_atCounter != null) Visits.Add((Ctx.RunMechanic.Place.Day, _atCounter.Card?.Name, _atCounter.Order.Name));
            }
            try
            {
                while (Stack.Count > 0)
                {
                    var top = Stack.Peek();
                    if (!top.MoveNext())
                    {
                        Stack.Pop();
                        continue;
                    }

                    if (top.Current is IEnumerator nested)
                    {
                        Stack.Push(nested);
                        continue;
                    }

                    return; // null: the next frame
                }

                Stop(null);
            }
            catch (Exception e)
            {
                Stop($"{e.GetType().Name}: {e.Message}\n  stage {Stage}; notes: {string.Join(" | ", Ctx.Notes.Lines())}\n{e.StackTrace}");
            }
        }

        // --- reading -------------------------------------------------------------------------------------------------

        /// <summary>A gesture the counter must refuse: the refusal is read, and no tick may pass.</summary>
        public static IEnumerator Refused(DragItemKind item, StationId target)
        {
            var ticks = TicksLeft;
            var done = Drink.Done.Count;
            yield return Drag(Item(item), Station(target));
            yield return Frames(10);
            Note($"{item} → {target}: «{Ctx.Notes[FlowNote.Refused]}»; ticks {ticks} → {TicksLeft}; steps done {done} → {Drink.Done.Count}");
            if (TicksLeft != ticks || Drink.Done.Count != done) throw new InvalidOperationException("a refused gesture changed the drink or spent a tick");
        }

        public static void Note(string line) => Log.AppendLine($"[{Time.frameCount} {(EditorApplication.isPlaying ? Stage.ToString() : "-")}] {line}");

        public static IEnumerable<T> Live<T>() where T : Component =>
            UnityEngine.Object.FindObjectsByType<T>(FindObjectsSortMode.None).Where(c => c.gameObject.activeInHierarchy);

        public static DragItem Item(DragItemKind kind, Func<DragItem, bool> pick = null) =>
            Live<DragItem>().FirstOrDefault(i => i.Kind == kind && DragMechanic.CanGrab(i) && (pick == null || pick(i)))
            ?? throw new InvalidOperationException($"no {kind} to grab");

        public static ClickTarget Station(StationId id) =>
            Live<ClickTarget>().FirstOrDefault(t => t.Kind == ClickTargetKind.Station && t.Station == id)
            ?? throw new InvalidOperationException($"no station {id}");

        public static ClickTarget Control(ControlId id, int index = -1) =>
            Live<ClickTarget>().FirstOrDefault(t => t.Kind == ClickTargetKind.Control && t.Control == id && (index < 0 || t.Index == index))
            ?? throw new InvalidOperationException($"no control {id}");

        public static bool HasControl(ControlId id) => Live<ClickTarget>().Any(t => t.Kind == ClickTargetKind.Control && t.Control == id);

        public static ClickTarget Customer(int slot) =>
            Live<ClickTarget>().FirstOrDefault(t => t.Kind == ClickTargetKind.Customer && t.QueueSlot == slot)
            ?? throw new InvalidOperationException($"no guest in slot {slot}");

        private static Camera Camera => Ctx.Camera.CurrentCamera.CameraObject;

        /// <summary>A number shown in a text, e.g. «Доза 17,4 / 18 г» → 17.4 (the first one).</summary>
        public static float Number(string text) =>
            float.Parse(Regex.Match(text, @"-?\d+([.,]\d+)?").Value.Replace(',', '.'), CultureInfo.InvariantCulture);

        private static float Angle(Transform t)
        {
            var z = t.localEulerAngles.z;
            return z > 180f ? z - 360f : z;
        }

        // --- the hand ------------------------------------------------------------------------------------------------

        public static void Aim(Vector3 world)
        {
            var v = Camera.WorldToViewportPoint(world);
            Ctx.PointerMechanic.InjectViewport(new Vector2(v.x, v.y));
        }

        public static void AimViewport(Vector2 viewport) => Ctx.PointerMechanic.InjectViewport(viewport);

        public static void Hold(bool held) => Ctx.PointerMechanic.InjectHold(held);

        public static IEnumerator Frames(int n)
        {
            for (var i = 0; i < n; i++) yield return null;
        }

        public static IEnumerator Seconds(float s)
        {
            var end = Time.time + s;
            while (Time.time < end) yield return null;
        }

        public static IEnumerator Until(Func<bool> condition, string what, float timeout = 30f)
        {
            var end = Time.realtimeSinceStartup + timeout;
            while (!condition())
            {
                if (Time.realtimeSinceStartup > end) throw new TimeoutException($"waited {timeout:0}s for: {what}");
                yield return null;
            }
        }

        public static IEnumerator Click(ClickTarget target)
        {
            Ctx.PointerMechanic.InjectClick(target);
            yield return Frames(2);
        }

        /// <summary>Picks the item up, carries it over the target in a few frames and lets go there.</summary>
        public static IEnumerator Drag(DragItem item, Func<Vector3> to, int steps = 8)
        {
            Hold(false);
            yield return null;
            yield return Until(() => Ctx.Drag.Returning.Count == 0 && DragMechanic.CanGrab(item), $"{item.Kind} and the counter at rest"); // a tool gliding home over it would be grabbed first
            var from = item.transform.position;
            Aim(from);
            yield return Frames(2);
            Hold(true);
            yield return Frames(2);
            if (Ctx.Drag.Grabbed != item)
                throw new InvalidOperationException($"{item.Kind} was not picked up (grabbed: {(Ctx.Drag.Grabbed ? Ctx.Drag.Grabbed.Kind.ToString() : "nothing")})");
            for (var i = 1; i <= steps; i++)
            {
                Aim(Vector3.Lerp(from, to(), (float)i / steps));
                yield return null;
            }

            yield return Frames(3);
            Hold(false);
            yield return Frames(3);
        }

        public static IEnumerator Drag(DragItem item, Component target) => Drag(item, () => target.transform.position);

        /// <summary>Holds the button until stop() says the screen shows the moment, then lets go.</summary>
        public static IEnumerator HoldUntil(Func<bool> stop, string what, float timeout = 15f)
        {
            Hold(true);
            yield return Until(stop, what, timeout);
            Hold(false);
            yield return Frames(2);
        }

        private static IEnumerator Focused()
        {
            yield return Until(() => Ctx.Focus.IsFocused && !Ctx.Focus.IsGliding, "the close-up");
            yield return Frames(3);
        }

        private static IEnumerator StepDone(StationId step) =>
            Until(() => Drink.Done.Contains(step) && Counter.Waiting, $"step {step} done");

        // --- scenario setup -----------------------------------------------------------------------------------------

        private static readonly FieldInfo OrderField = typeof(QueueScripts.Guest).GetField(nameof(QueueScripts.Guest.Order));

        public static int TicksLeft => Ctx.ActionClock.Day.TicksLeft;

        /// <summary>The stock of the cafe in one line: coffee jars, milk cartons, cookies, chocolates, additives, cup ingredients.</summary>
        public static string StockLine()
        {
            var s = Ctx.RunMechanic.Place.Stock;
            return $"coffee [{string.Join(",", s.Jars)}] milk [{string.Join(",", s.Milks)}] cookies {s.Cookies} chocolates {s.Chocolates} " +
                   $"additives [{string.Join(",", s.Additives)}] cup [{string.Join(",", s.CupIngredients)}]; wallet {Ctx.RunMechanic.Place.Wallet:0}";
        }

        /// <summary>
        /// The slot of a stranger who orders the recipe; with none in line the first stranger is given that order (the
        /// scenario needs it, the log says so). milk: the carton asked for, AnyMilk for none, null to keep the guest's.
        /// </summary>
        public static int SlotFor(string recipe, int? milk = null)
        {
            var queue = Ctx.ActionClock.Day.Queue;
            var slot = queue.FindIndex(g => g.Order.Name == recipe && g.Card == null && g.Lesson == null);
            if (slot < 0)
            {
                slot = queue.FindIndex(g => g.Card == null && g.Lesson == null);
                if (slot < 0) throw new InvalidOperationException("no stranger in line");
                OrderField.SetValue(queue[slot], Ctx.Run.Menu.First(m => m.Name == recipe));
                Note($"slot {slot}: the order set to {recipe} for the scenario");
            }

            if (milk != null) queue[slot].Milk = milk.Value;
            return slot;
        }

        public static IEnumerator Trash(DragItem item)
        {
            var before = Drink.Done.ToList();
            yield return Drag(item, Station(StationId.Trash));
            yield return Until(() => Counter.Waiting && !Drink.Done.SequenceEqual(before), $"{item.Kind} in the bin");
            Note($"{item.Kind} thrown away; done now: {string.Join(",", Drink.Done)}");
        }

        /// <summary>The carafe clicked: water instead of the order.</summary>
        public static IEnumerator EmergencyWater()
        {
            yield return Until(() => Counter.Waiting, "the counter");
            yield return Click(Station(StationId.Water));
            yield return Until(() => Counter.Waiting && !Drink.IsAsOrdered, "the water");
            Note("water instead of the order");
        }

        // --- the order ----------------------------------------------------------------------------------------------

        /// <summary>Clicks the guest in the slot and waits for the counter.</summary>
        public static IEnumerator Take(int slot)
        {
            yield return Until(() => Stage == GameStates.TakeOrder && Ctx.ActionClock.Day.Queue.Count > slot, $"a guest in slot {slot}");
            yield return Frames(2);
            yield return Click(Customer(slot));
            yield return Until(() => Stage == GameStates.Prepare && Counter.Waiting && Drink != null, "the counter");
            var d = Drink;
            Note($"order: {d.Order.Name}" + (d.OrderedMilk >= 0 ? $", milk {Ctx.Run.Pantry.Milks[d.OrderedMilk].Name}" : "") +
                 (d.OrderedAdditive != AdditiveMechanic.None ? $", additive {Ctx.Run.Additives.Items[d.OrderedAdditive].Name}" : "") +
                 $"; steps {string.Join(" → ", d.Recipe.Steps)}; ticks left {TicksLeft}");
        }


        /// <summary>From choosing the guest in the slot to the receipt: every step of the drink, then the serve.</summary>
        public static IEnumerator Order(int slot, Func<DrinkInProgress, IEnumerator> beforeServe = null)
        {
            yield return Take(slot);
            var d = Drink;
            foreach (var step in d.Recipe.Steps)
            {
                if (step == StationId.Serve || d.Done.Contains(step)) continue;
                yield return Step(step);
            }

            if (beforeServe != null) yield return beforeServe(d);
            yield return Serve();
        }

        public static IEnumerator Step(StationId step)
        {
            var before = Ctx.Notes[FlowNote.Refused];
            switch (step)
            {
                case StationId.TakeCoffee:
                    yield return Drag(Item(DragItemKind.CoffeeJar), Station(StationId.Grind));
                    break;
                case StationId.Grind:
                    yield return Drag(Item(DragItemKind.Portafilter), Station(StationId.Grind));
                    yield return Grind();
                    break;
                case StationId.Tamp:
                    yield return Drag(Item(DragItemKind.Portafilter), Station(StationId.Tamp));
                    yield return Tamp();
                    break;
                case StationId.Extract:
                    yield return Drag(Item(DragItemKind.Portafilter), Station(StationId.Extract));
                    yield return Extract();
                    break;
                case StationId.AddHotWater:
                    yield return Drag(Item(DragItemKind.Cup), Station(StationId.Water));
                    break;
                case StationId.TakeMilk:
                    var milk = Drink.OrderedMilk;
                    yield return Drag(Item(DragItemKind.MilkCarton, i => milk < 0 || i.Index == milk), Station(StationId.Steam));
                    break;
                case StationId.Steam:
                    yield return Drag(Item(DragItemKind.Pitcher), Station(StationId.Steam));
                    yield return Steam();
                    break;
                case StationId.LatteArt:
                case StationId.PourMilk:
                case StationId.AddToCup:
                    yield return LatteSpot();
                    break;
                default:
                    throw new InvalidOperationException($"the hand has no gesture for {step}");
            }

            var refused = Ctx.Notes[FlowNote.Refused];
            if (refused != null && refused != before) throw new InvalidOperationException($"{step}: refused — {refused}");
            if (step is StationId.Grind or StationId.Tamp)
            {
                // the step ends when the portafilter is taken off — by the drag of the next step
                Note($"{step} played, the portafilter waits to be taken");
                yield break;
            }

            yield return StepDone(step);
            Note($"{step} done");
        }

        private static IEnumerator Grind()
        {
            yield return Focused();
            var c = Ctx.GrindView.Container;
            var target = DialAt ?? Drink.Values[DrinkValues.GrindTarget];
            var place = Ctx.RunMechanic.Place;
            if (Mathf.Abs(place.GrinderSetting - target) > 0.01f)
            {
                // the crank: hold it and sweep the pointer around the dial until the setting is the jar's
                var center = c.Dial.position;
                var radius = 0.6f * c.Dial.lossyScale.x;
                Aim(center + Vector3.up * radius);
                yield return Frames(2);
                Ctx.PointerMechanic.InjectClick(Control(ControlId.GrindDial));
                Hold(true);
                yield return null;
                var best = float.MaxValue;
                for (var a = -170f; a <= 170f && Mathf.Abs(place.GrinderSetting - target) > 0.01f; a += 1f)
                {
                    var r = a * Mathf.Deg2Rad;
                    Aim(center + new Vector3(Mathf.Sin(r), Mathf.Cos(r), 0f) * radius);
                    yield return null;
                    best = Mathf.Min(best, Mathf.Abs(place.GrinderSetting - target));
                }

                Hold(false);
                yield return Frames(2);
                Note($"grinder {place.GrinderSetting:0.00} for the target {target:0.00}");
            }

            // the button: the dose grows while held; let go at the target read from the screen
            Ctx.PointerMechanic.InjectClick(Control(ControlId.GrindButton)); // pressed and held in one frame, as a mouse does
            Hold(true);
            yield return Until(() => c.Dose.text.Length > 0 && Number(c.Dose.text) >= Number(c.Dose.text.Split('/')[1]) - 0.2f,
                "the dose on the scale");
            Hold(false);
            yield return Frames(3);
            Note(c.Dose.text);
        }

        private static IEnumerator Tamp()
        {
            yield return Focused();
            var c = Ctx.TampView.Container;
            yield return Drag(Item(DragItemKind.Tamper), Control(ControlId.TampBasket));
            yield return Frames(5);
            yield return Until(() => Mathf.Abs(c.Bubble.localPosition.x) < 0.08f * c.BubbleRange, "the bubble in the middle", 10f);
            // pressure from the needle: the middle of the green band
            yield return HoldUntil(() => Mathf.InverseLerp(c.NeedleEmptyAngle, c.NeedleFullAngle, Angle(c.Needle)) >= 0.64f, "the pressure");
            yield return Frames(3);
            Note("tamp: " + c.Result.text.Replace('\n', ' '));
        }

        private static IEnumerator Extract()
        {
            yield return Focused();
            var c = Ctx.ExtractView.Container;
            yield return Drag(Item(DragItemKind.Cup), Control(ControlId.ExtractCup));
            yield return Frames(5);
            Note($"extract: the green zone {c.PeakZone.bounds.size.y:0.000} of the gauge {c.GaugeHeight * c.GaugeBottom.lossyScale.y:0.00}");
            if (Burn) yield return HoldUntil(() => c.Result.text.Length > 0, "the end of the gauge");
            else yield return HoldUntil(() => c.Marker.position.y >= c.PeakZone.bounds.center.y, "the marker in the green zone");
            yield return Frames(3);
            Note("extract: " + c.Result.text.Replace('\n', ' '));
        }

        private static IEnumerator Steam()
        {
            yield return Focused();
            var c = Ctx.SteamView.Container;
            var s = Ctx.Run.Steam;
            AimViewport(new Vector2(0.5f, 0.3f)); // near the surface: air makes foam
            yield return Frames(3);
            Hold(true);
            yield return Seconds(1.3f);
            AimViewport(new Vector2(0.5f, 0.7f)); // deep: heat without air
            yield return Until(() => Angle(c.Needle) <= Mathf.Lerp(37f, -101f, Mathf.InverseLerp(s.OkMin, s.OkMax, 62f)), "62° on the thermometer");
            Hold(false);
            yield return Frames(3);
            Note("steam: " + c.Result.text.Replace('\n', ' '));
        }

        /// <summary>The cup on the latte spot; then what the spot waits for: the ingredient or the pitcher.</summary>
        private static IEnumerator LatteSpot()
        {
            yield return Drag(Item(DragItemKind.Cup), Station(StationId.LatteArt));
            yield return Focused();
            yield return Until(() => Ctx.Notes[FlowNote.Waiting] != null, "what the latte spot waits for");
            var c = Ctx.LatteArtView.Container;
            var ingredient = Ctx.Notes[FlowNote.Waiting].StartsWith(DragItemKind.CupIngredient.ToString());
            if (ingredient)
                yield return Drag(Item(DragItemKind.CupIngredient, i => i.Index == Drink.Recipe.Ingredient), Control(ControlId.LattePitcher));
            else
                yield return Drag(Item(DragItemKind.Pitcher), Control(ControlId.LattePitcher));
            yield return Frames(5);
            if (HasControl(ControlId.LattePlain))
            {
                yield return Click(Control(ControlId.LattePlain));
                yield return Frames(3);
            }

            yield return HoldUntil(() => c.FillLevel.localScale.y >= c.FillBand.localPosition.y, "the level in the band");
            yield return Frames(3);
            Note((ingredient ? "add to cup: " : "milk: ") + c.Result.text.Replace('\n', ' '));
        }

        /// <summary>The cup to the serving tray: saucer, cup in the middle, spoon, a cookie, the asked additive, to the guest.</summary>
        public static IEnumerator Serve(bool spoon = true, bool compliment = true)
        {
            yield return Until(() => Counter.Waiting, "the counter before the serve");
            if (Drink.IsAsOrdered) yield return Drag(Item(DragItemKind.Cup), Station(StationId.Serve));
            else yield return Click(Station(StationId.Serve));
            yield return Focused();
            var c = Ctx.ServeView.Container;
            yield return Drag(c.Saucer, Control(ControlId.ServeTray));
            yield return Drag(c.Cup, () => c.TrayCenter.position);
            if (spoon) yield return Drag(c.Spoon, Control(ControlId.ServeTray));
            if (compliment && DragMechanic.CanGrab(c.Cookie)) yield return Drag(c.Cookie, Control(ControlId.ServeTray));
            if (Drink.IsAsOrdered && Drink.OrderedAdditive != AdditiveMechanic.None)
                yield return Drag(c.Additives.First(a => a.Index == Drink.OrderedAdditive), Control(ControlId.ServeTray));
            yield return Drag(c.Saucer, Control(ControlId.ServeGuest));
            yield return Until(() => Stage != GameStates.Prepare, "the serve");
            yield return Frames(3);
            Note("receipt: " + Ctx.CounterView.Container.Receipt.text.Replace("\n", " | "));
        }

        /// <summary>The card, invite or lesson panel, if one is open: yes or no.</summary>
        public static IEnumerator AnswerPanels(bool yes)
        {
            yield return Frames(5);
            while (Stage is GameStates.RegularCard or GameStates.Invite or GameStates.Lesson)
            {
                Note($"panel {Stage}: {(yes ? "yes" : "no")}");
                yield return Click(Control(yes ? ControlId.CardYes : ControlId.CardNo));
                yield return Frames(5);
            }
        }

        /// <summary>Main menu → «Новая игра» (the button's own mouse handlers).</summary>
        public static IEnumerator NewGame()
        {
            yield return Until(() => Stage == GameStates.StartGame, "the main menu");
            yield return Frames(10);
            var button = Ctx.StartGameMechanic.Component.ButtonContainer;
            button.SendMessage("OnMouseDown");
            yield return Frames(3);
            button.SendMessage("OnMouseUp");
            yield return Until(() => Stage == GameStates.TakeOrder, "the first shift", 60f);
            Note($"run: cafe {Ctx.RunMechanic.Run.PlaceIndex}, week seed {Ctx.RunMechanic.Place.WeekSeed}");
        }
    }
}
