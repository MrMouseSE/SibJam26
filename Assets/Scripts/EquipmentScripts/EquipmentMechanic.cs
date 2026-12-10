using System;
using System.Linq;
using RunScripts;
using StationScripts;

namespace EquipmentScripts
{
    /// <summary>
    /// Equipment of the cafe: bought in the evening shop for this cafe only (PlaceState.Equipment, lost with a failed week
    /// and left behind on the move). The installed piece adds its receipt lines to every step it serves.
    /// </summary>
    public static class EquipmentMechanic
    {
        /// <summary>No piece of this kind bought: the cafe's own equipment, tier 0.</summary>
        public const int None = -1;

        /// <summary>The step a piece serves.</summary>
        public static StationId StepOf(EquipmentPiece piece) => piece switch
        {
            EquipmentPiece.Grinder => StationId.Grind,
            EquipmentPiece.Machine => StationId.Extract,
            EquipmentPiece.Tamper => StationId.Tamp,
            EquipmentPiece.Pitcher => StationId.Steam,
            _ => throw new ArgumentOutOfRangeException(nameof(piece), piece, null)
        };

        /// <summary>Short name of a piece for the HUD.</summary>
        public static string PieceName(EquipmentPiece piece) => piece switch
        {
            EquipmentPiece.Grinder => "кофемолка",
            EquipmentPiece.Machine => "машина",
            EquipmentPiece.Tamper => "темпер",
            EquipmentPiece.Pitcher => "питчер",
            _ => throw new ArgumentOutOfRangeException(nameof(piece), piece, null)
        };

        /// <summary>Index in EquipmentSettings.Items of the installed piece, or None.</summary>
        public static int Installed(PlaceState place, EquipmentPiece piece) =>
            place.Equipment.TryGetValue(piece, out var index) ? index : None;

        public static int Tier(EquipmentSettings s, PlaceState place, EquipmentPiece piece)
        {
            var index = Installed(place, piece);
            return index == None ? 0 : s.Items[index].Tier;
        }

        /// <summary>Only a higher tier than the installed one is worth buying.</summary>
        public static bool IsUpgrade(EquipmentSettings s, PlaceState place, int index) =>
            s.Items[index].Tier > Tier(s, place, s.Items[index].Piece);

        public static void Install(EquipmentSettings s, PlaceState place, int index)
        {
            if (!IsUpgrade(s, place, index)) throw new InvalidOperationException($"{s.Items[index].Name} is not an upgrade");
            place.Equipment[s.Items[index].Piece] = index;
        }

        /// <summary>
        /// The lines of the installed piece that serves this step: its plus and the pro multiplier. Part of the step's
        /// result, so the bin takes them away with the step.
        /// </summary>
        public static void AddTo(StationResult result, EquipmentSettings s, PlaceState place, StationId step)
        {
            foreach (var (piece, index) in place.Equipment.OrderBy(kv => kv.Key))
            {
                if (StepOf(piece) != step) continue;
                var item = s.Items[index];
                if (item.Plus != 0f) result.Lines.Add(ReceiptLine.Add(item.Name, item.Plus));
                if (item.Multiplier != 1f) result.Lines.Add(ReceiptLine.Multiply(item.Name, item.Multiplier));
            }
        }

        /// <summary>Ease of the mini-game of this step from the installed piece; 0 with the cafe's own equipment.</summary>
        public static float Ease(EquipmentSettings s, PlaceState place, StationId step)
        {
            foreach (var (piece, index) in place.Equipment)
                if (StepOf(piece) == step) return s.Items[index].Ease;
            return 0f;
        }

        /// <summary>What gets easier in the mini-game of the piece (the shop tooltip).</summary>
        public static string EaseText(EquipmentPiece piece) => piece switch
        {
            EquipmentPiece.Grinder => "доза сыплется медленнее, шире зона дозы и помола",
            EquipmentPiece.Machine => "стрелка идёт медленнее, зелёная зона шире",
            EquipmentPiece.Tamper => "пузырёк качается и давление растёт медленнее, перекос прощается",
            EquipmentPiece.Pitcher => "молоко греется медленнее, шире зона температуры и пены",
            _ => throw new ArgumentOutOfRangeException(nameof(piece), piece, null)
        };

        /// <summary>HUD line: every piece bought, with stars by tier; empty when nothing is bought.</summary>
        public static string Describe(EquipmentSettings s, PlaceState place) =>
            string.Join(" · ", place.Equipment.OrderBy(kv => kv.Key)
                .Select(kv => PieceName(kv.Key) + " " + new string('★', s.Items[kv.Value].Tier)));
    }
}
