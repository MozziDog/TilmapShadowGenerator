using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(TilemapShadowPlacer))]
class TilemapShadowPlacerEditor : Editor { 
    public override void OnInspectorGUI() {
        base.OnInspectorGUI();
        
        var script = target as TilemapShadowPlacer;
        GUILayout.Space(10);
        if (GUILayout.Button("Place shadow in scene", GUILayout.Height(30)))
        {
            script?.PlaceShadowSprite();
        }
    }
}

