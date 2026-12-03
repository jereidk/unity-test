using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;

public static class APK {
    public static void Run() {
        var t = NamedBuildTarget.Android;
        PlayerSettings.SetApplicationIdentifier(t, "com.sigma.agrss");
        PlayerSettings.SetScriptingBackend(t, ScriptingImplementation.Mono2x);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7;
        PlayerSettings.SetManagedStrippingLevel(t, ManagedStrippingLevel.Disabled);
        PlayerSettings.stripEngineCode = false;
        var s = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects);
        EditorSceneManager.SaveScene(s, "Assets/vacia.unity");
        var r = BuildPipeline.BuildPlayer(new[] { "Assets/vacia.unity" }, "base.apk",
            BuildTarget.Android, BuildOptions.None);
        if (r.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new System.Exception("Fallo el APK");
    }
}
