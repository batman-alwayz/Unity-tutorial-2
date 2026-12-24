using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class Stage2SceneSetup
{
    [MenuItem("Stage 2/Apply scene colors")]
    public static void ApplyColors()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Materials"))
            AssetDatabase.CreateFolder("Assets", "Materials");

        var scene = EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        Apply(GameObject.Find("Player"), MaterialFor("Player Blue", "#268CFF"));
        Apply(GameObject.Find("Plane"), MaterialFor("Arena Slate", "#34465D"));
        Apply(GameObject.Find("PushalbleBlock"), MaterialFor("Block Teal", "#23B8A5"));
        Apply(GameObject.Find("TriggerZone"), MaterialFor("Danger Red", "#F23E48"));

        var coin = PrefabUtility.LoadPrefabContents("Assets/Prefabs/Coin.prefab");
        try
        {
            Apply(coin, MaterialFor("Coin Gold", "#FFC52E"));
            PrefabUtility.SaveAsPrefabAsset(coin, "Assets/Prefabs/Coin.prefab");
        }
        finally { PrefabUtility.UnloadPrefabContents(coin); }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
    }

    private static Material MaterialFor(string name, string hex)
    {
        string path = "Assets/Materials/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) throw new Exception("Universal Render Pipeline Lit shader not found");
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }
        if (!ColorUtility.TryParseHtmlString(hex, out var color)) throw new Exception("Invalid color");
        material.SetColor("_BaseColor", color);
        material.SetFloat("_Smoothness", 0.35f);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static void Apply(GameObject obj, Material material)
    {
        if (obj == null) throw new Exception("Scene object was not found");
        var renderer = obj.GetComponentInChildren<Renderer>();
        if (renderer == null) throw new Exception("Renderer missing on " + obj.name);
        renderer.sharedMaterial = material;
        EditorUtility.SetDirty(renderer);
    }
}
