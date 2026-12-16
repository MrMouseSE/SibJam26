using System.Collections.Generic;
using System.Linq;
using EquipmentScripts;
using RunScripts;
using ShopScripts;
using StationScripts;
using StationScripts.ExtractScripts;
using StationScripts.GrindScripts;
using UnityEditor;
using UnityEngine;

namespace DataValidator
{
    /// <summary>Editor-only checks of the run data (empty collections, ranges, missing sprites).</summary>
    public static class RunDataValidator
    {
        public static List<string> Validate(RunDescription run)
        {
            var errors = new List<string>();
            if (run.DaysPerWeek <= 0) errors.Add("DaysPerWeek must be > 0");
            if (run.TicksPerShift <= 0) errors.Add("TicksPerShift must be > 0");
            if (run.StubStationQuality < 0) errors.Add("StubStationQuality must be >= 0");
            if (run.TrashTicks < 0) errors.Add("TrashTicks must be >= 0");
            if (run.RefuseTicks < 0) errors.Add("RefuseTicks must be >= 0");

            if (run.Places.Count == 0) errors.Add("Places is empty");
            for (var i = 0; i < run.Places.Count; i++)
            {
                var p = run.Places[i];
                var where = $"Places[{i}] «{p.Name}»";
                if (string.IsNullOrEmpty(p.Name)) errors.Add($"Places[{i}]: Name is empty");
                if (p.BuyoutPrice <= 0) errors.Add($"{where}: BuyoutPrice must be > 0");
                if (!SpriteExists("Levels", p.Sprite, "jpg")) errors.Add($"{where}: sprite '{p.Sprite}' not found in Levels");
            }

            ValidateMenu(run, errors);
            ValidateRecipes(run, errors);
            ValidateMap(run, errors);
            ValidateHype(run, errors);
            errors.AddRange(TutorialErrors(run.Tutorial, run.Menu, run.Pantry, run.Guests));

            var q = run.Queue;
            if (q.MaxLength < 1) errors.Add("Queue.MaxLength must be >= 1");
            if (q.GuestsAtOpen < 0 || q.GuestsAtOpen > q.MaxLength) errors.Add("Queue.GuestsAtOpen must be in [0, MaxLength]");
            if (q.ExpectationPerTick < 0) errors.Add("Queue.ExpectationPerTick must be >= 0");
            if (q.TipShare < 0) errors.Add("Queue.TipShare must be >= 0");

            if (run.Guests.Count == 0) errors.Add("Guests is empty");
            for (var i = 0; i < run.Guests.Count; i++)
            {
                var g = run.Guests[i];
                var where = $"Guests[{i}] «{g.Name}»";
                if (string.IsNullOrEmpty(g.Name)) errors.Add($"Guests[{i}]: Name is empty");
                if (g.Weight <= 0) errors.Add($"{where}: Weight must be > 0");
                if (g.Patience <= 0) errors.Add($"{where}: Patience must be > 0");
                if (g.AdditiveChance < 0f || g.AdditiveChance > 1f) errors.Add($"{where}: AdditiveChance must be in [0, 1]");
                if (g.MilkChance < 0f || g.MilkChance > 1f) errors.Add($"{where}: MilkChance must be in [0, 1]");
                if (g.Sprites.Count == 0) errors.Add($"{where}: Sprites is empty");
                foreach (var s in g.Sprites)
                    if (!SpriteExists("Customers", s, "png")) errors.Add($"{where}: sprite '{s}' not found in Customers");
            }

            ValidateExtract(run, errors);
            ValidateGrind(run, errors);
            ValidateTamp(run, errors);
            ValidateSteam(run, errors);
            ValidateLatteArt(run, errors);
            ValidatePourMilk(run, errors);
            ValidatePantry(run, errors);
            ValidateServe(run, errors);
            ValidateWater(run, errors);
            ValidateShop(run, errors);
            ValidateRegulars(run, errors);
            ValidateAdditives(run, errors);
            ValidateAddToCup(run, errors);
            ValidateEquipment(run, errors);
            ValidateDifficulty(run, errors);

            return errors;
        }

        private static void ValidatePantry(RunDescription run, List<string> errors)
        {
            var p = run.Pantry;
            if (p.Jars.Count == 0) errors.Add("Pantry.Jars is empty");
            for (var i = 0; i < p.Jars.Count; i++)
            {
                var j = p.Jars[i];
                var where = $"Pantry.Jars[{i}] «{j.Name}»";
                if (string.IsNullOrEmpty(j.Name)) errors.Add($"Pantry.Jars[{i}]: Name is empty");
                if (string.IsNullOrEmpty(j.Tag)) errors.Add($"{where}: Tag is empty");
                if (j.Sprite == null) errors.Add($"{where}: Sprite is not set");
                if (j.Plus < 0) errors.Add($"{where}: Plus must be >= 0");
                if (j.StartPortions < 0) errors.Add($"{where}: StartPortions must be >= 0");
                if (j.GrindTarget <= 0 || j.GrindTarget >= 1) errors.Add($"{where}: GrindTarget must be in (0, 1)");
                if (j.GrindTarget - run.Grind.PerfectTolerance < 0 || j.GrindTarget + run.Grind.PerfectTolerance > 1)
                    errors.Add($"{where}: GrindTarget ± Grind.PerfectTolerance must stay inside [0, 1]");
            }

            if (p.Milks.Count == 0) errors.Add("Pantry.Milks is empty");
            for (var i = 0; i < p.Milks.Count; i++)
            {
                var m = p.Milks[i];
                var where = $"Pantry.Milks[{i}] «{m.Name}»";
                if (string.IsNullOrEmpty(m.Name)) errors.Add($"Pantry.Milks[{i}]: Name is empty");
                if (string.IsNullOrEmpty(m.Tag)) errors.Add($"{where}: Tag is empty");
                if (m.Sprite == null) errors.Add($"{where}: Sprite is not set");
                if (m.Plus < 0) errors.Add($"{where}: Plus must be >= 0");
                if (m.StartPortions < 0) errors.Add($"{where}: StartPortions must be >= 0");
            }

            if (p.FlySeconds <= 0) errors.Add("Pantry.FlySeconds must be > 0");
            if (p.TiltSeconds <= 0) errors.Add("Pantry.TiltSeconds must be > 0");
            if (p.PourSeconds <= 0) errors.Add("Pantry.PourSeconds must be > 0");
        }

        /// <summary>
        /// The evening shop: every lot is buyable and points at an existing item, every jar, milk and compliment can be
        /// restocked, the evening offer fits the screen (ShopMechanic.MaxLots slots).
        /// </summary>
        private static void ValidateShop(RunDescription run, List<string> errors)
        {
            var s = run.Shop;
            if (s.Catalog.Count == 0)
            {
                errors.Add("Shop.Catalog is empty");
                return;
            }

            // cup ingredients are on sale only while their recipe is open (ShopMechanic.OnSale): the draw must not need them
            var drawable = s.Catalog.Count(l => !l.Shelf && l.Kind != ShopLotKind.CupIngredient);
            var max = System.Math.Min(drawable, ShopMechanic.MaxLots);
            if (s.LotsPerEvening < 1 || s.LotsPerEvening > max)
                errors.Add($"Shop.LotsPerEvening must be in [1, {max}] (lots off the shelf always on sale, ShopMechanic.MaxLots screen slots)");
            if (s.Catalog.Count(l => l.Shelf) > ShopMechanic.MaxShelf)
                errors.Add($"Shop: more than {ShopMechanic.MaxShelf} lots on the base shelf (ShopMechanic.MaxShelf screen slots)");
            foreach (var lot in s.Catalog.Where(l => l.Shelf && !ShopMechanic.IsIngredient(l)))
                errors.Add($"Shop «{lot.Name}»: only ingredients go on the base shelf (it is sold any number of times)");
            for (var i = 0; i < s.Catalog.Count; i++)
            {
                var lot = s.Catalog[i];
                var where = $"Shop.Catalog[{i}] «{lot.Name}»";
                if (string.IsNullOrEmpty(lot.Name)) errors.Add($"Shop.Catalog[{i}]: Name is empty");
                if (lot.Price <= 0) errors.Add($"{where}: Price must be > 0");
                var ingredient = ShopMechanic.IsIngredient(lot);
                if (ingredient && lot.Portions <= 0) errors.Add($"{where}: Portions must be > 0");
                if (!ingredient && lot.Portions != 0) errors.Add($"{where}: Portions must be 0 (not an ingredient)");
                if (lot.Weight <= 0) errors.Add($"{where}: Weight must be > 0");
                if (lot.Sprite == null) errors.Add($"{where}: Sprite is not set");
                var count = lot.Kind switch
                {
                    ShopLotKind.CoffeeJar => run.Pantry.Jars.Count,
                    ShopLotKind.MilkCarton => run.Pantry.Milks.Count,
                    ShopLotKind.Additive => run.Additives.Items.Count,
                    ShopLotKind.CupIngredient => run.AddToCup.Items.Count,
                    ShopLotKind.Equipment => run.Equipment.Items.Count,
                    _ => 1
                };
                if (lot.Index < 0 || lot.Index >= count) errors.Add($"{where}: Index {lot.Index} is out of range for {lot.Kind}");
            }

            for (var j = 0; j < run.Pantry.Jars.Count; j++)
                if (!s.Catalog.Any(l => l.Kind == ShopLotKind.CoffeeJar && l.Index == j))
                    errors.Add($"Shop: no lot restocks Pantry.Jars[{j}] «{run.Pantry.Jars[j].Name}»");
            for (var m = 0; m < run.Pantry.Milks.Count; m++)
                if (!s.Catalog.Any(l => l.Kind == ShopLotKind.MilkCarton && l.Index == m))
                    errors.Add($"Shop: no lot restocks Pantry.Milks[{m}] «{run.Pantry.Milks[m].Name}»");
            if (s.Catalog.All(l => l.Kind != ShopLotKind.Cookie)) errors.Add("Shop: no lot restocks cookies");
            if (s.Catalog.All(l => l.Kind != ShopLotKind.Chocolate)) errors.Add("Shop: no lot restocks chocolates");
            if (s.Catalog.All(l => l.Kind != ShopLotKind.GuestCard)) errors.Add("Shop: no lot sells guest cards");
            if (s.Catalog.All(l => l.Kind != ShopLotKind.CardFileSlot)) errors.Add("Shop: no lot expands the card file");
            for (var i = 0; i < s.Catalog.Count; i++)
                if (s.Catalog[i].PriceStep < 0) errors.Add($"Shop.Catalog[{i}] «{s.Catalog[i].Name}»: PriceStep must be >= 0");
        }

        /// <summary>
        /// Regular guests: every person (customer sprite) belongs to one guest type and has a name, every type has its
        /// level 2 and 3 perks, the card file never takes every person (strangers must still come).
        /// </summary>
        private static void ValidateRegulars(RunDescription run, List<string> errors)
        {
            var r = run.Regulars;
            if (r.VisitChance < 0f || r.VisitChance > 1f) errors.Add("Regulars.VisitChance must be in [0, 1]");
            if (r.ArriveWithin <= 0f || r.ArriveWithin > 1f) errors.Add("Regulars.ArriveWithin must be in (0, 1]");
            if (r.OrdersPerLevel.Count == 0) errors.Add("Regulars.OrdersPerLevel is empty (no level to stamp)");
            for (var i = 0; i < r.OrdersPerLevel.Count; i++)
                if (r.OrdersPerLevel[i] < 1) errors.Add($"Regulars.OrdersPerLevel[{i}] must be >= 1");
            if (r.MaxLevel != 3) errors.Add("Regulars: OrdersPerLevel must have 2 entries (levels 1 and 2; level 3 is the last, GuestTypeInfo.Level2 / Level3)");
            if (r.GiveCardTicks < 0) errors.Add("Regulars.GiveCardTicks must be >= 0");
            if (r.InvitesPerShift < 0) errors.Add("Regulars.InvitesPerShift must be >= 0");
            if (r.InviteTicks < 0) errors.Add("Regulars.InviteTicks must be >= 0");
            if (r.InviteBonus <= 0f) errors.Add("Regulars.InviteBonus must be > 0");
            if (r.InviteSecondVisitChance < 0f || r.InviteSecondVisitChance > 1f) errors.Add("Regulars.InviteSecondVisitChance must be in [0, 1]");
            if (r.InviteMaxChance <= 0f || r.InviteMaxChance >= 1f)
                errors.Add("Regulars.InviteMaxChance must be in (0, 1): an invitation is never a sure visit");

            var sprites = run.Guests.SelectMany(g => g.Sprites).ToList();
            foreach (var dup in sprites.GroupBy(x => x).Where(g => g.Count() > 1))
                errors.Add($"Guests: sprite '{dup.Key}' belongs to several types (a sprite is one person)");
            if (r.MaxCap < new RunState().RegularsCap) errors.Add("Regulars.MaxCap must be >= the start card file (RunState.RegularsCap)");
            if (r.MaxCap >= sprites.Count) errors.Add("Regulars.MaxCap must be below the number of customer sprites (strangers must still come)");
            foreach (var sprite in sprites)
            {
                var names = r.Names.Where(n => n.Sprite == sprite).ToList();
                if (names.Count != 1) errors.Add($"Regulars.Names: sprite '{sprite}' needs exactly one name (has {names.Count})");
                else if (string.IsNullOrEmpty(names[0].Name)) errors.Add($"Regulars.Names: sprite '{sprite}' has an empty name");
            }

            foreach (var n in r.Names)
                if (!sprites.Contains(n.Sprite)) errors.Add($"Regulars.Names: '{n.Sprite}' is not a customer sprite");
            for (var i = 0; i < run.Guests.Count; i++)
            {
                var g = run.Guests[i];
                foreach (var (perk, level) in new[] { (g.Level2, 2), (g.Level3, 3) })
                {
                    var where = $"Guests[{i}] «{g.Name}».Level{level}";
                    if (string.IsNullOrEmpty(perk.Text)) errors.Add($"{where}: Text is empty (the player chooses the level by it)");
                    if (perk.PayMultiplier <= 0f) errors.Add($"{where}: PayMultiplier must be > 0");
                    if (g.Patience + perk.Patience < 1) errors.Add($"{where}: Patience with the perk must stay >= 1");
                }

                var visit = r.VisitChance + g.Level2.VisitChance + g.Level3.VisitChance;
                if (visit >= 1f) errors.Add($"Guests[{i}] «{g.Name}»: visit chance at level 3 is {visit:0.##}, must stay < 1 (a regular may skip a day)");
                else if (visit >= r.InviteMaxChance)
                    errors.Add($"Guests[{i}] «{g.Name}»: visit chance at level 3 is {visit:0.##}, at or above Regulars.InviteMaxChance (an invitation would not help)");
            }
        }

        /// <summary>Water is the way out when ingredients run out: it must be makeable from nothing and not on the menu.</summary>
        private static void ValidateWater(RunDescription run, List<string> errors)
        {
            var w = run.Water;
            if (w == null)
            {
                errors.Add("Water is not set");
                return;
            }

            if (string.IsNullOrEmpty(w.Name)) errors.Add("Water: Name is empty");
            if (w.BasePrice < 0) errors.Add("Water: BasePrice must be >= 0");
            if (w.Cup == null) errors.Add("Water: Cup is not set");
            if (w.Steps.Count != 2 || w.Steps[0] != StationId.Water || w.Steps[1] != StationId.Serve)
                errors.Add("Water: Steps must be exactly [Water, Serve] (no ingredients, it is never out of stock)");
            errors.AddRange(StepOrderErrors("Water", w.Steps));
            if (run.Menu.Contains(w)) errors.Add("Water must not be on the Menu (guests do not order it)");
            for (var i = 0; i < run.Menu.Count; i++)
                if (run.Menu[i].Steps.Contains(StationId.Water)) errors.Add($"Menu[{i}] «{run.Menu[i].Name}»: Water must not be a step of a menu drink");
        }

        private static void ValidateServe(RunDescription run, List<string> errors)
        {
            var s = run.Serve;
            if (s.MinPlus < 0) errors.Add("Serve.MinPlus must be >= 0");
            if (s.MaxPlus < s.MinPlus) errors.Add("Serve: need MaxPlus >= MinPlus");
            if (s.SpoonPlus < 0) errors.Add("Serve.SpoonPlus must be >= 0");
            if (s.PerfectAccuracy <= 0 || s.PerfectAccuracy > 1) errors.Add("Serve.PerfectAccuracy must be in (0, 1]");
            if (s.PerfectMultiplier < 1) errors.Add("Serve.PerfectMultiplier must be >= 1");
            if (s.CookiePlus < 0 || s.ChocolatePlus < 0) errors.Add("Serve: compliment pluses must be >= 0");
            if (s.ComplimentTicks < 0) errors.Add("Serve.ComplimentTicks must be >= 0");
            if (s.StartCookies < 0 || s.StartChocolates < 0) errors.Add("Serve: compliment start stocks must be >= 0");
            if (s.FlySeconds <= 0) errors.Add("Serve.FlySeconds must be > 0");
        }

        private static void ValidatePourMilk(RunDescription run, List<string> errors)
        {
            var p = run.PourMilk;
            if (p.FillSeconds <= 0) errors.Add("PourMilk.FillSeconds must be > 0");
            if (p.AutoStopFill <= 1f) errors.Add("PourMilk.AutoStopFill must be > 1");
            if (p.Falloff <= 0) errors.Add("PourMilk.Falloff must be > 0");
        }

        private static void ValidateLatteArt(RunDescription run, List<string> errors)
        {
            var l = run.LatteArt;
            if (l.PourSeconds <= 0) errors.Add("LatteArt.PourSeconds must be > 0");
            if (l.HitRadius <= 0) errors.Add("LatteArt.HitRadius must be > 0");
            if (l.DotSpacing <= 0) errors.Add("LatteArt.DotSpacing must be > 0");
            if (l.Tolerance <= 0) errors.Add("LatteArt.Tolerance must be > 0");
            if (l.MinTextureShare < 0 || l.MinTextureShare > 1) errors.Add("LatteArt.MinTextureShare must be in [0, 1]");
            if (l.OkQuality < 0 || l.OkQuality >= l.PerfectQuality || l.PerfectQuality > 1) errors.Add("LatteArt: need 0 <= OkQuality < PerfectQuality <= 1");
            if (l.MaxPlus < 0) errors.Add("LatteArt.MaxPlus must be >= 0");
            if (l.HeartMultiplier < 1 || l.TulipMultiplier < 1 || l.RosettaMultiplier < 1) errors.Add("LatteArt: pattern multipliers must be >= 1");
            if (l.ResultSeconds < 0) errors.Add("LatteArt.ResultSeconds must be >= 0");
        }

        private static void ValidateSteam(RunDescription run, List<string> errors)
        {
            var s = run.Steam;
            if (s.HeatRateMin <= 0 || s.HeatRateMin > s.HeatRateMax) errors.Add("Steam: need 0 < HeatRateMin <= HeatRateMax");
            if (!(s.StartTemp < s.OkMin && s.OkMin < s.PerfectMin && s.PerfectMin < s.PerfectMax && s.PerfectMax < s.OkMax && s.OkMax < s.CurdleTemp && s.CurdleTemp <= s.MaxTemp))
                errors.Add("Steam: need StartTemp < OkMin < PerfectMin < PerfectMax < OkMax < CurdleTemp <= MaxTemp");
            if (s.DepthLowY >= s.DepthHighY) errors.Add("Steam: need DepthLowY < DepthHighY");
            if (s.AirDepth <= 0 || s.AirDepth >= 1) errors.Add("Steam.AirDepth must be in (0, 1)");
            if (s.AirRate <= 0) errors.Add("Steam.AirRate must be > 0");
            if (s.FoamTarget <= 0 || s.FoamTarget >= 1) errors.Add("Steam.FoamTarget must be in (0, 1)");
            if (s.FoamPerfect < 0 || s.FoamPerfect >= s.FoamWorst) errors.Add("Steam: need 0 <= FoamPerfect < FoamWorst");
            if (s.MinTempShare < 0 || s.MinTempShare > 1) errors.Add("Steam.MinTempShare must be in [0, 1]");
            if (s.MinFoamShare < 0 || s.MinFoamShare > 1) errors.Add("Steam.MinFoamShare must be in [0, 1]");
            if (s.CurdledMultiplier < 0 || s.CurdledMultiplier > 1) errors.Add("Steam.CurdledMultiplier must be in [0, 1]");
            if (s.MaxPlus < 0) errors.Add("Steam.MaxPlus must be >= 0");
            if (s.PerfectMultiplier < 1) errors.Add("Steam.PerfectMultiplier must be >= 1");
            if (s.ResultSeconds < 0) errors.Add("Steam.ResultSeconds must be >= 0");
        }

        private static void ValidateTamp(RunDescription run, List<string> errors)
        {
            var t = run.Tamp;
            if (t.SwingPeriod <= 0) errors.Add("Tamp.SwingPeriod must be > 0");
            if (t.PressureRateMin <= 0 || t.PressureRateMin > t.PressureRateMax) errors.Add("Tamp: need 0 < PressureRateMin <= PressureRateMax");
            if (t.GreenStart <= 0 || t.GreenStart >= t.GreenEnd || t.GreenEnd >= 1) errors.Add("Tamp: need 0 < GreenStart < GreenEnd < 1");
            if (t.MinPressureShare < 0 || t.MinPressureShare > 1) errors.Add("Tamp.MinPressureShare must be in [0, 1]");
            if (t.MinEvenShare < 0 || t.MinEvenShare > 1) errors.Add("Tamp.MinEvenShare must be in [0, 1]");
            if (t.ChannelEvenness < 0 || t.ChannelEvenness >= t.PerfectEvenness || t.PerfectEvenness > 1) errors.Add("Tamp: need 0 <= ChannelEvenness < PerfectEvenness <= 1");
            if (t.MaxPlus < 0) errors.Add("Tamp.MaxPlus must be >= 0");
            if (t.PerfectMultiplier < 1) errors.Add("Tamp.PerfectMultiplier must be >= 1");
            if (t.ResultSeconds < 0) errors.Add("Tamp.ResultSeconds must be >= 0");
        }

        private static void ValidateExtract(RunDescription run, List<string> errors)
        {
            var e = run.Extract;
            if (e.FillSpeedMin <= 0 || e.FillSpeedMin > e.FillSpeedMax) errors.Add("Extract: need 0 < FillSpeedMin <= FillSpeedMax");
            if (e.PeakStart <= 0 || e.PeakStart >= e.PeakEnd || e.PeakEnd >= 1) errors.Add("Extract: need 0 < PeakStart < PeakEnd < 1");
            if (e.MaxPlus <= 0) errors.Add("Extract.MaxPlus must be > 0");
            if (e.UnderShare < 0 || e.UnderShare > 1) errors.Add("Extract.UnderShare must be in [0, 1]");
            if (e.OverEndShare > e.OverStartShare) errors.Add("Extract.OverEndShare must be <= OverStartShare");
            if (e.BurntMultiplier <= 0 || e.BurntMultiplier > 1) errors.Add("Extract.BurntMultiplier must be in (0, 1]");
            // full ease widens the green zone by half its width on each side: it must still end before the warning
            if (e.WarningStart >= 1 || e.PeakEnd + (e.PeakEnd - e.PeakStart) / 2 >= e.WarningStart)
                errors.Add("Extract: need PeakEnd (fully eased) < WarningStart < 1");
            if (e.ResultSeconds < 0) errors.Add("Extract.ResultSeconds must be >= 0");
            if (e.MinWindowShare <= 0 || e.MinWindowShare > 1) errors.Add("Extract.MinWindowShare must be in (0, 1]");
        }

        private static void ValidateGrind(RunDescription run, List<string> errors)
        {
            var g = run.Grind;
            if (g.DialDetent <= 0 || g.DialDetent > 0.25f) errors.Add("Grind.DialDetent must be in (0, 0.25]");
            if (g.DialAngle <= 45f || g.DialAngle >= 180f) errors.Add("Grind.DialAngle must be in (45, 180)");
            if (g.PerfectTolerance < 0 || g.PerfectTolerance >= g.Tolerance) errors.Add("Grind: need 0 <= PerfectTolerance < Tolerance");
            if (g.PerfectMultiplier < 1) errors.Add("Grind.PerfectMultiplier must be >= 1");
            if (g.TargetDose <= 0 || g.TargetDose >= g.MaxDose) errors.Add("Grind: need 0 < TargetDose < MaxDose");
            if (g.DoseRate <= 0) errors.Add("Grind.DoseRate must be > 0");
            if (g.DosePerfect < 0 || g.DosePerfect >= g.DoseWorst) errors.Add("Grind: need 0 <= DosePerfect < DoseWorst");
            if (g.MaxPlus <= 0) errors.Add("Grind.MaxPlus must be > 0");
            if (g.MinDoseShare < 0 || g.MinDoseShare > 1) errors.Add("Grind.MinDoseShare must be in [0, 1]");
            if (g.ResultSeconds < 0) errors.Add("Grind.ResultSeconds must be >= 0");
        }

        /// <summary>The recipe progression (Docs/Progression.md): starters, weights, signature recipes of cafes.</summary>
        private static void ValidateRecipes(RunDescription run, List<string> errors)
        {
            if (run.Menu.Count > 0 && !run.Menu.Any(m => m.Starter)) errors.Add("Menu: no Starter recipe, a run would open with an empty menu");
            foreach (var group in run.Menu.GroupBy(m => m.Name).Where(g => g.Count() > 1))
                errors.Add($"Menu: «{group.Key}» is there {group.Count()} times (cafes name their recipes)");
            for (var i = 0; i < run.Menu.Count; i++)
                if (run.Menu[i].Weight <= 0f) errors.Add($"Menu[{i}] «{run.Menu[i].Name}»: Weight must be > 0");
            if (run.SignatureRecipeWeight < 1f) errors.Add("SignatureRecipeWeight must be >= 1");
            for (var p = 0; p < run.Places.Count; p++)
            {
                var name = run.Places[p].Recipe;
                if (string.IsNullOrEmpty(name)) continue;
                if (run.Menu.All(m => m.Name != name)) errors.Add($"Places[{p}] «{run.Places[p].Name}»: Recipe «{name}» is not on the Menu");
            }
        }

        /// <summary>
        /// The drink's own shot stays reachable at any equipment level (plan task 14): the moved green zone, fully eased
        /// (half its width wider on each side), stays inside 0..WarningStart; the dose target is between the empty shot and
        /// MaxDose with its perfect band.
        /// </summary>
        public static IEnumerable<string> ShotErrors(string where, DrinkRecipe r, GrindSettings g, ExtractSettings e)
        {
            var half = (e.PeakEnd - e.PeakStart) / 2f;
            if (e.PeakStart + r.ShotShift - half <= 0f || e.PeakEnd + r.ShotShift + half >= e.WarningStart)
                yield return $"{where}: ShotShift {r.ShotShift} moves the green zone off the gauge (0 .. WarningStart, fully eased)";
            if (r.Dose < 0f) yield return $"{where}: Dose must be >= 0 (0 — the grinder's TargetDose)";
            else if (r.Dose > 0f && (r.Dose - g.DosePerfect < e.EmptyShotDose || r.Dose + g.DosePerfect > g.MaxDose))
                yield return $"{where}: Dose {r.Dose} g needs EmptyShotDose <= Dose ± DosePerfect <= MaxDose";
        }

        /// <summary>
        /// The tutorial shift (plan task 16): every lesson orders a starter of the menu (open on the first day), its milk
        /// is a carton of the fridge and goes into a milk drink; the lesson guest is the first guest type, with a sprite.
        /// Checked even while the scenario is off, so switching it on never breaks Play Mode.
        /// </summary>
        public static IEnumerable<string> TutorialErrors(TutorialScripts.TutorialSettings t, List<DrinkRecipe> menu,
            StationScripts.PantryScripts.PantrySettings pantry, List<QueueScripts.GuestTypeInfo> guests)
        {
            if (t.Patience < 1) yield return "Tutorial.Patience must be >= 1";
            if (t.Enabled && t.Lessons.Count == 0) yield return "Tutorial is enabled, but has no lessons";
            if (t.Lessons.Count > 0 && (guests.Count == 0 || guests[0].Sprites.Count == 0))
                yield return "Tutorial: the lesson guest is Guests[0], it needs a sprite";
            for (var i = 0; i < t.Lessons.Count; i++)
            {
                var l = t.Lessons[i];
                var where = $"Tutorial.Lessons[{i}] «{l.Recipe}»";
                var recipe = menu.FirstOrDefault(m => m.Name == l.Recipe);
                if (recipe == null) yield return $"{where}: no such recipe in Menu";
                else if (!recipe.Starter) yield return $"{where}: not a starter — closed on the first day";
                if (string.IsNullOrEmpty(l.Milk)) continue;
                if (pantry.Milks.All(m => m.Name != l.Milk)) yield return $"{where}: no milk «{l.Milk}» in Pantry.Milks";
                if (recipe != null && !recipe.Steps.Contains(StationId.TakeMilk)) yield return $"{where}: asks for milk, the recipe has none";
            }
        }

        private static void ValidateMenu(RunDescription run, List<string> errors)
        {
            if (run.Menu.Count == 0) errors.Add("Menu is empty");
            for (var i = 0; i < run.Menu.Count; i++)
            {
                var r = run.Menu[i];
                var where = $"Menu[{i}] «{r.Name}»";
                if (string.IsNullOrEmpty(r.Name)) errors.Add($"Menu[{i}]: Name is empty");
                if (r.BasePrice < 0) errors.Add($"{where}: BasePrice must be >= 0");
                errors.AddRange(ShotErrors(where, r, run.Grind, run.Extract));
                if (r.Steps.Count == 0)
                {
                    errors.Add($"{where}: Steps is empty");
                    continue;
                }

                var seen = new HashSet<StationId>();
                var serveCount = 0;
                foreach (var s in r.Steps)
                {
                    if (s == StationId.Order) errors.Add($"{where}: Order must not be a step");
                    if (s == StationId.Serve) serveCount++;
                    if (!seen.Add(s)) errors.Add($"{where}: duplicate step {s}");
                }

                if (serveCount != 1) errors.Add($"{where}: Serve must be present exactly once");
                if (serveCount > 0 && r.Cup == null) errors.Add($"{where}: Cup is not set");
                if (r.CupEmpty == null) errors.Add($"{where}: CupEmpty is not set");
                if (r.Steps.Contains(StationId.Extract) && r.CupEspresso == null) errors.Add($"{where}: CupEspresso is not set");
                if (r.Steps[r.Steps.Count - 1] != StationId.Serve) errors.Add($"{where}: last step must be Serve");
                if (seen.Contains(StationId.AddToCup) && (r.Ingredient < 0 || r.Ingredient >= run.AddToCup.Items.Count))
                    errors.Add($"{where}: Ingredient {r.Ingredient} is out of range for AddToCup.Items");

                if (seen.Contains(StationId.PourMilk) || seen.Contains(StationId.LatteArt))
                {
                    var t = r.PourTarget;
                    if (!(t.x > 0f && t.x < t.y && t.y <= 1f)) errors.Add($"{where}: PourTarget must satisfy 0 < x < y <= 1");
                    if (seen.Contains(StationId.PourMilk) && seen.Contains(StationId.LatteArt))
                        errors.Add($"{where}: LatteArt and PourMilk cannot be in one recipe");
                }

                errors.AddRange(StepOrderErrors(where, r.Steps));
            }
        }

        /// <summary>
        /// Every step has its prerequisites (StationRules.Prerequisites) and the writers of the values it reads
        /// (DrinkValues.ReadBy) in the recipe, before it. A missing one is an error too: the runtime only orders the steps
        /// that are there, so a step without its source would read a value nobody wrote (Audit 2026-12-15, validator).
        /// </summary>
        public static List<string> StepOrderErrors(string where, IReadOnlyList<StationId> steps)
        {
            var errors = new List<string>();
            for (var k = 0; k < steps.Count; k++)
            {
                var step = steps[k];
                var needs = new List<(StationId need, string why)>();
                foreach (var pre in StationRules.Prerequisites(step)) needs.Add((pre, "prerequisite"));
                foreach (var (key, writer) in DrinkValues.ReadBy(step))
                {
                    var i = needs.FindIndex(n => n.need == writer);
                    if (i >= 0) needs[i] = (writer, $"{needs[i].why}, writes {key}");
                    else needs.Add((writer, $"writes {key}"));
                }

                foreach (var (need, why) in needs)
                {
                    var at = IndexOf(steps, need);
                    if (at < 0) errors.Add($"{where}: step {step} needs {need} ({why}), it is not in the recipe");
                    else if (at > k) errors.Add($"{where}: step {step} comes before its prerequisite {need} ({why})");
                }
            }

            return errors;
        }

        private static int IndexOf(IReadOnlyList<StationId> steps, StationId id)
        {
            for (var i = 0; i < steps.Count; i++)
                if (steps[i] == id) return i;
            return -1;
        }

        private static void ValidateHype(RunDescription run, List<string> errors)
        {
            var h = run.Hype;
            if (h.Bands.Count == 0) errors.Add("Hype.Bands is empty");
            for (var i = 0; i < h.Bands.Count; i++)
            {
                var b = h.Bands[i];
                var where = $"Hype.Bands[{i}] «{b.Name}»";
                if (string.IsNullOrEmpty(b.Name)) errors.Add($"Hype.Bands[{i}]: Name is empty");
                if (i == 0 && b.MinHype != 0) errors.Add($"{where}: first band MinHype must be 0");
                if (i > 0 && b.MinHype <= h.Bands[i - 1].MinHype) errors.Add($"{where}: MinHype must be strictly increasing");
                if (b.MinHype >= 100) errors.Add($"{where}: MinHype must be < 100");
                if (b.PayMultiplier <= 0) errors.Add($"{where}: PayMultiplier must be > 0");
                if (b.ArrivalsPerTick < 0) errors.Add($"{where}: ArrivalsPerTick must be >= 0");
            }

            if (h.CrashTo < 0 || h.CrashTo > 100) errors.Add("Hype.CrashTo must be in [0, 100]");
            if (h.FreeQueue < 0) errors.Add("Hype.FreeQueue must be >= 0");
            if (h.Refused > 0) errors.Add("Hype.Refused must be <= 0 (a refusal never raises the hype)");
        }

        /// <summary>
        /// Additives: a guest type that asks for them needs a non-empty list (AdditiveMechanic.Order picks from it); every
        /// additive is named, drawn, tastes of something and can be restocked in the shop; the penalties are not rewards.
        /// </summary>
        private static void ValidateAdditives(RunDescription run, List<string> errors)
        {
            var a = run.Additives;
            if (a.Items.Count == 0 && run.Guests.Any(g => g.AdditiveChance > 0f))
                errors.Add("Additives.Items is empty, but some guest types ask for additives (AdditiveChance > 0)");
            if (a.MissingPenalty < 0f) errors.Add("Additives.MissingPenalty must be >= 0");
            if (a.WrongPenalty < 0f) errors.Add("Additives.WrongPenalty must be >= 0");
            if (a.Ticks < 0) errors.Add("Additives.Ticks must be >= 0");
            for (var i = 0; i < a.Items.Count; i++)
            {
                var item = a.Items[i];
                var where = $"Additives.Items[{i}] «{item.Name}»";
                if (string.IsNullOrEmpty(item.Name)) errors.Add($"Additives.Items[{i}]: Name is empty");
                if (item.Plus <= 0f) errors.Add($"{where}: Plus must be > 0");
                if (item.StartPortions < 0) errors.Add($"{where}: StartPortions must be >= 0");
                if (item.Sprite == null) errors.Add($"{where}: Sprite is not set");
                if (!run.Shop.Catalog.Any(l => l.Kind == ShopLotKind.Additive && l.Index == i))
                    errors.Add($"Shop: no lot restocks Additives.Items[{i}] «{item.Name}»");
            }
        }

        /// <summary>
        /// Equipment: every item is named, drawn, of a tier 1–3, one item per piece and tier, adds something (a plus, a
        /// multiplier above 1 or an easier mini-game, never a penalty), a higher tier is not worse than a lower one, and the
        /// shop sells it.
        /// </summary>
        /// <summary>
        /// «Добавить в чашку»: every ingredient has a name, a plus, a start stock, a green band inside the gauge and a lot
        /// that restocks it (the stock is the week's: without a lot the recipe turns into water by mid-week).
        /// </summary>
        private static void ValidateAddToCup(RunDescription run, List<string> errors)
        {
            var s = run.AddToCup;
            if (s.FillSeconds <= 0) errors.Add("AddToCup.FillSeconds must be > 0");
            if (s.AutoStopFill <= 1f) errors.Add("AddToCup.AutoStopFill must be > 1");
            if (s.Falloff <= 0) errors.Add("AddToCup.Falloff must be > 0");
            if (s.MaxPenalty < 0) errors.Add("AddToCup.MaxPenalty must be >= 0");
            if (s.ResultSeconds < 0) errors.Add("AddToCup.ResultSeconds must be >= 0");
            if (s.Items.Count > StationScripts.AddToCupScripts.AddToCupSettings.MaxItems)
                errors.Add($"AddToCup.Items: at most {StationScripts.AddToCupScripts.AddToCupSettings.MaxItems} (slots in the latte art close-up)");
            for (var i = 0; i < s.Items.Count; i++)
            {
                var item = s.Items[i];
                var where = $"AddToCup.Items[{i}] «{item.Name}»";
                if (string.IsNullOrEmpty(item.Name)) errors.Add($"AddToCup.Items[{i}]: Name is empty");
                if (item.Plus <= 0) errors.Add($"{where}: Plus must be > 0");
                if (item.StartPortions < 0) errors.Add($"{where}: StartPortions must be >= 0");
                var t = item.Target;
                if (!(t.x > 0f && t.x < t.y && t.y <= 1f)) errors.Add($"{where}: Target must satisfy 0 < x < y <= 1");
                if (!run.Shop.Catalog.Any(l => l.Kind == ShopLotKind.CupIngredient && l.Index == i))
                    errors.Add($"Shop: no lot restocks AddToCup.Items[{i}] «{item.Name}»");
            }
        }

        private static void ValidateEquipment(RunDescription run, List<string> errors)
        {
            var items = run.Equipment.Items;
            for (var i = 0; i < items.Count; i++)
            {
                var item = items[i];
                var where = $"Equipment.Items[{i}] «{item.Name}»";
                if (string.IsNullOrEmpty(item.Name)) errors.Add($"Equipment.Items[{i}]: Name is empty");
                if (item.Sprite == null) errors.Add($"{where}: Sprite is not set");
                if (item.Tier < 1 || item.Tier > 3) errors.Add($"{where}: Tier must be 1–3");
                if (item.Plus < 0f) errors.Add($"{where}: Plus must be >= 0");
                if (item.Multiplier < 1f) errors.Add($"{where}: Multiplier must be >= 1");
                if (item.Ease < 0f || item.Ease > 0.9f) errors.Add($"{where}: Ease must be in [0, 0.9] (speeds drop by half of it)");
                if (item.Plus == 0f && item.Multiplier == 1f && item.Ease == 0f) errors.Add($"{where}: gives nothing (Plus 0, Multiplier 1, Ease 0)");
                if (items.Take(i).Any(o => o.Piece == item.Piece && o.Tier == item.Tier))
                    errors.Add($"{where}: another item is already {item.Piece} of tier {item.Tier}");
                foreach (var lower in items.Where(o => o.Piece == item.Piece && o.Tier < item.Tier))
                    if (item.Plus < lower.Plus || item.Multiplier < lower.Multiplier || item.Ease < lower.Ease)
                        errors.Add($"{where}: worse than the lower tier «{lower.Name}»");
                if (!run.Shop.Catalog.Any(l => l.Kind == ShopLotKind.Equipment && l.Index == i))
                    errors.Add($"Shop: no lot sells Equipment.Items[{i}] «{item.Name}»");
            }
        }

        /// <summary>
        /// The city map (Docs/Progression.md, stage 2): acts in the order of the cafes, a path length the acts can give,
        /// and the generator on many seeds: every cafe once, steps of 1–3, roads forward without crossings, all reachable.
        /// </summary>
        private static void ValidateMap(RunDescription run, List<string> errors)
        {
            var s = run.Map;
            var n = run.Places.Count;
            if (s.MinPath < 1 || s.MaxPath < s.MinPath) errors.Add("Map: need 1 <= MinPath <= MaxPath");
            if (s.MaxPath > MapScripts.MapSettings.MaxSteps) errors.Add($"Map.MaxPath must be <= {MapScripts.MapSettings.MaxSteps} (columns of the map screen)");
            if (n > MapScripts.MapSettings.MaxSteps * MapScripts.MapSettings.MaxRows) errors.Add("Map: more cafes than nodes on the map screen");
            for (var i = 1; i < n; i++)
            {
                if (run.Places[i].Act < 1) errors.Add($"Places[{i}] «{run.Places[i].Name}»: Act must be >= 1");
                if (i > 1 && run.Places[i].Act < run.Places[i - 1].Act)
                    errors.Add($"Places[{i}] «{run.Places[i].Name}»: Act {run.Places[i].Act} after act {run.Places[i - 1].Act}, acts go in order");
            }
            if (n < 2 || errors.Any(e => e.StartsWith("Map") || e.Contains(": Act "))) return;

            var acts = MapScripts.MapMechanic.Acts(run, out _).Select(a => a.Count).ToList();
            var shortest = 2 + acts.Sum(c => (c + 2) / 3);
            var longest = 2 + acts.Sum(c => (c + 1) / 2);
            if (longest < s.MinPath || shortest > s.MaxPath)
            {
                errors.Add($"Map: the acts give paths of {shortest}–{longest} cafes, outside MinPath…MaxPath {s.MinPath}–{s.MaxPath}");
                return;
            }

            foreach (var e in MapProblems(run, 200)) errors.Add("Map: " + e);
        }

        /// <summary>What is wrong with the maps of the first seeds; empty when all are good (also used by tests).</summary>
        public static List<string> MapProblems(RunDescription run, int seeds)
        {
            var problems = new List<string>();
            for (var seed = 1; seed <= seeds && problems.Count == 0; seed++)
            {
                var map = MapScripts.MapMechanic.Generate(run, seed);
                var steps = MapScripts.MapMechanic.Steps(map);
                var where = $"seed {seed}";
                if (map.Select(x => x.Place).Distinct().Count() != run.Places.Count || map.Count != run.Places.Count)
                    problems.Add($"{where}: not every cafe is on the map once");
                if (steps < run.Map.MinPath || steps > run.Map.MaxPath)
                    problems.Add($"{where}: a path of {steps} cafes, outside {run.Map.MinPath}–{run.Map.MaxPath}");
                MapScripts.MapMechanic.Acts(run, out var final);
                if (map[0].Place != 0 || !map.Where(x => x.Step == steps - 1).Select(x => x.Place).SequenceEqual(final))
                    problems.Add($"{where}: the map must start at the first cafe and end at the final step (the last cafes of the last act)");
                for (var st = 0; st < steps; st++)
                {
                    var nodes = Enumerable.Range(0, map.Count).Where(i => map[i].Step == st).ToList();
                    if (nodes.Count is < 1 or > MapScripts.MapSettings.MaxRows) problems.Add($"{where}: step {st} has {nodes.Count} cafes");
                    if (nodes.Select(i => run.Places[map[i].Place].Act).Distinct().Count() > 1 && st > 0 && st < steps - 1)
                        problems.Add($"{where}: step {st} mixes acts");
                    foreach (var i in nodes)
                    {
                        if (st < steps - 1 && map[i].Next.Count == 0) problems.Add($"{where}: «{run.Places[map[i].Place].Name}» leads nowhere");
                        if (map[i].Next.Any(t => map[t].Step != st + 1)) problems.Add($"{where}: a road skips a step");
                        if (st > 0 && !map.Any(x => x.Next.Contains(i))) problems.Add($"{where}: «{run.Places[map[i].Place].Name}» is unreachable");
                    }
                    var roads = nodes.SelectMany(i => map[i].Next.Select(t => (a: map[i].Row, b: map[t].Row))).ToList();
                    if (roads.Any(r => roads.Any(o => r.a < o.a && r.b > o.b))) problems.Add($"{where}: roads cross after step {st}");
                }
            }
            return problems;
        }

        /// <summary>The difficulty curve (Docs/Difficulty.md): the overall curve in [0, 1], each lever once and in a sane range.</summary>
        private static void ValidateDifficulty(RunDescription run, List<string> errors)
        {
            var s = run.Difficulty;
            if (s.Overall == null || s.Overall.length == 0) errors.Add("Difficulty.Overall: the curve has no keys");
            else
                for (var i = 0; i < run.Places.Count; i++)
                {
                    var v = s.Overall.Evaluate(DifficultyScripts.DifficultyMechanic.X(i));
                    if (v < -0.001f || v > 1.001f) errors.Add($"Difficulty.Overall: {v:0.00} at cafe {i + 1}, must be in [0, 1]");
                }

            for (var n = 0; n < s.Levers.Count; n++)
            {
                var l = s.Levers[n];
                var where = $"Difficulty.Levers[{n}] {l.Lever}";
                if (s.Levers.Take(n).Any(o => o.Lever == l.Lever)) errors.Add($"{where}: the lever is already on the curve");
                if (l.Offset == null) errors.Add($"{where}: Offset is not set");
                if (!l.Enabled) continue;
                if (Mathf.Approximately(l.Easy, l.Hard)) errors.Add($"{where}: Easy equals Hard, the curve changes nothing");
                switch (l.Lever)
                {
                    case DifficultyScripts.DifficultyLever.BuyoutPrice:
                        if (l.Easy <= 0f || l.Hard <= 0f) errors.Add($"{where}: prices must be > 0");
                        break;
                    case DifficultyScripts.DifficultyLever.GuestFlow:
                    case DifficultyScripts.DifficultyLever.Patience:
                    case DifficultyScripts.DifficultyLever.Expectation:
                        if (l.Easy < 0.3f || l.Easy > 3f || l.Hard < 0.3f || l.Hard > 3f) errors.Add($"{where}: multipliers must be in [0.3, 3]");
                        break;
                    case DifficultyScripts.DifficultyLever.MiniGameWindows:
                        if (l.Easy < -0.5f || l.Easy > 0.9f || l.Hard < -0.5f || l.Hard > 0.9f)
                            errors.Add($"{where}: ease must be in [-0.5, 0.9]");
                        var equipment = run.Equipment.Items.Count == 0 ? 0f : run.Equipment.Items.Max(e => e.Ease);
                        if (equipment + Mathf.Max(l.Easy, l.Hard) > 0.9f)
                            errors.Add($"{where}: with the best equipment ({equipment:0.00}) the ease goes above 0.9");
                        break;
                    case DifficultyScripts.DifficultyLever.TopTierEquipmentWeight:
                        if (l.Easy < 0f || l.Hard < 0f) errors.Add($"{where}: weights must be >= 0");
                        break;
                }
            }

            // what the curve makes of the data in every cafe
            for (var i = 0; i < run.Places.Count && run.Guests.Count > 0; i++)
            {
                var d = DifficultyScripts.DifficultyMechanic.For(run, i);
                var shortest = run.Guests.Min(g => DifficultyScripts.DifficultyMechanic.Patience(g.Patience, d));
                if (shortest < 1) errors.Add($"Difficulty: at cafe {i + 1} a guest has patience {shortest}, must be >= 1");
                if (d.BuyoutPrice <= 0) errors.Add($"Difficulty: at cafe {i + 1} the buyout price is {d.BuyoutPrice}, must be > 0");
            }
        }

        private static bool SpriteExists(string folder, string name, string extension) =>
            AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Content/Textures/Sprites/{folder}/{name}.{extension}") != null;
    }
}
