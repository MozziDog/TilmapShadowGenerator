using UnityEditor;
using UnityEngine;

public class TilemapShadowPlacer : MonoBehaviour
{
#if UNITY_EDITOR
    public TilemapShadowGenerator shadowGenerator;
    public Color shadowColor;
    public string sortingLayerName;
    public int orderInLayer;

    public string filePath;

    public void PlaceShadowSprite()
    {
        // 스프라이트 가져오기 및 설정 조정
        filePath = shadowGenerator.FilePath;
        Sprite shadowSprite = (Sprite)AssetDatabase.LoadAssetAtPath(filePath, typeof(Sprite));

        // 새 오브젝트를 생성하고 위치 조정
        GameObject go = new GameObject();
        go.name = "TileShadow";
        
        Vector3 shadowPosition = shadowGenerator.Bounds.center;
        shadowPosition.z = 0;
        go.transform.position = shadowPosition;

        // 렌더러 부착하고 스프라이트 설정
        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = shadowSprite;

        // 기타 옵션 설정
        renderer.color = shadowColor;
        renderer.sortingLayerID = SortingLayer.NameToID(sortingLayerName);
        renderer.sortingOrder = orderInLayer;

        Debug.Log($"Added TilemapShadow to scene: {go.name}");
    }
#endif
}
