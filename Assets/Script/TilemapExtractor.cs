using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TilemapExtractor
{
    private DateTime _startTime;
    private BoundsInt _bounds;
    
    public BoundsInt Bounds => _bounds;

    public Texture2D ExtractTextureFromTilemap(List<Tilemap> tilemaps, int pixelPerTile, 
        bool marginU, bool marginD, bool marginL, bool marginR)
    {
        _startTime = DateTime.Now;

        var texture = GenerateTexture2DFromTilemap(tilemaps, pixelPerTile, marginU, marginD, marginL, marginR);
        
        Debug.Log($"Tilemap Extracted ({(DateTime.Now - _startTime).TotalMilliseconds} ms)");
        return texture;
    }

    private Texture2D GenerateTexture2DFromTilemap(List<Tilemap> tilemaps, int pixelPerTile,
                bool marginU, bool marginD, bool marginL, bool marginR)
    {
        // 작업 수행 전 타일맵 바운드 축소
        foreach(var t in tilemaps)
            t.CompressBounds();

        // // TilemapManager의 TileData dictionary 갱신
        // if (refreshTileDataInTilemapManager)
        //     tilemapManager.InitTileData();

        // 타일맵 바운드 가져오기
        int xMin = tilemaps.Min((t) => { return t.cellBounds.xMin; });
        int yMin = tilemaps.Min((t) => { return t.cellBounds.yMin; });
        int xMax = tilemaps.Max((t) => { return t.cellBounds.xMax; });
        int yMax = tilemaps.Max((t) => { return t.cellBounds.yMax; });

        if (marginU) yMax++;
        if (marginD) yMin--;
        if (marginL) xMin--;
        if (marginR) xMax++;

        _bounds = new BoundsInt(xMin, yMin, 0, xMax - xMin, yMax - yMin, 1);
        int width = (xMax - xMin) * pixelPerTile;
        int height = (yMax - yMin) * pixelPerTile;

        // 타일맵을 텍스쳐화
        Texture2D texture = new Texture2D(width, height);
        for (int i = 0; i < width; i++)
            for (int j = 0; j < height; j++)
                texture.SetPixel(i, j, Color.clear);
        
        foreach (var tilemap in tilemaps)
        {
            for (int y = Bounds.yMin; y < Bounds.yMax; y++)
            {
                for (int x = Bounds.xMin; x < Bounds.xMax; x++)
                {
                    Vector3Int cellPosition = new Vector3Int(x, y, 0);

                    TileBase tile = tilemap.GetTile(cellPosition);
                    if (tile == null) continue;

                    // TileData tileData = tilemapManager.GetTileData(tile);
                    // if (!tileData.isCastShadow) continue;

                    for (int ty = 0; ty < pixelPerTile; ty++)
                    {
                        for (int tx = 0; tx < pixelPerTile; tx++)
                        {
                            int pixelX = (x - Bounds.xMin) * pixelPerTile + tx;
                            int pixelY = (y - Bounds.yMin) * pixelPerTile + ty;
                            texture.SetPixel(pixelX, pixelY, Color.white);
                        }
                    }
                }
            }
        }

        texture.Apply();
        return texture;
    }
}
