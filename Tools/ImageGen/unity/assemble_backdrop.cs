// unity command script eval --file Tools/ImageGen/unity/assemble_backdrop.cs --result-only
// Builds the animated "MenuBackdrop" in MainMenuScene (re-runnable: replaces the previous one)
// and disables the old static "Enviroment" sprite. Values come from backdrop_layout.json.
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Linq;
using System.Text;
using MainMenuScripts.Backdrop;

const string ScenePath = "Assets/Scenes/MainMenuScene.unity";
const string Root = "Assets/Content/Textures/Sprites/MainMenu/Backdrop";
const float Distance = 26f, Ppu = 100f;
var image = new Vector2(2752f, 1536f);

var sb = new StringBuilder();
var scene = SceneManager.GetSceneByPath(ScenePath);
bool openedHere = !scene.isLoaded;
if (openedHere) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);

GameObject Find(string name) => scene.GetRootGameObjects()
    .SelectMany(r => r.GetComponentsInChildren<Transform>(true)).Select(t => t.gameObject).FirstOrDefault(g => g.name == name);

var old = Find("MenuBackdrop");
if (old != null) Object.DestroyImmediate(old);

Sprite S(string path) => AssetDatabase.LoadAssetAtPath<Sprite>($"{Root}/{path}");
Sprite[] Seq(string prefix, int count) => Enumerable.Range(0, count).Select(i => S($"{prefix}_{i:00}.png")).ToArray();
Vector3 Local(float x, float y, float w, float h) => MenuBackdropMath.PixelToLocal(new Vector2(x + w / 2f, y + h / 2f), image, Ppu);

SpriteRenderer Layer(Transform parent, string name, Sprite sprite, int order, Vector3 local)
{
    var go = new GameObject(name);
    go.transform.SetParent(parent, false);
    go.transform.localPosition = local;
    var r = go.AddComponent<SpriteRenderer>();
    r.sprite = sprite;
    r.sortingOrder = order;
    return r;
}

var holder = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<CameraScripts.CameraHolder>(true)).First();
var cameraRoot = holder.CameraRoot;

var backdrop = new GameObject("MenuBackdrop");
SceneManager.MoveGameObjectToScene(backdrop, scene);
backdrop.transform.SetPositionAndRotation(cameraRoot.position + cameraRoot.forward * Distance, cameraRoot.rotation);

var baseRenderer = Layer(backdrop.transform, "Base", S("MenuBackdropBase.png"), -10, Vector3.zero);

var glow = Layer(backdrop.transform, "LampGlow", S("MenuLampGlow.png"), -9, Local(0, 0, 712, 1094));
var lamp = glow.gameObject.AddComponent<MenuLampFlickerContainer>();
lamp.Glow = glow;
lamp.IntervalSeconds = new Vector2(8f, 20f);
FlickerPattern Pattern(string name, float weight, params float[] keys)
{
    var curve = new AnimationCurve();
    for (int i = 0; i < keys.Length; i += 2) curve.AddKey(new Keyframe(keys[i], keys[i + 1]));
    for (int i = 0; i < curve.length; i++)
    {
        AnimationUtility.SetKeyLeftTangentMode(curve, i, AnimationUtility.TangentMode.Linear);
        AnimationUtility.SetKeyRightTangentMode(curve, i, AnimationUtility.TangentMode.Linear);
    }
    return new FlickerPattern { Name = name, Weight = weight, Intensity = curve };
}
lamp.Patterns = new[]
{
    Pattern("Blink", 0.5f, 0f, 1f, 0.04f, 0.25f, 0.10f, 1f),
    Pattern("Double", 0.35f, 0f, 1f, 0.05f, 0.3f, 0.12f, 0.9f, 0.20f, 0.15f, 0.32f, 1f),
    Pattern("Brownout", 0.15f, 0f, 1f, 0.3f, 0.6f, 0.45f, 0.75f, 0.6f, 0.5f, 0.8f, 0.8f, 1.0f, 0.65f, 1.3f, 1f),
};

var leavesGo = new GameObject("Leaves");
leavesGo.transform.SetParent(backdrop.transform, false);
var leaves = leavesGo.AddComponent<MenuLeavesContainer>();
leaves.ImageSize = image;
leaves.PixelsPerUnit = Ppu;
leaves.Leaves = Enumerable.Range(0, 8).Select(n => new LeafFrames { Frames = Seq($"Leaves/MenuLeaf{n}", 24) }).ToArray();
leaves.Settings = new FallingLeavesSettings
{
    SpawnRect = Rect.MinMaxRect(1980f, 470f, 2360f, 660f),
    FadeY = new Vector2(880f, 960f),
};
const float leafScale = 44f / (128f * 0.68f);
leaves.Pool = Enumerable.Range(0, 3).Select(i =>
{
    var r = Layer(leavesGo.transform, $"Leaf{i}", leaves.Leaves[0].Frames[0], -8, Vector3.zero);
    r.transform.localScale = Vector3.one * leafScale;
    return r;
}).ToArray();

var steamRenderer = Layer(backdrop.transform, "Steam", S("Steam/MenuSteam_00.png"), -7, Local(1393, 706, 317, 425));
var steam = steamRenderer.gameObject.AddComponent<MenuSteamContainer>();
steam.Renderer = steamRenderer;
steam.Frames = Seq("Steam/MenuSteam", 48);
steam.Fps = 16f;

var fit = backdrop.AddComponent<MenuBackdropFitContainer>();
fit.Base = baseRenderer;
fit.Distance = Distance;
fit.VerticalFov = 60f;
backdrop.transform.localScale = Vector3.one * MenuBackdropMath.CoverScale(baseRenderer.sprite.bounds.size, Distance, 60f, 16f / 9f);

var env = Find("Enviroment");
env.SetActive(false);

int missing = steam.Frames.Count(f => f == null) + leaves.Leaves.Sum(l => l.Frames.Count(f => f == null));
sb.AppendLine($"backdrop pos={backdrop.transform.position:F2} rot={backdrop.transform.eulerAngles:F2} scale={backdrop.transform.localScale.x:F3}");
sb.AppendLine($"glow local={glow.transform.localPosition:F3} steam local={steamRenderer.transform.localPosition:F3} missing sprites={missing}");
sb.AppendLine($"Enviroment disabled (parent={(env.transform.parent ? env.transform.parent.name : "root")}, children={env.transform.childCount})");

EditorSceneManager.MarkSceneDirty(scene);
EditorSceneManager.SaveScene(scene);
if (openedHere) EditorSceneManager.CloseScene(scene, true);
return sb.ToString();
