using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace DependencyGraph
{
    /// <summary>
    /// The runtime C# sources by class: file name → text without comments. The graph reads them for what reflection
    /// does not see: which context members a method of the flow touches, which static mechanics a class calls,
    /// which scene container wires which mechanic.
    /// </summary>
    public class ProjectSources
    {
        private readonly Dictionary<string, string> _texts;

        /// <summary>File name without extension → path relative to the project ("Assets/…"), for opening the script.</summary>
        public readonly Dictionary<string, string> Paths;

        public ProjectSources(IEnumerable<(string path, string text)> files)
        {
            var list = files.ToList();
            // two files with one name are rare: their texts are joined, the first path is kept
            _texts = list.GroupBy(f => Path.GetFileNameWithoutExtension(f.path))
                .ToDictionary(g => g.Key, g => string.Join("\n", g.Select(f => StripComments(f.text))));
            Paths = list.GroupBy(f => Path.GetFileNameWithoutExtension(f.path))
                .ToDictionary(g => g.Key, g => g.First().path.Replace('\\', '/'));
        }

        /// <summary>Every *.cs under projectRoot/Assets/Scripts.</summary>
        public static ProjectSources Load(string projectRoot)
        {
            var scripts = Path.Combine(projectRoot, "Assets", "Scripts");
            return new ProjectSources(Directory.GetFiles(scripts, "*.cs", SearchOption.AllDirectories)
                .OrderBy(p => p, System.StringComparer.Ordinal)
                .Select(p => ("Assets/" + Path.GetRelativePath(Path.Combine(projectRoot, "Assets"), p), File.ReadAllText(p))));
        }

        /// <summary>The source of a class: its own file, else the file that declares it; null if none.</summary>
        public string Of(string className)
        {
            if (_texts.TryGetValue(className, out var text)) return text;
            var declares = new Regex($@"\b(class|struct|interface)\s+{Regex.Escape(className)}\b");
            return _texts.Where(t => declares.IsMatch(t.Value)).Select(t => t.Value).FirstOrDefault();
        }

        /// <summary>The path of a class's file (by file name, else by declaration); null if none.</summary>
        public string PathOf(string className)
        {
            if (Paths.TryGetValue(className, out var path)) return path;
            var declares = new Regex($@"\b(class|struct|interface)\s+{Regex.Escape(className)}\b");
            var file = _texts.Where(t => declares.IsMatch(t.Value)).Select(t => t.Key).FirstOrDefault();
            return file == null ? null : Paths[file];
        }

        public static string StripComments(string text)
        {
            text = Regex.Replace(text, @"/\*.*?\*/", "", RegexOptions.Singleline);
            return Regex.Replace(text, @"//[^\n]*", "");
        }

        /// <summary>
        /// Which methods of a source use each name: use's group 1 is the name. A method starts at a line that begins
        /// with a modifier and has "(" with no "=" before it (not a field initializer); its usages run to the next one.
        /// </summary>
        public static Dictionary<string, List<string>> UsageByMethod(string text, Regex use)
        {
            var result = new Dictionary<string, List<string>>();
            string method = null;
            foreach (var line in text.Split('\n'))
            {
                var declared = MethodName(line);
                if (declared != null) method = declared;
                if (method == null) continue;
                foreach (Match m in use.Matches(line))
                {
                    var name = m.Groups[1].Value;
                    if (!result.TryGetValue(name, out var methods)) result[name] = methods = new List<string>();
                    if (!methods.Contains(method)) methods.Add(method);
                }
            }
            return result;
        }

        private static readonly Regex Modifier = new(@"^\s*(public|private|protected|internal)\b");
        private static readonly Regex NameBeforeParen = new(@"(\w+)\s*(<[^()]*>)?\s*$");

        private static string MethodName(string line)
        {
            if (!Modifier.IsMatch(line)) return null;
            var paren = line.IndexOf('(');
            if (paren < 0) return null;
            var head = line.Substring(0, paren);
            if (head.Contains('=') || Regex.IsMatch(head, @"\b(class|struct|interface|new)\b")) return null;
            var m = NameBeforeParen.Match(head);
            return m.Success ? m.Groups[1].Value : null;
        }
    }
}
