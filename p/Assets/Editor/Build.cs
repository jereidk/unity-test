using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class Build {
    public static void Run() {
        var rd = ScriptableObject.CreateInstance<Renderer2DData>();
        AssetDatabase.CreateAsset(rd, "Assets/r2d.asset");
        var urp = UniversalRenderPipelineAsset.Create(rd);
        AssetDatabase.CreateAsset(urp, "Assets/urp.asset");
        GraphicsSettings.defaultRenderPipeline = urp;
        QualitySettings.renderPipeline = urp;

        var assets = new List<string>();
        Add(assets, "a", "Universal Render Pipeline/2D/Sprite-Lit-Default");
        Add(assets, "b", "Universal Render Pipeline/Particles/Unlit",
            "_COLORCOLOR_ON", "_EMISSION", "_SURFACE_TYPE_TRANSPARENT");
        var want=new HashSet<string>(File.ReadAllLines("lista.txt"));
        foreach(var g in AssetDatabase.FindAssets("t:Shader")){var q=AssetDatabase.GUIDToAssetPath(g);var sh=AssetDatabase.LoadAssetAtPath<Shader>(q);if(sh!=null&&want.Remove(sh.name)&&!assets.Contains(q))assets.Add(q);}
        foreach(var w in want)Debug.LogWarning("Sin shader: "+w);
        AssetDatabase.SaveAssets();

        Directory.CreateDirectory("Out");
        var b = new AssetBundleBuild { assetBundleName = "shaders", assetNames = assets.ToArray() };
        var r = BuildPipeline.BuildAssetBundles("Out", new[] { b },
            BuildAssetBundleOptions.ForceRebuildAssetBundle, BuildTarget.Android);
        if (r == null) throw new System.Exception("Fallo el bundle");
    }

    static void Add(List<string> list, string id, string name, params string[] keys) {
        var s = Shader.Find(name);
        if (s == null) throw new System.Exception("No existe: " + name);
        var m = new Material(s);
        foreach (var k in keys) m.EnableKeyword(k);
        var path = "Assets/" + id + ".mat";
        AssetDatabase.CreateAsset(m, path);
        list.Add(AssetDatabase.GetAssetPath(s));
        list.Add(path);
    }
}
