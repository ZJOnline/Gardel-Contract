using System;
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Google.Android.AppBundle.Editor.Internal;
using System.ComponentModel;

namespace GPCommon
{
    public enum AdType
    {
        [Description("无")]
        None,
        [Description("聚量")]
        JuLiang,
        [Description("广点通")]
        GuangDianTong,
    }

    public class QuickBuildWindow : EditorWindow
    {
        private static QuickBuildWindow _instance;

        [MenuItem("Tools/QuickBuild/QuickBuild Window &`")]
        public static void Init()
        {
            _instance = GetWindow<QuickBuildWindow>("Quick Build");

            _instance.Setup();
            _instance.Show();
        }

        public static string LastSelectedConfigPath
        {
            get { return EditorPrefs.GetString("QuickBuildWindows_LastSelectedConfigPath"); }
            private set { EditorPrefs.SetString("QuickBuildWindows_LastSelectedConfigPath", value); }
        }

        private string _buildComment = null;
        private bool _alsoApply = true;
        private string _selectedConfigPath;
        private BuildConfig _curConfig;

        private string DefaultConfigPath => QuickBuild.ConfigFolder + "Development.asset";

        private void Setup()
        {
            if (!EditorHelper.ValidateFile(LastSelectedConfigPath))
                LastSelectedConfigPath = DefaultConfigPath;

            LoadConfig(LastSelectedConfigPath);
        }

        private void LoadConfig(string configPath)
        {
            _selectedConfigPath = configPath;
            _curConfig = EditorHelper.DoScriptableAsset<BuildConfig>(configPath);
        }

        #region OnGUI

        private Vector2 _objectScrollPosition;
        private string _errorText;
        private string _warningText;
        private bool _inputChanged;
        private bool _dataChanged;
        private bool _hasDirtyFlag;
        private Action _updateAction;

        private readonly List<string> _pendingDeleteDefineList =
            new List<string>();

        void Update()
        {
            // Execute some action update due to avoid some OnGUI error
            CommonUtils.SafeInvokeOneshot(ref _updateAction);
        }

        void OnGUI()
        {
            if (_curConfig == null)
                return;

            _errorText = null;
            _warningText = null;

            GUI.enabled = !_curConfig.IsLock;

            EditorHelper.VerticalLayout(() =>
            {
                EditorGUI.BeginChangeCheck();

                DrawDefineList(_curConfig.DefineList, ref _objectScrollPosition);

                EditorHelper.SpaceLayout(3);

                DrawProductInfo();

                DrawBuildOptions();

                DrawVersionFlowConfig();

                DrawAttachment();

                GUI.enabled = true;

                DrawLocker();

                CheckEditorChange();

                DrawOutputFolder();

                DrawConfigManage();

                EditorHelper.SpaceLayout(3);

                DrawBuildButton();

                DrawApplyButton();

                DrawErrorInfo();

                DrawWarningInfo();
            });
        }

        void OnDestroy()
        {
            _curConfig = null;

            if (_hasDirtyFlag)
                Save();
        }

        private void DrawDefineList(List<string> list, ref Vector2 scrollPos)
        {
            EditorGUILayout.BeginVertical();

            // Display list
            scrollPos = EditorGUILayout.BeginScrollView(scrollPos, GUILayout.ExpandHeight(false));
            var allSymbols = QuickBuild.LoadGlobalConfig().DefineList;

            var group = allSymbols.GroupBy(x => x.Group);

            foreach (var g in group)
            {
                EditorGUILayout.LabelField(g.Key);
                foreach (var item in g)
                {
                    DrawItem(item, list);
                }
            }

            EditorGUILayout.EndScrollView();

            GUIHelper.DrawButton("New Define", () =>
            {
                BuildConfig.DefineSymbol newSymbol = new BuildConfig.DefineSymbol();
                AddDefineSymbolWizard.DisplayWizard(newSymbol, () =>
                {
                    _updateAction = () =>
                    {
                        QuickBuild.AddOrModDefineSymbol(newSymbol);
                        _curConfig.DefineList.Add(newSymbol.Name);
                        _dataChanged = true;
                    };
                });
            }, Color.white);

            EditorGUILayout.EndVertical();

            DeletePendingDefineItem();
        }

        private void DrawItem(BuildConfig.DefineSymbol item, List<string> list)
        {
            EditorHelper.HorizontalLayout(() =>
            {
                EditorHelper.SpaceLayout();

                var enabled =
                    EditorHelper.ToggleByListContains(item.Name, list);

                var hasLock = GUI.enabled;

                GUI.enabled = enabled && hasLock;

                EditorGUILayout.LabelField(item.Name);

                EditorGUILayout.Space();

                EditorGUILayout.LabelField($"/*{item.Desc ?? ""}*/");

                GUI.enabled = hasLock;

                GUIHelper.DrawButton("Edit",
                    () =>
                    {
                        AddDefineSymbolWizard.DisplayWizard(item,
                            () => { _updateAction = () => { QuickBuild.AddOrModDefineSymbol(item); }; });
                    },
                    Color.green);

                GUIHelper.DrawButton("Delete", () =>
                {
                    if (EditorHelper.SimpleEnsureDialog())
                        _pendingDeleteDefineList.Add(item.Name);
                }, Color.red);
            });
        }

        private void DeletePendingDefineItem()
        {
            if (_pendingDeleteDefineList == null || _pendingDeleteDefineList.Count == 0) return;

            // Delete pending items
            foreach (var item in _pendingDeleteDefineList)
            {
                // Delete all config define
                QuickBuild.GetAllConfigPathList().ForEach(p =>
                {
                    if (EditorHelper.DoScriptableAsset<BuildConfig>(p).DefineList.Contains(item))
                    {
                        EditorHelper.DoScriptableAsset<BuildConfig>(p, (config) => { config.DefineList.Remove(item); },
                            false);
                    }
                });

                QuickBuild.DeleteDefineSymbol(item);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            _pendingDeleteDefineList.Clear();
        }

        private void DrawProductInfo()
        {
            EditorGUILayout.LabelField($"CompanyName: {QuickBuild.CompanyName}");

            _curConfig.BundleIdentifier =
                EditorHelper.DrawStringField("BundleIdentifier:", _curConfig.BundleIdentifier, 100);

            if (string.IsNullOrEmpty(_curConfig.BundleIdentifier)) _errorText = "BundleIdentifier invalid";

            _curConfig.ProductName = EditorHelper.DrawStringField("ProductName:", _curConfig.ProductName, 85);
            if (string.IsNullOrEmpty(_curConfig.ProductName)) _errorText = "ProductName invalid";
        }

        private void DrawBuildOptions()
        {
            EditorHelper.HorizontalLayout(() =>
            {
                var currentOptions = _curConfig.GetBuildOptionList();

                EditorGUILayout.LabelField("BuildOptions: ", GUILayout.Width(80f));

                currentOptions.ForEach((x) =>
                {
                    GUIHelper.DrawButton(Enum.GetName(typeof(BuildOptions), x),
                        () =>
                        {
                            _updateAction = () =>
                            {
                                _curConfig.DeleteBuildOption(x);
                                _dataChanged = true;
                            };
                        },
                        Color.white);
                });

                GUIHelper.DrawButton("Add",
                    () =>
                    {
                        NewBuildOptionWizard.DisplayWizard((buildOption) =>
                        {
                            if (!buildOption.IsValid())
                            {
                                EditorUtility.DisplayDialog("DrawBuildOptions",
                                    "This buildOption was 'None' or 'Obsoleted',", "ok");
                                return;
                            }

                            if (_curConfig.HasBuildOption(buildOption)) return;
                            _updateAction = () =>
                            {
                                _curConfig.AddBuildOption(buildOption);
                                _dataChanged = true;
                            };
                        });
                    },
                    Color.green);
            });

            EditorHelper.HorizontalLayout(() =>
            {
                _curConfig.AndroidTargetAPILevel =
                    EditorHelper.DrawIntField("AndroidTargetAPILevel", _curConfig.AndroidTargetAPILevel, 150f);
                _curConfig.BuildAppBundle = EditorGUILayout.Toggle("buildAppBundle", _curConfig.BuildAppBundle);

                EditorHelper.SpaceLayout();
            });
            EditorHelper.SpaceLayout();
            _curConfig.IsIL2CPP = EditorGUILayout.Toggle("IL2CPP", _curConfig.IsIL2CPP);
            EditorHelper.SpaceLayout();
            EditorGUILayout.LabelField("// AndroidTargetAPILevel 为0表示自动， IL2CPP 在ios上强制打开, android会开启arm64");
            EditorHelper.SpaceLayout();
        }


        private void DrawVersionFlowConfig()
        {
            _curConfig.VersionFlowConfig =
                EditorHelper.DrawStringField("选择VersionFlowConfig", _curConfig.VersionFlowConfig, 150f);

            _curConfig.PlatformSource =
                EditorHelper.DrawIntField("选择注册来源source", _curConfig.PlatformSource, 150f);

            _curConfig.PkgURL =
                EditorHelper.DrawStringField("设置下载包URL", _curConfig.PkgURL, 150f);

            _curConfig.ChannelTag =
                EditorHelper.DrawStringField("渠道标识", _curConfig.ChannelTag, 150f);

            int adType = string.IsNullOrEmpty(_curConfig.AdType) ? 0 : int.Parse(_curConfig.AdType);
            _curConfig.AdType = ((int)(AdType)CustomEditorGUILayout.EnumPopup("广告类型: ", (AdType)adType, GUILayout.Width(500f))).ToString();

            GUIHelper.DrawButton("查看注册来源详情",
                () =>
                {
                    Application.OpenURL(
                        "http://192.168.0.202/index.php?title=%E7%99%BB%E5%BD%95%E8%B4%A6%E5%8F%B7%E7%B3%BB%E7%BB%9F#.E6.B8.B8.E5.AE.A2.E6.B3.A8.E5.86.8C");
                }, Color.white);
        }

        private void DrawAttachment()
        {
            EditorHelper.HorizontalLayout(() =>
            {
                EditorGUILayout.LabelField("Attachment:", GUILayout.Width(95));

                var onSelect = (Action<Action<string>>)((setAttachmentFolderName) =>
               {
                   var attachmentReposFolder = QuickBuild.AttachmentStoresFolder;
                   EditorHelper.PreparePath(attachmentReposFolder, true);

                   var path = EditorUtility.OpenFolderPanel("Select AttachmentFolder", attachmentReposFolder, null);
                   if (EditorHelper.ValidateFolder(path))
                   {
                       setAttachmentFolderName(Path.GetFileName(path));
                   }
               });

                GUIHelper.DrawButton(_curConfig.AttachmentFolderName1,
                    () => { onSelect((folderName) => _curConfig.AttachmentFolderName1 = folderName); }, Color.white);
            });
        }

        private void DrawOutputFolder()
        {
            EditorHelper.SpaceLayout(2);

            EditorHelper.HorizontalLayout(() =>
            {
                EditorGUILayout.LabelField("OutputFolder:", GUILayout.Width(95));
                GUIHelper.DrawButton(QuickBuild.OutputFolder, QuickBuild.ChangeOutputFolderPath, Color.white);
                if (string.IsNullOrEmpty(QuickBuild.OutputFolder)) _errorText = "OutputFolder invalid";
            });
        }

        private void DrawLocker()
        {
            EditorHelper.HorizontalLayout(() =>
            {
                EditorGUILayout.LabelField("IsLock: ", GUILayout.Width(60));
                _curConfig.IsLock = EditorGUILayout.Toggle(_curConfig.IsLock, GUILayout.Width(15));
            });
        }

        private void DrawConfigManage()
        {
            GUIHelper.DrawButton("Open Config Folder", () => { EditorUtility.RevealInFinder(QuickBuild.ConfigFolder); },
                Color.blue);

            GUIHelper.DrawButton("New Config", () =>
            {
                NewConfigWizard.DisplayWizard((configName) =>
                {
                    var newConfigPath = $"{QuickBuild.ConfigFolder}{configName}.asset";
                    LoadConfig(newConfigPath);
                });
            }, Color.blue);


            GUIHelper.DrawButton("Inspect", () => { Selection.activeObject = _curConfig; }, Color.blue);


            DrawConfigList();
        }

        private void DrawConfigList()
        {
            var configs = new List<List<string>>();

            QuickBuild.GetAllConfigPathList().ForEach(x =>
            {
                if (configs.Count == 0 || configs.Last().Count >= 4)
                {
                    configs.Add(new List<string>() { x });
                }
                else
                {
                    configs.Last().Add(x);
                }
            });

            foreach (var list in configs)
            {
                EditorHelper.HorizontalLayout(() =>
                {
                    foreach (var path in list)
                    {
                        var color = Color.white;
                        var buildConig = BuildConfig.LoadCurrentBuildConfig();
                        if (buildConig != null)
                        {
                            if (buildConig.OriginFileName ==
                                Path.GetFileNameWithoutExtension(path))
                            {
                                color = Color.red;
                            }
                            else if (_selectedConfigPath == path)
                            {
                                color = Color.cyan;
                            }
                        }

                        GUIHelper.DrawButton(Path.GetFileNameWithoutExtension(path), () =>
                        {
                            if (path == _selectedConfigPath) return;

                            LastSelectedConfigPath = path;
                            LoadConfig(path);
                        }, color);
                    }
                });
            }
        }

        private void CheckEditorChange()
        {
            _inputChanged = EditorGUI.EndChangeCheck();
            if (!_inputChanged && !_dataChanged) return;

            EditorUtility.SetDirty(_curConfig);
            Debug.Log("QuickBuild SetDirty! " + DateTimeUtils.DefaultNowDateTimeStr);

            _dataChanged = false;
            _hasDirtyFlag = true;
        }

        private void DrawBuildButton()
        {
            EditorHelper.HorizontalLayout(() =>
            {
                _buildComment = EditorHelper.DrawStringField("BuildComment", _buildComment, 120);
            });

            GUIHelper.DrawButton("Build " + ApplicationUtils.Platform,
                () =>
                {
                    _updateAction = () =>
                    {
                        if (_alsoApply)
                        {
                            if (_hasDirtyFlag)
                                Save();

                            QuickBuild.Apply(_curConfig, _buildComment);
                        }

                        if (_curConfig.BuildAppBundle)
                        {
                            BuildAssetsFolder();
                            var packagePath =
                            $"{QuickBuild.OutputFolder}/{QuickBuild.CurrentBuildParam.BuildTarget}/{QuickBuild.CurrentBuildParam.ProcessPackagePath(_curConfig.PackageName)}".Replace(".apk", ".aab");
                            EditorHelper.PreparePath(packagePath, true);
                            //谷歌aab StreamingAssetsPath不包含资源
                            EditorHelper.ResetFolder(AssetBundleManager.AssetBundlesPath, false);
                            AppBundlePublisher.Build(packagePath);
                        }
                        else
                        {
                            //PlayerSettings.Android.useAPKExpansionFiles = false;
                            if (!EditorHelper.ValidateFolder(AssetBundleManager.AssetBundlesPath))
                            {
                                AssetContainerEditor.CopyAssetBundlesFromTemp();
                            }
                            QuickBuild.Build(_curConfig, _buildComment);
                        }
                    };
                },
                Color.green);


            EditorHelper.HorizontalLayout(() =>
            {
                QuickBuild.BundleVersion =
                    EditorHelper.DrawStringField("Version", QuickBuild.BundleVersion, 80);

                QuickBuild.BuildNumber =
                    EditorHelper.DrawIntField("BuildNumber", QuickBuild.BuildNumber, 100);

                _alsoApply = EditorGUILayout.Toggle("AlsoApply", _alsoApply);
            });
        }

        private void BuildAssetsFolder()
        {
            //生成谷歌AAB配置文件

            string name = "install_time_asset_pack";
            string path2 = "AssetBundleEditorTemp/Android/AssetBundles";
            //文件夹路径
            string path = Path.Combine(Application.dataPath, "../" + path2);
            //AAB资源配置
            var assetPackConfig = new Google.Android.AppBundle.Editor.AssetPackConfig();
            assetPackConfig.SplitBaseModuleAssets = true;
            assetPackConfig.AddAssetsFolder(name, path, Google.Android.AppBundle.Editor.AssetPackDeliveryMode.InstallTime);
            //保存配置 之后可在Unity编辑界面调用Google>Build Android App Bundle打成AAB资源包。
            Google.Android.AppBundle.Editor.AssetPacks.AssetPackConfigSerializer.SaveConfig(assetPackConfig);

        }
        private void DrawApplyButton()
        {
            EditorHelper.SpaceLayout(1);

            GUIHelper.DrawButton("Only Build Config", () =>
                {
                    _updateAction = () =>
                    {
                        if (_hasDirtyFlag)
                            Save();

                        QuickBuild.UpdateCurrentConfig(_curConfig, _buildComment);
                    };
                },
                Color.green, -1, 30);

            GUIHelper.DrawButton("Apply", () =>
                {
                    _updateAction = () =>
                    {
                        if (_hasDirtyFlag)
                            Save();

                        QuickBuild.Apply(_curConfig);
                    };
                },
                Color.red, -1, 50);

            // If defines in config is different with in player setting, need to warning
            if (QuickBuild.ApplyScriptingDefineSymbols(_curConfig, true))
                _warningText = "defines in config is different with in playerSetting.";
        }

        private void DrawErrorInfo()
        {
            if (_errorText != null)
            {
                EditorGUILayout.HelpBox(_errorText, MessageType.Error);
            }
        }

        private void DrawWarningInfo()
        {
            if (_warningText != null)
            {
                EditorGUILayout.HelpBox(_warningText, MessageType.Warning);
            }
        }

        private void Save()
        {
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            _hasDirtyFlag = false;

            Debug.Log("QuickBuild Saved! " + DateTimeUtils.DefaultNowDateTimeStr);
        }

        #endregion
    }




    #region
    public class CustomEditorGUILayout
    {
        // Cache of enum values.
        private static Dictionary<Type, int[]> s_EnumValueCache = new Dictionary<Type, int[]>();
        private static Dictionary<Type, Enum[]> s_EnumCache = new Dictionary<Type, Enum[]>();
        // Cache of enum descriptions/nicified values.
        private static Dictionary<Type, string[]> s_EnumDescriptionCache = new Dictionary<Type, string[]>();
        private static int[] GetEnumValues(Type type)
        {
            if (!s_EnumValueCache.ContainsKey(type))
                s_EnumValueCache[type] = Enum.GetValues(type).Cast<int>().ToArray();
            return s_EnumValueCache[type];
        }

        public static Enum[] GetEnums(Type type)
        {
            if (!s_EnumCache.ContainsKey(type))
                s_EnumCache[type] = Enum.GetValues(type).Cast<Enum>().ToArray();
            return s_EnumCache[type];
        }

        private static string[] GetEnumDescriptions(Type type)
        {
            if (!s_EnumDescriptionCache.ContainsKey(type))
            {
                var list = new List<string>();
                foreach (var value in Enum.GetValues(type))
                {
                    var attribute = type.GetMember(value.ToString())[0].GetCustomAttributes(typeof(DescriptionAttribute), false).FirstOrDefault() as DescriptionAttribute;
                    list.Add(attribute != null ? attribute.Description : ObjectNames.NicifyVariableName(value.ToString()));
                }
                s_EnumDescriptionCache[type] = list.ToArray();
            }
            return s_EnumDescriptionCache[type];
        }


        public static Enum EnumPopup(Enum selected, params GUILayoutOption[] options)
        {
            Type type = selected.GetType();
            var enums = GetEnums(type);
            var values = GetEnumValues(type);
            var descriptions = GetEnumDescriptions(type);
            int selectedIndex = Array.IndexOf(enums, selected);
            int oldIntValue = values[selectedIndex];
            int newIntValue = EditorGUILayout.IntPopup(oldIntValue, descriptions, values, options);
            Enum newSelected = (Enum)Enum.ToObject(type, newIntValue);
            return newSelected;
        }

        public static Enum EnumPopup(string label, Enum selected, params GUILayoutOption[] options)
        {
            Type type = selected.GetType();
            var enums = GetEnums(type);
            var values = GetEnumValues(type);
            var descriptions = GetEnumDescriptions(type);
            int selectedIndex = Array.IndexOf(enums, selected);
            int oldIntValue = values[selectedIndex];
            int newIntValue = EditorGUILayout.IntPopup(label, oldIntValue, descriptions, values, options);
            Enum newSelected = (Enum)Enum.ToObject(type, newIntValue);
            return newSelected;
        }

        public static string GetEnumDescription(Enum e)
        {
            Type type = e.GetType();
            var enums = GetEnums(type);
            var index = Array.IndexOf(enums, e);
            var descriptions = GetEnumDescriptions(type);
            return descriptions[index];
        }
    }
    #endregion
}