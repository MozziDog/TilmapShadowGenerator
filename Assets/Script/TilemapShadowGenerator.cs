using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

#if UNITY_EDITOR
public class TilemapShadowGenerator : MonoBehaviour
{
    [Header("Input")]
    public List<Tilemap> Tilemaps;
    public int PixelPerTile = 16;
    [Space(10)]
    public ComputeShader MinFilterShader;   // 축소 필터
    public int MinFilterIterations = 10;    // 축소 반복 적용 횟수
    [Space(10)]
    public ComputeShader BlurShader;        // 블러 필터
    public int BlurRadius = 10;             // 블러 반경
    public int BlurIterations = 10;         // 블러 반복 적용 횟수
    
    [Header("Add margin to smooth the bounaries of shadow")]
    public bool MarginOnTop = false;
    public bool MarginOnBottom = false;
    public bool MarginOnLeft = false;
    public bool MarginOnRight = false;

    [Header("Output")]
    public string FilePath = "Assets/TilemapSprite/TilemapShadow.png";
    [HideInInspector] public BoundsInt Bounds;

    public void BakeAndPlaceTileShadow()
    {
        StartCoroutine(BakeAndPlaceTileShadowInternal());
    }

    IEnumerator BakeAndPlaceTileShadowInternal()
    {
        var extractor = new TilemapExtractor();
        var inputTexture = extractor.ExtractTextureFromTilemap(
            Tilemaps, PixelPerTile, MarginOnTop, MarginOnBottom, MarginOnLeft, MarginOnRight);
        Bounds = extractor.Bounds;
        yield return null;
        
        var imageProcessor = new TileShadowImageProcessor();
        imageProcessor.SetMinFilterShader(MinFilterShader);
        imageProcessor.SetBlurShader(BlurShader, BlurRadius);
        var outputTexture = imageProcessor.GenerateShadowImage(inputTexture, MinFilterIterations, BlurIterations);
        yield return null;
        
        // 결과 텍스처를 저장
        SaveRenderTextureAsPNG(outputTexture, FilePath);
    }
    
    private void SaveRenderTextureAsPNG(RenderTexture rt, string path)
    {
        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false);
        tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
        tex.Apply();
        RenderTexture.active = null;
        byte[] bytes = tex.EncodeToPNG();

        // 저장 폴더 없으면 생성
        var folderPath = Path.GetDirectoryName(path);
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }
        File.WriteAllBytes(path, bytes);

        AssetDatabase.ImportAsset(path);
        AssetImporter tempImporter = AssetImporter.GetAtPath(path);
        TextureImporter importer = (TextureImporter)tempImporter;
        importer.isReadable = true;
        importer.textureType = TextureImporterType.Sprite;
        importer.spritePixelsPerUnit = PixelPerTile;
        importer.maxTextureSize = 16384;
        // PPU 설정을 위해 강제 재임포트 수행
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
    }
}
#endif