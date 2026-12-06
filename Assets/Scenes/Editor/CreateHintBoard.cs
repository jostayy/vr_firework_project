#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEngine;

// Editor helper: Tools > Create Hint Board
// Builds a wooden sign (Sign_Board model + material + TextMeshPro text) in front of the Scene view camera.
// Put this file in a folder called "Editor" (Assets/Editor/CreateHintBoard.cs).
public static class CreateHintBoard
{
    [MenuItem("Tools/Create Hint Board")]
    static void Create()
    {
        string[] models = AssetDatabase.FindAssets("Sign_Board t:Model");
        if (models.Length == 0)
        {
            EditorUtility.DisplayDialog("Hint board", "Sign_Board.obj was not found in the project. Import the model first.", "OK");
            return;
        }
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(models[0]));

        Material mat = GetOrCreateMaterial();
        if (mat == null) return;

        var board = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        board.name = "HintBoard";
        foreach (var r in board.GetComponentsInChildren<Renderer>())
            r.sharedMaterial = mat;

        // text on the front panel (front faces -Z)
        var textGo = new GameObject("HintText");
        textGo.transform.SetParent(board.transform, false);
        textGo.transform.localPosition = new Vector3(0f, 1.25f, -0.125f);
        textGo.transform.localRotation = Quaternion.identity;
        var tmp = textGo.AddComponent<TextMeshPro>();
        tmp.text = "Hint";
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(1f, 0.92f, 0.78f);
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = 0.2f;
        tmp.fontSizeMax = 1f;
        tmp.rectTransform.sizeDelta = new Vector2(1.0f, 0.45f);

        // place it in front of the Scene view camera, front side towards the viewer
        var sv = SceneView.lastActiveSceneView;
        if (sv != null)
        {
            board.transform.position = sv.pivot;
            Vector3 f = sv.camera.transform.forward;
            f.y = 0f;
            if (f.sqrMagnitude > 0.001f) board.transform.rotation = Quaternion.LookRotation(f.normalized);
        }

        Undo.RegisterCreatedObjectUndo(board, "Create hint board");
        Selection.activeGameObject = board;
        Debug.Log("Hint board created. Move it where you want it, then assign the board as Root and HintText as Text in HintManager.");
    }

    static Material GetOrCreateMaterial()
    {
        string[] mats = AssetDatabase.FindAssets("Sign_Material t:Material");
        if (mats.Length > 0)
            return AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(mats[0]));

        string[] albedos = AssetDatabase.FindAssets("Sign_Atlas_albedo t:Texture2D");
        string[] normals = AssetDatabase.FindAssets("Sign_Atlas_normal t:Texture2D");
        if (albedos.Length == 0 || normals.Length == 0)
        {
            EditorUtility.DisplayDialog("Hint board", "Sign_Atlas_albedo.png and Sign_Atlas_normal.png were not found in the project.", "OK");
            return null;
        }

        string albedoPath = AssetDatabase.GUIDToAssetPath(albedos[0]);
        string normalPath = AssetDatabase.GUIDToAssetPath(normals[0]);

        var importer = AssetImporter.GetAtPath(normalPath) as TextureImporter;
        if (importer != null && importer.textureType != TextureImporterType.NormalMap)
        {
            importer.textureType = TextureImporterType.NormalMap;
            importer.SaveAndReimport();
        }

        var albedo = AssetDatabase.LoadAssetAtPath<Texture2D>(albedoPath);
        var normal = AssetDatabase.LoadAssetAtPath<Texture2D>(normalPath);

        var mat = new Material(Shader.Find("Standard"));
        mat.mainTexture = albedo;
        mat.SetTexture("_BumpMap", normal);
        mat.EnableKeyword("_NORMALMAP");
        mat.SetFloat("_Metallic", 0f);
        mat.SetFloat("_Glossiness", 0f);

        string folder = System.IO.Path.GetDirectoryName(albedoPath).Replace('\\', '/');
        AssetDatabase.CreateAsset(mat, folder + "/Sign_Material.mat");
        AssetDatabase.SaveAssets();
        return mat;
    }
}
#endif