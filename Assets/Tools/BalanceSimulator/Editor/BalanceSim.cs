using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using EquipmentScripts;
using HypeScripts;
using QueueScripts;
using RegularsScripts;
using PointerScripts;
using RunScripts;
using ShopScripts;
using StationScripts;
using StationScripts.AddToCupScripts;
using StationScripts.ExtractScripts;
using StationScripts.GrindScripts;
using StationScripts.HotWaterScripts;
using StationScripts.LatteArtScripts;
using StationScripts.PourMilkScripts;
using StationScripts.PantryScripts;
using StationScripts.WaterScripts;
using StationScripts.AdditiveScripts;
using StationScripts.ServeScripts;
using StationScripts.SteamScripts;
using StationScripts.TampScripts;
using UnityEditor;
using UnityEngine;

namespace BalanceSimulator
{
    /// <summary>How the bot picks the next guest from the line.</summary>
    /// <summary>
    /// The bots choose by what the player sees in the line (GuestInfo): a regular's order, a stranger's patience.
    /// GreedyOracle sees the hidden orders too — the old Greedy, kept only for comparison in the report.
    /// </summary>
    public enum BotStrategy { Fifo, Fast, Greedy, GreedyOracle }

    /// <summary>Deterministic seed sequence from a start seed.</summary>
    public class SimSeedSource : ISeedSource
    {
        private readonly System.Random _random;

        public SimSeedSource(int startSeed)
        {
            _random = new System.Random(startSeed);
        }

        public int NextSeed() => _random.Next();
    }

    /// <summary>Stats of one cafe in one simulated run.</summary>
    public class PlaceStats
    {
        public int PlaceIndex;
        public int Step;         // cafe number on this run's path, 1 for the first
        public int Menu;         // recipes open in the week here
        public int WeeksPlayed;
        public int DaysInSuccessfulWeek; // 0 when the run got stuck here
        public bool Stuck;
        public readonly List<int> IncomePerDay = new();
        public int Served;
        public int Satisfied;
        public int ActionTicks;  // ticks the actions asked for, the ones after closing time too (follow-up audit § 25)
        public readonly Dictionary<string, RecipeStat> Recipes = new(); // drinks served as ordered, by recipe
        public int Left;
        public int SentHome;     // still in line at closing time, sent home without a penalty (QueueMechanic.Close)
        public int Water;        // guests served water: an ingredient of their order had run out
        public int AdditivesAdded;   // the additive asked for was added
        public int AdditivesMissing; // asked for, none left
        public int CoffeeUsed;   // portions
        public int MilkUsed;
        public int ShopSpent;    // money spent in the evening shop
        public int EquipmentSpent;   // of it, on equipment
        public int EquipmentBought;  // pieces
        public float EquipmentPlus;  // plus of the equipment lines on the receipts
        public int RegularsServed;
        public int CardsGiven;
        public int LevelUps;
        public int L1Weeks;      // level 1 cards at the start of a week, summed over the weeks
        public int L1Ups;        // of them, reached level 2 by the end of that week
        public int L2Weeks;      // the same for level 2 cards and level 3
        public int L2Ups;
        public int RegularVisits; // regulars coming to the shift (planned in the morning)
        public int Invites;
        public readonly Dictionary<string, int> TicksPerBand = new();

        // ---- plan task 18: the cost of mistakes
        public int DaysPlayed;          // every shift here, the failed weeks too (DaysInSuccessfulWeek counts only the buyout week)
        public readonly Dictionary<Shortage, int> WaterBy = new(); // why the water: one entry per water, the combination of shortages
        public int DefectsServed;       // a defect left in the cup (a player would redo it; the bot cannot)
        public int UpsOfWeekStartCards; // level-ups of the cards that existed when the week started
        public int UpsOfNewCards;       // level-ups of the cards given out in the same week
        public int UpsLostOnRollback;   // level-ups undone by a failed week
        public int CardsLostOnRollback; // cards given out in a failed week, undone with it
        public readonly List<int> TopHypeStreaks = new(); // lengths (ticks) of uninterrupted stretches in the top hype band

        internal HashSet<GuestCardState> WeekCards = new();
        internal int WeekUps, WeekGiven, Streak;

        /// <summary>A water drink: counted once, its reason the combination of what ran out.</summary>
        public void RecordWater(Shortage shortage)
        {
            Water++;
            WaterBy[shortage] = WaterBy.GetValueOrDefault(shortage) + 1;
        }

        /// <summary>One tick in a hype band: stretches of the top band are measured.</summary>
        public void HypeTick(bool top)
        {
            if (top) Streak++;
            else EndStreak();
        }

        /// <summary>The stretch ends (another band, or the end of the shift).</summary>
        public void EndStreak()
        {
            if (Streak > 0) TopHypeStreaks.Add(Streak);
            Streak = 0;
        }
    }

    /// <summary>Drinks of a recipe served as ordered: the money of the receipt and the ticks from the order to the serve.</summary>
    public class RecipeStat
    {
        public int Served;
        public float Income;
        public int Ticks;
    }

    /// <summary>What a water drink ran out of (several at once are one water).</summary>
    [Flags]
    public enum Shortage { None = 0, Coffee = 1, Milk = 2, Ingredient = 4 }

    /// <summary>Result of one simulated run.</summary>
    public class SimRunResult
    {
        public readonly List<PlaceStats> Places = new();
        public bool Stuck;
        public bool Completed;
        public int TotalDays;
        public int TotalIncome;
        public readonly List<int> FinalLevels = new();  // levels of the regulars at the end of the run

        /// <summary>Every shift of the run, the failed weeks too.</summary>
        public int DaysPlayed => Places.Sum(p => p.DaysPlayed);

        /// <summary>The income of the run per day played (failed weeks included: one rule for every comparison).</summary>
        public float IncomePerPlayedDay => DaysPlayed == 0 ? 0f : (float)TotalIncome / DaysPlayed;
    }

    /// <summary>Plays the game model with bots, without the scene.</summary>
    public static class BalanceSim
    {
        /// <summary>How precisely the bots release the extract lever: max deviation from the peak center (gauge units).</summary>
        public static float BotSpread = 0.12f;

        /// <summary>How precisely the bots dose the grinder: max deviation from TargetDose, in grams.</summary>
        public static float DoseSpread = 2.5f;
        public static float TiltSpread = 0.5f;

        /// <summary>How precisely the bots stop the steam: max deviation from the middle of the perfect band, in degrees.</summary>
        public static float TempSpread = 5f;

        /// <summary>How precisely the bots stretch the foam: max deviation from FoamTarget.</summary>
        public static float FoamSpread = 0.12f;

        /// <summary>How much of the latte pattern the bots miss: coverage is 1 - up to CoverageSpread.</summary>
        public static float CoverageSpread = 0.3f;

        /// <summary>How far the bots drift from the latte path: mean distance up to DistanceSpread, in cup units.</summary>
        public static float DistanceSpread = 0.12f;

        /// <summary>
        /// How far the bots set the grinder dial from the jar's target (dial units, 0..1). 0 — the control: the dial right on
        /// the target, as before. Novice values are assumptions until the playtest (plan task 20) measures them.
        /// </summary>
        public static float GrindSpread;

        /// <summary>How far from the saucer's centre the bots release the cup, in shares of the reach. 0 — the control.</summary>
        public static float SaucerSpread;

        /// <summary>An assumed novice (no playtest measurements yet): the dial off by up to 0.12, the cup up to half the reach.</summary>
        public const float NoviceGrindSpread = 0.12f;
        public const float NoviceSaucerSpread = 0.5f;

        /// <summary>The bots invite every satisfied regular while the shift allows (the lever on); false — no invitations.</summary>
        public static bool BotInvites = true;

        /// <summary>The bots buy equipment upgrades in the shop when on pace; false — never (the report compares both).</summary>
        public static bool BotBuysEquipment = true;

        /// <summary>How precisely the bots stop the milk pour: max deviation from the band center, in fill share.</summary>
        public const float PourSpread = 0.08f;

        /// <summary>A sensible bot almost never runs out of ingredients: more water than this is a balance violation.</summary>
        public const float MaxWaterPercent = 5f;

        /// <summary>Equipment may shorten the run by at most this share: more and nothing else in the shop matters.</summary>
        public const float MaxEquipmentGainShare = 0.25f;

        /// <summary>Of the additives asked for, at most this share may be missing (none left in stock).</summary>
        public const float MaxAdditiveMissingPercent = 10f;

        /// <summary>Income per day in the final cafe at least this many times the first (owner, 2026-12-16; Docs/Progression.md).</summary>
        public const float MinProgression = 2f;

        /// <summary>Level 2 within a week for 60–70% of level 1 cards (Docs/GameDesign.md), with room for the bots' noise.</summary>
        public const float MinLevelUpPercent = 50f;
        public const float MaxLevelUpPercent = 80f;

        /// <summary>Mirrors CoffeeGameFlow.Evening with the shop bot (ShopMechanic.BotChoice); counts the money spent.</summary>
        private static void Evening(RunDescription run, RunState state, PlaceState place, PlaceStats stats)
        {
            var offer = ShopMechanic.Offer(run.Shop, run.Equipment, place.Difficulty, place.Random, ShopMechanic.OnSale(run, state));
            for (var choice = ShopMechanic.BotChoice(run, state, place, offer, BotBuysEquipment); choice != ShopMechanic.Close;
                 choice = ShopMechanic.BotChoice(run, state, place, offer, BotBuysEquipment))
            {
                var lot = offer.Lots[choice];
                var price = ShopMechanic.Price(lot, state);
                ShopMechanic.Buy(run, state, place, offer, choice);
                stats.ShopSpent += price;
                if (lot.Kind != ShopLotKind.Equipment) continue;
                stats.EquipmentSpent += price;
                stats.EquipmentBought++;
            }
        }

        public static SimRunResult RunOne(RunDescription run, BotStrategy bot, int seed, int maxWeeksPerPlace = 10)
        {
            var dir = Path.Combine(Directory.GetCurrentDirectory(), "Temp", "BalanceSim");
            Directory.CreateDirectory(dir);
            // a file of its own per run: two processes simulating in the same project (the editor and a build of the logic
            // outside it) shared Temp/BalanceSim/run.json and Windows refused the swap — the report crashed (2026-12-16)
            var store = new RunSaveStore(Path.Combine(dir, $"run-{System.Guid.NewGuid():N}.json"));

            var runMech = new RunMechanic(run, store, new SimSeedSource(seed));
            runMech.LoadOrNew();
            var hype = new HypeMechanic(run.Hype);
            var queue = new QueueMechanic(run, hype, () => runMech.Run);
            var serving = new ServeMechanic(run, hype);
            var clock = new ActionClock();
            var result = new SimRunResult();
            var botRandom = new SeededRandom(seed * 7919 + 13); // the bot's hands, not the game's random
            var roadRandom = new SeededRandom(seed * 104729 + 7); // the road on the map: hands that miss more do not change the route

            // Mirrors CoffeeGameFlow.Run: keep in step.
            while (!runMech.IsRunComplete)
            {
                var placeIndex = runMech.Run.PlaceIndex;
                var stats = result.Places.FirstOrDefault(p => p.PlaceIndex == placeIndex);
                if (stats == null)
                {
                    stats = new PlaceStats { PlaceIndex = placeIndex, Step = runMech.Run.Path.Count };
                    result.Places.Add(stats);
                }

                if (stats.WeeksPlayed >= maxWeeksPerPlace)
                {
                    stats.Stuck = true;
                    result.Stuck = true;
                    break;
                }

                runMech.StartWeek();
                stats.Menu = runMech.Run.Recipes.Count;
                var level1 = runMech.Run.Cards.Where(c => c.Level == 1).ToList();
                var level2 = runMech.Run.Cards.Where(c => c.Level == 2).ToList();
                stats.WeeksPlayed++;
                stats.WeekCards = new HashSet<GuestCardState>(runMech.Run.Cards);
                stats.WeekUps = 0;
                stats.WeekGiven = 0;
                var boughtOut = false;
                while (!boughtOut && !runMech.IsWeekOver)
                {
                    var walletBefore = runMech.Place.Wallet;
                    Shift(run, bot, runMech, hype, queue, serving, clock, stats, botRandom);
                    stats.IncomePerDay.Add(runMech.Place.Wallet - walletBefore);
                    stats.DaysPlayed++;
                    boughtOut = runMech.EndDay();
                    if (ShopMechanic.IsOpenTonight(boughtOut, runMech.IsWeekOver))
                        Evening(run, runMech.Run, runMech.Place, stats);
                }

                stats.L1Weeks += level1.Count;
                stats.L1Ups += level1.Count(c => c.Level >= 2); // before a rollback replaces the cards
                stats.L2Weeks += level2.Count;
                stats.L2Ups += level2.Count(c => c.Level >= 3);
                if (boughtOut)
                {
                    stats.DaysInSuccessfulWeek = runMech.Place.Day;
                    if (!runMech.IsRunComplete)   // CoffeeGameFlow.ChooseNextPlace: the bot takes any road forward
                        runMech.Choose(MapScripts.MapMechanic.BotChoice(runMech.Run, roadRandom));
                }
                else
                {
                    stats.UpsLostOnRollback += stats.WeekUps; // the save of the week start comes back: the progress is gone
                    stats.CardsLostOnRollback += stats.WeekGiven;
                    runMech.RollbackWeek();
                }
            }

            result.Completed = runMech.IsRunComplete;
            result.FinalLevels.AddRange(runMech.Run.Cards.Select(c => c.Level));
            result.TotalDays = result.Places.Sum(p => p.DaysInSuccessfulWeek);
            result.TotalIncome = result.Places.Sum(p => p.IncomePerDay.Sum());
            store.Delete();
            return result;
        }

        /// <summary>
        /// Synchronous copy of CoffeeGameFlow.Shift/ServeGuest: every recipe step is scored by its station's pure
        /// mechanic with the bot's hands and costs the ticks that mechanic returns. Keep in step.
        /// </summary>
        private static void Shift(RunDescription run, BotStrategy bot, RunMechanic runMech, HypeMechanic hype,
            QueueMechanic queue, ServeMechanic serving, ActionClock clock, PlaceStats stats, IRandom botRandom)
        {
            var place = runMech.Place;
            clock.StartShift(run.TicksPerShift);
            var day = clock.Day;
            var stock = place.Stock;
            queue.OpenShift(day, place);
            stats.RegularVisits += day.RegularsComing.Count + day.Queue.Count(g => g.Card != null);
            while (!clock.IsShiftOver)
            {
                if (day.Queue.Count == 0)
                {
                    PassTick(1, hype, queue, clock, place, stats);
                    continue;
                }

                var guest = day.Queue[Choose(bot, day.Queue.Select(g => bot == BotStrategy.GreedyOracle ? GuestInfo.Oracle(g) : GuestInfo.Of(g)).ToList(),
                    run.StubStationQuality)];
                queue.TakeToCounter(day, guest);
                var drink = new DrinkInProgress(guest.Order, guest.Additive, guest.Milk);
                var ticksAtOrder = stats.ActionTicks;
                PassTick(1, hype, queue, clock, place, stats);
                if (!PantryMechanic.CanFinish(stock, drink))
                {
                    // like AutoCounterInput: an ingredient has run out, water instead of the order
                    var water = WaterMechanic.Pour(run.Water);
                    var shortage = ShortageOf(stock, drink);
                    drink.Apply(StationId.Water, water);
                    PassTick(water.Ticks, hype, queue, clock, place, stats);
                    stats.RecordWater(shortage);
                }

                foreach (var step in drink.Recipe.Steps)
                {
                    if (drink.Done.Contains(step)) continue;
                    StationResult stepResult;
                    // the cafe's equipment and its difficulty widen or narrow the zones of the mini-game like in the game
                    // (the bots' hands do not get faster, so the speeds do not count here)
                    var ease = EquipmentMechanic.Ease(run.Equipment, place, step) + place.Difficulty.WindowEase;
                    if (step == StationId.Grind)
                    {
                        // the bot sets the dial once, on the target; the dose is off by up to DoseSpread grams
                        var g = GrindMechanic.ForRecipe(GrindMechanic.Eased(run.Grind, ease), drink.Recipe);
                        var dose = g.TargetDose + (botRandom.Value() * 2f - 1f) * DoseSpread;
                        var target = drink.Values[DrinkValues.GrindTarget];
                        var setting = GrindSpread > 0f ? Mathf.Clamp01(target + (botRandom.Value() * 2f - 1f) * GrindSpread) : target; // the control draws nothing
                        stepResult = GrindMechanic.Evaluate(g, target, setting, dose);
                    }
                    else if (step == StationId.TakeCoffee)
                    {
                        // the bot takes the medium roast while there is some, then any jar with portions
                        var jar = PantryMechanic.PickAvailable(stock.Jars, 1);
                        PantryMechanic.Consume(stock, DragItemKind.CoffeeJar, jar);
                        stats.CoffeeUsed++;
                        stepResult = PantryMechanic.TakeCoffee(run.Pantry.Jars[jar]);
                    }
                    else if (step == StationId.TakeMilk)
                    {
                        var milk = PantryMechanic.PickAvailable(stock.Milks, PantryMechanic.PreferredMilk(drink)); // the guest's carton if any
                        PantryMechanic.Consume(stock, DragItemKind.MilkCarton, milk);
                        stats.MilkUsed++;
                        stepResult = PantryMechanic.TakeMilk(run.Pantry.Milks[milk], milk);
                    }
                    else if (step == StationId.AddHotWater)
                    {
                        stepResult = AddHotWaterMechanic.Pour(); // draws nothing, like the station
                    }
                    else if (step == StationId.Tamp)
                    {
                        // the game's TampStation draws the swing phase and the pressure rate from the week random: keep it aligned
                        place.Random.Value();
                        place.Random.Value();
                        var t = TampMechanic.Eased(run.Tamp, ease);
                        var pressure = (t.GreenStart + t.GreenEnd) / 2f + (botRandom.Value() * 2f - 1f) * BotSpread;
                        var tilt = (botRandom.Value() * 2f - 1f) * TiltSpread;
                        stepResult = TampMechanic.Evaluate(t, pressure, tilt);
                    }
                    else if (step == StationId.Steam)
                    {
                        // the game's SteamStation draws the heat rate from the week random: keep it aligned
                        place.Random.Value();
                        var sm = SteamMechanic.Eased(run.Steam, ease);
                        var temp = (sm.PerfectMin + sm.PerfectMax) / 2f + (botRandom.Value() * 2f - 1f) * TempSpread;
                        var foam = sm.FoamTarget + (botRandom.Value() * 2f - 1f) * FoamSpread;
                        stepResult = SteamMechanic.Evaluate(sm, temp, foam);
                    }
                    else if (step == StationId.LatteArt)
                    {
                        // the station draws nothing from the week random
                        if (bot == BotStrategy.Fast)
                        {
                            // the Fast bot picks "Без узора": a plain pour into the latte band
                            var band = drink.Recipe.PourTarget;
                            var fill = (band.x + band.y) / 2f + (botRandom.Value() * 2f - 1f) * PourSpread;
                            stepResult = PourMilkMechanic.Evaluate(run.PourMilk, fill, band, drink.Values[DrinkValues.MilkTexture]);
                        }
                        else
                        {
                            var coverage = 1f - botRandom.Value() * CoverageSpread;
                            var meanDistance = botRandom.Value() * DistanceSpread;
                            stepResult = LatteArtMechanic.Evaluate(run.LatteArt, LattePattern.Tulip, coverage, meanDistance,
                                drink.Values[DrinkValues.MilkTexture]);
                        }
                    }
                    else if (step == StationId.PourMilk)
                    {
                        // the station draws nothing from the week random
                        var band = drink.Recipe.PourTarget;
                        var fill = (band.x + band.y) / 2f + (botRandom.Value() * 2f - 1f) * PourSpread;
                        stepResult = PourMilkMechanic.Evaluate(run.PourMilk, fill, band, drink.Values[DrinkValues.MilkTexture]);
                    }
                    else if (step == StationId.AddToCup)
                    {
                        // the station draws nothing from the week random; the bot misses the band center like the milk pour
                        var ingredient = AddToCupMechanic.Ingredient(run.AddToCup, drink.Recipe);
                        var fill = (ingredient.Target.x + ingredient.Target.y) / 2f + (botRandom.Value() * 2f - 1f) * PourSpread;
                        PantryMechanic.Consume(stock, DragItemKind.CupIngredient, drink.Recipe.Ingredient);
                        stepResult = AddToCupMechanic.Evaluate(run.AddToCup, ingredient, fill);
                    }
                    else if (step == StationId.Extract)
                    {
                        // the game's ExtractStation picks the fill speed from the week random: keep the sequence aligned
                        place.Random.Value();
                        var e = ExtractMechanic.Eased(ExtractMechanic.ForRecipe(run.Extract, drink.Recipe), ease);
                        var peakCenter = (e.PeakStart + e.PeakEnd) / 2f;
                        var v = peakCenter + (botRandom.Value() * 2f - 1f) * BotSpread;
                        var windowShare = ExtractMechanic.WindowShare(e, drink.Values[DrinkValues.GrindAccuracy],
                            drink.Values[DrinkValues.TampAccuracy], drink.Values[DrinkValues.DoseAccuracy]);
                        stepResult = ExtractMechanic.Shot(e, v, windowShare, drink.Values[DrinkValues.Dose]);
                    }
                    else if (step == StationId.Serve)
                    {
                        // the bot serves perfectly (center, spoon); only Greedy treats the guest with a compliment when it is short
                        var accuracy = SaucerSpread > 0f ? PresentationMechanic.Accuracy(botRandom.Value() * SaucerSpread, 1f) : 1f; // the control draws nothing
                        // every bot adds the additive the guest asked for while there is some (AutoServeStation.BotAdditive)
                        var added = AutoServeStation.BotAdditive(stock, drink);
                        var compliment = bot is BotStrategy.Greedy or BotStrategy.GreedyOracle
                            ? BotCompliment(run, guest, drink, accuracy, added, stock)
                            : Compliment.None;

                        if (compliment == Compliment.Cookie) PantryMechanic.Consume(stock, DragItemKind.Cookie, 0);
                        else if (compliment == Compliment.Chocolate) PantryMechanic.Consume(stock, DragItemKind.Chocolate, 0);
                        stepResult = PresentationMechanic.Evaluate(run.Serve, accuracy, true, compliment);

                        if (added != AdditiveMechanic.None)
                        {
                            PantryMechanic.Consume(stock, DragItemKind.Additive, added);
                            stats.AdditivesAdded++;
                        }
                        else if (drink.IsAsOrdered && drink.OrderedAdditive != AdditiveMechanic.None)
                        {
                            stats.AdditivesMissing++;
                        }

                        AdditiveMechanic.AddTo(stepResult, run.Additives, drink, added);
                    }
                    else
                    {
                        stepResult = new StationResult();
                        stepResult.Lines.Add(ReceiptLine.Add($"{StationTitles.Title(step)} (заглушка)", run.StubStationQuality));
                    }

                    var linesBefore = stepResult.Lines.Count;
                    EquipmentMechanic.AddTo(stepResult, run.Equipment, place, step);
                    stats.EquipmentPlus += stepResult.Lines.Skip(linesBefore).Sum(l => l.Plus);
                    drink.Apply(step, stepResult);
                    PassTick(stepResult.Ticks, hype, queue, clock, place, stats);
                }

                var satisfied = serving.Settle(guest, drink, place);
                var card = RegularsMechanic.Stamp(run, guest, drink, satisfied);
                runMech.AddToWallet(drink.Receipt.Total);
                if (drink.IsAsOrdered)
                {
                    var recipe = stats.Recipes.TryGetValue(drink.Recipe.Name, out var r) ? r : stats.Recipes[drink.Recipe.Name] = new RecipeStat();
                    recipe.Served++;
                    recipe.Income += drink.Receipt.Total;
                    recipe.Ticks += stats.ActionTicks - ticksAtOrder;
                }

                day.CustomersServed++;
                stats.Served++;
                if (guest.Card != null) stats.RegularsServed++;
                if (drink.HasDefect) stats.DefectsServed++;
                if (satisfied)
                {
                    day.Satisfied++;
                    stats.Satisfied++;
                }

                // like CoffeeGameFlow.CardFull / OfferCard with AutoCardInput: always raise, hand out every card
                if (card == CardEvent.Full)
                {
                    if (stats.WeekCards.Contains(guest.Card)) stats.UpsOfWeekStartCards++;
                    else stats.UpsOfNewCards++;
                    RegularsMechanic.Raise(run, runMech.Run, guest.Card, place.Random);
                    stats.LevelUps++;
                    stats.WeekUps++;
                }
                else if (satisfied && RegularsMechanic.CanGiveCard(runMech.Run, guest))
                {
                    RegularsMechanic.GiveCard(run, runMech.Run, guest, place.Random);
                    stats.CardsGiven++;
                    stats.WeekGiven++;
                    PassTick(run.Regulars.GiveCardTicks, hype, queue, clock, place, stats);
                }

                // like CoffeeGameFlow.Invite with AutoCardInput: every satisfied regular while invitations last
                if (BotInvites && RegularsMechanic.CanInvite(run, runMech.Run, day, guest, satisfied))
                {
                    RegularsMechanic.Invite(run, runMech.Run, day, guest);
                    stats.Invites++;
                    PassTick(run.Regulars.InviteTicks, hype, queue, clock, place, stats);
                }

                queue.LeaveCounter(day);
            }

            stats.SentHome += queue.Close(day); // like CoffeeGameFlow.Shift: closing time, the rest of the line goes home
            stats.EndStreak(); // a stretch of the top band ends with the shift
        }

        /// <summary>
        /// Greedy's compliment (follow-up audit 2026-12-15 § 24): the forecast of the whole serve — the saucer, the additive
        /// about to be added, a regular's plus, the milk penalty — against the expectation; the cheapest compliment that
        /// closes the gap, none when the guest is satisfied without one or can never be (water, a defect).
        /// </summary>
        public static Compliment BotCompliment(RunDescription run, Guest guest, DrinkInProgress drink, float accuracy, int additive,
            PantryStock stock)
        {
            if (!drink.IsAsOrdered || drink.HasDefect) return Compliment.None; // a cookie does not fix a defect
            var planned = PresentationMechanic.Evaluate(run.Serve, accuracy, true, Compliment.None);
            AdditiveMechanic.AddTo(planned, run.Additives, drink, additive);
            var quality = ServeMechanic.Forecast(run, guest, drink, planned.Lines);
            if (quality >= guest.Expectation) return Compliment.None;
            if (stock.Cookies > 0 && quality + run.Serve.CookiePlus >= guest.Expectation) return Compliment.Cookie;
            if (stock.Chocolates > 0 && quality + run.Serve.ChocolatePlus >= guest.Expectation) return Compliment.Chocolate;
            return Compliment.None;
        }

        private static void PassTick(int ticks, HypeMechanic hype, QueueMechanic queue, ActionClock clock,
            PlaceState place, PlaceStats stats)
        {
            stats.ActionTicks += ticks;
            for (var i = 0; i < ticks && !clock.IsShiftOver; i++) // after closing time the line stands still (the game too)
            {
                var band = hype.Band(place.Hype).Name;
                stats.TicksPerBand[band] = stats.TicksPerBand.GetValueOrDefault(band) + 1;
                stats.HypeTick(hype.Band(place.Hype) == hype.Band(float.MaxValue));
                queue.PassTick(clock, place, out var left);
                stats.Left += left;
            }
        }

        /// <summary>
        /// The index of the guest the bot takes, from what is seen of the line (GuestInfo). Regulars first (the star and
        /// the order on the card). Fast takes the shortest known order, Greedy the dearest by the stub quality per step (a
        /// rough guess, not the score of the real mini-games); with no order known both take the least patient guest, ties
        /// in line order. Fifo takes the first.
        /// </summary>
        public static int Choose(BotStrategy bot, IReadOnlyList<GuestInfo> line, float stubQuality)
        {
            var candidates = Enumerable.Range(0, line.Count).ToList();
            if (candidates.Any(i => line[i].Card != null)) candidates = candidates.Where(i => line[i].Card != null).ToList();
            if (bot == BotStrategy.Fifo) return candidates[0];
            var known = candidates.Where(i => line[i].Order != null).ToList();
            if (known.Count == 0) return Best(candidates, i => -line[i].Patience); // nothing known: the most urgent
            return bot switch
            {
                BotStrategy.Fast => Best(known, i => -line[i].Order.Steps.Count),
                BotStrategy.Greedy or BotStrategy.GreedyOracle => Best(known, i => line[i].Order.BasePrice + line[i].Order.Steps.Count * stubQuality),
                _ => throw new ArgumentOutOfRangeException(nameof(bot), bot, null)
            };
        }

        /// <summary>The first index with the highest score (ties: line order).</summary>
        private static int Best(List<int> indices, Func<int, float> score)
        {
            var best = indices[0];
            var bestScore = score(best);
            foreach (var i in indices)
            {
                var s = score(i);
                if (s > bestScore)
                {
                    best = i;
                    bestScore = s;
                }
            }

            return best;
        }

        /// <summary>What a water drink ran out of: every missing ingredient of the order at once.</summary>
        public static Shortage ShortageOf(PantryStock stock, DrinkInProgress drink) =>
            (PantryMechanic.HasCoffee(stock, drink) ? Shortage.None : Shortage.Coffee)
            | (PantryMechanic.HasMilk(stock, drink) ? Shortage.None : Shortage.Milk)
            | (PantryMechanic.HasCupIngredient(stock, drink) ? Shortage.None : Shortage.Ingredient);

        /// <summary>The p-th percentile (0..1) by linear interpolation between the closest ranks; 0 for no values.</summary>
        public static float Percentile(IEnumerable<float> values, float p)
        {
            var sorted = values.OrderBy(v => v).ToList();
            if (sorted.Count == 0) return 0f;
            var rank = p * (sorted.Count - 1);
            var low = (int)Math.Floor(rank);
            var high = Math.Min(low + 1, sorted.Count - 1);
            return sorted[low] + (sorted[high] - sorted[low]) * (rank - low);
        }

        /// <summary>The numbers of plan task 18 over the runs of one strategy.</summary>
        public class BotSummary
        {
            public int Runs;
            public float RetryLimitPercent;   // runs stopped by the retry limit
            public float DaysPlayed;          // per run, failed weeks included
            public float DaysCounted;         // per run, the buyout weeks only
            public float IncomeMean, IncomeMedian, IncomeP10, IncomeP90; // income per played day, by run
            public int Served, Satisfied, Left, SentHome, DefectsServed, Water;
            public readonly Dictionary<Shortage, int> WaterBy = new();
            public int L1Weeks, UpsOfWeekStartCards, UpsOfNewCards, UpsLostOnRollback, CardsGiven, CardsLostOnRollback;
            public readonly List<int> Streaks = new();
        }

        public static BotSummary Summarize(IReadOnlyList<SimRunResult> results)
        {
            var all = results.SelectMany(r => r.Places).ToList();
            var income = results.Select(r => r.IncomePerPlayedDay).ToList();
            var s = new BotSummary
            {
                Runs = results.Count,
                RetryLimitPercent = results.Count == 0 ? 0f : 100f * results.Count(r => r.Stuck) / results.Count,
                DaysPlayed = results.Count == 0 ? 0f : (float)results.Average(r => r.DaysPlayed),
                DaysCounted = results.Count == 0 ? 0f : (float)results.Average(r => r.Places.Sum(p => p.DaysInSuccessfulWeek)),
                IncomeMean = income.Count == 0 ? 0f : income.Average(),
                IncomeMedian = Percentile(income, 0.5f),
                IncomeP10 = Percentile(income, 0.1f),
                IncomeP90 = Percentile(income, 0.9f),
                Served = all.Sum(p => p.Served),
                Satisfied = all.Sum(p => p.Satisfied),
                Left = all.Sum(p => p.Left),
                SentHome = all.Sum(p => p.SentHome),
                DefectsServed = all.Sum(p => p.DefectsServed),
                Water = all.Sum(p => p.Water),
                L1Weeks = all.Sum(p => p.L1Weeks),
                UpsOfWeekStartCards = all.Sum(p => p.UpsOfWeekStartCards),
                UpsOfNewCards = all.Sum(p => p.UpsOfNewCards),
                UpsLostOnRollback = all.Sum(p => p.UpsLostOnRollback),
                CardsGiven = all.Sum(p => p.CardsGiven),
                CardsLostOnRollback = all.Sum(p => p.CardsLostOnRollback),
            };
            foreach (var (shortage, n) in all.SelectMany(p => p.WaterBy)) s.WaterBy[shortage] = s.WaterBy.GetValueOrDefault(shortage) + n;
            s.Streaks.AddRange(all.SelectMany(p => p.TopHypeStreaks));
            return s;
        }

        /// <summary>«кофе+молоко» for a combination of shortages.</summary>
        public static string ShortageName(Shortage s) => string.Join("+", new[]
        {
            s.HasFlag(Shortage.Coffee) ? "кофе" : null, s.HasFlag(Shortage.Milk) ? "молоко" : null,
            s.HasFlag(Shortage.Ingredient) ? "ингредиент" : null
        }.Where(n => n != null));

        public static string SummaryText(BotSummary s)
        {
            var streaks = s.Streaks.Select(x => (float)x).ToList();
            var water = s.WaterBy.Count == 0 ? "none" : string.Join(", ", s.WaterBy.OrderBy(p => (int)p.Key).Select(p => $"{ShortageName(p.Key)} {p.Value}"));
            return $"Summary of {s.Runs} runs: days played {s.DaysPlayed:F1} per run (counted, buyout weeks only: {s.DaysCounted:F1}); " +
                   $"runs stopped by the retry limit {s.RetryLimitPercent:F0}%. " +
                   $"Income per played day by run: mean {s.IncomeMean:F1}, median {s.IncomeMedian:F1}, p10 {s.IncomeP10:F1}, p90 {s.IncomeP90:F1}. " +
                   $"Served {s.Served}: satisfied {(s.Served == 0 ? 0f : 100f * s.Satisfied / s.Served):F1}%, " +
                   $"defects served (a player would redo them) {s.DefectsServed}; left {s.Left} of {s.Served + s.Left} guests " +
                   $"({(s.Served + s.Left == 0 ? 0f : 100f * s.Left / (s.Served + s.Left)):F1}%), sent home at closing time {s.SentHome}. " +
                   $"Water {s.Water} (one per guest) — ran out of: {water}. " +
                   $"Cards: level-ups of week-start cards {s.UpsOfWeekStartCards} (L1 observations {s.L1Weeks}), of cards given that week " +
                   $"{s.UpsOfNewCards}; undone by failed weeks: {s.UpsLostOnRollback} level-ups, {s.CardsLostOnRollback} of {s.CardsGiven} cards given. " +
                   $"Top hype stretches: {s.Streaks.Count}, ticks median {Percentile(streaks, 0.5f):F0}, p90 {Percentile(streaks, 0.9f):F0}, " +
                   $"max {(s.Streaks.Count == 0 ? 0 : s.Streaks.Max())}.";
        }

        public static string Report(RunDescription run, int runsPerBot = 100, int startSeed = 1)
        {
            var sb = new StringBuilder();
            var violations = new List<string>();
            var incomePerDayByBot = new Dictionary<BotStrategy, float>();
            var regularsByBot = new Dictionary<BotStrategy, float>();
            sb.AppendLine("# Balance report");
            sb.AppendLine();
            sb.AppendLine($"Runs per bot: {runsPerBot}, start seed: {startSeed}. Stub quality {run.StubStationQuality}, bot spread {BotSpread}, dose spread {DoseSpread} g, tilt spread {TiltSpread}, temp spread {TempSpread} °C, foam spread {FoamSpread}, latte coverage spread {CoverageSpread}, latte distance spread {DistanceSpread}, " +
                          $"{run.TicksPerShift} ticks per shift, {run.DaysPerWeek} days per week.");
            sb.AppendLine("Bots choose by what the player sees in the line (GuestInfo: patience, expectation, a regular's order; " +
                          "a stranger's order is hidden — Fast and Greedy then take the least patient). " +
                          "GreedyOracle sees the hidden orders: the old Greedy, for comparison only.");

            foreach (BotStrategy bot in Enum.GetValues(typeof(BotStrategy)))
            {
                var results = new List<SimRunResult>();
                for (var i = 0; i < runsPerBot; i++) results.Add(RunOne(run, bot, startSeed + i));

                sb.AppendLine();
                sb.AppendLine($"## Bot: {bot}");
                sb.AppendLine();
                sb.AppendLine("| # | Place | visits % | step | D | buyout | menu | avg days | % day-1 buyout | avg retries | income/day | satisfied % | left % | water % | coffee/day | milk/day | shop/day | shop % | regulars % | regular served % | cards given | L1→L2 week % | stuck % |");
                sb.AppendLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|");
                for (var p = 0; p < run.Places.Count; p++)
                {
                    var stats = results.SelectMany(r => r.Places).Where(s => s.PlaceIndex == p).ToList();
                    if (stats.Count == 0) continue;
                    var ok = stats.Where(s => !s.Stuck && s.DaysInSuccessfulWeek > 0).ToList();
                    var avgDays = ok.Count == 0 ? 0f : (float)ok.Average(s => s.DaysInSuccessfulWeek);
                    var firstDay = ok.Count == 0 ? 0f : 100f * ok.Count(s => s.DaysInSuccessfulWeek == 1) / ok.Count;
                    var retries = ok.Count == 0 ? 0f : (float)ok.Average(s => s.WeeksPlayed - 1);
                    var days = stats.SelectMany(s => s.IncomePerDay).ToList();
                    var income = days.Count == 0 ? 0f : (float)days.Average();
                    var served = stats.Sum(s => s.Served);
                    var left = stats.Sum(s => s.Left);
                    var satisfiedPct = served == 0 ? 0f : 100f * stats.Sum(s => s.Satisfied) / served;
                    var leftPct = served + left == 0 ? 0f : 100f * left / (served + left);
                    var stuckPct = 100f * stats.Count(s => s.Stuck) / stats.Count;
                    var waterPct = served == 0 ? 0f : 100f * stats.Sum(s => s.Water) / served;
                    var coffeePerDay = days.Count == 0 ? 0f : (float)stats.Sum(s => s.CoffeeUsed) / days.Count;
                    var milkPerDay = days.Count == 0 ? 0f : (float)stats.Sum(s => s.MilkUsed) / days.Count;
                    var shopPerDay = days.Count == 0 ? 0f : (float)stats.Sum(s => s.ShopSpent) / days.Count;
                    var shopPct = income <= 0f ? 0f : 100f * shopPerDay / income;
                    var regularsPct = served == 0 ? 0f : 100f * stats.Sum(s => s.RegularsServed) / served;
                    var cardsGiven = (float)stats.Sum(s => s.CardsGiven) / stats.Count;
                    var visits = stats.Sum(s => s.RegularVisits);
                    var visitServedPct = visits == 0 ? 0f : 100f * stats.Sum(s => s.RegularsServed) / visits;
                    var l1Weeks = stats.Sum(s => s.L1Weeks);
                    var levelUpPct = l1Weeks == 0 ? 0f : 100f * stats.Sum(s => s.L1Ups) / l1Weeks;
                    var name = run.Places[p].Name;
                    var difficulty = DifficultyScripts.DifficultyMechanic.For(run, p);
                    var visitedPct = 100f * stats.Count / results.Count;
                    var step = (float)stats.Average(s => s.Step);
                    var menu = (float)stats.Average(s => s.Menu);
                    sb.AppendLine($"| {p} | {name} | {visitedPct:F0} | {step:F1} | {difficulty.Overall:F2} | {difficulty.BuyoutPrice} | {menu:F1} | {avgDays:F2} | {firstDay:F0} | {retries:F2} | {income:F1} | {satisfiedPct:F0} | {leftPct:F0} | {waterPct:F1} | {coffeePerDay:F1} | {milkPerDay:F1} | {shopPerDay:F1} | {shopPct:F0} | {regularsPct:F0} | {visitServedPct:F0} | {cardsGiven:F1} | {levelUpPct:F0} | {stuckPct:F0} |");

                    if (waterPct > MaxWaterPercent) violations.Add($"{bot}: «{name}» runs out of ingredients ({waterPct:F1}% served water)");

                    if (stuckPct > 0) violations.Add($"{bot}: «{name}» impossible within the retry limit ({stuckPct:F0}% of runs stuck)");
                    else if (avgDays < 1.5f) violations.Add($"{bot}: «{name}» trivial (avg {avgDays:F2} days)");
                    if (retries > 1f) violations.Add($"{bot}: «{name}» too hard (avg {retries:F2} failed weeks)");
                }

                var allDays = results.SelectMany(r => r.Places).SelectMany(s => s.IncomePerDay).ToList();
                incomePerDayByBot[bot] = allDays.Count == 0 ? 0f : (float)allDays.Average();
                var stuckRuns = 100f * results.Count(r => r.Stuck) / results.Count;
                sb.AppendLine();
                sb.AppendLine($"Totals: avg cafes on the path {results.Average(r => r.Places.Count):F1}, avg days for the run (bought-out weeks) {results.Average(r => r.TotalDays):F1}, " +
                              $"avg income/day {incomePerDayByBot[bot]:F1}, runs stuck {stuckRuns:F0}%, " +
                              $"progression: income/day in the final cafe {Progression(results):F2}× the first (goal ≥ {MinProgression:0.#}×).");
                if (Progression(results) < MinProgression)
                    violations.Add($"{bot}: progression {Progression(results):F2}× — income/day in the final cafe below {MinProgression:0.#}× the first");
                sb.AppendLine();
                var levels = results.SelectMany(r => r.FinalLevels).ToList();
                var all = results.SelectMany(r => r.Places).ToList();
                var allL1 = all.Sum(s => s.L1Weeks);
                var allVisits = all.Sum(s => s.RegularVisits);
                var allL2 = all.Sum(s => s.L2Weeks);
                regularsByBot[bot] = allL1 == 0 ? 0f : 100f * all.Sum(s => s.L1Ups) / allL1;
                sb.AppendLine($"Regulars over the run: L1→L2 within a week {regularsByBot[bot]:F0}% of level 1 cards, " +
                              $"L2→L3 {(allL2 == 0 ? 0f : 100f * all.Sum(s => s.L2Ups) / allL2):F1}% of level 2 cards, " +
                              $"visits served {(allVisits == 0 ? 0f : 100f * all.Sum(s => s.RegularsServed) / allVisits):F0}%, " +
                              $"invitations {(float)all.Sum(s => s.Invites) / Math.Max(1, all.Sum(s => s.IncomePerDay.Count)):F1}/day" +
                              (BotInvites ? "" : " (bots do not invite)") + ".");
                sb.AppendLine($"Regulars at the end of the run: avg {(float)levels.Count / results.Count:F1} cards, by level " +
                              string.Join(" / ", Enumerable.Range(1, run.Regulars.MaxLevel).Select(l =>
                                  $"L{l} {(float)levels.Count(x => x == l) / results.Count:F1}")) + ".");
                var asked = all.Sum(s => s.AdditivesAdded + s.AdditivesMissing);
                var missingPct = asked == 0 ? 0f : 100f * all.Sum(s => s.AdditivesMissing) / asked;
                var allServed = all.Sum(s => s.Served);
                sb.AppendLine($"Additives: asked with {(allServed == 0 ? 0f : 100f * asked / allServed):F0}% of drinks served, " +
                              $"missing (none left) {missingPct:F1}% of those.");
                if (missingPct > MaxAdditiveMissingPercent)
                    violations.Add($"{bot}: additives run out ({missingPct:F1}% of the asked ones missing)");
                var weeks = all.Sum(s => s.WeeksPlayed);
                var allIncome = all.Sum(s => s.IncomePerDay.Sum());
                sb.AppendLine($"Equipment: {(float)all.Sum(s => s.EquipmentBought) / Math.Max(1, weeks):F1} pieces bought per week, " +
                              $"{(allIncome <= 0 ? 0f : 100f * all.Sum(s => s.EquipmentSpent) / allIncome):F1}% of the income, " +
                              $"its plus {(allServed == 0 ? 0f : all.Sum(s => s.EquipmentPlus) / allServed):F1} per drink served" +
                              (BotBuysEquipment ? "" : " (bots do not buy equipment)") + ".");
                sb.AppendLine();
                sb.AppendLine(SummaryText(Summarize(results))); // plan task 18: played days, income spread, water reasons, cards, streaks
                sb.AppendLine();
                sb.AppendLine("Ticks per hype band: " + string.Join(", ",
                    results.SelectMany(r => r.Places).SelectMany(s => s.TicksPerBand)
                        .GroupBy(kv => kv.Key).Select(g => $"{g.Key} {g.Sum(kv => kv.Value)}")));
            }

            // plan task 18: the cost of the hands' mistakes, the same seeds and roads (the road random is apart from the hands)
            sb.AppendLine();
            sb.AppendLine("## Руки бота: контроль и новичок");
            sb.AppendLine();
            sb.AppendLine($"Fifo, the same {runsPerBot} seeds. Control: the dial on the target, the cup in the centre. Novice (an assumption, " +
                          $"no playtest measurements yet): the dial off by up to {NoviceGrindSpread}, the cup up to {NoviceSaucerSpread:P0} of the reach.");
            var (grindBefore, saucerBefore) = (GrindSpread, SaucerSpread);
            List<SimRunResult> control = null;
            foreach (var (label, grind, saucer) in new[] { ("Control", 0f, 0f), ("Novice", NoviceGrindSpread, NoviceSaucerSpread) })
            {
                GrindSpread = grind;
                SaucerSpread = saucer;
                var hands = Enumerable.Range(0, runsPerBot).Select(i => RunOne(run, BotStrategy.Fifo, startSeed + i)).ToList();
                sb.AppendLine();
                sb.AppendLine($"**{label}.** " + SummaryText(Summarize(hands)));
                if (label == "Control") control = hands;
            }

            (GrindSpread, SaucerSpread) = (grindBefore, saucerBefore);

            // follow-up audit 2026-12-15 § 25: what a recipe earns per tick of the barista, net of the supplies
            sb.AppendLine();
            sb.AppendLine("## Рецепты: доход за ход");
            sb.AppendLine();
            sb.AppendLine("Fifo, control hands, drinks served as ordered. Ticks from taking the order to the serve. Supplies: a portion of " +
                          "coffee, milk and the cup ingredient at the cheapest shop price per portion.");
            sb.AppendLine();
            sb.AppendLine("| Recipe | served | income/drink | ticks/drink | supplies/drink | net/tick |");
            sb.AppendLine("|---|---|---|---|---|---|");
            foreach (var row in RecipeRows(run, control))
                sb.AppendLine($"| {row.Name} | {row.Served} | {row.Income:F1} | {row.Ticks:F1} | {row.Supplies:F1} | {row.NetPerTick:F2} |");

            sb.AppendLine();
            sb.AppendLine("## Цели баланса");
            sb.AppendLine();
            var greedy = incomePerDayByBot[BotStrategy.Greedy];
            var fast = incomePerDayByBot[BotStrategy.Fast];
            sb.AppendLine($"Greedy income/day {greedy:F1} vs Fast {fast:F1} (neither should dominate).");
            if (greedy > fast * 1.3f) violations.Add("Greedy dominates Fast (income/day > 1.3x)");
            if (fast > greedy * 1.3f) violations.Add("Fast dominates Greedy (income/day > 1.3x)");
            if (BotBuysEquipment && run.Equipment.Items.Count > 0)
            {
                // the same Greedy runs without equipment: buying it should shorten the run, not lengthen it
                var with = Enumerable.Range(0, runsPerBot).Select(i => RunOne(run, BotStrategy.Greedy, startSeed + i)).ToList();
                BotBuysEquipment = false;
                List<SimRunResult> without;
                try
                {
                    without = Enumerable.Range(0, runsPerBot).Select(i => RunOne(run, BotStrategy.Greedy, startSeed + i)).ToList();
                }
                finally
                {
                    BotBuysEquipment = true;
                }

                var daysWith = with.Average(r => r.TotalDays);
                var daysWithout = without.Average(r => r.TotalDays);
                sb.AppendLine($"Equipment pays back: Greedy runs {daysWith:F1} days with it, {daysWithout:F1} without " +
                              $"(income/day {with.Average(r => (double)r.TotalIncome / Math.Max(1, r.Places.Sum(p => p.IncomePerDay.Count))):F1} vs " +
                              $"{without.Average(r => (double)r.TotalIncome / Math.Max(1, r.Places.Sum(p => p.IncomePerDay.Count))):F1}).");
                if (daysWith > daysWithout) violations.Add($"Equipment does not pay back: the run takes {daysWith:F1} days with it, {daysWithout:F1} without");
                if (daysWith < daysWithout * (1f - MaxEquipmentGainShare))
                    violations.Add($"Equipment dominates: the run takes {daysWith:F1} days with it, {daysWithout:F1} without (> {MaxEquipmentGainShare:P0} shorter)");
            }

            sb.AppendLine("L1→L2 within a week: " + string.Join(", ", regularsByBot.Select(kv => $"{kv.Key} {kv.Value:F0}%")) +
                          $" (goal 60–70%, allowed {MinLevelUpPercent:F0}–{MaxLevelUpPercent:F0}%).");
            foreach (var (bot, pct) in regularsByBot)
                if (pct < MinLevelUpPercent || pct > MaxLevelUpPercent)
                    violations.Add($"{bot}: level 2 within a week for {pct:F0}% of level 1 cards (goal 60–70%)");
            sb.AppendLine();
            if (violations.Count == 0) sb.AppendLine("No violations.");
            foreach (var v in violations.Distinct()) sb.AppendLine("- " + v);
            return sb.ToString();
        }

        /// <summary>
        /// Income per day in the final cafe of the path over the first (Docs/Progression.md): the run should get richer.
        /// The final is any cafe of the last act (the map), so it is the last cafe of every completed run.
        /// </summary>
        /// <summary>Per recipe over the runs: served, income and ticks a drink, supplies a drink, net income a tick.</summary>
        public static List<(string Name, int Served, float Income, float Ticks, float Supplies, float NetPerTick)> RecipeRows(
            RunDescription run, IReadOnlyList<SimRunResult> results)
        {
            float PerPortion(ShopLotKind kind, int index = -1) => run.Shop.Catalog
                .Where(l => l.Kind == kind && (index < 0 || l.Index == index) && l.Portions > 0)
                .Select(l => (float)l.Price / l.Portions).DefaultIfEmpty(0f).Min();
            var rows = new List<(string, int, float, float, float, float)>();
            var stats = results.SelectMany(r => r.Places).SelectMany(p => p.Recipes).GroupBy(kv => kv.Key);
            foreach (var g in stats.OrderBy(g => run.Menu.FindIndex(m => m.Name == g.Key)))
            {
                var recipe = run.Menu.First(m => m.Name == g.Key);
                var served = g.Sum(kv => kv.Value.Served);
                var income = g.Sum(kv => kv.Value.Income) / served;
                var ticks = (float)g.Sum(kv => kv.Value.Ticks) / served;
                var supplies = recipe.Steps.Sum(step => step switch
                {
                    StationId.TakeCoffee => PerPortion(ShopLotKind.CoffeeJar),
                    StationId.TakeMilk => PerPortion(ShopLotKind.MilkCarton),
                    StationId.AddToCup => PerPortion(ShopLotKind.CupIngredient, recipe.Ingredient),
                    _ => 0f
                });
                rows.Add((g.Key, served, income, ticks, supplies, (income - supplies) / ticks));
            }

            return rows;
        }

        public static float Progression(List<SimRunResult> results)
        {
            static float Income(IEnumerable<PlaceStats> stats) => (float)stats.SelectMany(s => s.IncomePerDay).DefaultIfEmpty(0).Average();
            var first = Income(results.Select(r => r.Places[0]));
            return first <= 0f ? 0f : Income(results.Where(r => r.Completed).Select(r => r.Places[^1])) / first;
        }

        public static string WriteReport(RunDescription run, int runsPerBot = 100, int startSeed = 1)
        {
            var report = Report(run, runsPerBot, startSeed);
            var dir = Path.Combine(Directory.GetCurrentDirectory(), "Docs", "Balance");
            Directory.CreateDirectory(dir);
            var path = Path.Combine(dir, "BalanceReport.md");
            File.WriteAllText(path, report);
            var violations = report.Split('\n').Count(l => l.StartsWith("- "));
            return $"{path}: {violations} balance violations";
        }

        [MenuItem("SibJam26/Balance Simulator/Run Report")]
        public static void RunReportMenu()
        {
            var run = AssetDatabase.LoadAssetAtPath<RunDescription>("Assets/Descriptions/Run/RunDescription.asset");
            Debug.Log(WriteReport(run));
        }
    }
}
