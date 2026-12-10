using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using DependencyGraph;
using NUnit.Framework;

namespace DependencyGraphTests
{
    public class DependencyGraphTests
    {
        private static ContextGraph _graph;

        private static ContextGraph Graph => _graph ??= ArchitectureDoc.BuildProjectGraph();

        [Test]
        public void UsageByMethod_AttributesUsesToTheEnclosingMethod()
        {
            const string text =
                "class Flow {\n" +
                "    private readonly Tracker Stages = new Tracker();\n" +
                "    public async UniTask Run(CancellationToken ct)\n" +
                "    {\n" +
                "        _game.Shop.Open();\n" +
                "        var x = _game.Run.Place;\n" +
                "    }\n" +
                "    private void Close() => _game.Shop.Close();\n" +
                "}\n";
            var use = ProjectSources.UsageByMethod(text, new Regex(@"\b_game\.(\w+)"));

            CollectionAssert.AreEqual(new[] { "Run", "Close" }, use["Shop"]);
            CollectionAssert.AreEqual(new[] { "Run" }, use["Run"]);
        }

        [Test]
        public void StripComments_RemovesLineAndBlockComments()
        {
            var text = ProjectSources.StripComments("a(); // GrindMechanic.Eased\n/* ShopMechanic.Buy\n */b();");
            Assert.AreEqual("a(); \nb();", text);
        }

        [Test]
        public void Members_HaveTheirKinds()
        {
            Assert.AreEqual(NodeKind.Data, Graph["Run"].Kind);
            Assert.AreEqual(NodeKind.State, Graph["Pointer"].Kind);
            Assert.AreEqual(NodeKind.Infrastructure, Graph["Clock"].Kind);
            Assert.AreEqual(NodeKind.View, Graph["ShopViewMechanic"].Kind);
            Assert.AreEqual(NodeKind.Mechanic, Graph["RunMechanic"].Kind);
            Assert.AreEqual(NodeKind.Input, Graph["CardInput"].Kind);
            Assert.AreEqual(NodeKind.Station, Graph["Stations"].Kind);
            Assert.IsFalse(Graph.Has("IdleTickSeconds"), "a number is not a node");
        }

        [Test]
        public void ConstructorParameters_BecomeEdges_InterfacesResolveToTheMember()
        {
            CollectionAssert.Contains(Graph["ShopViewMechanic"].DependsOn, "PointerMechanic");
            CollectionAssert.Contains(Graph["ShopViewMechanic"].DependsOn, "Run");
            // GrindStation takes IFocus and a Func<PlaceState>: the focus is a member, the place is data
            CollectionAssert.Contains(Graph["GrindStation"].DependsOn, "FocusMechanic");
            CollectionAssert.Contains(Graph["GrindStation"].Data, "PlaceState");
        }

        [Test]
        public void Interfaces_ListTheirImplementations_TheGameOneGivesTheEdges()
        {
            var card = Graph["CardInput"];
            CollectionAssert.Contains(card.Implementations, "ClickCardInput");
            CollectionAssert.Contains(card.Implementations, "AutoCardInput (автоигра)");
            CollectionAssert.Contains(Graph["Counter"].DependsOn, "Stations");
        }

        [Test]
        public void StationTable_PointsAtTheGameStations_AutoPlayOnesAreListed()
        {
            CollectionAssert.Contains(Graph["Stations"].DependsOn, "GrindStation");
            CollectionAssert.Contains(Graph["Stations"].Implementations, "StubStation (автоигра)");
            Assert.IsFalse(Graph.Has("StubStation"));
        }

        [Test]
        public void StaticMechanics_AreCalled_FromStationsAndTheFlow()
        {
            CollectionAssert.Contains(Graph["GrindStation"].Calls, "GrindMechanic");
            Assert.AreEqual(NodeKind.Static, Graph["RunScreenMechanic"].Kind);
            CollectionAssert.Contains(Graph["RunScreenMechanic"].UsedIn, "CoffeeGameFlow.PlayRun");
        }

        [Test]
        public void FlowRunnerAndScene_UsesAreFound()
        {
            CollectionAssert.Contains(Graph["RunScreenViewMechanic"].UsedIn, "CoffeeGameFlow.ShowRunScreen");
            CollectionAssert.Contains(Graph["ShopViewMechanic"].UsedIn, "LoadGameComponent.Update");
            CollectionAssert.Contains(Graph["ShopViewMechanic"].Scene, "GameScene: SetContainer(ShopView)");
            CollectionAssert.Contains(Graph["StartGameMechanic"].Scene, "MainMenuScene: SetButtonContainer(StartButtonContainer)");
        }

        [Test]
        public void ArchitectureDoc_IsCurrent()
        {
            var expected = ArchitectureDoc.Text(Graph).Replace("\r\n", "\n");
            Assert.IsTrue(File.Exists(ArchitectureDoc.FullPath), $"{ArchitectureDoc.RelativePath} is missing: menu SibJam26/Dependency Graph/Write Architecture.md");
            var actual = File.ReadAllText(ArchitectureDoc.FullPath).Replace("\r\n", "\n");
            Assert.AreEqual(expected, actual,
                $"{ArchitectureDoc.RelativePath} is stale: menu SibJam26/Dependency Graph/Write Architecture.md");
        }

        [Test]
        public void EveryDrawnEdge_PointsAtANode()
        {
            foreach (var n in Graph.Nodes)
            foreach (var d in n.DependsOn.Concat(n.Calls))
                Assert.IsTrue(Graph.Has(d), $"{n.Name} → {d}");
        }
    }
}
