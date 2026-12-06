// unity command script eval --file Tools/ImageGen/unity/import_customers.cs --result-only
// Sprite import settings for queue customers (waist-up figures on transparency, sliced from a sheet by
// Tools/ImageGen/compose/slice_sheet.py). Pivot at the bottom center = the waist line hidden by the counter.
using UnityEngine;
using UnityEditor;
using System.Linq;

const string Root = "Assets/Content/Textures/Sprites/Customers";
AssetDatabase.Refresh();
var report = new System.Collections.Generic.List<string>();
foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Root }))
{
    var path = AssetDatabase.GUIDToAssetPath(guid);
    var importer = (TextureImporter)AssetImporter.GetAtPath(path);
    importer.textureType = TextureImporterType.Sprite;
    importer.spriteImportMode = SpriteImportMode.Single;
    importer.spritePixelsPerUnit = 100;
    importer.mipmapEnabled = false;
    importer.alphaIsTransparency = true;
    importer.wrapMode = TextureWrapMode.Clamp;
    importer.maxTextureSize = 1024;
    importer.textureCompression = TextureImporterCompression.CompressedHQ;
    var settings = new TextureImporterSettings();
    importer.ReadTextureSettings(settings);
    settings.spriteAlignment = (int)SpriteAlignment.BottomCenter;
    settings.spritePivot = new Vector2(0.5f, 0f);
    settings.spriteMeshType = SpriteMeshType.Tight;
    importer.SetTextureSettings(settings);
    importer.SaveAndReimport();
    var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
    report.Add($"{System.IO.Path.GetFileName(path)} {sprite.texture.width}x{sprite.texture.height} pivot {sprite.pivot}");
}
return string.Join("; ", report.OrderBy(s => s));
