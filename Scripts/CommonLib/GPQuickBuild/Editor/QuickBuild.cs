using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace GPCommon
{
    public static class QuickBuild
    {
        public class BuildPlatformParam
        {
            public BuildTarget BuildTarget;
            public BuildTargetGroup BuildTargetGroup;
            public Func<string, string> ProcessPackagePath;
            public Func<BuildConfig, bool> OnPreBuild;
        }

        public const string CompanyName = "Huanyouzhe";
        public const string GlobalConfigName = "QuickBuildGloabalConfig.asset";
        public const string ConfigFolder = "Assets/Etc/QuickBuildConfig/";

        public const string QuickBuildTempFolder = "TempQuickBuild";

        public static string CurrentBuildNameFilePath => Path.Combine(QuickBuildTempFolder, "CurrentBuildName.txt");

        public static string CurrentBuildPathFilePath => Path.Combine(QuickBuildTempFolder, "CurrentBuildPath.txt");

        public static string BuildNumberFilePath => Path.Combine(QuickBuildTempFolder, "BuildNumber.txt");
        public static string VersionCodeFilePath => Path.Combine(QuickBuildTempFolder, "VersionCode.txt");

        public static string PackageURL_FilePath => Path.Combine(QuickBuildTempFolder, "PackageURL.txt");


        private const string IconResPath = "Assets/appIcon/";

        public static string AttachmentStoresFolder => Directory.GetParent(Application.dataPath) + "/AttachmentStores/";

        public static string OutputFolder
        {
            get { return EditorPrefs.GetString("QuickBuild_OutputFolder"); }
            private set { EditorPrefs.SetString("QuickBuild_OutputFolder", value); }
        }

        public static string BundleVersion
        {
            get { return !File.Exists(VersionCodeFilePath) ? "1.0.0.0" : File.ReadAllText(VersionCodeFilePath); }
            set { File.WriteAllText(VersionCodeFilePath, value); }
        }

        public static int BuildNumber
        {
            get { return !File.Exists(BuildNumberFilePath) ? 0 : int.Parse(File.ReadAllText(BuildNumberFilePath)); }
            set { File.WriteAllText(BuildNumberFilePath, value.ToString()); }
        }

        public static string ExportIpaToolPath => EditorHelper.QuickSearchFile(ExportIpaToolName);
        public static string ExportIpaToolName = "make_ipa.py";


        #region Current Build Info

        public static string CurrentBuildName
        {
            get { return !File.Exists(CurrentBuildNameFilePath) ? "" : File.ReadAllText(CurrentBuildNameFilePath); }
            set { File.WriteAllText(CurrentBuildNameFilePath, value); }
        }

        public static string CurrentBuildPath
        {
            get { return !File.Exists(CurrentBuildPathFilePath) ? "" : File.ReadAllText(CurrentBuildPathFilePath); }
            set { File.WriteAllText(CurrentBuildPathFilePath, value); }
        }

        public static string CurrentBuildExportedIPA
        {
            get
            {
                if (CurrentBuildPath.IsNullOrEmpty())
                {
                    throw new Exception("CurrentBuildExportedIPA::CurrentBuildPath.IsNullOrEmpty()");
                }

                var target = EditorHelper.SearchFile("Unity-iPhone.ipa", CurrentBuildPath);
                return target;
            }
        }

        #endregion

        private static readonly BuildPlatformParam AndroidBuildParam;
        private static readonly BuildPlatformParam IosBuildParam;
        private static readonly BuildPlatformParam StandaloneParam;

        public static BuildPlatformParam CurrentBuildParam
        {
            get
            {
                switch (ApplicationUtils.Platform)
                {
                    case RuntimePlatform.Android:
                        return AndroidBuildParam;
                    case RuntimePlatform.IPhonePlayer:
                        return IosBuildParam;
                    default:
                        return StandaloneParam;
                }
            }
        }

        [Conditional("UNITY_IOS")]
        [MenuItem("Tools/QuickBuild/Export LastBuild IPA")]
        public static void ExportLastBuildIpa()
        {
            if (SystemInfo.operatingSystemFamily != OperatingSystemFamily.MacOSX)
            {
                Debug.LogWarning(
                    "ExportLastBuildIpa ignored:SystemInfo.operatingSystemFamily != OperatingSystemFamily.MacOSX");

                return;
            }

            Debug.Log("Exporting IPA....");

            EditorHelper.ProcessCmdCommand("/usr/local/bin/python3", $"{ExportIpaToolPath} {CurrentBuildPath}", true);

            Debug.Log("Exporting IPA End");
        }

        [MenuItem("Tools/QuickBuild/Open LastBuild Folder")]
        public static void OpenLastBuildFolder()
        {
            LogLastBuildInfo();

            EditorUtility.RevealInFinder(CurrentBuildPath);
        }

        private static void LogLastBuildInfo()
        {
            Debug.Log(CurrentBuildPath);
            Debug.Log(CurrentBuildName);
        }

        static QuickBuild()
        {
            AndroidBuildParam = new BuildPlatformParam
            {
                BuildTarget = BuildTarget.Android,
                BuildTargetGroup = BuildTargetGroup.Android,
                ProcessPackagePath = (fileName) => fileName + ".apk",
                OnPreBuild = (buildConfig) =>
                {
                    // Handle Keystore file location.
                    var keystoreFilePath = PlayerSettings.Android.keystoreName;

                    if (!File.Exists(keystoreFilePath))
                    {
                        var fileName = Path.GetFileName(keystoreFilePath);
                        var searchResult = EditorHelper.SearchFile(fileName);

                        if (searchResult == null)
                        {
                            Debug.LogError($"Android Keystore path:{fileName} not found!");
                            return false;
                        }
                        else
                        {
                            keystoreFilePath = searchResult;
                        }
                    }

                    Debug.Log("keystoreFilePath:" + keystoreFilePath);

                    PlayerSettings.Android.keystoreName = keystoreFilePath;
                    PlayerSettings.Android.keystorePass = CompanyName;
                    PlayerSettings.Android.keyaliasPass = CompanyName;
                    PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)buildConfig.AndroidTargetAPILevel;

                    return true;
                },
            };

            IosBuildParam = new BuildPlatformParam
            {
                BuildTarget = BuildTarget.iOS,
                BuildTargetGroup = BuildTargetGroup.iOS,
                ProcessPackagePath = (fileName) => fileName, // Folder
                OnPreBuild = null,
            };

            StandaloneParam = new BuildPlatformParam
            {
                BuildTarget = BuildTarget.StandaloneWindows64,
                BuildTargetGroup = BuildTargetGroup.Standalone,
                ProcessPackagePath = (fileName) => string.Format("{0}/{0}.exe", fileName),
                OnPreBuild = null,
            };

            if (!Directory.Exists(QuickBuildTempFolder))
            {
                Directory.CreateDirectory(QuickBuildTempFolder);
            }
        }

        public static void ChangeOutputFolderPath()
        {
            var path = EditorUtility.OpenFolderPanel("Select Package Folder", "", "");

            if (EditorHelper.ValidateFolder(path))
            {
                OutputFolder = path;
            }
        }

        public static void Build(string configName, string buildComment)
        {
            var _configName = configName;
            var _buildComment = buildComment;

            // BatchMode call support
            if (Application.isBatchMode)
            {
                var args = EditorHelper.GetBatchModeCommandlineArgs();

                _configName = args[0];

                if (args.Count > 1)
                    _buildComment = args[1];
            }

            Build(LoadConfigByName(_configName), _buildComment);
        }

        public static void Build(BuildConfig inputConfig, string buildComment = null)
        {
            Debug.Log($"QuickBuild >>> {inputConfig.OriginFileName} <<<".Colored());

            if (inputConfig == null)
            {
                throw new Exception("config == null, building canceled!");
            }

            if (BuildConfig.LoadCurrentBuildConfig().OriginFileName != inputConfig.OriginFileName)
            {
                throw new Exception("runtime config name mismatched!, consider call Apply first!");
            }

            // Validate folder path
            if (!EditorHelper.ValidateFolder(OutputFolder))
            {
                if (Application.isBatchMode)
                {
                    throw new Exception("OutputFolder is null");
                }

                ChangeOutputFolderPath();
            }

            var currentConfig = UpdateCurrentConfig(inputConfig, buildComment);

            if (CurrentBuildParam.OnPreBuild != null && !CurrentBuildParam.OnPreBuild(inputConfig))
            {
                throw new Exception("OnPreBuild failed, building canceled!");
            }

            // Prepare output path
            var packagePath =
                $"{OutputFolder}/{CurrentBuildParam.BuildTarget}/{CurrentBuildParam.ProcessPackagePath(currentConfig.PackageName)}";

            EditorHelper.PreparePath(packagePath);

            // Save as last configuration before building
            CurrentBuildName = currentConfig.PackageName;
            CurrentBuildPath = packagePath;

            Debug.Log("Prepare complete! isCompiling:" + EditorApplication.isCompiling);

            _Build(currentConfig.GetBuildOptions());
        }


        private static void _Build(BuildOptions buildOptions)
        {
            PlayerSettings.stripEngineCode = false;
            PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.iOS, ManagedStrippingLevel.Disabled);

            var scenes = GetBuildScenes();

            Debug.Log($"Start building... {scenes.ToDebuggingStr()}");

            var result = BuildPipeline.BuildPlayer(scenes, CurrentBuildPath, CurrentBuildParam.BuildTarget,
                buildOptions);

            Debug.Log(result.summary.ToString());

            if (result.summary.result == BuildResult.Succeeded)
            {
                Debug.Log("Build Complete!");

                // RevealInFinder after build complete
                EditorUtility.RevealInFinder(CurrentBuildPath);
            }
            else
            {
                throw new Exception("Build failed!");
            }
        }

        // Cautions: Just include only one scene, other scenes should be in AssetBundle
        private static string[] GetBuildScenes()
        {
            var names = new List<string>() { };

            foreach (var e in EditorBuildSettings.scenes)
            {
                if (e == null) continue;
                if (!e.enabled) continue;

                names.Add(e.path);

                // Just include only one scene
                break;
            }

            return names.ToArray();
        }

        public static QuickBuildGlobalConfig LoadGlobalConfig()
        {
            var path = $"{ConfigFolder}{GlobalConfigName}";
            return EditorHelper.DoScriptableAsset<QuickBuildGlobalConfig>(path);
        }

        public static void AddOrModDefineSymbol(BuildConfig.DefineSymbol define)
        {
            var path = $"{ConfigFolder}{GlobalConfigName}";
            EditorHelper.DoScriptableAsset<QuickBuildGlobalConfig>(path, (config) =>
            {
                var exist = config.DefineList.Find(x => x.Name == define.Name);
                if (exist != null)
                    config.DefineList.Remove(exist);
                config.DefineList.Add(define);
            });
        }

        public static void DeleteDefineSymbol(string name)
        {
            var path = $"{ConfigFolder}{GlobalConfigName}";
            EditorHelper.DoScriptableAsset<QuickBuildGlobalConfig>(path, (config) =>
            {
                var exist = config.DefineList.Find(x => x.Name == name);
                if (exist != null)
                    config.DefineList.Remove(exist);
            }, false);
        }

        public static List<string> GetAllConfigPathList()
        {
            var t = Directory.GetFiles(ConfigFolder).ToList();
            var result =
                t.Where(path => Path.GetFileName(path) != GlobalConfigName && path.Split('.').Last() == "asset")
                    .ToList();
            return result;
        }

        public static BuildConfig LoadConfigByName(string name)
        {
            var path = $"{ConfigFolder}{name}";
            return EditorHelper.DoScriptableAsset<BuildConfig>(path);
        }

        #region Apply

        public static void Apply(string configName, string buildComment = null)
        {
            var _configName = configName;
            var _buildComment = buildComment;

            // BatchMode call support
            if (Application.isBatchMode)
            {
                var args = EditorHelper.GetBatchModeCommandlineArgs();

                _configName = args[0];

                if (args.Count > 1)
                    _buildComment = args[1];
            }

            Apply(LoadConfigByName(_configName), _buildComment);
        }

        public static void Apply(BuildConfig config, string buildComment = null)
        {
            if (config == null) return;

            UpdateProductionBasicInfo(config);

            UpdateCurrentConfig(config, buildComment);

            ApplyAttachment(config);

            ApplyScriptingDefineSymbols(config);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            // Load icons after refresh
            ApplyIconRes(config);
        }

        public static bool ApplyScriptingDefineSymbols(BuildConfig config, bool justCheck = false)
        {
            // Start to define symbols
            var defineStr = config.DefineStr;

            if (PlayerSettings.GetScriptingDefineSymbolsForGroup(CurrentBuildParam.BuildTargetGroup) != defineStr)
            {
                if (justCheck) return true;

                PlayerSettings.SetScriptingDefineSymbolsForGroup(CurrentBuildParam.BuildTargetGroup,
                    defineStr);

                return true;
            }

            if (!justCheck)
                Debug.Log($"Current scripting define: {defineStr} isCompling: {EditorApplication.isCompiling}");

            return false;
        }

        private static void UpdateProductionBasicInfo(BuildConfig config)
        {
            PlayerSettings.companyName = CompanyName;
            PlayerSettings.productName = config.ProductName;
            PlayerSettings.SetApplicationIdentifier(CurrentBuildParam.BuildTargetGroup, config.BundleIdentifier);

            // Force il2cpp on ios
            var isIL2CPP = ApplicationUtils.Platform == RuntimePlatform.IPhonePlayer || config.IsIL2CPP;

            PlayerSettings.SetScriptingBackend(CurrentBuildParam.BuildTargetGroup, isIL2CPP
                ? ScriptingImplementation.IL2CPP
                : ScriptingImplementation.Mono2x);

            // Android fix architecture
            if (ApplicationUtils.Platform == RuntimePlatform.Android)
            {
                var targetArchitectures = AndroidArchitecture.ARMv7;
                if (isIL2CPP)
                {
                    targetArchitectures |= AndroidArchitecture.ARM64;
                    //内部会打包库符号。可将其用来符号化堆栈跟踪
                    //EditorUserBuildSettings.androidCreateSymbolsZip = isIL2CPP;
                }

                PlayerSettings.Android.targetArchitectures = targetArchitectures;
                //PlayerSettings.Android.useAPKExpansionFiles = config.BuildAppBundle;
                EditorUserBuildSettings.buildAppBundle = config.BuildAppBundle;
            }

            PlayerSettings.bundleVersion = BundleVersion;

            if (ApplicationUtils.Platform == RuntimePlatform.Android)
            {
                PlayerSettings.Android.bundleVersionCode = BuildNumber;
            }
            else if (ApplicationUtils.Platform == RuntimePlatform.IPhonePlayer)
            {
                PlayerSettings.iOS.buildNumber = BuildNumber.ToString();
                //PlayerSettings.iOS.appleDeveloperTeamID = "62J5K774KA";
                PlayerSettings.iOS.appleEnableAutomaticSigning = true;
            }
            else
            {
                throw new NotSupportedException();
            }
        }

        public static BuildConfig UpdateCurrentConfig(BuildConfig config, string buildComment)
        {
            config.BuildNumber = BuildNumber;
            config.BundleVersion = BundleVersion;

            string adTypeStr = CustomEditorGUILayout.GetEnumDescription((AdType)int.Parse(config.AdType));
            var packageName =
                $"{config.ProductName}_{DateTimeUtils.DefaultNowDateTimeStr}_{config.name}_{adTypeStr}_v{BundleVersion}b{BuildNumber}";

            if (!string.IsNullOrEmpty(buildComment))
                packageName += "_" + buildComment;

            config.PackageName = packageName;

            config.OriginFileName =
                Path.GetFileNameWithoutExtension(AssetDatabase.GetAssetPath(config.GetInstanceID()));

            return EditorHelper.DoScriptableAsset(BuildConfig.CurConfigAssetPath, config);
        }

        private static void ApplyAttachment(BuildConfig config)
        {
            if (string.IsNullOrEmpty(config.AttachmentFolderName1)) return;

            var srcFolderName = $"{AttachmentStoresFolder}{config.AttachmentFolderName1}/";
            if (!EditorHelper.ValidateFolder(srcFolderName))
            {
                var info = $"{srcFolderName} not found!";
                EditorHelper.SimpleEnsureDialog(info);
                throw new Exception(info);
            }
            EditorHelper.ResetFolder("Assets/Firebase/".ToAbsolutePath(),false);
            EditorHelper.ResetFolder(IconResPath.ToAbsolutePath());
            EditorHelper.ResetFolder("Assets/Attachment/".ToAbsolutePath());
            EditorHelper.ResetFolder("Assets/AppsFlyer/".ToAbsolutePath());
            EditorHelper.ResetFolder("Assets/Plugins/Android/".ToAbsolutePath());
            EditorHelper.DirectoryCopy(srcFolderName, Application.dataPath, true);
        }

        private static void ApplyIconRes(BuildConfig config)
        {
            var folderPath = IconResPath.ToAbsolutePath();
            if (!EditorHelper.ValidateFolder(folderPath))
            {
                Debug.LogError("AppIcon folder " + folderPath + " not found!");
                return;
            }

            var files = Directory.GetFiles(folderPath).ToList();
            var pngFiles = files.Where(path => path.EndsWith("png")).ToList();

            var textures = pngFiles.Select(
                src => AssetDatabase.LoadAssetAtPath<Texture2D>(src.ToUnityAssetsPath())).ToArray();

            IconCalculator.ChooseIconResForPlatform(textures, BuildTargetGroup.Android);
            IconCalculator.ChooseIconResForPlatform(textures, BuildTargetGroup.iOS);
            IconCalculator.ChooseIconResForPlatform(textures, BuildTargetGroup.Unknown);
        }

        #endregion
    }
}