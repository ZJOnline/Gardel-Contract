#if UNITY_IOS

using UnityEditor.XCodeEditor;
using System.Collections.Generic;
using System.IO;
using GPCommon;
using UnityEngine;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;

public static class XCodePostProcessor
{
    public static string ExportIpaOptionPath => EditorHelper.QuickSearchFile(ExportIpaOptionName);
    public static string ExportIpaOptionName = "ExportOptions.plist";

    // Facebook:100 firebase:0 ~ 6
    [PostProcessBuild(9999)]
    public static void OnPostProcessBuild(BuildTarget target, string pathToBuiltProject)
    {
        if (target != BuildTarget.iOS)
        {
            Debug.LogWarning("Target is not iPhone. XCodePostProcess will not run");
            return;
        }

        Debug.Log($"XCodePostProcess Start pathToBuiltProject:{pathToBuiltProject}");


        XCodeUtils.HandlePBXProject(pathToBuiltProject, (pbxProject) =>
        {
            pbxProject.AddObjCFlag();
            pbxProject.SetBitCode(false);
            pbxProject.AddFramework("StoreKit.framework");
            pbxProject.AddFramework("GameKit.framework");
            pbxProject.AddFramework("AuthenticationServices.framework");

            //            pbxProject.AddFramework("SystemConfiguration.framework");
            //            pbxProject.AddFramework("Security.framework");
            //            pbxProject.AddFramework("JavaScriptCore.framework");
            //            pbxProject.AddLib("libz.tbd");
            //            pbxProject.AddLib("libc++.tbd");

            pbxProject.AddMyCapability(PBXCapabilityType.GameCenter);
            pbxProject.AddMyCapability(PBXCapabilityType.InAppPurchase);
            pbxProject.AddMyCapability(PBXCapabilityType.PushNotifications);
            pbxProject.AddMyCapability(PBXCapabilityType.SignInWithApple);


        });

                XCodeUtils.HandlePlist(pathToBuiltProject,
                    (dict) => { dict.SetString("NSPhotoLibraryUsageDescription", "允许访问相册");
                                dict.SetString("NSCameraUsageDescription", "允许访问相机");
                                });

        XCodeUtils.HandlePlist(pathToBuiltProject,
            (dict) =>
            {
                var parts = PlayerSettings.bundleVersion.Split('.');
                if (parts.Length > 3)
                {
                    var shortVersion = $"{parts[0]}.{parts[1]}.{parts[2]}";
                    dict.SetString("CFBundleShortVersionString", shortVersion);
                    Debug.Log($"CFBundleShortVersionString -> {shortVersion}");
                }

                // remove exit on suspend if it exists.
                // https://forum.unity.com/threads/the-info-plist-contains-a-key-uiapplicationexitsonsuspend.689200/
                var exitsOnSuspendKey = "UIApplicationExitsOnSuspend";
                if(dict.values.ContainsKey(exitsOnSuspendKey))
                {
                    dict.values.Remove(exitsOnSuspendKey);
                }

#if Firebase
                // facebook ios 13 login issue
                // https://developers.facebook.com/support/bugs/2879909015372522/
                var LSApplicationQueriesSchemes = "LSApplicationQueriesSchemes";
                if(dict.values.ContainsKey(LSApplicationQueriesSchemes))
                {
                    dict.values.Remove(LSApplicationQueriesSchemes);
                }
#endif

            });

        //EditSuitIpXCode(pathToBuiltProject);
        var path = ExportIpaOptionPath;
        if (!path.IsNullOrEmpty())
        {
            FileUtil.CopyFileOrDirectory(path,
                Path.Combine(pathToBuiltProject, ExportIpaOptionName));
        }
        else
        {
            Debug.LogError($"{ExportIpaOptionName} not found! can't export ipa from QuickBuild!");
        }

        Debug.Log("XCodePostProcess End");
    }

    public static void EditSuitIpXCode(string path)
    {
        //插入代码
        //读取UnityAppController.mm文件
        string src = @"return res;";
        string dst = @"return UIRectEdgeAll;";
        string unityAppControllerPath = path + "/Classes/UI/UnityViewControllerBase+iOS.mm";
        XClassExt UnityAppController = new XClassExt(unityAppControllerPath);
        UnityAppController.Replace(src, dst);
    }
}
#endif

