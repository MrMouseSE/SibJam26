// unity command script eval --file Tools/ImageGen/unity/import_levels.cs --result-only
// Import settings for game level backgrounds (coffee shop halls, see Docs/Levels.md).
// Normals/<Level>_Normal.png (half resolution, Tools/ImageGen/compose/bg_normals.py): Normal map textures, attached to
// their level sprite as the _NormalMap secondary texture, so the hall reacts to lights like the customers do.
using UnityEngine;
using UnityEditor;
using System.Linq;

const string Root = "Assets/Content/Textures/Sprites/Levels";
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
    importer.maxTextureSize = 2048;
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
    importer.wrapMode = TextureWrapMode.Clamp;
    importer.maxTextureSize = 4096;
    importer.textureCompression = TextureImporterCompression.CompressedHQ;
    var settings = new TextureImporterSettings();
    importer.ReadTextureSettings(settings);
    settings.spriteMeshType = SpriteMeshType.FullRect;
    importer.SetTextureSettings(settings);
    var normalPath = $"{Root}/Normals/{System.IO.Path.GetFileNameWithoutExtension(path)}_Normal.png";
    var normal = AssetDatabase.LoadAssetAtPath<Texture2D>(normalPath);
    importer.secondarySpriteTextures = normal == null
        ? new SecondarySpriteTexture[0]
        : new[] { new SecondarySpriteTexture { name = "_NormalMap", texture = normal } };
    importer.SaveAndReimport();
    var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
    report.Add($"{System.IO.Path.GetFileName(path)} {sprite.texture.width}x{sprite.texture.height}{(normal != null ? " +normal" : "")}");
}
return $"{normals.Count} normal maps; " + string.Join("; ", report.OrderBy(s => s));
