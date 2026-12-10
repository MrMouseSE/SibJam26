using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEngine;

namespace DependencyGraph
{
    /// <summary>What a node is; the order is the order of the report.</summary>
    public enum NodeKind
    {
        Data,           // ScriptableObject descriptions
        State,          // *Component: data of the game and the scene views
        Infrastructure, // clocks
        Input,          // what the player does: interface members, a click and an auto-play implementation
        Station,        // the station table and the stations of the game
        View,           // *ViewMechanic: draws a scene view
        Mechanic,       // logic with state
        Static          // static *Mechanic: pure logic, called directly
    }

    /// <summary>A member of the composition root, a station or a static mechanic.</summary>
    public class GraphNode
    {
        public string Name;
        public Type Type;
        public NodeKind Kind;
        public bool IsMember;                                // a field or property of the composition root
        public readonly List<string> DependsOn = new();      // nodes passed to the constructor
        public readonly List<string> Calls = new();          // static mechanics its source calls
        public readonly List<string> Data = new();           // constructor parameters that are not nodes
        public readonly List<string> Implementations = new(); // of an interface member, or the auto-play stations
        public readonly List<string> UsedIn = new();         // "CoffeeGameFlow.Evening", "LoadGameComponent.Update"
        public readonly List<string> Scene = new();          // "GameScene: SetContainer(ShopView)"

        public string TypeName => ContextGraph.TypeName(Type);
        public string Label => TypeName == Name ? Name : $"{Name}: {TypeName}";
    }

    /// <summary>
    /// The dependency graph of the composition root (GameContext): every member, the stations of its station table
    /// and the static mechanics, with constructor dependencies (reflection), static calls, the methods of the flow
    /// and the runner that use them and the scene containers that wire them (sources).
    /// </summary>
    public class ContextGraph
    {
        /// <summary>Who uses the members: class and the name it calls the composition root by.</summary>
        public static readonly (string cls, string receiver)[] Users =
        {
            ("CoffeeGameFlow", "_game"),
            ("LoadGameComponent", "_context")
        };

        /// <summary>Scene containers that pass their views to the members.</summary>
        public static readonly (string cls, string scene)[] SceneContainers =
        {
            ("GameSystemContainer", "GameScene"),
            ("MainMenuSystemContainer", "MainMenuScene")
        };

        public readonly List<GraphNode> Nodes;
        private readonly Dictionary<string, GraphNode> _byName;

        private ContextGraph(List<GraphNode> nodes)
        {
            Nodes = nodes.OrderBy(n => n.Kind).ThenBy(n => n.Name, StringComparer.Ordinal).ToList();
            _byName = Nodes.ToDictionary(n => n.Name);
        }

        public GraphNode this[string name] => _byName[name];
        public bool Has(string name) => _byName.ContainsKey(name);

        /// <summary>Nodes that depend on or call the node.</summary>
        public IEnumerable<GraphNode> Dependents(string name) =>
            Nodes.Where(n => n.DependsOn.Contains(name) || n.Calls.Contains(name));

        /// <summary>Nodes nothing points at: no dependent, no use in the flow or the runner, no scene wiring.</summary>
        public IEnumerable<GraphNode> Unused() =>
            Nodes.Where(n => !Dependents(n.Name).Any() && n.UsedIn.Count == 0 && n.Scene.Count == 0);

        public static ContextGraph Build(Type root, ProjectSources sources)
        {
            var nodes = new List<GraphNode>();
            foreach (var f in root.GetFields(BindingFlags.Public | BindingFlags.Instance))
                AddMember(nodes, f.Name, f.FieldType);
            foreach (var p in root.GetProperties(BindingFlags.Public | BindingFlags.Instance))
                AddMember(nodes, p.Name, p.PropertyType);
            var members = nodes.ToList();
            var types = root.Assembly.GetTypes().Where(t => !t.IsAbstract && !t.IsInterface && !t.IsGenericTypeDefinition).ToList();

            // the station table: its game stations become nodes, the auto-play ones are listed
            foreach (var table in members.Where(n => n.Kind == NodeKind.Station))
            {
                var element = table.Type.GetGenericArguments().Last();
                foreach (var impl in types.Where(element.IsAssignableFrom).OrderBy(t => t.Name, StringComparer.Ordinal))
                {
                    if (IsAutoPlay(impl))
                    {
                        table.Implementations.Add($"{impl.Name} (автоигра)");
                        continue;
                    }
                    nodes.Add(new GraphNode { Name = impl.Name, Type = impl, Kind = NodeKind.Station });
                    table.DependsOn.Add(impl.Name);
                }
            }

            // constructor dependencies: a parameter is a member whose type fits it, else data
            foreach (var node in nodes)
            {
                foreach (var type in ConstructedTypes(node, types))
                {
                    var ctor = type.GetConstructors(BindingFlags.Public | BindingFlags.Instance)
                        .OrderByDescending(c => c.GetParameters().Length).FirstOrDefault();
                    if (ctor == null) continue;
                    foreach (var parameter in ctor.GetParameters())
                    {
                        var p = Unwrap(parameter.ParameterType);
                        if (p.IsPrimitive || p.IsEnum || p == typeof(string)) continue;
                        var fits = members.Where(m => m != node && p.IsAssignableFrom(m.Type)).ToList();
                        if (fits.Count == 0) AddOnce(node.Data, TypeName(p));
                        foreach (var m in fits) AddOnce(node.DependsOn, m.Name);
                    }
                }
                if (node.Type.IsInterface)
                    foreach (var impl in types.Where(node.Type.IsAssignableFrom).OrderBy(t => t.Name, StringComparer.Ordinal))
                        node.Implementations.Add(IsAutoPlay(impl) ? $"{impl.Name} (автоигра)" : impl.Name);
            }

            // static mechanics: those the nodes, the flow or the runner call, and what they call in turn
            var statics = root.Assembly.GetTypes()
                .Where(t => t.IsAbstract && t.IsSealed && t.Name.EndsWith("Mechanic")).ToDictionary(t => t.Name);
            var staticUse = new Regex(@"(?<![\w.])(\w+Mechanic)\.");
            var pending = new Queue<GraphNode>(nodes);
            while (pending.Count > 0)
            {
                var node = pending.Dequeue();
                foreach (var type in ConstructedTypes(node, types))
                {
                    var text = sources.Of(type.Name);
                    if (text == null) continue;
                    foreach (Match m in staticUse.Matches(text))
                    {
                        var name = m.Groups[1].Value;
                        if (!statics.ContainsKey(name) || name == node.Name) continue;
                        AddOnce(node.Calls, name);
                        if (nodes.All(n => n.Name != name)) pending.Enqueue(AddStatic(nodes, statics[name]));
                    }
                }
            }

            // where the flow and the runner use them
            foreach (var (cls, receiver) in Users)
            {
                var text = sources.Of(cls) ?? throw new InvalidOperationException($"No source of {cls}");
                var memberUse = ProjectSources.UsageByMethod(text, new Regex($@"\b{Regex.Escape(receiver)}\.(\w+)"));
                foreach (var (name, methods) in memberUse.Select(kv => (kv.Key, kv.Value)))
                    if (members.Any(m => m.Name == name))
                        foreach (var method in methods) AddOnce(nodes.First(n => n.Name == name).UsedIn, $"{cls}.{method}");
                foreach (var (name, methods) in ProjectSources.UsageByMethod(text, staticUse).Select(kv => (kv.Key, kv.Value)))
                {
                    if (!statics.ContainsKey(name)) continue;
                    var node = nodes.FirstOrDefault(n => n.Name == name) ?? AddStatic(nodes, statics[name]);
                    foreach (var method in methods) AddOnce(node.UsedIn, $"{cls}.{method}");
                }
            }

            // what the scene containers wire
            var wiring = new Regex(@"\bcontext\.(\w+)\.(\w+)\(([^;]*)\);");
            foreach (var (cls, scene) in SceneContainers)
            {
                var text = sources.Of(cls) ?? throw new InvalidOperationException($"No source of {cls}");
                foreach (Match m in wiring.Matches(text))
                {
                    var node = nodes.FirstOrDefault(n => n.IsMember && n.Name == m.Groups[1].Value);
                    if (node != null) AddOnce(node.Scene, $"{scene}: {m.Groups[2].Value}({Regex.Replace(m.Groups[3].Value.Trim(), @"\s+", " ")})");
                }
            }
            return new ContextGraph(nodes);
        }

        private static void AddMember(List<GraphNode> nodes, string name, Type type)
        {
            if (type.IsPrimitive || type.IsEnum || type == typeof(string)) return;
            nodes.Add(new GraphNode { Name = name, Type = type, Kind = KindOf(type), IsMember = true });
        }

        private static GraphNode AddStatic(List<GraphNode> nodes, Type type)
        {
            var node = new GraphNode { Name = type.Name, Type = type, Kind = NodeKind.Static };
            nodes.Add(node);
            return node;
        }

        public static NodeKind KindOf(Type t)
        {
            if (typeof(ScriptableObject).IsAssignableFrom(t)) return NodeKind.Data;
            if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(Dictionary<,>)) return NodeKind.Station;
            if (t.IsInterface) return NodeKind.Input;
            if (t.Name.EndsWith("Component")) return NodeKind.State;
            if (t.Name.EndsWith("Clock")) return NodeKind.Infrastructure;
            if (t.Name.EndsWith("ViewMechanic")) return NodeKind.View;
            return NodeKind.Mechanic;
        }

        /// <summary>The classes a node stands for: the game implementations of an interface, else its own type.</summary>
        private static IEnumerable<Type> ConstructedTypes(GraphNode node, List<Type> types)
        {
            if (node.Kind == NodeKind.Station && node.IsMember) return Array.Empty<Type>();
            if (node.Type.IsInterface) return types.Where(t => node.Type.IsAssignableFrom(t) && !IsAutoPlay(t));
            return new[] { node.Type };
        }

        /// <summary>Dev / CLI auto-play and stubs: listed, not drawn.</summary>
        public static bool IsAutoPlay(Type t) => t.Name.StartsWith("Auto") || t.Name.StartsWith("Stub");

        private static Type Unwrap(Type t) =>
            t.IsGenericType && t.GetGenericTypeDefinition() == typeof(Func<>) ? t.GetGenericArguments()[0] : t;

        public static string TypeName(Type t) =>
            t.IsGenericType
                ? $"{t.Name.Substring(0, t.Name.IndexOf('`'))}<{string.Join(", ", t.GetGenericArguments().Select(TypeName))}>"
                : t.Name;

        private static void AddOnce(List<string> list, string item)
        {
            if (!list.Contains(item)) list.Add(item);
        }
    }
}
