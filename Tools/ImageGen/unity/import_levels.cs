// unity command script eval --file Tools/ImageGen/unity/import_levels.cs --result-only
// Sprite import settings for game level backgrounds (coffee shop halls, see Docs/Levels.md).
using UnityEngine;
using UnityEditor;
using System.Linq;

const string Root = "Assets/Content/Textures/Sprites/Levels";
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
    importer.wrapMode = TextureWrapMode.Clamp;
    importer.maxTextureSize = 4096;
    importer.textureCompression = TextureImporterCompression.CompressedHQ;
    var settings = new TextureImporterSettings();
    importer.ReadTextureSettings(settings);
    settings.spriteMeshType = SpriteMeshType.FullRect;
    importer.SetTextureSettings(settings);
    importer.SaveAndReimport();
    var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
    report.Add($"{System.IO.Path.GetFileName(path)} {sprite.texture.width}x{sprite.texture.height}");
}
return string.Join("; ", report.OrderBy(s => s));
