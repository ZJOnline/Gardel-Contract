using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace GPCommon
{
    public class AssetItemMakerWindow : EditorWindow
    {
        private static AssetItemMakerWindow _instance;

        [MenuItem("AssetContainer/AssetItemMaker(资源配置刷新)/AssetItemMakerWindows &G")]
        public static void Init()
        {
            _instance = GetWindow<AssetItemMakerWindow>("AssetItem");
            _instance.Setup();
            _instance.Show();
        }

        #region Config Manage

        private AssetItemTaskConfig _curConfig;

        private void Setup()
        {
            _curConfig = AssetItemMaker.LoadConfig();
        }

        #endregion

        #region OnGUI

        private bool _isDirty;
        private Vector2 _objectScrollPosition = new Vector2();

        private readonly List<AssetItemTaskConfig.CreatorTask> _pendingDeleteList =
            new List<AssetItemTaskConfig.CreatorTask>();

        void OnGUI()
        {
            if (_curConfig == null)
                return;

            EditorGUI.BeginChangeCheck();

            EditorHelper.VerticalLayout(() =>
            {
                DrawCreatorTaskList(_curConfig.TaskList);

                DeletePendingItem();

                EditorHelper.SpaceLayout(3);
            });

            _isDirty = EditorGUI.EndChangeCheck();

            if (_isDirty)
            {
                EditorUtility.SetDirty(_curConfig);
                _isDirty = false;
            }

            GUIHelper.DrawButton("Edit API Class Config", () => { Selection.activeObject = _curConfig; },
                Color.gray);

            GUIHelper.DrawButton("Add Task", () =>
            {
                _curConfig.TaskList.Add(new AssetItemTaskConfig.CreatorTask());
                _isDirty = true;
            }, Color.blue);

            GUIHelper.DrawButton("Execute", AssetItemMaker.UpdateAll, Color.green);
        }

        private void DrawCreatorTaskList(List<AssetItemTaskConfig.CreatorTask> list)
        {
            EditorHelper.VerticalLayout(() =>
            {
                _objectScrollPosition =
                    EditorGUILayout.BeginScrollView(_objectScrollPosition, GUILayout.ExpandHeight(false));

                // Draw Items
                foreach (AssetItemTaskConfig.CreatorTask task in list)
                {
                    EditorHelper.HorizontalLayout(() =>
                    {
                        EditorGUILayout.LabelField($"Type:{task.Type}", GUILayout.Width(200f));
                        EditorGUILayout.LabelField($"Path:{task.AssetPath}", GUILayout.Width(300f));

                        task.mForceCheckAssetBundle =
                            EditorGUILayout.Toggle("CheckAssetBundle", task.mForceCheckAssetBundle);

                        GUIHelper.DrawButton("Bind Folder",
                            () =>
                            {
                                task.SrcAbsolutePath =
                                    EditorUtility.OpenFolderPanel("Select Asset Folder", task.SrcAbsolutePath, "");
                            }, Color.green);
                    });

                    EditorGUILayout.LabelField($"Source Code Name:{task.CodeClassName}");

                    task.mSearchPattern =
                        EditorHelper.DrawStringField("Search Pattern", task.mSearchPattern, 100f, 400f);

                    GUIHelper.DrawButton("Delete", () =>
                    {
                        if (EditorHelper.SimpleEnsureDialog())
                            _pendingDeleteList.Add(task);
                    }, Color.red);
                }

                EditorGUILayout.EndScrollView();
            });
        }

        private void DeletePendingItem()
        {
            if (_pendingDeleteList != null)
            {
                // delete pending items
                foreach (var item in _pendingDeleteList)
                {
                    if (_curConfig.TaskList.Contains(item))
                    {
                        _curConfig.TaskList.Remove(item);
                        _isDirty = true;
                    }
                }

                _pendingDeleteList.Clear();
            }
        }

        #endregion
    }
}