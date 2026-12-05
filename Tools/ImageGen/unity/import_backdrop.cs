// unity command script eval --file Tools/ImageGen/unity/import_backdrop.cs --result-only
// Sprite import settings for the animated main-menu backdrop.
using UnityEngine;
using UnityEditor;
using System.Text;

const string Root = "Assets/Content/Textures/Sprites/MainMenu/Backdrop";
AssetDatabase.Refresh();
var sb = new StringBuilder();
int count = 0;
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
    importer.filterMode = FilterMode.Bilinear;
    importer.maxTextureSize = 4096;
    importer.textureCompression = TextureImporterCompression.CompressedHQ;
    var settings = new TextureImporterSettings();
    importer.ReadTextureSettings(settings);
    settings.spriteMeshType = SpriteMeshType.FullRect;
    settings.spriteAlignment = (int)SpriteAlignment.Center;
    importer.SetTextureSettings(settings);
    importer.SaveAndReimport();
    count++;
}
var baseSprite = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/MenuBackdropBase.png");
sb.Append($"imported {count}; base sprite size={baseSprite.bounds.size} tex={baseSprite.texture.width}x{baseSprite.texture.height}");
return sb.ToString();
