#if UNITY_IOS
using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;

namespace CargoJam.EditorTools
{
    /// <summary>
    /// Answers App Store Connect's export-compliance question in the build itself: the game uses no
    /// encryption of its own, so every upload is marked exempt instead of asking each time.
    /// </summary>
    static class IosInfoPlist
    {
        [PostProcessBuild]
        static void OnPostprocessBuild(BuildTarget target, string path)
        {
            if (target != BuildTarget.iOS) return;
            var plistPath = Path.Combine(path, "Info.plist");
            var plist = new PlistDocument();
            plist.ReadFromFile(plistPath);
            plist.root.SetBoolean("ITSAppUsesNonExemptEncryption", false);
            plist.WriteToFile(plistPath);
        }
    }
}
#endif
