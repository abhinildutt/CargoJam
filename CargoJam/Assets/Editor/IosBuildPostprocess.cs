#if UNITY_IOS
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;

namespace CargoJam.EditorTools
{
    /// <summary>
    /// Fixes up Unity's Xcode project so App Store uploads come through without warnings:
    /// <list type="bullet">
    /// <item>Info.plist answers the export-compliance question: the game uses no encryption of its own.</item>
    /// <item>A build step writes a dSYM for the embedded UnityRuntime.framework. Unity links its runtime
    /// statically into UnityFramework (whose dSYM covers that code) and Xcode embeds only a code-free
    /// placeholder that carries the runtime's privacy manifest. App Store Connect still wants a dSYM with
    /// the placeholder's UUID, so the step makes one from the embedded binary.</item>
    /// </list>
    /// </summary>
    static class IosBuildPostprocess
    {
        const string DsymPhaseName = "Write UnityRuntime dSYM";
        const string DsymOutput = "$(DWARF_DSYM_FOLDER_PATH)/UnityRuntime.framework.dSYM";
        const string DsymScript =
            "STUB=\"${TARGET_BUILD_DIR}/${FRAMEWORKS_FOLDER_PATH}/UnityRuntime.framework/UnityRuntime\"\n" +
            "OUT=\"${DWARF_DSYM_FOLDER_PATH}/UnityRuntime.framework.dSYM\"\n" +
            "if [ \"${DEBUG_INFORMATION_FORMAT}\" != \"dwarf-with-dsym\" ] || [ ! -f \"$STUB\" ]; then exit 0; fi\n" +
            "rm -rf \"$OUT\"\n" +
            "# The placeholder has no code, so dsymutil always notes that it found no debug symbols.\n" +
            "xcrun dsymutil \"$STUB\" -o \"$OUT\" 2>&1 | grep -v 'no debug symbols in executable'\n" +
            "if [ ! -d \"$OUT\" ]; then echo \"error: could not write $OUT\"; exit 1; fi\n";

        [PostProcessBuild]
        static void OnPostprocessBuild(BuildTarget target, string path)
        {
            if (target != BuildTarget.iOS) return;
            MarkNoEncryption(path);
            AddRuntimeDsymStep(path);
        }

        static void MarkNoEncryption(string path)
        {
            var plistPath = Path.Combine(path, "Info.plist");
            var plist = new PlistDocument();
            plist.ReadFromFile(plistPath);
            plist.root.SetBoolean("ITSAppUsesNonExemptEncryption", false);
            plist.WriteToFile(plistPath);
        }

        static void AddRuntimeDsymStep(string path)
        {
            var projectPath = PBXProject.GetPBXProjectPath(path);
            var project = new PBXProject();
            project.ReadFromFile(projectPath);
            var app = project.GetUnityMainTargetGuid();
            var inputs = new List<string> { "$(TARGET_BUILD_DIR)/$(FRAMEWORKS_FOLDER_PATH)/UnityRuntime.framework/UnityRuntime" };

            // An Append build keeps the old project: add the step only once.
            if (project.GetShellScriptBuildPhaseForTarget(app, DsymPhaseName, "/bin/sh", DsymScript, inputs) != null) return;
            var phase = project.AddShellScriptBuildPhase(app, DsymPhaseName, "/bin/sh", DsymScript, inputs);
            project.WriteToFile(projectPath);

            // Unity's API has no output paths. Declaring the dSYM as the output lets Xcode skip the step when
            // nothing changed, and keeps it from warning that the step runs on every build.
            // The phase's own definition is "<guid> /* ShellScript */ = {" (Unity doesn't put the name there).
            var text = File.ReadAllText(projectPath);
            var head = Regex.Match(text, Regex.Escape(phase) + @" /\*[^*]*\*/ = \{");
            if (!head.Success) throw new BuildFailedException("Couldn't find the '" + DsymPhaseName + "' build phase in " + projectPath);
            var isa = text.IndexOf("isa = PBXShellScriptBuildPhase;", head.Index, System.StringComparison.Ordinal);
            var lineEnd = text.IndexOf('\n', isa) + 1;
            text = text.Insert(lineEnd, "\t\t\toutputPaths = (\n\t\t\t\t\"" + DsymOutput + "\",\n\t\t\t);\n");
            File.WriteAllText(projectPath, text);
        }
    }
}
#endif
