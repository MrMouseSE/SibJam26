using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace DependencyGraph
{
    /// <summary>
    /// Browse the composition root: every member of GameContext, the stations and the static mechanics, with what
    /// each depends on, who depends on it, where the flow uses it and which scene wires it. Click a name to jump.
    /// </summary>
    public class DependencyGraphWindow : EditorWindow
    {
        private ContextGraph _graph;
        private ProjectSources _sources;
        private string _search = "";
        private string _selected;
        private Vector2 _scroll;
        private readonly HashSet<string> _open = new();

        [MenuItem("SibJam26/Dependency Graph/Open")]
        public static void Open() => GetWindow<DependencyGraphWindow>("Dependency Graph");

        private void OnEnable() => Rebuild();

        private void Rebuild()
        {
            _sources = ProjectSources.Load(ArchitectureDoc.ProjectRoot);
            _graph = ContextGraph.Build(typeof(GameStartupScripts.GameContext), _sources);
        }

        private void OnGUI()
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                _search = EditorGUILayout.TextField(_search, EditorStyles.toolbarSearchField, GUILayout.MinWidth(160));
                if (GUILayout.Button("Обновить", EditorStyles.toolbarButton, GUILayout.Width(70))) Rebuild();
                if (GUILayout.Button("Записать Architecture.md", EditorStyles.toolbarButton, GUILayout.Width(170)))
                    ArchitectureDoc.Write();
            }

            var unused = new HashSet<string>(_graph.Unused().Select(n => n.Name));
            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            foreach (var group in _graph.Nodes.Where(Matches).GroupBy(n => n.Kind))
            {
                EditorGUILayout.Space(4);
                EditorGUILayout.LabelField(ArchitectureDoc.KindName(group.Key), EditorStyles.boldLabel);
                foreach (var node in group) DrawNode(node, unused.Contains(node.Name));
            }
            EditorGUILayout.EndScrollView();
        }

        private bool Matches(GraphNode n) =>
            _search.Length == 0 || n.Label.IndexOf(_search, System.StringComparison.OrdinalIgnoreCase) >= 0;

        private void DrawNode(GraphNode node, bool unused)
        {
            var open = _open.Contains(node.Name) || node.Name == _selected;
            var title = node.Label + (unused ? "   — ни с чем не связан" : "");
            var now = EditorGUILayout.Foldout(open, title, true);
            if (now != open)
            {
                if (now) _open.Add(node.Name);
                else
                {
                    _open.Remove(node.Name);
                    if (_selected == node.Name) _selected = null;
                }
            }
            if (!now) return;

            EditorGUI.indentLevel++;
            Links("Зависит от", node.DependsOn);
            Links("Вызывает", node.Calls);
            Links("От него зависят", _graph.Dependents(node.Name).Select(n => n.Name).ToList());
            Plain("Данные", node.Data);
            Plain("Реализации", node.Implementations);
            Plain("Где работает", node.UsedIn);
            Plain("Сцена", node.Scene);
            var path = _sources.PathOf(node.Type.IsGenericType ? node.Name : node.Type.Name);
            if (path != null)
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    GUILayout.Space(EditorGUI.indentLevel * 15f);
                    if (GUILayout.Button("Открыть скрипт", GUILayout.Width(120)))
                        AssetDatabase.OpenAsset(AssetDatabase.LoadAssetAtPath<MonoScript>(path));
                    GUILayout.Label(path, EditorStyles.miniLabel);
                }
            }
            EditorGUI.indentLevel--;
        }

        private void Links(string label, List<string> names)
        {
            if (names.Count == 0) return;
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField(label, GUILayout.Width(150));
                using (new EditorGUILayout.VerticalScope())
                {
                    foreach (var row in names.Select((n, i) => (n, i)).GroupBy(x => x.i / 4))
                        using (new EditorGUILayout.HorizontalScope())
                            foreach (var (name, _) in row)
                                if (GUILayout.Button(name, EditorStyles.miniButton, GUILayout.ExpandWidth(false)))
                                    Select(name);
                }
            }
        }

        private static void Plain(string label, List<string> items)
        {
            if (items.Count == 0) return;
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField(label, GUILayout.Width(150));
                EditorGUILayout.LabelField(string.Join("\n", items), EditorStyles.wordWrappedMiniLabel);
            }
        }

        private void Select(string name)
        {
            _selected = name;
            _open.Add(name);
            _search = "";
            GUI.FocusControl(null);
        }
    }
}
