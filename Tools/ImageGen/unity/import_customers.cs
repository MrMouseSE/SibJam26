// unity command script eval --file Tools/ImageGen/unity/import_customers.cs --result-only
// Import settings for queue customers (waist-up figures on transparency, sliced from a sheet by
// Tools/ImageGen/compose/slice_sheet.py), main variant and Alternative/.
// Sprites: pivot at the bottom center = the waist line hidden by the counter.
// Normals/*_Normal.png (Tools/ImageGen/compose/normals.py): Normal map textures, attached to their sprite as the
// _NormalMap secondary texture — the name URP 2D lit sprite shaders read.
using UnityEngine;
using UnityEditor;
using System.Linq;

const string Root = "Assets/Content/Textures/Sprites/Customers";
AssetDatabase.Refresh();
var paths = AssetDatabase.FindAssets("t:Texture2D", new[] { Root }).Select(AssetDatabase.GUIDToAssetPath).ToList();
var normals = paths.Where(p => p.EndsWith("_Normal.png")).ToList();
var sprites = paths.Except(normals).ToList();

foreach (var path in normals)
{
    var importer = (TextureImporter)AssetImporter.GetAtPath(path);
    importer.textureType = TextureImporterType.NormalMap;
    importer.mipmapEnabled = false;
    importer.wrapMode = TextureWrapMode.Clamp;
    importer.maxTextureSize = 1024;
    importer.textureCompression = TextureImporterCompression.CompressedHQ;
    importer.SaveAndReimport();
}

var report = new System.Collections.Generic.List<string>();
foreach (var path in sprites)
{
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
    var dir = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
    var normalPath = $"{dir}/Normals/{System.IO.Path.GetFileNameWithoutExtension(path)}_Normal.png";
    var normal = AssetDatabase.LoadAssetAtPath<Texture2D>(normalPath);
    importer.secondarySpriteTextures = normal == null
        ? new SecondarySpriteTexture[0]
        : new[] { new SecondarySpriteTexture { name = "_NormalMap", texture = normal } };
    importer.SaveAndReimport();
    var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
    report.Add($"{System.IO.Path.GetFileName(path)} {sprite.texture.width}x{sprite.texture.height} normal {(normal != null ? "yes" : "MISSING")}");
}
return $"{normals.Count} normal maps; " + string.Join("; ", report.OrderBy(s => s));
