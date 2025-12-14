#if UNITY_IOS

using System;
using System.IO;
using UnityEditor;
using UnityEditor.iOS.Xcode;
using UnityEngine;
namespace GPCommon
{
    public static class XCodeUtils
    {
        private static string EntitlementsFileName => "app.entitlements"; // Don't use chinese! May break xcode project.
        private static string EntitlementsFilePath => EditorHelper.QuickSearchFile(EntitlementsFileName);

        public static void HandlePBXProject(string pathToBuiltProject, Action<PBXProject> action)
        {
            var projectPath = pathToBuiltProject + "/Unity-iPhone.xcodeproj/project.pbxproj";

            var pbxProject = new PBXProject();
            pbxProject.ReadFromFile(projectPath);
            pbxProject.CopyEntitlementFile(pathToBuiltProject);

            action(pbxProject);

            pbxProject.WriteToFile(projectPath);
        }

        public static void HandlePlist(string pathToBuiltProject, Action<PlistElementDict> action)
        {
            var plistPath = pathToBuiltProject + "/Info.plist";

            var plist = new PlistDocument();
            plist.ReadFromString(File.ReadAllText(plistPath));

            action(plist.root);

            File.WriteAllText(plistPath, plist.WriteToString());
        }

        public static void SetBitCode(this PBXProject pbxProject, bool enable)
        {
            pbxProject.SetBuildProperty(pbxProject.UnityTargetGuid(), "ENABLE_BITCODE", enable.ToObjCStr());
        }

        public static void AddObjCFlag(this PBXProject pbxProject)
        {
            pbxProject.AddBuildProperty(pbxProject.UnityTargetGuid(), "OTHER_LDFLAGS", "-ObjC");
        }

        public static void AddFramework(this PBXProject pbxProject, string framework, bool weak = false)
        {
            Debug.Log($"AddFramework:{framework}");
            pbxProject.AddFrameworkToProject(pbxProject.UnityTargetGuid(), framework, weak);
        }

        public static void AddLib(this PBXProject pbxProject, string lib)
        {
            var fileGuid = pbxProject.AddFile("usr/lib/" + lib, "Frameworks/" + lib, PBXSourceTree.Sdk);
            pbxProject.AddFileToBuild(pbxProject.UnityTargetGuid(), fileGuid);
        }

        public static void AddMyCapability(this PBXProject pbxProject, PBXCapabilityType capabilityType)
        {   Debug.Log($"AddMyCapability:{capabilityType}");
            pbxProject.AddCapability(pbxProject.UnityTargetGuid(), capabilityType, EntitlementsFileName, true);
        }

        private static void CopyEntitlementFile(this PBXProject pbxProject, string pathToBuiltProject)
        {
            FileUtil.CopyFileOrDirectory(EntitlementsFilePath,
                Path.Combine(pathToBuiltProject, EntitlementsFileName));
        }

        private static string UnityTargetGuid(this PBXProject pbxProject)
        {
            return pbxProject.TargetGuidByName(PBXProject.GetUnityTargetName());
        }

        private static string ToObjCStr(this bool b)
        {
            return b ? "YES" : "NO";
        }
    }
}

#endif