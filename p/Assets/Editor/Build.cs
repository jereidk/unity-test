using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class Build {
    public static void Run() {
        string[] names = {
            "Universal Render Pipeline/2D/Sprite-Lit-Default",
            "Universal Render Pipeline/Particles/Unlit"
        };
        var paths = names.Select(n => {
            var s = Shader.Find(n);
            if (s == null) throw new System.Exception("No existe: " + n);
            return AssetDatabase.GetAssetPath(s);
        }).ToArray();
        Directory.CreateDirectory("Out");
        var b = new AssetBundleBuild { assetBundleName = "shaders", assetNames = paths };
        var r = BuildPipeline.BuildAssetBundles("Out", new[] { b },
            BuildAssetBundleOptions.None, BuildTarget.Android);
        if (r == null) throw new System.Exception("Fallo el bundle");
    }
}
