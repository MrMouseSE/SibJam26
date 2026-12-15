using System.Globalization;
using UnityEngine;

namespace StationScripts.GrindScripts
{
    /// <summary>Pure evaluation of the grind: setting and dose.</summary>
    public static class GrindMechanic
    {
        /// <summary>
        /// The grinder of the cafe makes the grind easier: the perfect grind and the good dose are wider by ease, the dose
        /// pours slower by half of it (EquipmentMechanic.Ease).
        /// </summary>
        public static GrindSettings Eased(GrindSettings s, float ease)
        {
            var e = s.Clone();
            e.PerfectTolerance *= 1f + ease;
            e.Tolerance *= 1f + ease;
            e.DosePerfect *= 1f + ease;
            e.DoseWorst *= 1f + ease;
            e.DoseRate *= 1f - ease / 2f;
            return e;
        }

        /// <summary>The drink's own dose target (DrinkRecipe.Dose; 0 keeps the settings'), on a copy.</summary>
        public static GrindSettings ForRecipe(GrindSettings s, DrinkRecipe recipe)
        {
            if (recipe.Dose <= 0f) return s;
            var r = s.Clone();
            r.TargetDose = recipe.Dose;
            return r;
        }

        public static StationResult Evaluate(GrindSettings s, float target, float setting, float dose)
        {
            var result = new StationResult();
            var error = Mathf.Abs(setting - target);
            result.Values[DrinkValues.GrindAccuracy] = Mathf.Clamp01(1f - error / s.Tolerance);
            result.Values[DrinkValues.Dose] = dose;
            result.Values[DrinkValues.DoseAccuracy] = DoseAccuracy(s, dose);

            result.Lines.Add(ReceiptLine.Add("Смолоть: доза " + dose.ToString("0.0", CultureInfo.InvariantCulture) + " г",
                s.MaxPlus * DoseShare(s, dose)));

            if (error <= s.PerfectTolerance)
            {
                result.Lines.Add(ReceiptLine.Multiply("Смолоть: идеальный помол", s.PerfectMultiplier));
                result.Tags.Add("Идеальный помол");
            }
            else
            {
                result.Tags.Add(setting < target ? "Тонкий помол" : "Грубый помол");
            }

            return result;
        }

        public static string ResultText(GrindSettings s, float target, float setting, float dose)
        {
            var text = "Доза " + dose.ToString("0.0", CultureInfo.InvariantCulture) + " г · ";
            var error = Mathf.Abs(setting - target);
            text += error <= s.PerfectTolerance
                ? "помол идеальный ×" + s.PerfectMultiplier.ToString("0.##", CultureInfo.InvariantCulture)
                : setting < target ? "слишком тонко" : "слишком грубо";
            return CanTopUp(s, dose) ? text + "\nМало кофе — зажмите кнопку, чтобы досыпать" : text;
        }

        /// <summary>
        /// Too little coffee in the basket: the grinder adds to the same dose (the jar's portion is already spent at
        /// TakeCoffee, a top-up spends nothing). An over-dose cannot be taken back: the bin and a new portion.
        /// </summary>
        public static bool CanTopUp(GrindSettings s, float dose) => DoseState(s, dose) is GrindDose.Empty or GrindDose.Under;

        /// <summary>1 within DosePerfect of the target, falls to 0 at DoseWorst: narrows the extraction window like the grind.</summary>
        public static float DoseAccuracy(GrindSettings s, float dose) =>
            1f - Mathf.InverseLerp(s.DosePerfect, s.DoseWorst, Mathf.Abs(dose - s.TargetDose));

        /// <summary>Dial angle in degrees for a setting 0..1 (finest to the left, positive).</summary>
        public static float DialAngleOf(GrindSettings s, float setting) => Mathf.Lerp(s.DialAngle, -s.DialAngle, setting);

        /// <summary>Angle of a vector in degrees: 0 is up, counter-clockwise is positive.</summary>
        public static float PointerAngle(Vector2 fromCenter) => Mathf.Atan2(-fromCenter.x, fromCenter.y) * Mathf.Rad2Deg;

        /// <summary>Setting under the pointer angle, snapped to detents; the dead zone keeps the current one.</summary>
        public static float DialSetting(GrindSettings s, float pointerAngle, float current)
        {
            if (Mathf.Abs(pointerAngle) > s.DialAngle) return current;
            var t = Mathf.InverseLerp(s.DialAngle, -s.DialAngle, pointerAngle);
            var snapped = Mathf.Clamp01(Mathf.Round(t / s.DialDetent) * s.DialDetent);
            return Mathf.Round(snapped * 1000f) / 1000f;
        }

        public static GrindDose DoseState(GrindSettings s, float dose)
        {
            if (dose <= 0f) return GrindDose.Empty;
            var error = dose - s.TargetDose;
            if (Mathf.Abs(error) <= 2f * s.DosePerfect) return GrindDose.Good;
            return error < 0f ? GrindDose.Under : GrindDose.Over;
        }

        public static GrindCoarseness Coarseness(GrindSettings s, float target, float setting)
        {
            if (Mathf.Abs(setting - target) <= s.PerfectTolerance * 2f) return GrindCoarseness.Medium;
            return setting < target ? GrindCoarseness.Fine : GrindCoarseness.Coarse;
        }

        private static float DoseShare(GrindSettings s, float dose)
        {
            var doseError = Mathf.Abs(dose - s.TargetDose);
            if (doseError <= s.DosePerfect) return 1f;
            return Mathf.Lerp(1f, s.MinDoseShare, Mathf.InverseLerp(s.DosePerfect, s.DoseWorst, doseError));
        }
    }
}
