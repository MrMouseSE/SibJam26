// After a scenario: removes the saves it made, only if guard.cs marked the folder.
var dir = UnityEngine.Application.persistentDataPath;
var marker = System.IO.Path.Combine(dir, "playtest-hand.marker");
if (!System.IO.File.Exists(marker)) return "no marker: nothing removed";
var saves = System.IO.Directory.GetFiles(dir, "run.json*");
foreach (var f in saves) System.IO.File.Delete(f);
System.IO.File.Delete(marker);
return $"removed {saves.Length} scenario saves";
