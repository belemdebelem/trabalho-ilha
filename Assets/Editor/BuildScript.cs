using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Ilha.EditorTools
{
    /// <summary>
    /// Builds por menu ou linha de comando:
    /// -executeMethod Ilha.EditorTools.BuildScript.BuildLinux
    /// -executeMethod Ilha.EditorTools.BuildScript.BuildWindows
    /// </summary>
    public static class BuildScript
    {
        const string ScenePath = "Assets/Scenes/Ilha.unity";

        [MenuItem("Ilha/Build/Linux")]
        public static void BuildLinux()
        {
            Build(BuildTarget.StandaloneLinux64, "Builds/Linux/IlhaDosCristais.x86_64");
        }

        [MenuItem("Ilha/Build/Windows")]
        public static void BuildWindows()
        {
            Build(BuildTarget.StandaloneWindows64, "Builds/Windows/IlhaDosCristais.exe");
        }

        static void Build(BuildTarget target, string path)
        {
            string directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = path,
                target = target,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                Debug.LogError($"[Ilha] Build {target} falhou: {report.summary.result}");
                if (Application.isBatchMode) EditorApplication.Exit(1);
                return;
            }

            Debug.Log($"[Ilha] Build {target} concluido -> {path}");
            if (Application.isBatchMode) EditorApplication.Exit(0);
        }
    }
}
