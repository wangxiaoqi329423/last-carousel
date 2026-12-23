using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class ParkBuild
{
    // Build the authored scene. Recreating it here would discard inspector-assigned content.
    public static void Run()
    {
        const string scene = "Assets/Starfall.unity";
        if (!File.Exists(scene))
            throw new FileNotFoundException(scene);
        ModelCatalogEditor.EnsureCatalog();
        AssetDatabase.SaveAssets();
        var report = BuildPipeline.BuildPlayer(new[] { scene }, "Play/LastCarousel.exe", BuildTarget.StandaloneWindows64, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception("Player build failed");
        Debug.Log("STARFALL_BUILD_OK");
    }
}
