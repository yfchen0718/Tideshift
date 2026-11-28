using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

// Unity's persistent filesystem needs automatic IndexedDB synchronization on Web.
public sealed class WebSaveSyncPostprocessor : IPostprocessBuildWithReport
{
    public int callbackOrder => 100;

    public void OnPostprocessBuild(BuildReport report)
    {
        if (report.summary.platform == BuildTarget.WebGL)
            Apply(report.summary.outputPath);
    }

    public static void Apply(string outputDirectory)
    {
        string path = Path.Combine(outputDirectory, "index.html");
        string html = File.ReadAllText(path);
        if (System.Text.RegularExpressions.Regex.IsMatch(html,
            @"^\s*autoSyncPersistentDataPath\s*:\s*true\s*,?\s*$",
            System.Text.RegularExpressions.RegexOptions.Multiline)) return;
        const string marker = "var config = {";
        if (!html.Contains(marker))
            throw new BuildFailedException("Web save sync: Unity template config was not found in " + path);
        html = html.Replace(marker, marker + "\n        autoSyncPersistentDataPath: true,");
        File.WriteAllText(path, html);
    }
}
