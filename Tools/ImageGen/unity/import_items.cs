// unity command script eval --file Tools/ImageGen/unity/import_items.cs --result-only --timeout 600
// Import settings for counter items (Docs/Items.md).
// Items/<Group>/<Name>.png: sprites cut by compose/cutout.py and compose/slice_sheet.py. The pivot is where the
// game attaches or rotates the sprite: bottom center by default (stands on the counter), special pivots below.
// <dir>/Normals/<Name>_Normal.png (compose/normals.py): Normal map textures, attached to their sprite as the
// _NormalMap secondary texture, like the customers and levels.
using UnityEngine;
using UnityEditor;
using System.Linq;
using System.Collections.Generic;

const string ItemsRoot = "Assets/Content/Textures/Sprites/Items";

// pivot in sprite fractions (0,0 = bottom left), read from the sprites
var pivots = new Dictionary<string, Vector2>
{
    { "Machine_Lever", new Vector2(0.17f, 0.05f) },      // the pivot ring at the bottom end
    { "SteamWand", new Vector2(0.90f, 0.95f) },          // the valve joint at the top right
    { "Gauge_Dial", new Vector2(0.5f, 0.5f) },
    { "Gauge_Needle", new Vector2(0.5f, 0.06f) },        // the hub
    { "Thermometer_Dial", new Vector2(0.5f, 0.62f) },    // the dial center, the probe below
    { "Thermometer_Needle", new Vector2(0.5f, 0.06f) },
    { "Stream_Drip", new Vector2(0.5f, 1f) },            // streams hang from the spout
    { "Stream_Good", new Vector2(0.5f, 1f) },
    { "Stream_Blond", new Vector2(0.5f, 1f) },
    { "Grinder_Dial", new Vector2(0.5f, 0.5f) },         // turns around its center
    { "Grinder_Button_Up", new Vector2(0.5f, 0.5f) },
    { "Grinder_Button_Down", new Vector2(0.5f, 0.5f) },
    { "Portafilter_Locked", new Vector2(0.5f, 1f) },     // hangs under the group head
    { "Origin_1", new Vector2(0.5f, 0.5f) },              // stuck onto a jar by its center
    { "Origin_2", new Vector2(0.5f, 0.5f) },              // stuck onto a jar by its center
    { "Origin_3", new Vector2(0.5f, 0.5f) },              // stuck onto a jar by its center
    { "Origin_4", new Vector2(0.5f, 0.5f) },              // stuck onto a jar by its center
    { "Origin_5", new Vector2(0.5f, 0.5f) },              // stuck onto a jar by its center
    { "Origin_6", new Vector2(0.5f, 0.5f) },              // stuck onto a jar by its center
    { "FreshnessTag", new Vector2(0.5f, 0.5f) },
    { "Coin", new Vector2(0.5f, 0.5f) },                  // flies to the wallet, spins around its center
    { "Ticket_Blank", new Vector2(0.5f, 1f) },            // hangs from its clip on the order rail
    { "Ticket_Clip", new Vector2(0.5f, 1f) },
    { "Receipt_Top", new Vector2(0.5f, 0f) },             // the strip grows down: top piece above the join,
    { "Receipt_Middle", new Vector2(0.5f, 1f) },          // middle tiles and the bottom hang below it
    { "Receipt_Bottom", new Vector2(0.5f, 1f) },
    { "GuestCard_L1", new Vector2(0.5f, 0.5f) },
    { "GuestCard_L2", new Vector2(0.5f, 0.5f) },
    { "GuestCard_L3", new Vector2(0.5f, 0.5f) },
    { "Stamp_Mark", new Vector2(0.5f, 0.5f) },            // pressed into a circle on the card
    { "LevelSeal", new Vector2(0.5f, 0.5f) },
    { "InviteCoupon", new Vector2(0.5f, 0.5f) },
    { "PriceTag", new Vector2(0.5f, 0.5f) },
    { "Chalk", new Vector2(0.5f, 0.5f) },                 // picked up and dragged by its middle
    { "OrderRail", new Vector2(0.5f, 0.5f) },             // hangs on the wall over the counter
};

// tiled and sliced sprites (SpriteRenderer draw mode Tiled / Sliced) need a full rect mesh
var fullRect = new HashSet<string> { "Receipt_Middle", "OrderRail" };
// sliced sprites (draw mode Sliced): border L, B, R, T in px; the rail stretches between the counter posts
var borders = new Dictionary<string, Vector4> { { "OrderRail", new Vector4(190, 0, 190, 0) } };
// sprites larger than the usual 2048 limit: the counter spans the scene (~5800 px at the item scale)
var maxSize = new Dictionary<string, int> { { "Counter", 8192 } };

AssetDatabase.Refresh();
var report = new List<string>();
int normalCount = 0;

void ImportNormal(string path)
{
    var importer = (TextureImporter)AssetImporter.GetAtPath(path);
    importer.textureType = TextureImporterType.NormalMap;
    importer.mipmapEnabled = false;
    importer.wrapMode = TextureWrapMode.Clamp;
    importer.maxTextureSize = 1024;
    importer.textureCompression = TextureImporterCompression.CompressedHQ;
    importer.SaveAndReimport();
    normalCount++;
}

void ImportSprite(string path, Vector2 pivot)
{
    var importer = (TextureImporter)AssetImporter.GetAtPath(path);
    var dir = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
    var name = System.IO.Path.GetFileNameWithoutExtension(path);
    importer.textureType = TextureImporterType.Sprite;
    importer.spriteImportMode = SpriteImportMode.Single;
    importer.spritePixelsPerUnit = 100;
    importer.mipmapEnabled = false;
    importer.alphaIsTransparency = true;
    importer.wrapMode = TextureWrapMode.Clamp;
    importer.maxTextureSize = maxSize.TryGetValue(name, out var size) ? size : 2048;
    importer.textureCompression = TextureImporterCompression.CompressedHQ;
    var settings = new TextureImporterSettings();
    importer.ReadTextureSettings(settings);
    settings.spriteAlignment = (int)SpriteAlignment.Custom;
    settings.spritePivot = pivot;
    settings.spriteMeshType = fullRect.Contains(name) ? SpriteMeshType.FullRect : SpriteMeshType.Tight;
    settings.spriteBorder = borders.TryGetValue(name, out var border) ? border : Vector4.zero;
    importer.SetTextureSettings(settings);
    var normal = AssetDatabase.LoadAssetAtPath<Texture2D>($"{dir}/Normals/{name}_Normal.png");
    importer.secondarySpriteTextures = normal == null
        ? new SecondarySpriteTexture[0]
        : new[] { new SecondarySpriteTexture { name = "_NormalMap", texture = normal } };
    importer.SaveAndReimport();
    var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
    report.Add($"{name} {sprite.texture.width}x{sprite.texture.height} pivot {pivot.x:0.##},{pivot.y:0.##} normal {(normal != null ? "yes" : "MISSING")}");
}

foreach (var path in AssetDatabase.FindAssets("t:Texture2D", new[] { ItemsRoot }).Select(AssetDatabase.GUIDToAssetPath)
             .Where(p => p.EndsWith("_Normal.png")))
    ImportNormal(path);

foreach (var path in AssetDatabase.FindAssets("t:Texture2D", new[] { ItemsRoot }).Select(AssetDatabase.GUIDToAssetPath)
             .Where(p => !p.EndsWith("_Normal.png")))
{
    var name = System.IO.Path.GetFileNameWithoutExtension(path);
    ImportSprite(path, pivots.TryGetValue(name, out var pivot) ? pivot : new Vector2(0.5f, 0f));
}

return $"{normalCount} normal maps; " + string.Join("; ", report.OrderBy(s => s));
