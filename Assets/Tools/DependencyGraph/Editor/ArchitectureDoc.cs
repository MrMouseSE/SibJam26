using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using GameStartupScripts;
using UnityEditor;
using UnityEngine;

namespace DependencyGraph
{
    /// <summary>
    /// Docs/Architecture.md: how to find anything, the mermaid graph of the logic and the table of every member of
    /// GameContext. Generated from the code; the test ArchitectureDoc_IsCurrent fails when it is stale.
    /// </summary>
    public static class ArchitectureDoc
    {
        public const string RelativePath = "Docs/Architecture.md";

        public static string ProjectRoot => Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        public static string FullPath => Path.Combine(ProjectRoot, RelativePath);

        public static ContextGraph BuildProjectGraph() =>
            ContextGraph.Build(typeof(GameContext), ProjectSources.Load(ProjectRoot));

        [MenuItem("SibJam26/Dependency Graph/Write Architecture.md")]
        public static void Write()
        {
            File.WriteAllText(FullPath, Text(BuildProjectGraph()));
            Debug.Log($"[DependencyGraph] {RelativePath} written");
        }

        private static readonly Dictionary<NodeKind, string> KindNames = new()
        {
            [NodeKind.Data] = "Данные",
            [NodeKind.State] = "Состояние",
            [NodeKind.Infrastructure] = "Инфраструктура",
            [NodeKind.Input] = "Ввод",
            [NodeKind.Station] = "Станции",
            [NodeKind.View] = "Экраны",
            [NodeKind.Mechanic] = "Механики",
            [NodeKind.Static] = "Чистая логика"
        };

        public static string KindName(NodeKind kind) => KindNames[kind];

        /// <summary>Kinds drawn in the graph: the logic. Data, state and clocks are only in the table.</summary>
        public static bool IsDrawn(NodeKind kind) => kind >= NodeKind.Input;

        public static string Text(ContextGraph graph)
        {
            var sb = new StringBuilder();
            sb.Append("# Архитектура: граф зависимостей\n\n");
            sb.Append("> Сгенерировано из кода: меню `SibJam26/Dependency Graph/Write Architecture.md` или кнопка в окне\n");
            sb.Append("> `SibJam26/Dependency Graph`. Руками не править: тест `ArchitectureDoc_IsCurrent` падает, если файл устарел.\n\n");

            sb.Append("## Как найти что угодно\n\n");
            sb.Append("| Вопрос | Где смотреть |\n|---|---|\n");
            sb.Append("| **Где** живёт X | `GameContext`: каждый член — поле, зависимости — параметры конструктора (таблица ниже) |\n");
            sb.Append("| **Когда** работает X | `CoffeeGameFlow` — весь проход игры сверху вниз; `LoadGameComponent.Update` — покадровый список (колонка «Где работает») |\n");
            sb.Append("| **Что** делает X | `XMechanic` рядом с `XComponent` (данные) и `XContainer` (ссылки сцены, колонка «Сцена») |\n\n");

            sb.Append("## Граф логики\n\n");
            sb.Append("Стрелка `A --> B`: A получает B в конструктор. Пунктир `A -.-> B`: A вызывает чистую логику B.\n");
            sb.Append("Данные, состояние и часы — только в таблице; автоигра и заглушки — в колонке «Реализации».\n\n");
            sb.Append("```mermaid\nflowchart LR\n");
            foreach (var group in graph.Nodes.Where(n => IsDrawn(n.Kind)).GroupBy(n => n.Kind))
            {
                sb.Append($"  subgraph {group.Key}[\"{KindName(group.Key)}\"]\n");
                foreach (var n in group) sb.Append($"    {n.Name}[\"{Escape(n.Label)}\"]\n");
                sb.Append("  end\n");
            }
            foreach (var n in graph.Nodes.Where(n => IsDrawn(n.Kind)))
            {
                foreach (var d in n.DependsOn.Where(d => IsDrawn(graph[d].Kind))) sb.Append($"  {n.Name} --> {d}\n");
                foreach (var c in n.Calls) sb.Append($"  {n.Name} -.-> {c}\n");
            }
            sb.Append("```\n\n");

            sb.Append("## Все узлы\n\n");
            sb.Append("| Узел | Вид | Зависит от | От него зависят | Вызывает | Данные | Реализации | Где работает | Сцена |\n");
            sb.Append("|---|---|---|---|---|---|---|---|---|\n");
            foreach (var n in graph.Nodes)
                sb.Append($"| `{n.Label}` | {KindName(n.Kind)} | {List(n.DependsOn)} | {List(graph.Dependents(n.Name).Select(d => d.Name).ToList())} | {List(n.Calls)} | {List(n.Data)} | " +
                          $"{List(n.Implementations)} | {List(n.UsedIn)} | {List(n.Scene)} |\n");

            var unused = graph.Unused().ToList();
            sb.Append("\n## Ни с чем не связаны\n\n");
            sb.Append("Узлы без зависимых, без вызова из потока и раннера и без подключения в сцене — кандидаты на удаление\n");
            sb.Append("или на проверку, что их используют иначе (рефлексия, тесты, editor-тулы).\n\n");
            if (unused.Count == 0) sb.Append("Нет.\n");
            foreach (var n in unused) sb.Append($"- `{n.Label}` ({KindName(n.Kind)})\n");
            return sb.ToString();
        }

        private static string List(List<string> items) =>
            items.Count == 0 ? "" : string.Join(", ", items.Select(i => $"`{i.Replace("|", "\\|")}`"));

        private static string Escape(string label) => label.Replace("<", "#lt;").Replace(">", "#gt;").Replace("\"", "#quot;");
    }
}
