using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CameraScripts;
using CounterScripts;
using FocusScripts;
using PointerScripts;
using RegularsScripts;
using RunScripts;
using RunScreenScripts;
using MapScripts;
using ScenesOperatingScripts;
using ShopScripts;
using SoundsComponentsScripts;
using StationScripts;
using StationScripts.ExtractScripts;
using StationScripts.GrindScripts;
using StationScripts.LatteArtScripts;
using StationScripts.PortafilterScripts;
using StationScripts.PantryScripts;
using StationScripts.ServeScripts;
using StationScripts.SteamScripts;
using StationScripts.TampScripts;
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
        private const string GrinderDir = "Assets/Content/Textures/Sprites/Items/Grinder";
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
        private static SpriteRenderer _hopperRenderer;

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

            var removed = BuildScene(scene, places, customerSprites, run);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            if (!wasLoaded) EditorSceneManager.CloseScene(scene, true);

            return $"GameScene rebuilt: {places.Count} backgrounds, {customerSprites.Count} customers, 9 stations (incl. water), {QueueSpots.Length} queue slots, extract gauge, grinder, tamp, steam, latte art, pantry with stock labels, serve, evening shop, regular card and invitation panel, focus, removed {removed} missing scripts";
        }

        private static int BuildScene(Scene scene, List<Sprite> places, List<Sprite> customerSprites, RunDescription run)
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
            var grinderGeo = default(GrinderGeometry);
            var tampGeo = default(TampGeometry);
            var extractGeo = default(ExtractGeometry);
            var steamGeo = default(SteamGeometry);
            var latteGeo = default(LatteGeometry);
            var pantryItems = new List<DragItem>();
            var pantryCounts = new List<TMP_Text>();
            for (var i = 0; i < ids.Length; i++)
            {
                var id = ids[i];
                if (id == StationId.Grind)
                {
                    stations.Add(BuildGrinder(ct, -10.8f + i * (21.6f / 7f), -6.5f, out grinderGeo));
                    continue;
                }

                if (id == StationId.Tamp)
                {
                    stations.Add(BuildTampStation(ct, -10.8f + i * (21.6f / 7f), -6.5f, out tampGeo));
                    continue;
                }

                if (id == StationId.Extract)
                {
                    stations.Add(BuildExtractStation(ct, -10.8f + i * (21.6f / 7f), -5.0f, out extractGeo));
                    continue;
                }

                if (id == StationId.Steam)
                {
                    stations.Add(BuildSteamStation(ct, -10.8f + i * (21.6f / 7f), -6.5f, out steamGeo));
                    continue;
                }

                if (id == StationId.TakeCoffee)
                {
                    stations.Add(BuildShelf(ct, id, -10.8f + i * (21.6f / 7f), -6.5f, "Кофе", 0.85f, 0.92f,
                        run.Pantry.Jars.Select(j => j.Sprite).ToList(), DragItemKind.CoffeeJar, "Jar", pantryItems, pantryCounts));
                    continue;
                }

                if (id == StationId.TakeMilk)
                {
                    stations.Add(BuildShelf(ct, id, -10.8f + i * (21.6f / 7f), -6.5f, "Молоко", 0.66f, 0.7f,
                        run.Pantry.Milks.Select(m => m.Sprite).ToList(), DragItemKind.MilkCarton, "Milk", pantryItems, pantryCounts));
                    continue;
                }

                if (id == StationId.LatteArt)
                {
                    stations.Add(BuildLatteArtStation(ct, -10.8f + i * (21.6f / 7f), -6.5f, out latteGeo));
                    continue;
                }

                if (id == StationId.Serve)
                {
                    var serve = BuildServeStation(ct, -10.8f + i * (21.6f / 7f), -6.5f);
                    stations.Add(serve);
                    stations.Add(BuildWaterStation(ct, serve.GetComponent<BoxCollider>()));
                    stations.Add(BuildTrashStation(ct, -10.8f + (i - 0.45f) * (21.6f / 7f), -6.5f)); // between the latte spot and serving
                    continue;
                }

            }

            // Paper panel shared by the ticket and the receipt
            Rect("PaperPanel", ct, new Vector3(-9.6f, 2.0f, -0.1f), new Vector2(5f, 5.6f), new Color(1f, 0.96f, 0.86f), 20);
            var ticket = Text("Ticket", ct, new Vector3(-9.6f, 2.0f, -0.15f), new Vector2(4.6f, 5.2f),
                "", 3.2f, TextAlignmentOptions.TopLeft, new Color(0.15f, 0.1f, 0.05f), 21);
            var receipt = Text("Receipt", ct, new Vector3(-9.6f, 2.0f, -0.15f), new Vector2(4.6f, 5.2f),
                "", 3.0f, TextAlignmentOptions.TopLeft, Color.black, 21);

            stations.Add(BuildRefuseButton(ct));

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

            var tools = BuildEspressoTools(ct, extractGeo, tampGeo, steamGeo);
            view.Pitcher = tools.Pitcher.Renderer;   // lit for a carried milk carton (CounterViewMechanic.ShowTargets)
            EditorUtility.SetDirty(view);

            var extractView = BuildExtractView(ct, extractGeo, tools);

            var grindView = BuildGrindView(ct, grinderGeo, tools);

            var tampView = BuildTampView(ct, tampGeo, tools);

            var steamView = BuildSteamView(ct, steamGeo);

            var latteArtView = BuildLatteArtView(ct, ct.Find("Station_LatteArt/LatteCupSlot"),
                ct.Find("Station_LatteArt/PitcherPourSlot"), latteGeo, run);

            var pantryView = BuildPantryView(ct, pantryItems, pantryCounts, tools);

            var serveView = BuildServeView(ct, tools, run);

            var shopView = BuildShopView(ct);

            var cardView = BuildCardView(ct);

            var runScreenView = BuildRunScreenView(ct);

            var mapView = BuildMapView(ct);

            var focusView = BuildFocus(ct, extractView, grindView, tampView, tools, extractGeo, tampGeo, steamView, steamGeo,
                latteArtView, latteGeo, serveView, customerGo.transform);

            // The general plan (Audit 2026-12-15 § 2): everything the player works with stays on screen at any aspect;
            // FocusMechanic.FitOverview pulls the camera back from camPos when the window is narrower than 16:9.
            var overview = new List<Bounds>();
            foreach (var station in stations) overview.AddRange(station.GetComponents<BoxCollider>().Select(WorldBox));
            foreach (var item in pantryItems) overview.AddRange(item.GetComponents<BoxCollider>().Select(WorldBox));
            foreach (var item in new[] { tools.Portafilter, tools.Tamper, tools.Cup, tools.Pitcher })
                overview.AddRange(item.GetComponents<BoxCollider>().Select(WorldBox));
            foreach (var slot in slots) overview.AddRange(slot.GetComponents<BoxCollider>().Select(WorldBox));
            overview.Add(new Bounds(ct.TransformPoint(new Vector3(-9.6f, 2.0f, -0.1f)), new Vector3(5f, 5.6f, 0f)));  // ticket
            overview.Add(new Bounds(ct.TransformPoint(new Vector3(-8.6f, 6.3f, -0.1f)), new Vector3(7.4f, 2.4f, 0f)));  // HUD
            focusView.Overview = overview.ToArray();
            focusView.OverviewHome = camPos;
            focusView.CameraHolder = holder;
            EditorUtility.SetDirty(focusView);

            var gsc = interactiveRoot.GetComponent<GameSystemContainer>();
            var so = new SerializedObject(gsc);
            so.FindProperty("CounterView").objectReferenceValue = view;
            so.FindProperty("ExtractView").objectReferenceValue = extractView;
            so.FindProperty("GrindView").objectReferenceValue = grindView;
            so.FindProperty("TampView").objectReferenceValue = tampView;
            so.FindProperty("SteamView").objectReferenceValue = steamView;
            so.FindProperty("LatteArtView").objectReferenceValue = latteArtView;
            so.FindProperty("PantryView").objectReferenceValue = pantryView;
            so.FindProperty("ServeView").objectReferenceValue = serveView;
            so.FindProperty("Focus").objectReferenceValue = focusView;
            so.FindProperty("EspressoTools").objectReferenceValue = tools;
            so.FindProperty("ShopView").objectReferenceValue = shopView;
            so.FindProperty("CardView").objectReferenceValue = cardView;
            so.FindProperty("RunScreenView").objectReferenceValue = runScreenView;
            so.FindProperty("MapView").objectReferenceValue = mapView;
            so.FindProperty("CounterSound").objectReferenceValue = BuildCounterSound(ct);
            so.ApplyModifiedPropertiesWithoutUndo();

            var rootHolder = logicRoot.GetComponent<SceneRootHolder>();
            rootHolder.VisibleObjects = new List<GameObject> { interactiveRoot, graphicsRoot };
            EditorUtility.SetDirty(rootHolder);

            return removed;
        }

        /// <summary>
        /// The counter's action sounds (audit 2026-12-15 § 4): placeholder clips from the jam until the real ones come
        /// (Docs/MissingAssets.md); swap a clip here and rebuild.
        /// </summary>
        public const string PortafilterLockClip = "Assets/Content/Sounds/BoilMachine/button on.ogg";
        public const string GrindDoneClip = "Assets/Content/Sounds/BoilMachine/button off.ogg";
        public const string MilkPourClip = "Assets/Content/Sounds/ElementContainerSounds/Hoverlmilk.ogg";
        public const string WaterPourClip = "Assets/Content/Sounds/BoilMachine/manometr work.ogg";

        private static CounterSoundContainer BuildCounterSound(Transform ct)
        {
            var go = new GameObject("CounterSound");
            go.transform.SetParent(ct, false);
            var c = go.AddComponent<CounterSoundContainer>();
            c.PortafilterLock = AssetDatabase.LoadAssetAtPath<AudioClip>(PortafilterLockClip);
            c.GrindDone = AssetDatabase.LoadAssetAtPath<AudioClip>(GrindDoneClip);
            c.MilkPour = AssetDatabase.LoadAssetAtPath<AudioClip>(MilkPourClip);
            c.WaterPour = AssetDatabase.LoadAssetAtPath<AudioClip>(WaterPourClip);
            return c;
        }

        /// <summary>Focus mode: the black backdrop and one close-up frame per full-screen mini-game.</summary>
        private static FocusContainer BuildFocus(Transform ct, ExtractViewContainer extract, GrindViewContainer grind,
            TampViewContainer tamp, EspressoToolsContainer tools, ExtractGeometry extractGeo, TampGeometry tampGeo,
            SteamViewContainer steam, SteamGeometry steamGeo, LatteArtViewContainer latteArt, LatteGeometry latteGeo,
            ServeViewContainer serve, Transform customer)
        {
            const float frameZ = -0.3f;
            var go = new GameObject("Focus");
            go.transform.SetParent(ct, false);
            var focus = go.AddComponent<FocusContainer>();
            focus.Backdrop = Rect("Backdrop", go.transform, new Vector3(0f, 0f, -0.25f), new Vector2(80f, 50f),
                new Color(0f, 0f, 0f, 0f), 35);

            FocusFrameContainer Frame(StationId id, Vector3 center, Vector2 size, params Transform[] lift)
            {
                var frameGo = new GameObject("Frame_" + id);
                frameGo.transform.SetParent(go.transform, false);
                frameGo.transform.position = new Vector3(center.x, center.y, frameZ);
                var frame = frameGo.AddComponent<FocusFrameContainer>();
                frame.Station = id;
                frame.Size = size;
                frame.Lift = lift;
                return frame;
            }

            var panelSize = new Vector2(5f, 6.3f);

            // serve: the tray backing and the guest at the counter
            var servePos = serve.Root.transform.position;
            var serveBounds = new Bounds(servePos, new Vector3(panelSize.x, panelSize.y, 0f));
            serveBounds.Encapsulate(new Bounds(
                new Vector3(-1.8f, Waist(1f) + GuestHeight / 2f, 0f), new Vector3(3.5f, GuestHeight, 0f)));

            // grind: every sprite of the grinder, the panel backing and the control buttons
            var station = ct.Find("Station_Grind");
            Bounds? grindBounds = null;
            void Grow(Bounds b)
            {
                if (grindBounds == null) grindBounds = b;
                else
                {
                    var merged = grindBounds.Value;
                    merged.Encapsulate(b);
                    grindBounds = merged;
                }
            }
            foreach (var sr in station.GetComponentsInChildren<SpriteRenderer>(true)) Grow(sr.bounds);
            Grow(new Bounds(grind.Panel.transform.position, new Vector3(3.6f, 1.9f, 0f)));
            foreach (var button in grind.Controls.GetComponentsInChildren<SpriteRenderer>(true))
                Grow(new Bounds(button.transform.position, new Vector3(0.55f, 0.55f, 0f)));
            Grow(new Bounds(grind.HolderSlot.position, tools.Portafilter.Renderer.bounds.size)); // the portafilter under the spout
            foreach (var hit in grind.Controls.GetComponentsInChildren<BoxCollider>(true))
                Grow(new Bounds(hit.transform.position, new Vector3(0.7f, 0.7f, 0f)));

            // tamp: the mat station, the portafilter on the mat and the instruments panel above
            var tampStation = ct.Find("Station_Tamp");
            var tampBounds = new Bounds(tampGeo.StationBounds.center, tampGeo.StationBounds.size);
            tampBounds.Encapsulate(new Bounds(tampGeo.MatSlot, tools.Portafilter.Renderer.bounds.size));
            tampBounds.Encapsulate(new Bounds(tampGeo.PanelPos, new Vector3(tampGeo.PanelSize.x, tampGeo.PanelSize.y, 0f)));

            // extract: the machine, the portafilter hanging in the group and the gauge panel above
            var extractStation = ct.Find("Station_Extract");
            var extractBounds = new Bounds(extractGeo.StationBounds.center, extractGeo.StationBounds.size);
            extractBounds.Encapsulate(new Bounds(extractGeo.GroupSlot, tools.Portafilter.Renderer.bounds.size));
            extractBounds.Encapsulate(new Bounds(extractGeo.PanelPos, new Vector3(extractGeo.PanelSize.x, extractGeo.PanelSize.y, 0f)));
            extractBounds.Encapsulate(new Bounds(extractGeo.CupRest, new Vector3(extractGeo.CupSize.x, extractGeo.CupSize.y, 0f))); // the cup on the warmer
            extractBounds.Encapsulate(new Bounds(extractGeo.CupSlot, new Vector3(extractGeo.CupSize.x, extractGeo.CupSize.y, 0f))); // and on the drip tray

            // steam: the station with the wand and the pitcher's rest spot, and the instruments panel above
            var steamStation = ct.Find("Station_Steam");
            var steamBounds = new Bounds(steamGeo.StationBounds.center, steamGeo.StationBounds.size);
            steamBounds.Encapsulate(new Bounds(steamGeo.PanelPos, new Vector3(steamGeo.PanelSize.x, steamGeo.PanelSize.y, 0f)));

            // latte art: the station, the panel above it and the pitcher waiting at its rest spot
            var latteStation = ct.Find("Station_LatteArt");
            var latteBounds = new Bounds(latteGeo.StationBounds.center, latteGeo.StationBounds.size);
            latteBounds.Encapsulate(new Bounds(latteGeo.PanelPos, new Vector3(latteGeo.PanelSize.x, latteGeo.PanelSize.y, 0f)));
            latteBounds.Encapsulate(new Bounds(tools.PitcherRest.position, tools.Pitcher.Renderer.bounds.size));

            focus.Frames = new[]
            {
                Frame(StationId.Extract, extractBounds.center, extractBounds.size, extractStation, extract.transform,
                    tools.Portafilter.transform, tools.Cup.transform),
                Frame(StationId.Grind, grindBounds.Value.center, grindBounds.Value.size, station, grind.transform,
                    tools.Portafilter.transform),
                Frame(StationId.Tamp, tampBounds.center, tampBounds.size, tampStation, tamp.transform,
                    tools.Portafilter.transform, tools.Tamper.transform),
                Frame(StationId.Steam, steamBounds.center, steamBounds.size, steamStation, steam.transform,
                    tools.Pitcher.transform),
                Frame(StationId.LatteArt, latteBounds.center, latteBounds.size, latteStation, latteArt.transform,
                    tools.Cup.transform, tools.Pitcher.transform),
                Frame(StationId.PourMilk, latteBounds.center, latteBounds.size, latteStation, latteArt.transform,
                    tools.Cup.transform, tools.Pitcher.transform),
                Frame(StationId.AddToCup, latteBounds.center, latteBounds.size, latteStation, latteArt.transform,
                    tools.Cup.transform),
                Frame(StationId.Serve, serveBounds.center, serveBounds.size, customer, tools.Cup.transform)
            };
            EditorUtility.SetDirty(focus);
            return focus;
        }

        private struct GrinderGeometry
        {
            public float Bx, By, W, H;
            public Transform Dial;
            public SpriteRenderer Button;
            public Sprite ButtonUp;
            public Vector3 DialPos, ButtonPos, SpoutPos;
            public Transform Root;
            public Vector2 DialSize; // world size of the dial sprite
        }

        private static Sprite LoadGrinderSprite(string name)
        {
            var path = $"{GrinderDir}/{name}.png";
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) throw new InvalidOperationException(path);
            return sprite;
        }

        private static SpriteRenderer SpriteObject(string name, Transform parent, Vector3 localPos, Sprite sprite, float scale, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = new Vector3(scale, scale, scale);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = order;
            return sr;
        }

        /// <summary>The grinder station from real sprites; returns its station view.</summary>
        private static StationViewContainer BuildGrinder(Transform ct, float bx, float by, out GrinderGeometry geo)
        {
            const float scale = 0.55f;
            var bodySprite = LoadGrinderSprite("Grinder_Body");
            var hopperSprite = LoadGrinderSprite("Grinder_Hopper_Empty");
            var dialSprite = LoadGrinderSprite("Grinder_Dial");
            var buttonUp = LoadGrinderSprite("Grinder_Button_Up");

            var w = bodySprite.bounds.size.x * scale;
            var h = bodySprite.bounds.size.y * scale;

            // landmark as a fraction of the body sprite: x from the left, y from the top
            Vector3 Point(float fx, float fy) => new((fx - 0.5f) * w, h * (1f - fy), 0f);

            var st = new GameObject("Station_Grind");
            st.transform.SetParent(ct, false);
            st.transform.localPosition = new Vector3(bx, by, -0.12f);
            var target = st.AddComponent<ClickTarget>();
            target.Kind = ClickTargetKind.Station;
            target.Station = StationId.Grind;

            var body = SpriteObject("Body", st.transform, Vector3.zero, bodySprite, scale, 12);
            var hopperPos = Point(0.50f, 0.03f);
            _hopperRenderer = SpriteObject("Hopper", st.transform, hopperPos, hopperSprite, scale, 11);
            var dialLocal = Point(0.50f, 0.23f);
            var dial = SpriteObject("Dial", st.transform, dialLocal, dialSprite, scale, 13);
            var buttonLocal = Point(0.78f, 0.22f);
            var button = SpriteObject("Button", st.transform, buttonLocal, buttonUp, scale, 13);

            var hopperW = hopperSprite.bounds.size.x * scale;
            var hopperH = hopperSprite.bounds.size.y * scale;
            var top = Mathf.Max(h, hopperPos.y + hopperH);
            var width = Mathf.Max(w, hopperW);
            var col = st.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, top / 2f, 0f);
            col.size = new Vector3(width, top, 0.2f);

            var sv = st.AddComponent<StationViewContainer>();
            sv.Station = StationId.Grind;
            sv.Body = body;
            sv.Label = Text("Label", st.transform, new Vector3(0f, -0.35f, -0.03f), new Vector2(2.6f, 0.6f),
                StationTitles.Title(StationId.Grind), 2.8f, TextAlignmentOptions.Center, Color.white, 12);

            geo = new GrinderGeometry
            {
                Bx = bx, By = by, W = w, H = h,
                Dial = dial.transform,
                Button = button,
                ButtonUp = buttonUp,
                DialPos = new Vector3(bx + dialLocal.x, by + dialLocal.y, -0.3f),
                ButtonPos = new Vector3(bx + buttonLocal.x, by + buttonLocal.y, -0.3f),
                SpoutPos = new Vector3(bx + Point(0.50f, 0.60f).x, by + Point(0.50f, 0.60f).y, -0.25f),
                Root = st.transform,
                DialSize = new Vector2(dialSprite.bounds.size.x * scale, dialSprite.bounds.size.y * scale)
            };
            return sv;
        }

        /// <summary>A shelf slot: a board with draggable items (jars / cartons) standing on it. The shelf itself is not clickable.</summary>
        private static StationViewContainer BuildShelf(Transform ct, StationId id, float bx, float by, string title,
            float itemWidth, float spacing, List<Sprite> sprites, DragItemKind kind, string itemName, List<DragItem> items,
            List<TMP_Text> counts)
        {
            const float boardH = 0.18f;
            var st = new GameObject("Station_" + id);
            st.transform.SetParent(ct, false);
            st.transform.localPosition = new Vector3(bx, by, -0.12f);

            var sv = st.AddComponent<StationViewContainer>();
            sv.Station = id;
            sv.Body = Rect("Board", st.transform, new Vector3(0f, boardH / 2f, 0f), new Vector2(2.8f, boardH),
                new Color(0.45f, 0.30f, 0.20f), 11);
            sv.Label = Text("Label", st.transform, new Vector3(0f, -0.35f, -0.03f), new Vector2(2.6f, 0.6f),
                title, 2.8f, TextAlignmentOptions.Center, Color.white, 12);

            for (var i = 0; i < sprites.Count; i++)
            {
                var sprite = sprites[i] != null ? sprites[i] : _placeholder; // real art is assigned in the asset later
                var scale = itemWidth / sprite.bounds.size.x;
                var x = (i - (sprites.Count - 1) / 2f) * spacing;
                var y = boardH - sprite.bounds.min.y * scale; // stands on the board
                var sr = SpriteObject($"{itemName}_{i}", st.transform, new Vector3(x, y, -0.02f), sprite, scale, 14);
                var col = sr.gameObject.AddComponent<BoxCollider>();
                col.center = sprite.bounds.center;
                col.size = new Vector3(sprite.bounds.size.x, sprite.bounds.size.y, 0.2f);
                var item = sr.gameObject.AddComponent<DragItem>();
                item.Kind = kind;
                item.Index = i;
                item.Renderer = sr;
                items.Add(item);
                counts.Add(Text($"{itemName}Count_{i}", st.transform, new Vector3(x, -0.8f, -0.03f), new Vector2(spacing, 0.45f),
                    "×0", 2.4f, TextAlignmentOptions.Center, Color.white, 12)); // PantryViewMechanic.ShowStock
            }

            return sv;
        }

        /// <summary>The pantry view: grinder hopper, the persistent milk pitcher, pour points and all draggable items.</summary>
        private static PantryViewContainer BuildPantryView(Transform ct, List<DragItem> items, List<TMP_Text> counts,
            EspressoToolsContainer tools)
        {
            var go = new GameObject("Pantry");
            go.transform.SetParent(ct, false);
            var view = go.AddComponent<PantryViewContainer>();

            var hopperTop = _hopperRenderer.transform.TransformPoint(new Vector3(0f, _hopperRenderer.sprite.bounds.max.y, 0f));
            var pitcherTop = new Vector3(tools.Pitcher.transform.position.x, tools.Pitcher.Renderer.bounds.max.y, 0f); // above the rest spot

            var hopperPour = new GameObject("HopperPour");
            hopperPour.transform.SetParent(go.transform, false);
            hopperPour.transform.position = new Vector3(hopperTop.x + 0.4f, hopperTop.y + 0.5f, -0.3f);
            var pitcherPour = new GameObject("PitcherPour");
            pitcherPour.transform.SetParent(go.transform, false);
            pitcherPour.transform.position = new Vector3(pitcherTop.x + 0.35f, pitcherTop.y + 0.6f, -0.3f);

            view.Hopper = _hopperRenderer;
            view.HopperEmpty = LoadGrinderSprite("Grinder_Hopper_Empty");
            view.HopperFull = LoadGrinderSprite("Grinder_Hopper_Full");
            view.Pitcher = tools.Pitcher.Renderer;
            view.PitcherEmpty = LoadMachineSprite("Pitcher_Empty");
            view.PitcherMilk = LoadMachineSprite("Pitcher_Milk");
            view.PitcherFoam = LoadMachineSprite("Pitcher_Foam");
            view.HopperPour = hopperPour.transform;
            view.PitcherPour = pitcherPour.transform;
            view.Items = new List<DragItem>(items);
            view.Counts = new List<TMP_Text>(counts);
            EditorUtility.SetDirty(view);
            return view;
        }

        private static Sprite LoadMachineSprite(string name)
        {
            var path = $"Assets/Content/Textures/Sprites/Items/Machine/{name}.png";
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) throw new InvalidOperationException(path);
            return sprite;
        }

        /// <summary>World width of the persistent cup.</summary>
        private const float CupWidth = 1.1f;

        private const float PortafilterScale = 0.55f;
        private const float TamperScale = 0.55f;

        /// <summary>World width of the persistent portafilter.</summary>
        private static float PortafilterWidth() => LoadGrinderSprite("Portafilter_Empty").bounds.size.x * PortafilterScale;

        private struct TampGeometry
        {
            public Vector3 MatSlot;     // world: item origin of the portafilter standing on the mat
            public Vector3 TamperPos;   // world: item origin of the tamper on its stand
            public float TamperWidth, TamperHeight;
            public float BasketX, BasketTop;
            public Bounds StationBounds;
            public Vector3 PanelPos;    // world: center of the instruments backing
            public Vector2 PanelSize;
        }

        /// <summary>World width of the persistent milk pitcher is its Pitcher_Empty sprite width times this.</summary>
        private const float PitcherItemScale = 0.4f;

        private struct SteamGeometry
        {
            public Vector3 WandSlot;    // world: item origin of the pitcher hanging under the wand (low position x)
            public Vector3 PitcherRest; // world: item origin of the pitcher waiting left of the wand
            public float PitcherW, PitcherH; // world size of the persistent pitcher
            public Vector3 Tip;         // world: the wand tip
            public float LowY, HighY;   // world: pitcher item origin y, tip at the surface .. tip deep
            public Bounds StationBounds;
            public Vector3 PanelPos;    // world: center of the instruments backing
            public Vector2 PanelSize;
        }

        private struct LatteGeometry
        {
            public Vector3 PitcherSlot; // world: item origin of the tilted pitcher over the cup
            public Bounds StationBounds;
            public Vector3 PanelPos;    // world: center of the panel backing
            public Vector2 PanelSize;
        }

        private struct ExtractGeometry
        {
            public Vector3 GroupSlot;   // world: item origin of the portafilter hanging in the group
            public Bounds StationBounds;
            public Vector3 PanelPos;    // world: center of the gauge backing
            public Vector2 PanelSize;
            public Vector3 CupRest;     // world: item origin of the cup on the cup warmer
            public Vector3 CupSlot;     // world: item origin of the cup on the drip tray under the group
            public Vector2 CupSize;     // world size of the persistent cup
            public Vector3 StreamTop;   // world: the stream starts at the visible bottom of the basket
            public Vector2 StreamSize;  // world size of the stream sprite
        }

        /// <summary>The tamp station on the counter: a mat that holds the portafilter (left) and the tamper (right).</summary>
        private static StationViewContainer BuildTampStation(Transform ct, float bx, float by, out TampGeometry geo)
        {
            var matSprite = LoadGrinderSprite("TampingMat");
            var tamperSprite = LoadGrinderSprite("Tamper");
            var emptySprite = LoadGrinderSprite("Portafilter_Empty");
            var pfW = PortafilterWidth();
            var pfH = emptySprite.bounds.size.y * PortafilterScale;
            var tamperW = tamperSprite.bounds.size.x * TamperScale;
            var tamperH = tamperSprite.bounds.size.y * TamperScale;
            var matScale = 1.1f * pfW / matSprite.bounds.size.x;
            var matW = matSprite.bounds.size.x * matScale;
            var matH = matSprite.bounds.size.y * matScale;

            var st = new GameObject("Station_Tamp");
            st.transform.SetParent(ct, false);
            st.transform.localPosition = new Vector3(bx, by, -0.12f);
            var target = st.AddComponent<ClickTarget>();
            target.Kind = ClickTargetKind.Station;
            target.Station = StationId.Tamp;

            var matY = -matSprite.bounds.min.y * matScale;
            var mat = SpriteObject("Mat", st.transform, new Vector3(0f, matY, 0f), matSprite, matScale, 12);

            // the mat is drawn in perspective: the tools stand on its surface, not on its top edge
            var surfaceY = by + matY + 0.3f * matH;
            // the basket (left of the sprite center) is at the left third of the mat
            var basketX = bx - matW / 6f;
            var matSlot = new Vector3(basketX + 0.33f * pfW, surfaceY + emptySprite.bounds.center.y * PortafilterScale, -0.2f);
            var basketTop = surfaceY + 0.55f * pfH;
            var tamperPos = new Vector3(bx + matW / 2f - 0.5f * tamperW, // at the right edge of the mat
               
                surfaceY + tamperSprite.bounds.center.y * TamperScale, -0.2f);

            var top = Mathf.Max(matY + matH, 0.3f * matH + tamperH);
            var col = st.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, top / 2f, 0f);
            col.size = new Vector3(matW, top, 0.2f);

            var sv = st.AddComponent<StationViewContainer>();
            sv.Station = StationId.Tamp;
            sv.Body = mat;
            sv.Label = Text("Label", st.transform, new Vector3(0f, -0.35f, -0.03f), new Vector2(2.6f, 0.6f),
                StationTitles.Title(StationId.Tamp), 2.8f, TextAlignmentOptions.Center, Color.white, 12);

            // the instruments panel stands right above the station, just over the highest tamper position
            var tamperUpY = basketTop + 0.5f * tamperH;
            var panelSize = new Vector2(3.6f, 3.4f);
            var panelBottom = Mathf.Max(by + matY + matH, tamperUpY + 0.5f * tamperH) + 0.1f;
            geo = new TampGeometry
            {
                MatSlot = matSlot,
                TamperPos = tamperPos,
                TamperWidth = tamperW,
                TamperHeight = tamperH,
                BasketX = basketX,
                BasketTop = basketTop,
                StationBounds = new Bounds(new Vector3(bx, by + top / 2f, 0f), new Vector3(matW, top, 0f)),
                PanelPos = new Vector3(bx, panelBottom + panelSize.y / 2f, -0.3f),
                PanelSize = panelSize
            };
            return sv;
        }

        /// <summary>The persistent tools of the counter: the portafilter at its rest spot and the tamper on the mat.</summary>
        private static EspressoToolsContainer BuildEspressoTools(Transform ct, ExtractGeometry extract, TampGeometry tamp,
            SteamGeometry steam)
        {
            var go = new GameObject("EspressoTools");
            go.transform.SetParent(ct, false);
            var tools = go.AddComponent<EspressoToolsContainer>();

            var empty = LoadGrinderSprite("Portafilter_Empty");
            var pfW = PortafilterWidth();
            var restPos = extract.GroupSlot; // the portafilter rests in the machine group
            var rest = new GameObject("GroupSlot");
            rest.transform.SetParent(go.transform, false);
            rest.transform.localPosition = restPos;
            // the draggable item's origin is the sprite center, not the sprite pivot
            var portafilter = DragSprite("Portafilter", go.transform, restPos, empty, pfW, 14, DragItemKind.Portafilter);
            var tamper = DragSprite("Tamper", go.transform, tamp.TamperPos, LoadGrinderSprite("Tamper"), tamp.TamperWidth, 16,
                DragItemKind.Tamper);

            // the one cup: waits on the cup warmer on top of the machine
            var cupRest = new GameObject("CupRest");
            cupRest.transform.SetParent(go.transform, false);
            cupRest.transform.localPosition = extract.CupRest;
            var cup = DragSprite("Cup", go.transform, extract.CupRest, LoadServeSprite("Cup_Cappuccino_Empty"), CupWidth, 15,
                DragItemKind.Cup);

            // the one milk pitcher: waits left of the steam wand
            var pitcherRest = new GameObject("PitcherRest");
            pitcherRest.transform.SetParent(go.transform, false);
            pitcherRest.transform.localPosition = steam.PitcherRest;
            var pitcher = DragSprite("Pitcher", go.transform, steam.PitcherRest, LoadMachineSprite("Pitcher_Empty"), steam.PitcherW, 14,
                DragItemKind.Pitcher);

            tools.Pitcher = pitcher;
            tools.PitcherRest = pitcherRest.transform;
            tools.Portafilter = portafilter;
            tools.Tamper = tamper;
            tools.Cup = cup;
            tools.CupRest = cupRest.transform;
            tools.PortafilterRest = rest.transform;
            tools.PortafilterEmpty = empty;
            EditorUtility.SetDirty(tools);
            return tools;
        }

        /// <summary>The tamp instruments panel: gauge and level bar only; the tools live on the counter.</summary>
        private static TampViewContainer BuildTampView(Transform ct, TampGeometry g, EspressoToolsContainer tools)
        {
            var go = new GameObject("TampView");
            go.transform.SetParent(ct, false);
            var view = go.AddComponent<TampViewContainer>();

            var root = new GameObject("Root");
            root.transform.SetParent(go.transform, false);
            root.transform.position = g.PanelPos;
            var rt = root.transform;
            Rect("Backing", rt, Vector3.zero, g.PanelSize, new Color(0f, 0f, 0f, 0.7f), 40);
            Text("Title", rt, new Vector3(0f, 1.4f, 0f), new Vector2(3.4f, 0.5f), "Темперовка", 3.0f,
                TextAlignmentOptions.Center, Color.white, 43);

            // gauge: the needle pivot is its hub, placed at the dial center
            var dial = SpriteObject("Dial", rt, new Vector3(0f, 0.35f, 0f), LoadMachineSprite("Gauge_Dial"), 0.8f, 41);
            var needle = SpriteObject("Needle", dial.transform, Vector3.zero, LoadMachineSprite("Gauge_Needle"), 1f, 42);
            needle.transform.localRotation = Quaternion.Euler(0f, 0f, 128f);

            // the drop zone of the tamper: over the basket of the portafilter standing on the mat
            ControlHit("BasketHit", rt, new Vector3(g.BasketX - g.PanelPos.x, g.BasketTop + 0.5f - g.PanelPos.y, 0f),
                new Vector2(0.9f, 1.4f), ControlId.TampBasket);

            // level bar with the swinging bubble
            Rect("LevelBar", rt, new Vector3(0f, -1.05f, 0f), new Vector2(3.0f, 0.25f), new Color(0.25f, 0.25f, 0.25f), 41);
            Rect("CenterMark", rt, new Vector3(0f, -1.05f, 0f), new Vector2(0.5f, 0.25f), new Color(0.3f, 0.8f, 0.35f), 42);
            var bubble = Rect("Bubble", rt, new Vector3(0f, -1.05f, 0f), new Vector2(0.3f, 0.3f), new Color(0.95f, 0.95f, 0.9f), 43);

            var result = Text("Result", rt, new Vector3(0f, -0.7f, 0f), new Vector2(3.4f, 0.4f), "", 2.4f,
                TextAlignmentOptions.Center, new Color(1f, 0.95f, 0.6f), 43);
            var hint = Text("Hint", rt, new Vector3(0f, -1.45f, 0f), new Vector2(3.4f, 0.45f), "", 1.8f,
                TextAlignmentOptions.Center, Color.white, 43);

            var matSlot = new GameObject("MatSlot");
            matSlot.transform.SetParent(go.transform, false);
            matSlot.transform.position = g.MatSlot;

            view.Root = root;
            view.MatSlot = matSlot.transform;
            view.PortafilterItem = tools.Portafilter;
            view.Portafilter = tools.Portafilter.Renderer;
            view.PortafilterGround = LoadGrinderSprite("Portafilter_Ground");
            view.PortafilterTamping = LoadGrinderSprite("Portafilter_Tamping");
            view.PortafilterTamped = LoadGrinderSprite("Portafilter_Tamped");
            view.PortafilterUneven = LoadGrinderSprite("Portafilter_Uneven");
            view.TamperX = g.BasketX;
            view.TamperUpY = g.BasketTop + 0.5f * g.TamperHeight;
            view.TamperDownY = g.BasketTop + 0.15f * g.TamperHeight;
            view.MaxTiltDegrees = 12f;
            view.Needle = needle.transform;
            view.NeedleEmptyAngle = 128f;
            view.NeedleFullAngle = -170f;
            view.Bubble = bubble.transform;
            view.BubbleRange = 1.25f;
            view.Hint = hint;
            view.Result = result;
            root.SetActive(false);
            EditorUtility.SetDirty(view);
            return view;
        }

        /// <summary>The coffee machine placeholder on the counter: a body, the group and two labels.</summary>
        private static StationViewContainer BuildExtractStation(Transform ct, float bx, float cy, out ExtractGeometry geo)
        {
            const float bodyW = 3.0f;
            const float bodyH = 3.0f;
            var emptySprite = LoadGrinderSprite("Portafilter_Empty");

            var st = new GameObject("Station_Extract");
            st.transform.SetParent(ct, false);
            st.transform.localPosition = new Vector3(bx, cy, -0.12f);
            var target = st.AddComponent<ClickTarget>();
            target.Kind = ClickTargetKind.Station;
            target.Station = StationId.Extract;
            var col = st.AddComponent<BoxCollider>();
            col.size = new Vector3(bodyW, bodyH, 0.2f);

            var sv = st.AddComponent<StationViewContainer>();
            sv.Station = StationId.Extract;
            sv.Body = Rect("Body", st.transform, Vector3.zero, new Vector2(bodyW, bodyH),
                Color.white, 11); // CounterViewMechanic tints it by the order (to do / done / not in recipe)
            var groupY = -bodyH / 2f + 0.72f * bodyH;
            const float groupX = -0.5f; // left of center: the handle of the hanging portafilter stays off the milk shelf
            Rect("Group", st.transform, new Vector3(groupX, groupY, -0.01f), new Vector2(1.2f, 0.35f), new Color(0.3f, 0.3f, 0.32f), 12);
            Text("GroupLabel", st.transform, new Vector3(groupX, groupY, -0.02f), new Vector2(1.2f, 0.35f), "Группа", 1.8f,
                TextAlignmentOptions.Center, Color.white, 13);
            sv.Label = Text("Label", st.transform, new Vector3(0f, bodyH / 2f - 0.35f, -0.02f), new Vector2(2.6f, 0.5f),
                "Кофемашина", 2.6f, TextAlignmentOptions.Center, Color.black, 12);

            // the portafilter rests in the group: its basket (0.33 of its width left of the item origin) is centered under
            // the group and the visible top of the sprite (about 0.45 of its height is transparent above the basket) touches the bottom of the group
            var pfW = PortafilterWidth();
            var groupBottom = cy + groupY - 0.175f;
            var slotY = groupBottom - (emptySprite.bounds.size.y - emptySprite.bounds.center.y) * PortafilterScale
                + 0.45f * emptySprite.bounds.size.y * PortafilterScale;
            var panelSize = new Vector2(3.2f, 5.0f);
            var machineTop = cy + bodyH / 2f;

            // the cup warmer on top of the machine and the cup standing on it (right of center)
            const float warmerH = 0.12f;
            var cupSprite = LoadServeSprite("Cup_Cappuccino_Empty");
            var cupH = cupSprite.bounds.size.y * CupWidth / cupSprite.bounds.size.x;
            Rect("Warmer", st.transform, new Vector3(0f, bodyH / 2f + warmerH / 2f, -0.01f), new Vector2(2.6f, warmerH),
                new Color(0.2f, 0.2f, 0.22f), 12);
            var cupRest = new Vector3(bx + 0.7f, machineTop + warmerH + cupH / 2f, -0.21f);
            var cupTop = machineTop + warmerH + cupH;

            // the cup on the drip tray under the group: centered under the basket, 0.15 above the bottom of the machine body
            var basketX = bx + groupX;
            var cupSlot = new Vector3(basketX, cy - bodyH / 2f + 0.15f + cupH / 2f, -0.21f);
            var slotTop = cy - bodyH / 2f + 0.15f + cupH;
            var spoutBottom = slotY - 0.5f * emptySprite.bounds.size.y * PortafilterScale
                + 0.09f * emptySprite.bounds.size.y * PortafilterScale; // the visible end of the spouts, a little above the sprite bottom
            const float streamOverlap = 0.25f; // the stream runs a bit behind the cup, the cup hides the end
            var stationBounds = new Bounds(new Vector3(bx, cy, 0f), new Vector3(bodyW, bodyH, 0f));
            stationBounds.Encapsulate(new Vector3(bx + groupX + 0.33f * pfW, slotY - emptySprite.bounds.center.y * PortafilterScale, 0f)); // lowest point of the hanging portafilter
            geo = new ExtractGeometry
            {
                GroupSlot = new Vector3(bx + groupX + 0.33f * pfW, slotY, -0.2f),
                StationBounds = stationBounds,
                PanelPos = new Vector3(bx, cupTop + 0.1f + panelSize.y / 2f, -0.3f),
                PanelSize = panelSize,
                CupRest = cupRest,
                CupSlot = cupSlot,
                CupSize = new Vector2(CupWidth, cupH),
                StreamTop = new Vector3(basketX, spoutBottom, -0.2f),
                StreamSize = new Vector2(0.25f, Mathf.Max(spoutBottom - slotTop + streamOverlap, 0.3f))
            };
            return sv;
        }

        /// <summary>The extraction gauge panel above the machine: zones, marker, result and hint only.</summary>
        private static ExtractViewContainer BuildExtractView(Transform ct, ExtractGeometry g, EspressoToolsContainer tools)
        {
            var extractGo = new GameObject("ExtractView");
            extractGo.transform.SetParent(ct, false);
            var extractView = extractGo.AddComponent<ExtractViewContainer>();
            var overlay = new GameObject("Overlay");
            overlay.transform.SetParent(extractGo.transform, false);
            overlay.transform.position = g.PanelPos;
            var ot = overlay.transform;
            Rect("Backing", ot, Vector3.zero, g.PanelSize, new Color(0f, 0f, 0f, 0.7f), 40);
            Text("Title", ot, new Vector3(0f, 2.25f, 0f), new Vector2(3f, 0.5f), "Пролив", 3.0f,
                TextAlignmentOptions.Center, Color.white, 43);
            var gaugeBottom = new GameObject("GaugeBottom");
            gaugeBottom.transform.SetParent(ot, false);
            gaugeBottom.transform.localPosition = new Vector3(0f, -1.6f, 0f);
            var gb = gaugeBottom.transform;
            var underZone = Rect("UnderZone", gb, Vector3.zero, new Vector2(1f, 1f), new Color(0.85f, 0.75f, 0.35f), 41);
            var peakZone = Rect("PeakZone", gb, Vector3.zero, new Vector2(1f, 1f), new Color(0.3f, 0.8f, 0.35f), 41);
            var overZone = Rect("OverZone", gb, Vector3.zero, new Vector2(1f, 1f), new Color(0.9f, 0.55f, 0.25f), 41);
            var warningZone = Rect("WarningZone", gb, Vector3.zero, new Vector2(1f, 1f), new Color(0.85f, 0.2f, 0.2f), 41);
            var marker = Rect("Marker", gb, Vector3.zero, new Vector2(1.6f, 0.08f), Color.white, 42);

            var hint = Text("Hint", ot, new Vector3(0f, -2.3f, 0f), new Vector2(3f, 0.4f), "", 1.8f,
                TextAlignmentOptions.Center, Color.white, 43);
            var result = Text("Result", ot, new Vector3(0f, -1.9f, 0f), new Vector2(3f, 0.45f), "", 2.6f,
                TextAlignmentOptions.Center, new Color(1f, 0.95f, 0.6f), 43);

            // the drip tray slot of the cup (the overlay is only the active / inactive switch, it is not scaled)
            var cupSlot = new GameObject("CupSlot");
            cupSlot.transform.SetParent(extractGo.transform, false);
            cupSlot.transform.position = g.CupSlot;
            ControlHit("CupHit", ot, g.CupSlot - g.PanelPos, new Vector2(1.4f, 1.4f), ControlId.ExtractCup);

            // the coffee stream from the basket into the cup, the pivot is its top
            var streamGood = LoadMachineSprite("Stream_Good");
            var stream = SpriteObject("Stream", ot, g.StreamTop - g.PanelPos, streamGood, 1f, 14);
            stream.transform.localScale = new Vector3(g.StreamSize.x / streamGood.bounds.size.x,
                g.StreamSize.y / streamGood.bounds.size.y, 1f);
            stream.gameObject.SetActive(false);
            extractView.CupSlot = cupSlot.transform;
            extractView.Stream = stream;
            extractView.StreamDrip = LoadMachineSprite("Stream_Drip");
            extractView.StreamGood = streamGood;
            extractView.StreamBlond = LoadMachineSprite("Stream_Blond");
            extractView.StreamSize = g.StreamSize;
            extractView.Root = overlay;
            extractView.GaugeBottom = gb;
            extractView.GaugeHeight = 3.6f;
            extractView.UnderZone = underZone;
            extractView.PeakZone = peakZone;
            extractView.OverZone = overZone;
            extractView.WarningZone = warningZone;
            extractView.Marker = marker.transform;
            extractView.Hint = hint;
            extractView.PortafilterItem = tools.Portafilter;
            extractView.PortafilterEmpty = tools.PortafilterEmpty;
                        extractView.GroupSlot = tools.PortafilterRest;
            extractView.PortafilterRest = tools.PortafilterRest;
            extractView.Result = result;
            overlay.SetActive(false);
            EditorUtility.SetDirty(extractView);
            return extractView;
        }

        private static Sprite LoadLatteArtSprite(string name)
        {
            var path = $"Assets/Content/Textures/Sprites/Items/LatteArt/{name}.png";
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) throw new InvalidOperationException(path);
            return sprite;
        }

        /// <summary>The steam station from real sprites: the wand over the pitcher slot; the pitcher itself is a carried item.</summary>
        private static StationViewContainer BuildSteamStation(Transform ct, float bx, float by, out SteamGeometry geo)
        {
            const float wandScale = 0.3f;
            var pitcherSprite = LoadMachineSprite("Pitcher_Empty");
            var wandSprite = LoadMachineSprite("SteamWand");

            var st = new GameObject("Station_Steam");
            st.transform.SetParent(ct, false);
            st.transform.localPosition = new Vector3(bx, by, -0.12f);
            var target = st.AddComponent<ClickTarget>();
            target.Kind = ClickTargetKind.Station;
            target.Station = StationId.Steam;

            // the pitcher item stands under the wand: its visual center is where the old pitcher sprite was (pivot: bottom center)
            var pitcherW = pitcherSprite.bounds.size.x * PitcherItemScale;
            var pitcherH = pitcherSprite.bounds.size.y * PitcherItemScale;
            var slotY = by + pitcherSprite.bounds.center.y * PitcherItemScale;
            var wandSlot = new Vector3(bx, slotY, -0.2f);
            var restPos = new Vector3(bx - 0.95f, slotY, -0.2f);

            // the wand pivot is near its top-right, its tip hangs over the pitcher slot
            var wandPos = new Vector3(0.45f * pitcherW, pitcherH + 0.9f * wandSprite.bounds.size.y * wandScale, -0.01f);
            var wand = SpriteObject("Wand", st.transform, wandPos, wandSprite, wandScale, 13);

            // the tip is assumed near the bottom-left of the wand sprite
            var tip = new Vector3(
                bx + wandPos.x + wandSprite.bounds.min.x * wandScale + 0.15f * wandSprite.bounds.size.x * wandScale,
                by + wandPos.y + wandSprite.bounds.min.y * wandScale + 0.05f * wandSprite.bounds.size.y * wandScale, -0.3f);

            // pitcher item origin y: the pitcher top from tip + 0.07 (tip at the surface) to tip + 0.45 (deep)
            var lowY = tip.y + 0.07f - pitcherH / 2f;
            var highY = tip.y + 0.45f - pitcherH / 2f;

            // the collider covers the wand slot, the rest spot and the highest pitcher position
            var left = Mathf.Min(-0.95f - pitcherW / 2f, wandPos.x + wandSprite.bounds.min.x * wandScale);
            var right = Mathf.Max(pitcherW / 2f, wandPos.x + wandSprite.bounds.max.x * wandScale);
            var top = Mathf.Max(pitcherH, Mathf.Max(wandPos.y + wandSprite.bounds.max.y * wandScale, highY + pitcherH / 2f - by));
            var col = st.AddComponent<BoxCollider>();
            col.center = new Vector3((left + right) / 2f, top / 2f, 0f);
            col.size = new Vector3(right - left, top, 0.2f);

            var sv = st.AddComponent<StationViewContainer>();
            sv.Station = StationId.Steam;
            sv.Body = wand;
            sv.Label = Text("Label", st.transform, new Vector3(0f, -0.35f, -0.03f), new Vector2(2.6f, 0.6f),
                StationTitles.Title(StationId.Steam), 2.8f, TextAlignmentOptions.Center, Color.white, 12);

            // the instruments panel stands right above the station, 0.1 over the wand top
            var panelSize = new Vector2(3.6f, 3.4f);
            geo = new SteamGeometry
            {
                WandSlot = wandSlot,
                PitcherRest = restPos,
                PitcherW = pitcherW,
                PitcherH = pitcherH,
                Tip = tip,
                LowY = lowY,
                HighY = highY,
                StationBounds = new Bounds(new Vector3(bx + (left + right) / 2f, by + top / 2f, 0f), new Vector3(right - left, top, 0f)),
                PanelPos = new Vector3(bx, by + top + 0.1f + panelSize.y / 2f, -0.3f),
                PanelSize = panelSize
            };
            return sv;
        }

        /// <summary>The steam instruments panel above the station: thermometer, milk inset, texts; the puff at the wand tip.</summary>
        private static SteamViewContainer BuildSteamView(Transform ct, SteamGeometry g)
        {
            var go = new GameObject("SteamView");
            go.transform.SetParent(ct, false);
            var view = go.AddComponent<SteamViewContainer>();

            var root = new GameObject("Root");
            root.transform.SetParent(go.transform, false);
            root.transform.position = g.PanelPos;
            var rt = root.transform;
            Rect("Backing", rt, Vector3.zero, g.PanelSize, new Color(0f, 0f, 0f, 0.7f), 40);
            Text("Title", rt, new Vector3(0f, 1.4f, 0f), new Vector2(3.4f, 0.5f), "Молоко паром", 3.0f,
                TextAlignmentOptions.Center, Color.white, 43);

            // the puff at the counter wand tip (a child of the view, not of the panel)
            var puffFrames = new[] { LoadMachineSprite("Steam_Puff_1"), LoadMachineSprite("Steam_Puff_2"), LoadMachineSprite("Steam_Puff_3") };
            var puff = SpriteObject("Puff", go.transform, g.Tip, puffFrames[0], 0.18f, 43);
            puff.gameObject.SetActive(false); // the view toggles the object, not the renderer

            // thermometer: the dial pivot is the face center, the needle pivot is its hub
            var dial = SpriteObject("Thermometer", rt, new Vector3(-0.85f, 0.05f, 0f), LoadMachineSprite("Thermometer_Dial"), 0.65f, 41);
            var needle = SpriteObject("Needle", dial.transform, Vector3.zero, LoadMachineSprite("Thermometer_Needle"), 1f, 42);
            needle.transform.localRotation = Quaternion.Euler(0f, 0f, 125f);

            // top-view inset of the milk surface
            var topRaw = LoadLatteArtSprite("PitcherTop_Raw");
            var inset = SpriteObject("Inset", rt, new Vector3(0.95f, 0.05f, 0f), topRaw, 0.14f, 41);

            var result = Text("Result", rt, new Vector3(0f, -0.85f, 0f), new Vector2(3.4f, 0.4f), "", 2.2f,
                TextAlignmentOptions.Center, new Color(1f, 0.95f, 0.6f), 43);
            var hint = Text("Hint", rt, new Vector3(0f, -1.3f, 0f), new Vector2(3.4f, 0.6f), "", 1.5f,
                TextAlignmentOptions.Center, Color.white, 43);

            var wandSlot = new GameObject("WandSlot");
            wandSlot.transform.SetParent(go.transform, false);
            wandSlot.transform.position = g.WandSlot;

            view.Root = root;
            view.WandSlot = wandSlot.transform;
            view.WandSlotX = g.WandSlot.x;
            view.PitcherMilk = LoadMachineSprite("Pitcher_Milk");
            view.PitcherFoam = LoadMachineSprite("Pitcher_Foam");
            view.PitcherLowY = g.LowY;
            view.PitcherHighY = g.HighY;
            view.Needle = needle.transform;
            view.Puff = puff;
            view.PuffFrames = puffFrames;
            view.Inset = inset;
            view.TopRaw = topRaw;
            view.TopSilky = LoadLatteArtSprite("PitcherTop_Silky");
            view.TopBubbly = LoadLatteArtSprite("PitcherTop_Bubbly");
            view.TopCurdled = LoadLatteArtSprite("PitcherTop_Curdled");
            view.Hint = hint;
            view.Result = result;
            root.SetActive(false);
            EditorUtility.SetDirty(view);
            return view;
        }

        private static Sprite LoadSprite(string path)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) throw new InvalidOperationException(path);
            return sprite;
        }

        private static Sprite LoadServeSprite(string name)
        {
            var path = $"Assets/Content/Textures/Sprites/Items/Serve/{name}.png";
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) throw new InvalidOperationException(path);
            return sprite;
        }

        /// <summary>World height of the persistent cup with its initial sprite.</summary>
        private static float CupHeight()
        {
            var sprite = LoadServeSprite("Cup_Cappuccino_Empty");
            return sprite.bounds.size.y * CupWidth / sprite.bounds.size.x;
        }

        /// <summary>The latte art station from real sprites: the cup spot and the pour slot of the carried pitcher above it.</summary>
        private static StationViewContainer BuildLatteArtStation(Transform ct, float bx, float by, out LatteGeometry geo)
        {
            const float cupScale = 0.5f;
            const float pitcherScale = 0.3f;
            var cupSprite = LoadServeSprite("Cup_Cappuccino_Full");
            var pitcherSprite = LoadMachineSprite("Pitcher_Foam");

            var st = new GameObject("Station_LatteArt");
            st.transform.SetParent(ct, false);
            st.transform.localPosition = new Vector3(bx, by, -0.12f);
            var target = st.AddComponent<ClickTarget>();
            target.Kind = ClickTargetKind.Station;
            target.Station = StationId.LatteArt;

            var cupW = cupSprite.bounds.size.x * cupScale;
            var cupH = cupSprite.bounds.size.y * cupScale;
            var cupX = -0.2f * cupW; // the carried cup stands here (LatteCupSlot), the old static cup sprite is gone
            var coaster = Rect("Body", st.transform, new Vector3(cupX, 0.03f, 0f), new Vector2(1.3f, 0.1f), Color.white, 11);
            var cupSlot = new GameObject("LatteCupSlot");
            cupSlot.transform.SetParent(st.transform, false);
            cupSlot.transform.localPosition = new Vector3(cupX, 0.05f + CupHeight() / 2f, -0.09f);

            // where the old static tilted pitcher stood: the slot is its visual center (the carried pitcher is tilted by the view)
            var pitcherW = pitcherSprite.bounds.size.x * pitcherScale;
            var pitcherPos = new Vector3(0.55f * cupW + 0.3f * pitcherW - 0.7f, 0.8f * cupH - 0.3f, -0.01f); // the spout just over the carried cup's rim
            var tilt = -25f * Mathf.Deg2Rad;
            var center = (Vector2)pitcherSprite.bounds.center * pitcherScale;
            var slotLocal = new Vector2(
                pitcherPos.x + center.x * Mathf.Cos(tilt) - center.y * Mathf.Sin(tilt),
                pitcherPos.y + center.x * Mathf.Sin(tilt) + center.y * Mathf.Cos(tilt));
            var pourSlot = new GameObject("PitcherPourSlot");
            pourSlot.transform.SetParent(st.transform, false);
            pourSlot.transform.position = new Vector3(bx + slotLocal.x, by + slotLocal.y, -0.25f);

            // the collider covers the cup and the tilted persistent pitcher over it
            var itemSprite = LoadMachineSprite("Pitcher_Empty");
            var reach = 0.5f * PitcherItemScale * itemSprite.bounds.size.magnitude;
            var left = Mathf.Min(cupX - cupW / 2f, slotLocal.x - reach);
            var right = Mathf.Max(cupX + cupW / 2f, slotLocal.x + reach);
            var top = Mathf.Max(cupH, slotLocal.y + reach);
            var col = st.AddComponent<BoxCollider>();
            col.center = new Vector3((left + right) / 2f, top / 2f, 0f);
            col.size = new Vector3(right - left, top, 0.2f);

            var sv = st.AddComponent<StationViewContainer>();
            sv.Station = StationId.LatteArt;
            sv.Body = coaster;
            sv.Label = Text("Label", st.transform, new Vector3(0f, -0.35f, -0.03f), new Vector2(2.6f, 0.6f),
                "Налив молока", 2.8f, TextAlignmentOptions.Center, Color.white, 12);

            // the panel stands right above the station, 0.1 over the collider top
            var panelSize = new Vector2(5f, 6.3f);
            geo = new LatteGeometry
            {
                PitcherSlot = pourSlot.transform.position,
                StationBounds = new Bounds(new Vector3(bx + (left + right) / 2f, by + top / 2f, 0f), new Vector3(right - left, top, 0f)),
                PanelPos = new Vector3(bx, by + top + 0.1f + panelSize.y / 2f, -0.3f),
                PanelSize = panelSize
            };
            return sv;
        }

        /// <summary>The serving station: a saucer with an empty cup on it.</summary>
        private static StationViewContainer BuildServeStation(Transform ct, float bx, float by)
        {
            const float scale = 0.45f;
            var saucerSprite = LoadServeSprite("Saucer");
            var cupSprite = LoadServeSprite("Cup_Cappuccino_Empty");

            var st = new GameObject("Station_Serve");
            st.transform.SetParent(ct, false);
            st.transform.localPosition = new Vector3(bx, by, -0.12f);
            var target = st.AddComponent<ClickTarget>();
            target.Kind = ClickTargetKind.Station;
            target.Station = StationId.Serve;

            var saucerW = saucerSprite.bounds.size.x * scale;
            var saucerH = saucerSprite.bounds.size.y * scale;
            var saucer = SpriteObject("Saucer", st.transform, Vector3.zero, saucerSprite, scale, 12);
            var cupH = cupSprite.bounds.size.y * scale;
            var cupY = saucerH / 2f; // the cup stands on the saucer center
            SpriteObject("Cup", st.transform, new Vector3(0f, cupY, -0.01f), cupSprite, scale, 13);

            var top = Mathf.Max(saucerH, cupY + cupH);
            var col = st.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, top / 2f, 0f);
            col.size = new Vector3(saucerW, top, 0.2f);

            var sv = st.AddComponent<StationViewContainer>();
            sv.Station = StationId.Serve;
            sv.Body = saucer;
            sv.Label = Text("Label", st.transform, new Vector3(0f, -0.35f, -0.03f), new Vector2(2.6f, 0.6f),
                StationTitles.Title(StationId.Serve), 2.8f, TextAlignmentOptions.Center, Color.white, 12);
            return sv;
        }

        /// <summary>
        /// The regular's card question over the counter: the card art of the level, a title, the text and two buttons
        /// (ControlId.CardYes / CardNo). Placeholder: rectangles over a dimmed screen (Docs/MissingAssets.md).
        /// </summary>
        private static CardViewContainer BuildCardView(Transform ct)
        {
            const int order = 70;
            var go = new GameObject("CardView");
            go.transform.SetParent(ct, false);
            var view = go.AddComponent<CardViewContainer>();
            var root = new GameObject("Root");
            root.transform.SetParent(go.transform, false);
            root.transform.localPosition = new Vector3(0f, 0.8f, -1.2f); // in front of the counter: clicks hit the buttons first
            var rt = root.transform;

            Rect("Dim", rt, Vector3.zero, new Vector2(80f, 50f), new Color(0f, 0f, 0f, 0.8f), order);
            Rect("Panel", rt, new Vector3(0f, 0f, -0.01f), new Vector2(15f, 6.6f), new Color(0.96f, 0.91f, 0.8f), order + 1);
            var cards = new List<Sprite>();
            for (var level = 1; level <= 3; level++)
                cards.Add(LoadSprite($"Assets/Content/Textures/Sprites/Items/Paper/GuestCard_L{level}.png"));
            // the art is fit at runtime into view.ArtSize around this anchor (CardViewMechanic.Show): card or invitation coupon
            var anchor = new GameObject("ArtAnchor").transform;
            anchor.SetParent(rt, false);
            anchor.localPosition = new Vector3(-5.2f, 0.2f, -0.02f);
            var cardScale = view.ArtSize / Mathf.Max(cards[0].bounds.size.x, cards[0].bounds.size.y);
            var art = SpriteObject("CardArt", anchor, -cards[0].bounds.center * cardScale, cards[0], cardScale, order + 2);
            var ink = new Color(0.15f, 0.1f, 0.05f);
            var title = Text("Title", rt, new Vector3(1.6f, 2.55f, -0.02f), new Vector2(10.5f, 0.9f), "", 4.4f,
                TextAlignmentOptions.Center, ink, order + 2);
            var text = Text("Text", rt, new Vector3(1.6f, 0.45f, -0.02f), new Vector2(10.5f, 3.2f), "", 3.2f,
                TextAlignmentOptions.TopLeft, ink, order + 2);
            var yes = PanelButton("Yes", rt, new Vector3(-0.9f, -2.45f, -0.02f), ControlId.CardYes, new Color(0.55f, 0.8f, 0.45f), order + 2);
            var no = PanelButton("No", rt, new Vector3(4.1f, -2.45f, -0.02f), ControlId.CardNo, new Color(0.85f, 0.72f, 0.6f), order + 2);

            view.Root = root;
            view.Title = title;
            view.Text = text;
            view.YesLabel = yes;
            view.NoLabel = no;
            view.CardArt = art;
            view.LevelCards = cards;
            view.InviteArt = LoadSprite("Assets/Content/Textures/Sprites/Items/Paper/InviteCoupon.png");
            root.SetActive(false);
            EditorUtility.SetDirty(view);
            return view;
        }

        /// <summary>
        /// The screen between the weeks over everything (RunScreenMechanic): the buyout and the move, the failed week,
        /// the won run. A placeholder paper on a dark backdrop (Docs/MissingAssets.md), one button ControlId.RunScreenOk.
        /// </summary>
        private static RunScreenViewContainer BuildRunScreenView(Transform ct)
        {
            const int order = 80;
            var go = new GameObject("RunScreenView");
            go.transform.SetParent(ct, false);
            var view = go.AddComponent<RunScreenViewContainer>();
            var root = new GameObject("Root");
            root.transform.SetParent(go.transform, false);
            root.transform.localPosition = new Vector3(0f, 0.6f, -1.4f); // in front of the shop and the card panel
            var rt = root.transform;

            Rect("Dim", rt, Vector3.zero, new Vector2(80f, 50f), new Color(0.05f, 0.03f, 0.02f, 0.93f), order);
            Rect("Edge", rt, new Vector3(0f, 0f, -0.01f), new Vector2(15.4f, 8.4f), new Color(0.42f, 0.27f, 0.16f), order + 1);
            Rect("Paper", rt, new Vector3(0f, 0f, -0.02f), new Vector2(15f, 8f), new Color(0.98f, 0.94f, 0.84f), order + 2);
            var ink = new Color(0.15f, 0.1f, 0.05f);
            var title = Text("Title", rt, new Vector3(0f, 3.05f, -0.03f), new Vector2(14f, 1.1f), "", 5.2f,
                TextAlignmentOptions.Center, ink, order + 3);
            var body = Text("Body", rt, new Vector3(0f, 0.25f, -0.03f), new Vector2(13.6f, 4.3f), "", 3.3f,
                TextAlignmentOptions.TopLeft, ink, order + 3);
            var button = PanelButton("Ok", rt, new Vector3(0f, -3.1f, -0.03f), ControlId.RunScreenOk,
                new Color(0.55f, 0.8f, 0.45f), order + 3);

            view.Root = root;
            view.Title = title;
            view.Body = body;
            view.ButtonLabel = button;
            root.SetActive(false);
            EditorUtility.SetDirty(view);
            return view;
        }

        /// <summary>
        /// The city map after a buyout (MapViewMechanic): a placeholder paper (Docs/MissingAssets.md) with pools of
        /// cafe nodes (ClickTarget ControlId.MapNode) and roads; the mechanic places them for the run's map.
        /// </summary>
        private static MapViewContainer BuildMapView(Transform ct)
        {
            const int order = 80;
            var go = new GameObject("MapView");
            go.transform.SetParent(ct, false);
            var view = go.AddComponent<MapViewContainer>();
            var root = new GameObject("Root");
            root.transform.SetParent(go.transform, false);
            root.transform.localPosition = new Vector3(0f, 0.6f, -1.4f); // where the run screen is
            var rt = root.transform;

            Rect("Dim", rt, Vector3.zero, new Vector2(80f, 50f), new Color(0.05f, 0.03f, 0.02f, 0.93f), order);
            Rect("Edge", rt, new Vector3(0f, 0f, -0.01f), new Vector2(15.8f, 8.4f), new Color(0.42f, 0.27f, 0.16f), order + 1);
            Rect("Paper", rt, new Vector3(0f, 0f, -0.02f), new Vector2(15.4f, 8f), new Color(0.93f, 0.9f, 0.8f), order + 2);
            var ink = new Color(0.15f, 0.1f, 0.05f);
            view.Title = Text("Title", rt, new Vector3(0f, 3.45f, -0.03f), new Vector2(14.6f, 0.8f), "", 4f,
                TextAlignmentOptions.Center, ink, order + 3);
            view.Choices = Text("Choices", rt, new Vector3(0f, -3.3f, -0.03f), new Vector2(14.6f, 1.1f), "", 2.6f,
                TextAlignmentOptions.Center, ink, order + 3);
            view.HalfSize = new Vector2(6.75f, 2.05f);
            view.Center = new Vector3(0f, 0.15f, -0.03f);
            view.RoadWidth = 0.07f;

            var roads = new List<SpriteRenderer>();
            for (var i = 0; i < 64; i++) // a gap of p and q cafes has at most p + q - 1 roads: 5 × 11 gaps < 64
            {
                var road = Rect($"Road{i}", rt, new Vector3(0f, 0f, -0.035f), Vector2.one, ink, order + 4);
                road.gameObject.SetActive(false);
                roads.Add(road);
            }

            var nodes = new List<ClickTarget>();
            var backs = new List<SpriteRenderer>();
            var labels = new List<TMP_Text>();
            for (var i = 0; i < MapSettings.MaxSteps * MapSettings.MaxRows; i++)
            {
                var node = new GameObject($"Node{i}");
                node.transform.SetParent(rt, false);
                var target = node.AddComponent<ClickTarget>();
                target.Kind = ClickTargetKind.Control;
                target.Control = ControlId.MapNode;
                node.AddComponent<BoxCollider>().size = new Vector3(1.12f, 1.2f, 0.2f);
                Rect("Edge", node.transform, new Vector3(0f, 0f, -0.01f), new Vector2(1.12f, 1.2f), ink, order + 5);
                backs.Add(Rect("Back", node.transform, new Vector3(0f, 0f, -0.02f), new Vector2(1.06f, 1.14f), Color.white, order + 6));
                labels.Add(Text("Label", node.transform, new Vector3(0f, 0f, -0.03f), new Vector2(1.02f, 1.1f), "", 1.5f,
                    TextAlignmentOptions.Center, Color.black, order + 7));
                node.SetActive(false);
                nodes.Add(target);
            }

            view.Root = root;
            view.Nodes = nodes.ToArray();
            view.NodeBacks = backs.ToArray();
            view.NodeLabels = labels.ToArray();
            view.Roads = roads.ToArray();
            root.SetActive(false);
            EditorUtility.SetDirty(view);
            return view;
        }

        /// <summary>A clickable placeholder button: a rectangle with a label, ClickTarget Control.</summary>
        private static TextMeshPro PanelButton(string name, Transform parent, Vector3 pos, ControlId control, Color color, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var target = go.AddComponent<ClickTarget>();
            target.Kind = ClickTargetKind.Control;
            target.Control = control;
            var col = go.AddComponent<BoxCollider>();
            col.size = new Vector3(4.6f, 1.0f, 0.2f);
            Rect("Back", go.transform, Vector3.zero, new Vector2(4.5f, 0.95f), color, order);
            return Text("Label", go.transform, new Vector3(0f, 0f, -0.01f), new Vector2(4.3f, 0.85f), "", 3.4f,
                TextAlignmentOptions.Center, Color.black, order + 1);
        }

        /// <summary>
        /// The evening panel over the whole counter: day report, wallet, ShopMechanic.MaxLots slots of the drawn lots on price
        /// tags, the base shelf of ShopMechanic.MaxShelf small slots (coffee and milk, every evening) and "Открыть смену".
        /// Placeholder art: rectangles and the shop items' own sprites (Docs/MissingAssets.md).
        /// </summary>
        private static ShopViewContainer BuildShopView(Transform ct)
        {
            const int order = 60;
            const float slotW = 3.1f, slotH = 4.8f, step = 3.5f, iconSize = 1.8f, slotY = 0.45f;
            const float shelfW = 2.4f, shelfH = 1.9f, shelfStep = 2.6f, shelfIcon = 1.1f, shelfY = -3.8f;
            var go = new GameObject("ShopView");
            go.transform.SetParent(ct, false);
            var view = go.AddComponent<ShopViewContainer>();
            var root = new GameObject("Root");
            root.transform.SetParent(go.transform, false);
            root.transform.localPosition = new Vector3(0f, 0.3f, -1.0f); // in front of the counter: clicks hit the panel first
            var rt = root.transform;

            // blending is in linear space: 0.985 still lets a hint of the room through, 0.93 left it at a quarter
            Rect("Backing", rt, Vector3.zero, new Vector2(80f, 50f), new Color(0.06f, 0.04f, 0.03f, 0.985f), order);
            Text("Title", rt, new Vector3(0f, 5.5f, -0.01f), new Vector2(16f, 1f), "Вечер · магазин", 6f,
                TextAlignmentOptions.Center, new Color(1f, 0.92f, 0.7f), order + 1);
            var report = Text("Report", rt, new Vector3(0f, 4.35f, -0.01f), new Vector2(16f, 1.6f), "", 3.4f,
                TextAlignmentOptions.Center, Color.white, order + 1);
            var wallet = Text("Wallet", rt, new Vector3(0f, 3.2f, -0.01f), new Vector2(12f, 0.8f), "", 4.2f,
                TextAlignmentOptions.Center, new Color(1f, 0.92f, 0.7f), order + 1);

            var priceTag = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Content/Textures/Sprites/Items/Paper/PriceTag.png");
            if (priceTag == null) throw new InvalidOperationException("PriceTag sprite");
            var slots = new List<ShopSlotView>();
            for (var i = 0; i < ShopMechanic.MaxLots; i++)
            {
                var slotGo = new GameObject($"Lot_{i}");
                slotGo.transform.SetParent(rt, false);
                slotGo.transform.localPosition = new Vector3((i - (ShopMechanic.MaxLots - 1) / 2f) * step, slotY, -0.01f);
                var target = slotGo.AddComponent<ClickTarget>();
                target.Kind = ClickTargetKind.Control;
                target.Control = ShopMechanic.LotControl(i);
                var col = slotGo.AddComponent<BoxCollider>();
                col.size = new Vector3(slotW, slotH, 0.2f);
                var slot = slotGo.AddComponent<ShopSlotView>();
                slot.Collider = col;
                slot.Back = Rect("Back", slotGo.transform, Vector3.zero, new Vector2(slotW, slotH), new Color(0.95f, 0.9f, 0.8f), order + 1);
                var anchor = new GameObject("IconAnchor");
                anchor.transform.SetParent(slotGo.transform, false);
                anchor.transform.localPosition = new Vector3(0f, 1.25f, -0.01f);
                slot.Icon = SpriteObject("Icon", anchor.transform, Vector3.zero, _placeholder, 1f, order + 2); // ShopViewMechanic fits the lot sprite
                slot.Name = Text("Name", slotGo.transform, new Vector3(0f, -0.2f, -0.01f), new Vector2(slotW - 0.2f, 1.0f), "",
                    3.4f, TextAlignmentOptions.Center, new Color(0.15f, 0.1f, 0.05f), order + 2);
                var tagScale = 1.4f / priceTag.bounds.size.x;
                SpriteObject("PriceTag", slotGo.transform, new Vector3(0f, -1.7f, -0.01f) - priceTag.bounds.center * tagScale,
                    priceTag, tagScale, order + 2);
                slot.Price = Text("Price", slotGo.transform, new Vector3(0f, -1.75f, -0.02f), new Vector2(1.2f, 0.6f), "",
                    4f, TextAlignmentOptions.Center, new Color(0.15f, 0.1f, 0.05f), order + 3);
                slots.Add(slot);
            }

            // the base shelf: small slots, icon on the left, name and price on the right
            Text("ShelfTitle", rt, new Vector3(0f, shelfY + shelfH / 2f + 0.4f, -0.01f), new Vector2(12f, 0.6f),
                "Полка основы — каждый вечер, сколько угодно", 3f, TextAlignmentOptions.Center, new Color(1f, 0.92f, 0.7f), order + 1);
            var shelf = new List<ShopSlotView>();
            for (var k = 0; k < ShopMechanic.MaxShelf; k++)
            {
                var slotGo = new GameObject($"Shelf_{k}");
                slotGo.transform.SetParent(rt, false);
                slotGo.transform.localPosition = new Vector3((k - (ShopMechanic.MaxShelf - 1) / 2f) * shelfStep, shelfY, -0.01f);
                var target = slotGo.AddComponent<ClickTarget>();
                target.Kind = ClickTargetKind.Control;
                target.Control = ShopMechanic.ShelfControl(k);
                var col = slotGo.AddComponent<BoxCollider>();
                col.size = new Vector3(shelfW, shelfH, 0.2f);
                var slot = slotGo.AddComponent<ShopSlotView>();
                slot.Collider = col;
                slot.Back = Rect("Back", slotGo.transform, Vector3.zero, new Vector2(shelfW, shelfH), new Color(0.95f, 0.9f, 0.8f), order + 1);
                var anchor = new GameObject("IconAnchor");
                anchor.transform.SetParent(slotGo.transform, false);
                anchor.transform.localPosition = new Vector3(-0.6f, 0f, -0.01f);
                slot.Icon = SpriteObject("Icon", anchor.transform, Vector3.zero, _placeholder, 1f, order + 2);
                slot.Name = Text("Name", slotGo.transform, new Vector3(0.45f, 0.35f, -0.01f), new Vector2(1.45f, 1.0f), "",
                    2.6f, TextAlignmentOptions.Center, new Color(0.15f, 0.1f, 0.05f), order + 2);
                slot.Price = Text("Price", slotGo.transform, new Vector3(0.45f, -0.5f, -0.01f), new Vector2(1.4f, 0.6f), "",
                    3.4f, TextAlignmentOptions.Center, new Color(0.15f, 0.1f, 0.05f), order + 2);
                shelf.Add(slot);
            }

            var close = new GameObject("OpenShift");
            close.transform.SetParent(rt, false);
            close.transform.localPosition = new Vector3(0f, -5.6f, -0.01f);
            var closeTarget = close.AddComponent<ClickTarget>();
            closeTarget.Kind = ClickTargetKind.Control;
            closeTarget.Control = ControlId.ShopClose;
            var closeCol = close.AddComponent<BoxCollider>();
            closeCol.size = new Vector3(4.6f, 1.0f, 0.2f);
            Rect("Back", close.transform, Vector3.zero, new Vector2(4.5f, 0.95f), new Color(0.55f, 0.8f, 0.45f), order + 1);
            Text("Sign", close.transform, new Vector3(0f, 0f, -0.01f), new Vector2(4.3f, 0.85f), "Открыть смену", 3.4f,
                TextAlignmentOptions.Center, Color.black, order + 2);

            view.Root = root;
            view.Report = report;
            view.Wallet = wallet;
            view.Slots = slots;
            view.SlotStep = step;
            view.IconSize = iconSize;
            view.Shelf = shelf;
            view.ShelfStep = shelfStep;
            view.ShelfIconSize = shelfIcon;
            view.ShelfTooltipY = shelfY + shelfH / 2f + 0.05f;

            // the tooltip over the hovered lot: the pivot sits on the slot's top edge, the paper grows upwards from it
            // (ShopViewMechanic.Tick scales y); no collider, so the slot under it stays hovered
            const float tipW = 6.6f, tipH = 3.1f;
            var tip = new GameObject("Tooltip");
            tip.transform.SetParent(rt, false);
            tip.transform.localPosition = new Vector3(0f, slotY + slotH / 2f + 0.05f, -0.05f);
            Rect("Edge", tip.transform, new Vector3(0f, tipH / 2f, 0f), new Vector2(tipW + 0.12f, tipH + 0.12f),
                new Color(0.35f, 0.22f, 0.12f), order + 5);
            Rect("Paper", tip.transform, new Vector3(0f, tipH / 2f, -0.01f), new Vector2(tipW, tipH),
                new Color(1f, 0.97f, 0.88f), order + 6);
            var tipText = Text("Text", tip.transform, new Vector3(0f, tipH / 2f, -0.02f), new Vector2(tipW - 0.4f, tipH - 0.3f), "",
                3.6f, TextAlignmentOptions.MidlineLeft, new Color(0.2f, 0.12f, 0.06f), order + 7);
            tip.SetActive(false);
            view.Tooltip = tip.transform;
            view.TooltipText = tipText;
            view.TooltipY = tip.transform.localPosition.y;
            view.TooltipMaxX = 11.4f - tipW / 2f - 0.2f; // the screen is ±11.4 wide at 16:9
            view.TooltipUnfoldSeconds = 0.18f;
            root.SetActive(false);
            EditorUtility.SetDirty(view);
            return view;
        }

        /// <summary>
        /// The trash bin on the counter: the portafilter, the cup or the pitcher dropped into it is emptied (TrashScripts).
        /// A drop target only: a click does nothing (CarryRules.StartsByDrop).
        /// </summary>
        private static StationViewContainer BuildTrashStation(Transform ct, float bx, float by)
        {
            const float width = 0.9f;
            var sprite = LoadSprite("Assets/Content/Textures/Sprites/Items/Extras/Trash_Open.png");
            var scale = width / sprite.bounds.size.x;
            var height = sprite.bounds.size.y * scale;

            var st = new GameObject("Station_Trash");
            st.transform.SetParent(ct, false);
            st.transform.localPosition = new Vector3(bx, by, -0.12f);
            var target = st.AddComponent<ClickTarget>();
            target.Kind = ClickTargetKind.Station;
            target.Station = StationId.Trash;

            var bin = SpriteObject("Bin", st.transform, new Vector3(0f, -sprite.bounds.min.y * scale, 0f), sprite, scale, 12);
            var col = st.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, height / 2f, 0f);
            col.size = new Vector3(width + 0.3f, height + 0.3f, 0.2f);

            var sv = st.AddComponent<StationViewContainer>();
            sv.Station = StationId.Trash;
            sv.Body = bin;
            sv.Label = Text("Label", st.transform, new Vector3(0f, -0.35f, -0.03f), new Vector2(1.5f, 0.6f),
                StationTitles.Title(StationId.Trash), 2.4f, TextAlignmentOptions.Center, Color.white, 12);
            return sv;
        }

        /// <summary>
        /// "Отказать гостю" under the ticket: a click sends the guest at the counter away without a drink. Placeholder: a
        /// paper-white rectangle with dark red text (Docs/MissingAssets.md); dimmed while nobody is at the counter.
        /// </summary>
        private static StationViewContainer BuildRefuseButton(Transform ct)
        {
            var st = new GameObject("Station_Refuse");
            st.transform.SetParent(ct, false);
            st.transform.localPosition = new Vector3(-9.6f, -1.4f, -0.12f);
            var target = st.AddComponent<ClickTarget>();
            target.Kind = ClickTargetKind.Station;
            target.Station = StationId.Refuse;

            var size = new Vector2(2.8f, 0.7f); // narrow: the grinder hopper starts right of it
            var body = Rect("Button", st.transform, Vector3.zero, size, Color.white, 20);
            var col = st.AddComponent<BoxCollider>();
            col.size = new Vector3(size.x, size.y, 0.2f);

            var sv = st.AddComponent<StationViewContainer>();
            sv.Station = StationId.Refuse;
            sv.Body = body;
            sv.Label = Text("Label", st.transform, new Vector3(0f, 0f, -0.03f), new Vector2(2.7f, 0.65f),
                "Отказать гостю", 2.8f, TextAlignmentOptions.Center, new Color(0.55f, 0.1f, 0.1f), 21);
            return sv;
        }

        /// <summary>
        /// The water carafe above the serving station: a click pours water instead of the order. Placeholder: the empty
        /// latte glass tinted blue (Docs/MissingAssets.md).
        /// </summary>
        private static StationViewContainer BuildWaterStation(Transform ct, BoxCollider serveCollider)
        {
            // collider bounds are not synced in edit mode: from the local box
            var serveRight = serveCollider.transform.TransformPoint(serveCollider.center + serveCollider.size / 2f);
            var serveBottom = serveCollider.transform.TransformPoint(serveCollider.center - serveCollider.size / 2f);
            const float width = 0.5f;
            var sprite = LoadServeSprite("Glass_Latte_Empty");
            var scale = width / sprite.bounds.size.x;
            var height = sprite.bounds.size.y * scale;

            var st = new GameObject("Station_Water");
            st.transform.SetParent(ct, false);
            st.transform.position = new Vector3(serveRight.x + 0.05f + width / 2f, serveBottom.y, serveCollider.transform.position.z);
            var target = st.AddComponent<ClickTarget>();
            target.Kind = ClickTargetKind.Station;
            target.Station = StationId.Water;

            var glass = SpriteObject("Glass", st.transform, new Vector3(0f, -sprite.bounds.min.y * scale, 0f), sprite, scale, 12);
            var col = st.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, height / 2f, 0f);
            col.size = new Vector3(width + 0.2f, height, 0.2f);

            var sv = st.AddComponent<StationViewContainer>();
            sv.Station = StationId.Water;
            sv.Body = glass;
            sv.Label = Text("Label", st.transform, new Vector3(0f, -0.35f, -0.03f), new Vector2(1.2f, 0.6f),
                StationTitles.Title(StationId.Water), 2.8f, TextAlignmentOptions.Center, Color.white, 12);
            return sv;
        }

        /// <summary>
        /// A draggable sprite of the given world width. The DragItem sits on an empty object whose pivot is the visual
        /// center of the sprite, so the drop distances and the tilt are measured from the middle of the thing.
        /// </summary>
        private static DragItem DragSprite(string name, Transform parent, Vector3 localPos, Sprite sprite, float width,
            int order, DragItemKind kind)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var scale = width / sprite.bounds.size.x;
            go.transform.localScale = new Vector3(scale, scale, scale);
            var sr = SpriteObject("Sprite", go.transform, -sprite.bounds.center, sprite, 1f, order);
            var col = go.AddComponent<BoxCollider>();
            col.size = new Vector3(sprite.bounds.size.x, sprite.bounds.size.y, 0.2f / scale);
            var item = go.AddComponent<DragItem>();
            item.Kind = kind;
            item.Renderer = sr;
            return item;
        }

        /// <summary>The serving panel: tray, saucer, cup, spoon, cookie, chocolate, the guest target.</summary>
        private static ServeViewContainer BuildServeView(Transform ct, EspressoToolsContainer tools, RunDescription run)
        {
            var go = new GameObject("ServeView");
            go.transform.SetParent(ct, false);
            var view = go.AddComponent<ServeViewContainer>();

            var root = new GameObject("Root");
            root.transform.SetParent(go.transform, false);
            root.transform.position = new Vector3(5.5f, 1.25f, -0.3f);
            var rt = root.transform;
            Rect("Backing", rt, Vector3.zero, new Vector2(5f, 6.3f), new Color(0f, 0f, 0f, 0.7f), 40);
            Text("Title", rt, new Vector3(0f, 2.8f, 0f), new Vector2(4.6f, 0.6f), "Подача", 3.2f,
                TextAlignmentOptions.Center, Color.white, 43);

            // the tray: a placeholder wooden rectangle, the drop target of everything but the guest handover
            var trayPos = new Vector3(0.75f, -0.3f, 0f);
            var tray = new GameObject("Tray");
            tray.transform.SetParent(rt, false);
            tray.transform.localPosition = trayPos;
            var trayCol = tray.AddComponent<BoxCollider>();
            trayCol.size = new Vector3(2.9f, 2.6f, 0.2f);
            var trayTarget = tray.AddComponent<ClickTarget>();
            trayTarget.Kind = ClickTargetKind.Control;
            trayTarget.Control = ControlId.ServeTray;
            Rect("Wood", tray.transform, Vector3.zero, new Vector2(2.9f, 2.6f), new Color(0.55f, 0.35f, 0.2f), 41);
            var trayCenter = new GameObject("TrayCenter");
            trayCenter.transform.SetParent(rt, false);
            trayCenter.transform.localPosition = new Vector3(trayPos.x, trayPos.y, -0.02f);

            var saucerSprite = LoadServeSprite("Saucer");
            const float saucerWidth = 1.7f;
            var saucer = DragSprite("Saucer", rt, new Vector3(-1.6f, 1.5f, -0.02f), saucerSprite, saucerWidth, 42, DragItemKind.Saucer);
            // the persistent cup of the counter is brought here: CupSpot is where the panel's own cup stood
            var cupSpot = new GameObject("CupSpot");
            cupSpot.transform.SetParent(rt, false);
            cupSpot.transform.localPosition = new Vector3(-1.6f, 0.35f, -0.02f);
            var spoon = DragSprite("Spoon", rt, new Vector3(-1.6f, -0.6f, -0.02f), LoadServeSprite("Spoon"), 0.9f, 44, DragItemKind.Spoon);
            spoon.transform.localRotation = Quaternion.Euler(0f, 0f, -30f);
            var cookie = DragSprite("Cookie", rt, new Vector3(-1.95f, -1.55f, -0.02f), LoadServeSprite("Compliment_Cookie"), 0.55f, 45, DragItemKind.Cookie);
            var chocolate = DragSprite("Chocolate", rt, new Vector3(-1.15f, -1.55f, -0.02f), LoadServeSprite("Compliment_Chocolate"), 0.6f, 46, DragItemKind.Chocolate);

            var cookieCount = Text("CookieCount", rt, new Vector3(-1.95f, -2.05f, -0.03f), new Vector2(0.8f, 0.4f), "×0", 2.0f,
                TextAlignmentOptions.Center, Color.white, 47);
            var chocolateCount = Text("ChocolateCount", rt, new Vector3(-1.15f, -2.05f, -0.03f), new Vector2(0.8f, 0.4f), "×0", 2.0f,
                TextAlignmentOptions.Center, Color.white, 47);
            var hint = Text("Hint", rt, new Vector3(0f, -2.75f, 0f), new Vector2(4.6f, 0.6f), "", 2.0f,
                TextAlignmentOptions.Center, Color.white, 43);

            // the additives above the tray, each fitted into a 0.55 x 0.8 box, "×N" under it
            var additives = new List<DragItem>();
            var additiveCounts = new List<TMP_Text>();
            for (var i = 0; i < run.Additives.Items.Count; i++)
            {
                var a = run.Additives.Items[i];
                var size = a.Sprite.bounds.size;
                var width = size.x * Mathf.Min(0.55f / size.x, 0.8f / size.y);
                var x = -0.25f + i * 0.75f;
                var item = DragSprite($"Additive_{i}", rt, new Vector3(x, 1.75f, -0.02f), a.Sprite, width, 48 + i, DragItemKind.Additive);
                item.Index = i;
                additives.Add(item);
                additiveCounts.Add(Text($"AdditiveCount_{i}", rt, new Vector3(x, 1.2f, -0.03f), new Vector2(0.7f, 0.35f), "×0", 2.0f,
                    TextAlignmentOptions.Center, Color.white, 47));
            }

            // the guest at the counter: the saucer flies to GuestPoint, an invisible target over the guest catches the drop
            var guestWorld = ct.TransformPoint(new Vector3(-1.8f, Waist(1f) + 0.45f * GuestHeight, -0.35f));
            var guestPoint = new GameObject("GuestPoint");
            guestPoint.transform.SetParent(rt, false);
            guestPoint.transform.position = guestWorld;
            var guestTarget = new GameObject("GuestTarget");
            guestTarget.transform.SetParent(rt, false);
            guestTarget.transform.position = guestWorld;
            var guestCol = guestTarget.AddComponent<BoxCollider>();
            guestCol.size = new Vector3(3.5f, GuestHeight, 0.2f);
            var guestClick = guestTarget.AddComponent<ClickTarget>();
            guestClick.Kind = ClickTargetKind.Control;
            guestClick.Control = ControlId.ServeGuest;

            var sw = saucerSprite.bounds.size.x; // saucer-local units: the saucer pivot is its center
            view.Root = root;
            view.Saucer = saucer;
            view.Cup = tools.Cup;
            view.CupSpot = cupSpot.transform;
            view.Spoon = spoon;
            view.Cookie = cookie;
            view.Chocolate = chocolate;
            view.CookieCount = cookieCount;
            view.ChocolateCount = chocolateCount;
            view.Additives = additives;
            view.AdditiveCounts = additiveCounts;
            view.Hint = hint;
            view.TrayCenter = trayCenter.transform;
            view.Reach = 0.5f * saucerWidth * 0.8f;
            view.SpoonOffset = new Vector3(0.32f * sw, 0f, 0f);
            view.ComplimentOffset = new Vector3(-0.3f * sw, -0.18f * sw, 0f);
            view.AdditiveOffset = new Vector3(-0.36f * sw, 0.12f * sw, 0f);
            view.GuestPoint = guestPoint.transform;
            root.SetActive(false);
            EditorUtility.SetDirty(view);
            return view;
        }

        private static LatteArtViewContainer BuildLatteArtView(Transform ct, Transform latteCupSlot, Transform pitcherPourSlot,
            LatteGeometry g, RunDescription run)
        {
            var go = new GameObject("LatteArtView");
            go.transform.SetParent(ct, false);
            var view = go.AddComponent<LatteArtViewContainer>();

            var root = new GameObject("Root");
            root.transform.SetParent(go.transform, false);
            root.transform.position = g.PanelPos;
            var rt = root.transform;
            Rect("Backing", rt, Vector3.zero, g.PanelSize, new Color(0f, 0f, 0f, 0.7f), 40);

            // the drop zone of the carried pitcher: over the cup top, in front of the station collider (world z -0.3)
            ControlHit("PitcherHit", rt, new Vector3(g.PitcherSlot.x - g.PanelPos.x, g.PitcherSlot.y - g.PanelPos.y, 0f),
                new Vector2(1.4f, 1.4f), ControlId.LattePitcher);
            var title = Text("Title", rt, new Vector3(0f, 2.8f, 0f), new Vector2(4.6f, 0.6f), "Латте-арт", 3.2f,
                TextAlignmentOptions.Center, Color.white, 43);

            // cup seen from above: the liquid circle center is (-57, +300) px from the pivot, radius 240 px
            const float cupScale = 0.62f;
            var cupPos = new Vector3(0.25f, -1.55f, 0f);
            var cup = SpriteObject("Cup", rt, cupPos, LoadLatteArtSprite("CupTop_Crema"), cupScale, 41);
            var art = SpriteObject("Art", rt, cupPos, null, cupScale, 42);

            var dotsRoot = new GameObject("DotsRoot");
            dotsRoot.transform.SetParent(rt, false);
            var dot = Rect("Dot", rt, Vector3.zero, new Vector2(0.13f, 0.13f), Color.white, 43);
            dot.gameObject.SetActive(false);
            var marker = Rect("Marker", rt, Vector3.zero, new Vector2(0.2f, 0.2f), Color.white, 44);
            marker.gameObject.SetActive(false);

            // the milk pour gauge: its origin is the gauge bottom, the bars are center-pivot rects set by the view
            const float gaugeHeight = 3.0f;
            var gauge = new GameObject("FillGauge");
            gauge.transform.SetParent(rt, false);
            gauge.transform.localPosition = new Vector3(2.05f, cupPos.y + 3.0f * cupScale - gaugeHeight / 2f, 0f);
            Rect("GaugeBack", gauge.transform, new Vector3(0f, gaugeHeight / 2f, 0f), new Vector2(0.28f, gaugeHeight),
                new Color(0.12f, 0.12f, 0.12f, 1f), 44);
            var fillBand = Rect("FillBand", gauge.transform, new Vector3(0f, gaugeHeight / 2f, -0.01f), new Vector2(0.28f, 0.5f),
                new Color(0.25f, 0.8f, 0.3f, 1f), 45);
            var fillLevel = Rect("FillLevel", gauge.transform, new Vector3(0f, 0f, -0.02f), new Vector2(0.14f, 0.01f),
                Color.white, 46);
            gauge.SetActive(false);

            var buttons = new GameObject("Buttons");
            buttons.transform.SetParent(rt, false);
            WideButton("Heart", buttons.transform, new Vector3(-1.6f, 2.1f, -0.01f), "Сердце ×1.1", ControlId.LatteHeart);
            WideButton("Tulip", buttons.transform, new Vector3(0f, 2.1f, -0.01f), "Тюльпан ×1.2", ControlId.LatteTulip);
            WideButton("Rosetta", buttons.transform, new Vector3(1.6f, 2.1f, -0.01f), "Розетта ×1.35", ControlId.LatteRosetta);
            WideButton("Plain", buttons.transform, new Vector3(0f, -1.7f, -0.01f), "Без узора", ControlId.LattePlain);

            var result = Text("Result", rt, new Vector3(0f, -2.2f, 0f), new Vector2(4.6f, 0.45f), "", 2.6f,
                TextAlignmentOptions.Center, new Color(1f, 0.95f, 0.6f), 43);
            var hint = Text("Hint", rt, new Vector3(0f, -2.75f, 0f), new Vector2(4.6f, 0.6f), "", 2.0f,
                TextAlignmentOptions.Center, Color.white, 43);

            // «Добавить в чашку»: up to AddToCupSettings.MaxItems ingredients in one row over the cup and the gauge (the
            // pattern buttons are hidden then), each fitted into a 0.5 x 0.5 box, "×N" under it; placeholder art for
            // the ones not drawn yet (Docs/MissingAssets.md)
            var ingredients = new List<DragItem>();
            var ingredientCounts = new List<TMP_Text>();
            for (var i = 0; i < run.AddToCup.Items.Count; i++)
            {
                var sprite = run.AddToCup.Items[i].Sprite != null ? run.AddToCup.Items[i].Sprite : _placeholder;
                var size = sprite.bounds.size;
                var width = size.x * Mathf.Min(0.5f / size.x, 0.5f / size.y);
                var x = -2.1f + i * 0.6f;
                var item = DragSprite($"Ingredient_{i}", rt, new Vector3(x, 2.3f, -0.02f), sprite, width, 48 + i,
                    DragItemKind.CupIngredient);
                item.Index = i;
                if (sprite == _placeholder) item.Renderer.color = new Color(0.98f, 0.92f, 0.8f);
                if (sprite == _placeholder)
                    Text($"Name_{i}", item.transform, new Vector3(0f, 0f, -0.01f) / item.transform.localScale.x,
                        new Vector2(0.55f, 0.45f) / item.transform.localScale.x, run.AddToCup.Items[i].Name,
                        1.2f / item.transform.localScale.x, TextAlignmentOptions.Center, Color.black, 56 + i);
                ingredients.Add(item);
                ingredientCounts.Add(Text($"IngredientCount_{i}", rt, new Vector3(x, 1.95f, -0.03f), new Vector2(0.6f, 0.3f), "×0", 1.6f,
                    TextAlignmentOptions.Center, Color.white, 47));
            }

            view.Ingredients = ingredients;
            view.IngredientCounts = ingredientCounts;
            view.Root = root;
            view.Buttons = buttons;
            view.LatteCupSlot = latteCupSlot;
            view.PitcherPourSlot = pitcherPourSlot;
            view.Cup = cup.transform;
            view.CupCenter = new Vector2(cupPos.x - 0.57f * cupScale * 1f, cupPos.y + 3.0f * cupScale);
            view.CupRadius = 2.4f * cupScale;
            view.Art = art;
            view.HeartArt = new[] { LoadLatteArtSprite("Heart_Bad"), LoadLatteArtSprite("Heart_Ok"), LoadLatteArtSprite("Heart_Perfect") };
            view.TulipArt = new[] { LoadLatteArtSprite("Tulip_Bad"), LoadLatteArtSprite("Tulip_Ok"), LoadLatteArtSprite("Tulip_Perfect") };
            view.RosettaArt = new[] { LoadLatteArtSprite("Rosetta_Bad"), LoadLatteArtSprite("Rosetta_Ok"), LoadLatteArtSprite("Rosetta_Perfect") };
            view.DotPrefab = dot;
            view.DotsRoot = dotsRoot.transform;
            view.DotDim = new Color(1f, 1f, 1f, 0.35f);
            view.DotLit = new Color(1f, 0.95f, 0.5f, 1f);
            view.Marker = marker.transform;
            view.Hint = hint;
            view.Result = result;
            view.Title = title;
            view.FillGauge = gauge;
            view.FillBand = fillBand.transform;
            view.FillLevel = fillLevel.transform;
            view.FillHeight = gaugeHeight;
            root.SetActive(false);
            EditorUtility.SetDirty(view);
            return view;
        }

        private static void WideButton(string name, Transform parent, Vector3 pos, string label, ControlId control)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var col = go.AddComponent<BoxCollider>();
            col.size = new Vector3(1.5f, 0.6f, 0.2f);
            var t = go.AddComponent<ClickTarget>();
            t.Kind = ClickTargetKind.Control;
            t.Control = control;
            Rect("Back", go.transform, Vector3.zero, new Vector2(1.45f, 0.55f), new Color(0.95f, 0.9f, 0.8f), 43);
            Text("Sign", go.transform, new Vector3(0f, 0f, -0.01f), new Vector2(1.4f, 0.5f), label, 2.2f,
                TextAlignmentOptions.Center, Color.black, 44);
        }

        private static void ControlButton(string name, Transform parent, Vector3 pos, string label, ControlId control)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var col = go.AddComponent<BoxCollider>();
            col.size = new Vector3(0.6f, 0.6f, 0.2f);
            var t = go.AddComponent<ClickTarget>();
            t.Kind = ClickTargetKind.Control;
            t.Control = control;
            Rect("Back", go.transform, Vector3.zero, new Vector2(0.55f, 0.55f), new Color(0.95f, 0.9f, 0.8f), 30);
            Text("Sign", go.transform, new Vector3(0f, 0f, -0.01f), new Vector2(0.55f, 0.55f), label, 4f,
                TextAlignmentOptions.Center, Color.black, 31);
        }

        private static GrindViewContainer BuildGrindView(Transform ct, GrinderGeometry g, EspressoToolsContainer tools)
        {
            var go = new GameObject("GrindView");
            go.transform.SetParent(ct, false);
            var view = go.AddComponent<GrindViewContainer>();

            var controls = new GameObject("Controls");
            controls.transform.SetParent(go.transform, false);
            var dialHit = new GameObject("DialHit");
            dialHit.transform.SetParent(controls.transform, false);
            dialHit.transform.localPosition = g.DialPos;
            var dialCol = dialHit.AddComponent<BoxCollider>();
            dialCol.size = new Vector3(g.DialSize.x * 1.4f, g.DialSize.y * 1.4f, 0.2f);
            var dialTarget = dialHit.AddComponent<ClickTarget>();
            dialTarget.Kind = ClickTargetKind.Control;
            dialTarget.Control = ControlId.GrindDial;
            var hit = new GameObject("ButtonHit");
            hit.transform.SetParent(controls.transform, false);
            hit.transform.localPosition = g.ButtonPos;
            var hitCol = hit.AddComponent<BoxCollider>();
            hitCol.size = new Vector3(0.7f, 0.7f, 0.2f);
            var hitTarget = hit.AddComponent<ClickTarget>();
            hitTarget.Kind = ClickTargetKind.Control;
            hitTarget.Control = ControlId.GrindButton;

            var ticks = new GameObject("Ticks");
            ticks.transform.SetParent(go.transform, false);
            var tickRadius = 0.62f * g.DialSize.x;
            var tickSettings = new GrindSettings();
            for (var i = 0; i <= 10; i++)
            {
                var angle = GrindMechanic.DialAngleOf(tickSettings, i / 10f);
                var rad = angle * Mathf.Deg2Rad;
                var isEnd = i == 0 || i == 10;
                var tickPos = new Vector3(g.DialPos.x - Mathf.Sin(rad) * tickRadius, g.DialPos.y + Mathf.Cos(rad) * tickRadius, -0.3f);
                var tick = Rect("Tick" + i, ticks.transform, tickPos, new Vector2(0.05f, isEnd ? 0.32f : 0.22f),
                    new Color(0.3f, 0.2f, 0.12f), 14); // dark on the cream body
                tick.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
            }

            ticks.SetActive(false);

            // the portafilter basket (left part of the sprite, 0.33 of its width from the center) sits under the spout
            var portafilterEmpty = LoadGrinderSprite("Portafilter_Empty");
            var pfW = portafilterEmpty.bounds.size.x * PortafilterScale;
            var pfH = portafilterEmpty.bounds.size.y * PortafilterScale;
            var pfPos = new Vector3(g.SpoutPos.x + 0.33f * pfW, g.By + 0.12f, -0.2f);
            // the draggable item's origin is the sprite center, not the sprite pivot
            var holderPos = pfPos + portafilterEmpty.bounds.center * PortafilterScale;
            var catchPos = new Vector3(g.SpoutPos.x, pfPos.y + 0.05f, g.SpoutPos.z);
            var streamLength = Vector3.Distance(g.SpoutPos, catchPos);
            var stream = Rect("Stream", go.transform, (g.SpoutPos + catchPos) / 2f, new Vector2(0.1f, streamLength),
                new Color(0.3f, 0.18f, 0.1f), 13);
            stream.gameObject.SetActive(false);

            var pileMedium = LoadGrinderSprite("GroundPile_Medium");
            var sample = SpriteObject("Sample", go.transform, new Vector3(g.Bx - 0.45f * g.W - 0.35f, g.By + 0.05f, -0.2f),
                pileMedium, 0.55f, 13);
            var holderSlot = new GameObject("HolderSlot");
            holderSlot.transform.SetParent(go.transform, false);
            holderSlot.transform.localPosition = holderPos;

            var panel = new GameObject("Panel");
            panel.transform.SetParent(go.transform, false);
            panel.transform.localPosition = new Vector3(g.Bx + 3.3f, -2.6f, -0.3f);
            Rect("Backing", panel.transform, Vector3.zero, new Vector2(3.6f, 1.9f), new Color(0f, 0f, 0f, 0.7f), 40);
            var hint = Text("Hint", panel.transform, new Vector3(0f, 0.6f, -0.01f), new Vector2(3.4f, 0.8f), "", 2.1f,
                TextAlignmentOptions.Top, Color.white, 41);
            var dose = Text("Dose", panel.transform, new Vector3(0f, 0f, -0.01f), new Vector2(3.4f, 0.6f), "", 2.6f,
                TextAlignmentOptions.Center, Color.white, 41);
            var result = Text("Result", panel.transform, new Vector3(0f, -0.65f, -0.01f), new Vector2(3.4f, 0.6f), "", 2.4f,
                TextAlignmentOptions.Bottom, new Color(1f, 0.95f, 0.6f), 41);

            view.Controls = controls;
            view.Shake = g.Root;
            view.Stream = stream;
            view.Ticks = ticks;
            view.Dial = g.Dial;
            view.Button = g.Button;
            view.ButtonUp = g.ButtonUp;
            view.ButtonDown = LoadGrinderSprite("Grinder_Button_Down");
            view.Sample = sample;
            view.PileFine = LoadGrinderSprite("GroundPile_Fine");
            view.PileMedium = pileMedium;
            view.PileCoarse = LoadGrinderSprite("GroundPile_Coarse");
            view.PortafilterItem = tools.Portafilter;
            view.HolderSlot = holderSlot.transform;
            view.Portafilter = tools.Portafilter.Renderer;
            view.PortafilterEmpty = portafilterEmpty;
            view.PortafilterUnder = LoadGrinderSprite("Portafilter_Underdosed");
            view.PortafilterGround = LoadGrinderSprite("Portafilter_Ground");
            view.PortafilterOver = LoadGrinderSprite("Portafilter_Overdosed");
            view.Panel = panel;
            view.Hint = hint;
            view.Dose = dose;
            view.Result = result;
            controls.SetActive(false);
            panel.SetActive(false);
            EditorUtility.SetDirty(view);
            return view;
        }

        /// <summary>An invisible Control click target (a drop slot) with a box collider.</summary>
        private static void ControlHit(string name, Transform parent, Vector3 localPos, Vector2 size, ControlId control)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var col = go.AddComponent<BoxCollider>();
            col.size = new Vector3(size.x, size.y, 0.2f);
            var target = go.AddComponent<ClickTarget>();
            target.Kind = ClickTargetKind.Control;
            target.Control = control;
        }

        /// <summary>World bounds of a box collider from its own transform (no physics sync needed in edit mode).</summary>
        private static Bounds WorldBox(BoxCollider box)
        {
            var t = box.transform;
            var half = box.size / 2f;
            var bounds = new Bounds(t.TransformPoint(box.center), Vector3.zero);
            for (var i = 0; i < 8; i++)
                bounds.Encapsulate(t.TransformPoint(box.center + new Vector3(
                    (i & 1) == 0 ? -half.x : half.x, (i & 2) == 0 ? -half.y : half.y, (i & 4) == 0 ? -half.z : half.z)));
            return bounds;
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
