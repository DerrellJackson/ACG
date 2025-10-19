using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

#if UNITY_EDITOR
using UnityEditor;
#endif

[DefaultExecutionOrder(-100)]
public class Map : MonoBehaviour
{
    [field: SerializeField] public Vector2Int Region { get; private set; }
    [SerializeField] LayerMask coastMask;
    [SerializeField] float waterLevel;
    [SerializeField] Texture2D coastMap;

    public Vector3 GetRegionCenter => new Vector3(Region.x / 2, 0, Region.y / 2);    

    public static Map Instance { get; private set; }

    void OnEnable()
    {
        Instance = this;
    }

    void OnDisable()
    {
        if (Instance == this) Instance = null;
    }

    #if UNITY_EDITOR
    public void BakeCoastMap(int resolution)
    {
        string path = default;
        if (coastMap == null)
        {
            path = EditorUtility.SaveFilePanelInProject("Save Texture", "coast", "png", "Where does this text show up?");
            if (path == null) return;
        }

        Debug.Log("Baking coast map...");

        Color[] cols = new Color[Region.x * Region.y];

        Collider[] results = new Collider[1];
        float step = 1f / resolution;
        Vector3 halfExtents = new(step / 2, 0.1f, step / 2);

        Vector3 c = default;
        for (int y = 0; y < Region.y; y++)
        {
            for (int x = 0; x < Region.x; x++)
            {
                float sum = 0;
                for (float v = step / 2; v < 1; v += step)
                {
                    for (float u = step / 2; u < 1; u += step)
                    {
                        c.Set(x + u, waterLevel, y + v);
                        if (Physics.OverlapBoxNonAlloc(c, halfExtents, results, Quaternion.identity, coastMask) > 0) sum++;
                    }
                }
                sum *= step;
                int index = y * Region.x + x;

                cols[index] = new Color(sum, sum, sum);
            }
        }

        Texture2D tx = new(Region.x, Region.y);

        tx.SetPixels(cols);
        tx.Apply();
        if (coastMap == null)
        {
            
            File.WriteAllBytes(path, ImageConversion.EncodeToPNG(tx));
            AssetDatabase.ImportAsset(path);

            TextureImporter textureImporter = AssetImporter.GetAtPath(path) as TextureImporter;
            textureImporter.textureCompression = TextureImporterCompression.Uncompressed;
            TextureImporterSettings settings = new ()
            {
                filterMode = FilterMode.Bilinear,
                alphaSource = TextureImporterAlphaSource.None,
                mipmapEnabled = false,
                wrapMode = TextureWrapMode.Clamp
            };
            textureImporter.SetTextureSettings(settings);
        }
        else
        {
            path = AssetDatabase.GetAssetPath(coastMap);
            File.WriteAllBytes(path, ImageConversion.EncodeToPNG(tx));
            AssetDatabase.ImportAsset(path);
        }
        AssetDatabase.SaveAssets();
        Debug.Log("Done.");
    }

    void OnDrawGizmosSelected()
    {
        // visualizes the map region, which is important for properly rendering the ocean
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(GetRegionCenter, new Vector3(Region.x, waterLevel * 2, Region.y));
    }
#endif
}

#if UNITY_EDITOR
[CustomEditor(typeof(Map))]
public class MapEditor : Editor
{
    int resolution = 1;

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        EditorGUILayout.Separator();
        resolution = EditorGUILayout.IntField("Bake Resolution", resolution);
        if (GUILayout.Button("Bake Coast Map"))
        {
            ((Map)target).BakeCoastMap(resolution);
        }
    }
}
#endif