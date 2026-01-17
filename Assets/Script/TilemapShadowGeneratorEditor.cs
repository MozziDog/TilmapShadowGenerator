using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(TilemapShadowGenerator))]
class TilemapShadowGeneratorEditor : Editor { 
    public override void OnInspectorGUI() {
        base.OnInspectorGUI();
        
        var script = target as TilemapShadowGenerator;
        GUILayout.Space(10);
        if (GUILayout.Button("Run", GUILayout.Height(30)))
        {
            script?.BakeAndPlaceTileShadow();
        }
    }
}

