using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CameraScripts;
using CounterScripts;
using PointerScripts;
using RunScripts;
using ScenesOperatingScripts;
using StationScripts;
using StationScripts.ExtractScripts;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SceneBuilder
{
    public static class CounterSceneBuilder
    {
        private const string PlaceholderPath = "Assets/Content/Textures/Sprites/Placeholders/Placeholder.png";
        private const string RunPath = "Assets/Descriptions/Run/RunDescription.asset";
        private const string LevelsDir = "Assets/Content/Textures/Sprites/Levels";
        private const string CustomersDir = "Assets/Content/Textures/Sprites/Customers";
        private const string ScenePath = "Assets/Scenes/GameScene.unity";

        /// <summary>World y of the counter's top edge: the guests' waist line.</summary>
        private const float CounterTopEdge = -2.4f;

        private const float Horizon = 2.28f;
        private const float WaistAtCounter = -3.7f;
        private const float GuestHeight = 7f;

        private static readonly Vector2[] QueueSpots =
        {
            new(1.2f, 0.93f), new(3.9f, 0.87f), new(6.3f, 0.83f), new(8.6f, 0.78f), new(10.4f, 0.74f), new(-5.2f, 0.80f)
        };

        private static float Waist(float s) => Horizon + (WaistAtCounter - Horizon) * s;

        private static Sprite _placeholder;

        [MenuItem("SibJam26/Build Counter Scene")]
        public static void BuildMenu() => Debug.Log(Build());

        public static string Build()
        {
            _placeholder = EnsurePlaceholder();

            var run = AssetDatabase.LoadAssetAtPath<RunDescription>(RunPath);
            if (run == null) throw new InvalidOperationException(RunPath);

            var places = new List<Sprite>();
            foreach (var p in run.Places)
            {
                var spritePath = $"{LevelsDir}/{p.Sprite}.jpg";
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
                if (sprite == null) throw new InvalidOperationException(spritePath);
                places.Add(sprite);
            }

            var customerSprites = new List<Sprite>();
            var customerFiles = Directory.GetFiles(CustomersDir, "*.png", SearchOption.TopDirectoryOnly)
                .Select(f => f.Replace('\\', '/'))
                .OrderBy(f => Path.GetFileName(f), StringComparer.Ordinal);
            foreach (var file in customerFiles)
            {
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(file);
                if (sprite == null) throw new InvalidOperationException(file);
                customerSprites.Add(sprite);
            }

            if (places.Count == 0) throw new InvalidOperationException("No places in " + RunPath);
            if (customerSprites.Count == 0) throw new InvalidOperationException("No customer sprites in " + CustomersDir);

            var existing = SceneManager.GetSceneByPath(ScenePath);
            var wasLoaded = existing.isLoaded;
            var scene = wasLoaded ? existing : EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);

            var removed = BuildScene(scene, places, customerSprites);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            if (!wasLoaded) EditorSceneManager.CloseScene(scene, true);

            return $"GameScene rebuilt: {places.Count} backgrounds, {customerSprites.Count} customers, 8 stations, {QueueSpots.Length} queue slots, extract gauge, removed {removed} missing scripts";
        }

        private static int BuildScene(Scene scene, List<Sprite> places, List<Sprite> customerSprites)
        {
            var roots = scene.GetRootGameObjects();
            var logicRoot = roots.First(r => r.name == "----Logic----");
            var interactiveRoot = roots.First(r => r.name == "----InteractiveObjects----");
            var graphicsRoot = roots.First(r => r.name == "----Graphics----");

            var toDestroy = new List<GameObject>();
            foreach (Transform child in interactiveRoot.transform)
            {
                if (child.name != "CameraHolder" && child.name != "MusicObjectPrefab")
                    toDestroy.Add(child.gameObject);
            }
            var decorations = graphicsRoot.transform.Find("Decorations");
            if (decorations != null)
            {
                foreach (Transform child in decorations) toDestroy.Add(child.gameObject);
            }
            foreach (var go in toDestroy) UnityEngine.Object.DestroyImmediate(go);

            var removed = 0;
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var t in root.GetComponentsInChildren<Transform>(true))
                    removed += GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
            }

            var holder = interactiveRoot.GetComponentInChildren<CameraHolder>(true);
            var camPos = new Vector3(0f, 0f, -13.3f);
            holder.CameraHandler.position = camPos;
            holder.CameraRoot.position = camPos;
            holder.CameraHandler.rotation = Quaternion.identity;
            holder.CameraRoot.rotation = Quaternion.identity;
            EditorUtility.SetDirty(holder.CameraHandler);
            EditorUtility.SetDirty(holder.CameraRoot);

            var counter = new GameObject("Counter");
            counter.transform.SetParent(interactiveRoot.transform, false);
            var view = counter.AddComponent<CounterViewContainer>();
            var ct = counter.transform;

            // Background
            var bg = Rect("Background", ct, Vector3.zero, Vector2.one, Color.white, 0);
            bg.transform.localScale = Vector3.one;
            bg.sprite = places[0];

            // Customer: pivot = waist line (Docs/Customers.md), the counter top hides the cut;
            // one scale for every guest, so their relative sizes stay as drawn on the sheet
            var customerGo = new GameObject("Customer");
            customerGo.transform.SetParent(ct, false);
            customerGo.transform.localPosition = new Vector3(-1.8f, Waist(1f), -0.06f);
            var cSprite = customerSprites[0];
            var cScale = GuestHeight / cSprite.bounds.size.y;
            customerGo.transform.localScale = new Vector3(cScale, cScale, cScale);
            var customerRenderer = customerGo.AddComponent<SpriteRenderer>();
            customerRenderer.sprite = cSprite;
            customerRenderer.sortingOrder = 8;

            // The line: guests stand in perspective, scale and height by depth factor s
            var queueRoot = new GameObject("Queue");
            queueRoot.transform.SetParent(ct, false);
            var slots = new List<QueueSlotView>();
            for (var i = 0; i < QueueSpots.Length; i++)
            {
                var x = QueueSpots[i].x;
                var s = QueueSpots[i].y;
                var slotGo = new GameObject("Slot" + i);
                slotGo.transform.SetParent(queueRoot.transform, false);
                slotGo.transform.localPosition = new Vector3(x, Waist(s), -0.02f - 0.005f * (6 - i));
                slotGo.transform.localScale = new Vector3(cScale * s, cScale * s, cScale * s);
                var body = slotGo.AddComponent<SpriteRenderer>();
                body.sprite = cSprite;
                body.sortingOrder = 7 - i;
                var col = slotGo.AddComponent<BoxCollider>();
                col.center = cSprite.bounds.center;
                col.size = new Vector3(cSprite.bounds.size.x * 0.7f, cSprite.bounds.size.y, 0.2f);
                var target = slotGo.AddComponent<ClickTarget>();
                target.Kind = ClickTargetKind.Customer;
                target.QueueSlot = i;

                // label does not inherit the slot scale
                var labelGo = new GameObject("SlotLabel" + i);
                labelGo.transform.SetParent(queueRoot.transform, false);
                labelGo.transform.localPosition = new Vector3(x, Waist(s) + GuestHeight * s + 0.75f * s, -0.2f);
                Rect("Backing", labelGo.transform, Vector3.zero, new Vector2(2.6f * s, 1.25f * s), new Color(0f, 0f, 0f, 0.6f), 24);
                var labelText = Text("Text", labelGo.transform, Vector3.zero, new Vector2(2.5f * s, 1.15f * s), "",
                    3.4f * s, TextAlignmentOptions.Center, Color.white, 25);

                var slotView = slotGo.AddComponent<QueueSlotView>();
                slotView.Body = body;
                slotView.Label = labelText;
                slots.Add(slotView);
            }

            var prompt = new GameObject("CustomerPrompt");
            prompt.transform.SetParent(ct, false);
            prompt.transform.localPosition = new Vector3(0f, 6.7f, -0.2f);
            Rect("Panel", prompt.transform, Vector3.zero, new Vector2(9f, 1.0f), new Color(0f, 0f, 0f, 0.6f), 29);
            Text("Text", prompt.transform, Vector3.zero, new Vector2(8.6f, 0.9f),
                "Выберите гостя в очереди", 4f, TextAlignmentOptions.Center, Color.white, 30);

            // Counter top: everything stays inside x ±12.3, visible from 16:10 up (vertical FOV is fixed)
            Rect("CounterTop", ct, new Vector3(0f, (-7.68f + CounterTopEdge) / 2f, -0.1f), new Vector2(27.6f, CounterTopEdge + 7.68f),
                new Color(0.45f, 0.30f, 0.20f), 10);
            Text("CounterLabel", ct, new Vector3(-9.3f, CounterTopEdge - 0.35f, -0.15f), new Vector2(6f, 0.5f),
                "Стойка — заглушка", 2.6f, TextAlignmentOptions.Left, new Color(1f, 1f, 1f, 0.6f), 12);

            // Stations
            var ids = new[]
            {
                StationId.TakeCoffee, StationId.Grind, StationId.Tamp, StationId.Extract,
                StationId.TakeMilk, StationId.Steam, StationId.LatteArt, StationId.Serve
            };
            var stations = new List<StationViewContainer>();
            for (var i = 0; i < ids.Length; i++)
            {
                var id = ids[i];
                var st = new GameObject("Station_" + id);
                st.transform.SetParent(ct, false);
                st.transform.localPosition = new Vector3(-10.8f + i * (21.6f / 7f), -5.0f, -0.12f);
                var target = st.AddComponent<ClickTarget>();
                target.Kind = ClickTargetKind.Station;
                target.Station = id;
                var col = st.AddComponent<BoxCollider>();
                col.size = new Vector3(2.8f, 2.2f, 0.2f);
                var sv = st.AddComponent<StationViewContainer>();
                sv.Station = id;
                sv.Body = Rect("Body", st.transform, Vector3.zero, new Vector2(2.8f, 2.2f),
                    Color.white, 11); // CounterViewMechanic tints it by the order (to do / done / not in recipe)
                sv.Label = Text("Label", st.transform, Vector3.zero, new Vector2(2.6f, 2.0f),
                    StationTitles.Title(id) + (id == StationId.Extract ? "" : "\n(заглушка)"), 3.2f, TextAlignmentOptions.Center, Color.black, 12);
                stations.Add(sv);
            }

            // Paper panel shared by the ticket and the receipt
            Rect("PaperPanel", ct, new Vector3(-9.6f, 1.6f, -0.1f), new Vector2(5f, 6f), new Color(1f, 0.96f, 0.86f), 20);
            var ticket = Text("Ticket", ct, new Vector3(-9.6f, 1.6f, -0.15f), new Vector2(4.6f, 5.6f),
                "", 3.2f, TextAlignmentOptions.TopLeft, new Color(0.15f, 0.1f, 0.05f), 21);
            var receipt = Text("Receipt", ct, new Vector3(-9.6f, 1.6f, -0.15f), new Vector2(4.6f, 5.6f),
                "", 3.0f, TextAlignmentOptions.TopLeft, Color.black, 21);

            // HUD
            Rect("HudPanel", ct, new Vector3(-8.6f, 6.3f, -0.1f), new Vector2(7.4f, 2.4f), new Color(0f, 0f, 0f, 0.55f), 20);
            var hud = Text("Hud", ct, new Vector3(-8.6f, 6.3f, -0.15f), new Vector2(7.0f, 2.2f),
                "", 3.0f, TextAlignmentOptions.TopLeft, Color.white, 21);

            view.Background = bg;
            view.PlaceBackgrounds = new List<Sprite>(places);
            view.Customer = customerRenderer;
            view.CustomerSprites = new List<Sprite>(customerSprites);
            view.CustomerPrompt = prompt;
            view.QueueSlots = slots;
            view.Stations = stations;
            view.Ticket = ticket;
            view.Receipt = receipt;
            view.Hud = hud;
            EditorUtility.SetDirty(view);

            // Extract gauge overlay: the container sits on an always-active object, Root is its inactive child
            var extractGo = new GameObject("ExtractView");
            extractGo.transform.SetParent(ct, false);
            var extractView = extractGo.AddComponent<ExtractViewContainer>();
            var overlay = new GameObject("Overlay");
            overlay.transform.SetParent(extractGo.transform, false);
            overlay.transform.position = new Vector3(-5.6f, 0.4f, -0.3f);
            var ot = overlay.transform;
            Rect("Backing", ot, Vector3.zero, new Vector2(3.2f, 7.6f), new Color(0f, 0f, 0f, 0.7f), 40);
            Text("Title", ot, new Vector3(0f, 3.4f, 0f), new Vector2(3f, 0.6f), "Пролив", 3.2f,
                TextAlignmentOptions.Center, Color.white, 43);
            var gaugeBottom = new GameObject("GaugeBottom");
            gaugeBottom.transform.SetParent(ot, false);
            gaugeBottom.transform.localPosition = new Vector3(0f, -2.6f, 0f);
            var gb = gaugeBottom.transform;
            var underZone = Rect("UnderZone", gb, Vector3.zero, new Vector2(1f, 1f), new Color(0.85f, 0.75f, 0.35f), 41);
            var peakZone = Rect("PeakZone", gb, Vector3.zero, new Vector2(1f, 1f), new Color(0.3f, 0.8f, 0.35f), 41);
            var overZone = Rect("OverZone", gb, Vector3.zero, new Vector2(1f, 1f), new Color(0.9f, 0.55f, 0.25f), 41);
            var burntZone = Rect("BurntZone", gb, Vector3.zero, new Vector2(1f, 1f), new Color(0.85f, 0.2f, 0.2f), 41);
            var marker = Rect("Marker", gb, Vector3.zero, new Vector2(1.6f, 0.08f), Color.white, 42);
            var hint = Text("Hint", ot, new Vector3(0f, -3.15f, 0f), new Vector2(3f, 0.9f), "", 2.2f,
                TextAlignmentOptions.Center, Color.white, 43);
            var result = Text("Result", ot, new Vector3(0f, 2.85f, 0f), new Vector2(3f, 0.6f), "", 2.8f,
                TextAlignmentOptions.Center, new Color(1f, 0.95f, 0.6f), 43);
            extractView.Root = overlay;
            extractView.GaugeBottom = gb;
            extractView.GaugeHeight = 5f;
            extractView.UnderZone = underZone;
            extractView.PeakZone = peakZone;
            extractView.OverZone = overZone;
            extractView.BurntZone = burntZone;
            extractView.Marker = marker.transform;
            extractView.Hint = hint;
            extractView.Result = result;
            overlay.SetActive(false);
            EditorUtility.SetDirty(extractView);

            var gsc = interactiveRoot.GetComponent<GameSystemContainer>();
            var so = new SerializedObject(gsc);
            so.FindProperty("CounterView").objectReferenceValue = view;
            so.FindProperty("ExtractView").objectReferenceValue = extractView;
            so.ApplyModifiedPropertiesWithoutUndo();

            var rootHolder = logicRoot.GetComponent<SceneRootHolder>();
            rootHolder.VisibleObjects = new List<GameObject> { interactiveRoot, graphicsRoot };
            EditorUtility.SetDirty(rootHolder);

            return removed;
        }

        private static SpriteRenderer Rect(string name, Transform parent, Vector3 pos, Vector2 size, Color color, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = _placeholder;
            sr.color = color;
            sr.sortingOrder = order;
            return sr;
        }

        private static TextMeshPro Text(string name, Transform parent, Vector3 pos, Vector2 box, string text,
            float fontSize, TextAlignmentOptions align, Color color, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var tmp = go.AddComponent<TextMeshPro>();
            tmp.rectTransform.sizeDelta = box;
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.enableAutoSizing = true; // long receipts shrink to fit the panel
            tmp.fontSizeMax = fontSize;
            tmp.fontSizeMin = fontSize * 0.5f;
            tmp.alignment = align;
            tmp.color = color;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            go.GetComponent<MeshRenderer>().sortingOrder = order;
            return tmp;
        }

        private static Sprite EnsurePlaceholder()
        {
            if (!File.Exists(PlaceholderPath))
            {
                EnsureFolder("Assets/Content/Textures/Sprites/Placeholders");
                var tex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
                var pixels = new Color32[32 * 32];
                for (var i = 0; i < pixels.Length; i++) pixels[i] = new Color32(255, 255, 255, 255);
                tex.SetPixels32(pixels);
                tex.Apply();
                File.WriteAllBytes(PlaceholderPath, tex.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(PlaceholderPath);

                var importer = (TextureImporter)AssetImporter.GetAtPath(PlaceholderPath);
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 32;
                importer.filterMode = FilterMode.Point;
                importer.SaveAndReimport();
            }

            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(PlaceholderPath);
            if (sprite == null) throw new InvalidOperationException(PlaceholderPath);
            return sprite;
        }

        private static void EnsureFolder(string path)
        {
            var parts = path.Split('/');
            var current = parts[0];
            for (var i = 1; i < parts.Length; i++)
            {
                var next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }
    }
}
