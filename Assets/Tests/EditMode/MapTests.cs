using System.IO;
using System.Linq;
using MapScripts;
using NUnit.Framework;
using RunScripts;
using UnityEngine;

namespace Tests.EditMode
{
    /// <summary>The city map (Docs/Progression.md, stage 2): generator, path, save.</summary>
    public class MapTests
    {
        private static RunDescription Real =>
            UnityEditor.AssetDatabase.LoadAssetAtPath<RunDescription>("Assets/Descriptions/Run/RunDescription.asset");

        [Test]
        public void RealData_ThousandSeeds_GiveGoodMaps()
        {
            var d = Real;
            for (var seed = 1; seed <= 1000; seed++)
            {
                var map = MapMechanic.Generate(d, seed);
                var steps = MapMechanic.Steps(map);
                var at = $"seed {seed}";
                CollectionAssert.AreEquivalent(Enumerable.Range(0, d.Places.Count), map.Select(n => n.Place), at + ": every cafe once");
                Assert.That(steps, Is.InRange(d.Map.MinPath, d.Map.MaxPath), at);
                Assert.AreEqual(0, map[0].Place, at);
                CollectionAssert.AreEqual(new[] { 17, 18, 19 }, map.Where(n => n.Step == steps - 1).Select(n => n.Place),
                    at + ": the final is picked among Аэроклуб, Облако, Звездочёт; За кулисами goes a step earlier");
                Assert.AreEqual(16, map.Single(n => n.Step == steps - 2).Place, at);
                for (var s = 1; s < steps - 1; s++)
                {
                    var step = map.Where(n => n.Step == s).ToList();
                    Assert.That(step.Count, Is.InRange(1, MapSettings.MaxRows), at);
                    Assert.AreEqual(1, step.Select(n => d.Places[n.Place].Act).Distinct().Count(), at + ": one act a step");
                }
                for (var i = 0; i < map.Count; i++)
                {
                    if (map[i].Step < steps - 1) Assert.IsNotEmpty(map[i].Next, at);
                    if (i > 0) Assert.IsTrue(map.Any(n => n.Next.Contains(i)), at + ": reachable");
                    Assert.IsTrue(map[i].Next.All(t => map[t].Step == map[i].Step + 1), at);
                }
                for (var i = 0; i < map.Count; i++)
                    Assert.IsTrue(map[i].Next.All(t => map[t].Place > map[i].Place), at + ": the cafes go in the order of the city");
                var acts = Enumerable.Range(1, steps - 2).Select(s => d.Places[map.First(n => n.Step == s).Place].Act).ToList();
                CollectionAssert.IsOrdered(acts, at + ": acts in order");
            }
        }

        [Test]
        public void Roads_NeverCross()
        {
            var d = Real;
            for (var seed = 1; seed <= 300; seed++)
            {
                var map = MapMechanic.Generate(d, seed);
                for (var s = 0; s < MapMechanic.Steps(map) - 1; s++)
                {
                    var roads = map.Where(n => n.Step == s).SelectMany(n => n.Next.Select(t => (a: n.Row, b: map[t].Row))).ToList();
                    Assert.IsFalse(roads.Any(r => roads.Any(o => r.a < o.a && r.b > o.b)), $"seed {seed}, step {s}");
                }
            }
        }

        [Test]
        public void SameSeed_SameMap_OtherSeeds_OtherMaps()
        {
            var d = Real;
            string Json(int seed) => string.Join("|", MapMechanic.Generate(d, seed).Select(JsonUtility.ToJson));
            Assert.AreEqual(Json(7), Json(7));
            Assert.Greater(Enumerable.Range(1, 20).Select(Json).Distinct().Count(), 15);
        }

        [Test]
        public void Map_SurvivesTheSave()
        {
            var run = RunMechanic.NewRun(Real, 3);
            var copy = run.Clone();
            Assert.AreEqual(run.Map.Count, copy.Map.Count);
            CollectionAssert.AreEqual(run.Map[0].Next, copy.Map[0].Next);
            Assert.AreEqual(run.Seed, copy.Seed);
        }

        [Test]
        public void WalkingAPath_BuyingEveryCafe_WinsTheRun()
        {
            var d = ScriptableObject.CreateInstance<RunDescription>();
            for (var i = 0; i < 5; i++) d.Places.Add(new PlaceInfo { Name = "К" + i, BuyoutPrice = 10, Act = 1 });
            var path = Path.Combine(Application.temporaryCachePath, "map_test_run.json");
            var store = new RunSaveStore(path);
            store.Delete(); // the main file, its copy (.bak) and a cut write: a leftover copy would load a finished run
            var mech = new RunMechanic(d, store, new Seeds());
            mech.LoadOrNew();
            var steps = MapMechanic.Steps(mech.Run.Map);
            Assert.AreEqual(3, steps, "the last 3 of the act are the final, the 4th a step before: 1 + 1 + 1");

            for (var s = 0; s < steps; s++)
            {
                Assert.IsFalse(mech.IsRunComplete);
                mech.StartWeek();
                mech.AddToWallet(10f);
                Assert.IsTrue(mech.EndDay());
                if (!mech.IsRunComplete) mech.Choose(MapMechanic.BotChoice(mech.Run, new SeededRandom(s)));
            }
            Assert.IsTrue(mech.IsRunComplete);
            Assert.That(mech.Run.PlaceIndex, Is.InRange(2, 4), "a final cafe");
            Assert.AreEqual(steps, mech.Run.Path.Select(n => mech.Run.Map[n].Step).Distinct().Count(), "one cafe a step");
            store.Delete();
            Object.DestroyImmediate(d);
        }

        [Test]
        public void Labels_ShowTheRecipeAndTheBuyout()
        {
            var d = Real;
            var run = RunMechanic.NewRun(d, 5);
            var beach = run.Map.First(n => d.Places[n.Place].Name == "Пляж");
            var label = MapMechanic.Label(d, beach);
            StringAssert.Contains("Пляж", label);
            StringAssert.Contains("★ Гляссе", label);
            StringAssert.Contains(DifficultyScripts.DifficultyMechanic.For(d, beach.Place).BuyoutPrice.ToString(), label);
            StringAssert.StartsWith("Карта города: кофейня 2 из ", MapMechanic.Title(run));
        }

        private class Seeds : ISeedSource
        {
            public int NextSeed() => 5;
        }
    }
}

