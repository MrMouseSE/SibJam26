// Before a scenario: the run must start from a clean save folder without losing a player's run.
// A save left by an earlier scenario carries the marker and is removed; any other save stops the run.
var dir = UnityEngine.Application.persistentDataPath;
var marker = System.IO.Path.Combine(dir, "playtest-hand.marker");
var saves = System.IO.Directory.GetFiles(dir, "run.json*");
if (saves.Length > 0 && !System.IO.File.Exists(marker))
    return $"REFUSED: a player's save is in {dir} — back it up and move it away, then run again";
foreach (var f in saves) System.IO.File.Delete(f);
System.IO.File.WriteAllText(marker, "the saves here belong to a PlaytestHand scenario; cleanup.cs removes them");
return $"clean ({saves.Length} scenario saves removed)";
