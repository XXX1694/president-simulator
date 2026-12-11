using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace PresidentSimulator.Editor
{
    public static class BuildScript
    {
        private const string OutputRoot = "Build";
        private const string ProductFolder = "President Simulator";

        [MenuItem("President Simulator/Build/macOS")]
        public static void BuildMacOS() => Build(BuildTarget.StandaloneOSX, Path.Combine(OutputRoot, "macOS", ProductFolder + ".app"));

        [MenuItem("President Simulator/Build/Windows")]
        public static void BuildWindows() => Build(BuildTarget.StandaloneWindows64, Path.Combine(OutputRoot, "Windows", ProductFolder, ProductFolder + ".exe"));

        public static void BuildMacOSBatch() => ExitWith(Build(BuildTarget.StandaloneOSX, Path.Combine(OutputRoot, "macOS", ProductFolder + ".app")));

        public static void BuildWindowsBatch() => ExitWith(Build(BuildTarget.StandaloneWindows64, Path.Combine(OutputRoot, "Windows", ProductFolder, ProductFolder + ".exe")));

        private static bool Build(BuildTarget target, string path)
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, target))
            {
                Debug.LogError($"BUILD_FAILED {target}: build support module is not installed");
                return false;
            }

            var options = new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
                locationPathName = path,
                target = target,
                targetGroup = BuildTargetGroup.Standalone,
                options = BuildOptions.None
            };

            var report = BuildPipeline.BuildPlayer(options);
            var summary = report.summary;
            var megabytes = summary.totalSize / (1024f * 1024f);
            if (summary.result != BuildResult.Succeeded)
            {
                Debug.LogError($"BUILD_FAILED {target}: {summary.result}, errors {summary.totalErrors}");
                return false;
            }

            Debug.Log($"BUILD_OK {target} {path} {megabytes:F1} MB in {summary.totalTime.TotalSeconds:F0} s");
            return true;
        }

        private static void ExitWith(bool succeeded) => EditorApplication.Exit(succeeded ? 0 : 1);
    }
}
