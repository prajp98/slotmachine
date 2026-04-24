#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.Build.Reporting;

namespace SlotMachineGame.Editor
{
    public static class WebGLBuild
    {
        private const string BuildPath = "Build/WebGL";
        private static readonly string[] Scenes = { "Assets/Scenes/Main.unity" };

        [MenuItem("Slot Machine/Build WebGL")]
        public static void BuildWebGL()
        {
            PlayerSettings.companyName = "Slot Machine Assignment";
            PlayerSettings.productName = "Lucky Reel Slot";
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = Scenes,
                locationPathName = BuildPath,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new InvalidOperationException("WebGL build failed: " + report.summary.result);
            }
        }
    }
}
#endif
