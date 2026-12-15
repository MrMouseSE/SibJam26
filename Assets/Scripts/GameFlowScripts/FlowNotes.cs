using System;
using System.Collections.Generic;
using PointerScripts;
using StationScripts;

namespace GameFlowScripts
{
    /// <summary>What the diagnostics of a stuck order show (audit 2026-12-15 § 4, plan task 12).</summary>
    public enum FlowNote
    {
        Station,  // the station running now
        Waiting,  // the item and the slot the station waits for (PortafilterMechanic.TryPlace, ServeStation)
        Stock,    // what the order still needs from the stock
        Refused   // the last drop or click that did nothing, and why
    }

    /// <summary>
    /// The diagnostic lines of the current stage: a [Flow] line is written only when one changes, never per frame;
    /// StageTracker.Stage clears them, so a served or refused guest and a replayed week leave nothing stale.
    /// Reads only: no random, no game state changes.
    /// </summary>
    public class FlowNotes
    {
        private readonly string[] _lines = new string[Enum.GetValues(typeof(FlowNote)).Length];
        private readonly Action<string> _log;
        private DragItemKind? _waitingKind;
        private ControlId _waitingSlot;

        public FlowNotes(Action<string> log)
        {
            _log = log;
        }

        public string this[FlowNote note] => _lines[(int)note];

        public void Set(FlowNote note, string text)
        {
            if (_lines[(int)note] == text) return;
            _lines[(int)note] = text;
            if (text != null) _log($"[Flow] {note}: {text}");
        }

        /// <summary>Each frame (the runner): copies what the stations wait for; formats text only when it changes.</summary>
        public void Watch(DragComponent drag)
        {
            if (drag.ExpectedKind == _waitingKind && drag.ExpectedSlot == _waitingSlot) return;
            _waitingKind = drag.ExpectedKind;
            _waitingSlot = drag.ExpectedSlot;
            Set(FlowNote.Waiting, _waitingKind == null ? null : $"{_waitingKind} → {_waitingSlot}");
        }

        public void Clear()
        {
            Array.Clear(_lines, 0, _lines.Length);
            _waitingKind = null;
            _waitingSlot = default;
        }

        /// <summary>The lines set now, for the crash report and the State Debugger.</summary>
        public IEnumerable<string> Lines()
        {
            for (var i = 0; i < _lines.Length; i++)
                if (_lines[i] != null) yield return $"{(FlowNote)i}: {_lines[i]}";
        }
    }

    /// <summary>The counter's feedback that also keeps the last refusal in the notes (once per change).</summary>
    public class NotedCounterFeedback : ICounterFeedback
    {
        private readonly ICounterFeedback _screen;
        private readonly FlowNotes _notes;

        public NotedCounterFeedback(ICounterFeedback screen, FlowNotes notes)
        {
            _screen = screen;
            _notes = notes;
        }

        public void ShowTargets(DrinkInProgress drink, IReadOnlyCollection<StationId> accepted, DragItemKind? carried) =>
            _screen.ShowTargets(drink, accepted, carried);

        public void ShowRefusal(string reason)
        {
            _notes.Set(FlowNote.Refused, reason);
            _screen.ShowRefusal(reason);
        }
    }
}
