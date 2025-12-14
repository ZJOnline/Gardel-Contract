using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.IO;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;
using Process = System.Diagnostics.Process;

namespace GPCommon
{
    public static class EditorHelper
    {
        public static void SimpleTipsDialog(string info)
        {
            SimpleTipsDialog("Tips", info);
        }

        public static void SimpleTipsDialog(string title, string info)
        {
            EditorUtility.DisplayDialog(title, info, "ok");
        }

        public static void SimpleTipsProgressBar(string info)
        {
            SimpleTipsProgressBar("tips", info);
        }

        public static void SimpleTipsProgressBar(string title, string info)
        {
            EditorUtility.DisplayProgressBar(title, info, 0f);
        }

        public static bool SimpleEnsureDialog(string info = null)
        {
            var message = info ?? "are you sure?";
            Debug.LogWarning("SimpleEnsureDialog::" + info);
            return EditorUtility.DisplayDialog("tips", message, "ok", "cancel");
        }

        public static void SpaceLayout(int count = 1)
        {
            for (var i = 0; i < count; i++)
                EditorGUILayout.Space();
        }

        public static void VerticalLayout(Action action)
        {
            EditorGUILayout.BeginVertical();
            action();
            EditorGUILayout.EndVertical();
        }

        public static void HorizontalLayout(Action action)
        {
            EditorGUILayout.BeginHorizontal();
            action();
            EditorGUILayout.EndHorizontal();
        }

        public static void Log2File(string info, string filePath)
        {
            if (info.IsNullOrEmpty())
                return;

            using (var writer = new StreamWriter(filePath, true))
            {
                writer.WriteLine(info);
            }

            Debug.Log(info);
        }

        /// <summary>
        /// Check & Create path
        /// </summary>
        public static void PreparePath(string path, bool isFolder = false)
        {
            var t = isFolder ? path : Path.GetDirectoryName(path);

            // Check if directory exist
            if (!Directory.Exists(t))
            {
                // Create it
                Directory.CreateDirectory(t);
            }
        }

        public static bool ValidateFolder(string path)
        {
            return !string.IsNullOrEmpty(path) && Directory.Exists(path);
        }

        public static void ResetFolder(string path, bool create = true)
        {
            if (ValidateFolder(path))
            {
                Debug.Log($"Delete{path}");
                Directory.Delete(path, true);
            }

            if (create)
            {
                AssetDatabase.Refresh();
                Directory.CreateDirectory(path);
            }
        }

        public static void DirectoryCopy(string sourceDirName, string destDirName, bool copySubDirs)
        {
            // Get the subdirectories for the specified directory.
            var dir = new DirectoryInfo(sourceDirName);

            if (!dir.Exists)
            {
                throw new DirectoryNotFoundException(
                    "Source directory does not exist or could not be found: "
                    + sourceDirName);
            }

            var dirs = dir.GetDirectories();
            // If the destination directory doesn't exist, create it.
            if (!Directory.Exists(destDirName))
            {
                Directory.CreateDirectory(destDirName);
            }

            // Get the files in the directory and copy them to the new location.
            var files = dir.GetFiles();
            for (var i = 0; i < files.Length; i++)
            {
                var file = files[i];
                var tempPath = Path.Combine(destDirName, file.Name);

                EditorUtility.DisplayProgressBar("DirectoryCopy...", tempPath,
                    files.PercentByIndex(i));

                file.CopyTo(tempPath, true);
            }

            // If copying subdirectories, copy them and their contents to new location.
            if (copySubDirs)
            {
                foreach (var subdir in dirs)
                {
                    var temppath = Path.Combine(destDirName, subdir.Name);
                    DirectoryCopy(subdir.FullName, temppath, copySubDirs);
                }
            }

            EditorUtility.ClearProgressBar();
        }

        public static bool DirectoriesAreIdentical(string pathA, string pathB)
        {
            var dir1 = new DirectoryInfo(pathA);
            var dir2 = new DirectoryInfo(pathB);

            // Take a snapshot of the file system.
            IEnumerable<FileInfo> list1 = dir1.GetFiles("*.*", SearchOption.AllDirectories);
            IEnumerable<FileInfo> list2 = dir2.GetFiles("*.*", SearchOption.AllDirectories);

            // This query determines whether the two folders contain
            // identical file lists, based on the custom file comparer
            // that is defined in the FileCompare class.
            // The query executes immediately because it returns a bool.
            var areIdentical = list1.SequenceEqual(list2, new FileCompare());
            return areIdentical;
        }

        public static bool ValidateFile(string path)
        {
            return !string.IsNullOrEmpty(path) && File.Exists(path);
        }

        public static string SearchFile(string fileName, string dir = null)
        {
            var d = dir.IsNullOrEmpty() ? Environment.CurrentDirectory : dir;
            var files = Directory.GetFiles(d, fileName, SearchOption.AllDirectories);

            return files.Length != 0 ? files[0] : null;
        }

        public static string QuickSearchFile(string fileName)
        {
            var path = EditorPrefs.GetString($"QuickSearchFile_{fileName}");

            if (File.Exists(path) && Path.GetFileName(path) == fileName && path.Contains(Environment.CurrentDirectory))
            {
                Debug.Log($"QuickSearchFile::{path} cache:true");
                return path;
            }

            path = SearchFile(fileName);
            if (path != null)
            {
                EditorPrefs.SetString($"QuickSearchFile_{fileName}", path);
            }

            Debug.Log($"QuickSearchFile::{path} cache:false");

            return path;
        }

        public static void NavigateProjectView(string targetFolder)
        {
            var results =
                SearchAssets<Object>(targetFolder.ToAbsolutePath());

            if (results.Count > 0)
            {
                Selection.activeObject = results[0];
            }
            else
            {
                Selection.activeObject = AssetDatabase.LoadAssetAtPath<Object>(targetFolder);
            }
        }

        public static List<T> SearchAssets<T>(string folderAbsPath, SearchOption option = SearchOption.AllDirectories,
            Func<string, bool> assetNameCheck = null) where T : Object
        {
            // Find textures
            var paths = folderAbsPath.SearchFiles("*.*", option).Select(x => x.ToUnityAssetsPath()).ToList();
            var result = new List<T>();

            paths.ForEach(x =>
            {
                var assetName = Path.GetFileNameWithoutExtension(x);
                if (assetNameCheck != null && !assetNameCheck(assetName)) return;

                var t = AssetDatabase.GetMainAssetTypeAtPath(x);

                if (t != null &&
                    (t == typeof(T) || t.IsSubclassOf(typeof(T))))
                {
                    var content = AssetDatabase.LoadAssetAtPath<T>(x);
                    if (content != null)
                        result.Add(content);
                }
            });

            return result;
        }

        public static bool ToggleByListContains<T>(T item, List<T> list)
        {
            var enabled = EditorGUILayout.Toggle(list.Contains(item), GUILayout.Width(100));

            if (enabled && !list.Contains(item))
                list.Add(item);
            else if (!enabled && list.Contains(item))
                list.Remove(item);

            return enabled;
        }

        public static void DrawLabel(string label, Color color, int fontSize = -1)
        {
            var previous = GUI.color;
            GUI.color = color;

            if (fontSize != -1)
            {
                var font = new GUIStyle(GUI.skin.label)
                {
                    fontSize = fontSize
                };

                EditorGUILayout.LabelField(label, font, GUILayout.Height(fontSize + 6));
            }
            else
            {
                EditorGUILayout.LabelField(label);
            }

            GUI.color = previous;
        }

        public static string DrawStringField(string label, string content, float labelWidth = -1f,
            float contentWidth = -1f)
        {
            HorizontalLayout(() =>
            {
                if (labelWidth == -1f)
                {
                    EditorGUILayout.LabelField($"{label}: ");
                }
                else
                {
                    EditorGUILayout.LabelField($"{label}: ", GUILayout.Width(labelWidth));
                }

                if (contentWidth == -1f)
                {
                    content = EditorGUILayout.TextField(content);
                }
                else
                {
                    content = EditorGUILayout.TextField(content, GUILayout.Width(contentWidth));
                }
            });

            return content?.Trim();
        }

        public static string DrawPopupField(string label, string content, string[] contents,
            float labelWidth = -1f)
        {
            var index = Mathf.Clamp(contents.ToList().IndexOf(content), 0, contents.Length);
            var newIndex = DrawPopupField(label, index, contents, labelWidth);

            return contents[newIndex];
        }

        public static int DrawPopupField(string label, int index, string[] contents,
            float labelWidth = -1f)
        {
            var newIndex = 0;

            HorizontalLayout(() =>
            {
                if (labelWidth == -1f)
                {
                    EditorGUILayout.LabelField($"{label}: ");
                }
                else
                {
                    EditorGUILayout.LabelField($"{label}: ", GUILayout.Width(labelWidth));
                }

                newIndex = EditorGUILayout.Popup(index, contents);
            });

            return newIndex;
        }

        public static int DrawIntField(string label, int content, float width = -1f)
        {
            HorizontalLayout(() =>
            {
                if (width == -1)
                {
                    EditorGUILayout.LabelField($"{label}: ");
                }
                else
                {
                    EditorGUILayout.LabelField($"{label}: ", GUILayout.Width(width));
                }

                content = EditorGUILayout.IntField(content);
            });

            return content;
        }

        public static float DrawFloatField(string label, float content, float width = -1f)
        {
            HorizontalLayout(() =>
            {
                if (width == -1)
                {
                    EditorGUILayout.LabelField($"{label}: ");
                }
                else
                {
                    EditorGUILayout.LabelField($"{label}: ", GUILayout.Width(width));
                }

                content = EditorGUILayout.FloatField(content);
            });

            return content;
        }

        public static bool IsStartAsNumber(string content)
        {
            var s = content[0];
            var isMatch = Regex.IsMatch(s.ToString(), @"[0-9]");
            return isMatch;
        }

        public static List<string> GetBatchModeCommandlineArgs()
        {
            var args = Environment.GetCommandLineArgs();
            var result = new List<string>();

            var start = false;
            for (var i = 0; i < args.Length; i++)
            {
                var s = args[i];
                if (start)
                {
                    if (s.StartsWith("-"))
                        return result;
                    result.Add(s);
                }
                else
                {
                    if (s == "-executeMethod")
                    {
                        i++; // Skip method name
                        start = true;
                    }
                }
            }

            return result;
        }

        public static bool IsLegalVariableName(string content)
        {
            return !Regex.IsMatch(content, @"[^\w+$]") && !IsStartAsNumber(content);
        }

        public static string ClampVersionNumber(string version)
        {
            var arr = version.Split('.');
            if (arr.Length <= 3) return version;

            var newArr = arr.ToList().GetRange(0, 3).ToArray();
            var newVersion = string.Join(".", newArr);
            return newVersion;
        }

        public static bool ProcessCmdCommand(string cmd, string argument = null, bool wait = true)
        {
            Debug.Log(
                $"cmd:{cmd.Colored("green")} argument:{argument.Colored("green")} wait:{wait.ToString().Colored("green")}");

            if (SystemInfo.operatingSystemFamily == OperatingSystemFamily.MacOSX)
            {
                var command = argument == null ? cmd : $"{cmd} {argument}";
                var tempFileName = "ProcessCmdCommand.sh";
                File.WriteAllText(tempFileName, command);

                var process = new Process
                {
                    StartInfo =
                    {
                        FileName = "/bin/bash",
                        Arguments = tempFileName,
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true
                    }
                };

                process.Start();

                var outputInfo = process.StandardOutput.ReadToEnd();
                var outputError = process.StandardError.ReadToEnd();
                process.WaitForExit();
                var exitCode = process.ExitCode;

                if (!outputInfo.IsNullOrEmpty())
                    Debug.Log(outputInfo);

                if (!outputError.IsNullOrEmpty())
                    Debug.LogWarning(outputError);

                // File.Delete(tempFileName);

                return exitCode == 0;
            }
            else if (SystemInfo.operatingSystemFamily == OperatingSystemFamily.Windows)
            {
                var start = new ProcessStartInfo(cmd)
                {
                    Arguments = argument,
                    CreateNoWindow = false,
                    ErrorDialog = true,
                    UseShellExecute = true,
                    RedirectStandardOutput = false,
                    RedirectStandardError = false,
                    RedirectStandardInput = false,
                };

                var p = Process.Start(start);
                if (p == null) return false;

                if (wait)
                {
                    p.WaitForExit();
                    var exitCode = p.ExitCode;
                    p.Close();
                    return exitCode == 0;
                }
                else
                {
                    return true;
                }
            }
            else
            {
                throw new Exception("unknown operatingSystemFamily");
            }
        }

        public static void ChangeAssetBundleName(string assetPath, string bundleName, bool refresh = true)
        {
            var importer =
                AssetImporter.GetAtPath(assetPath);

            if (importer == null || importer.assetBundleName == bundleName) return;

            importer.assetBundleName = bundleName;

            // Force reimport with all children
            if (refresh) AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ImportRecursive);
        }

        /// <summary>
        /// Load | Create | Update
        /// </summary>
        public static T DoScriptableAsset<T>(string desPath, Action<T> update = null, bool refresh = true)
            where T : ScriptableObject
        {
            // Check if exist
            var t = AssetDatabase.LoadAssetAtPath<T>(desPath);
            if (t == null)
            {
                // Prepare directory
                PreparePath(desPath);

                // Create instance
                var asset = ScriptableObject.CreateInstance<T>();

                // Create asset and load
                AssetDatabase.CreateAsset(asset, desPath);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                t = AssetDatabase.LoadAssetAtPath<T>(desPath);
            }

            if (update != null)
            {
                update(t);

                EditorUtility.SetDirty(t);

                if (refresh)
                {
                    AssetDatabase.SaveAssets();
                    AssetDatabase.Refresh();
                }
            }

            return t;
        }

        public static T DoScriptableAsset<T>(string desPath, T sourceAsset) where T : ScriptableObject
        {
            return DoScriptableAsset<T>(desPath, (t) => { EditorUtility.CopySerialized(sourceAsset, t); });
        }

        /// <summary>
        /// Create | Update
        /// </summary>
        public static void UpdatePrefab(string prefabPath, GameObject go)
        {
            var prefab = (GameObject) AssetDatabase.LoadAssetAtPath(prefabPath, typeof(GameObject));
            if (prefab == null)
            {
                prefab = new GameObject();
                PrefabUtility.CreatePrefab(prefabPath, go);
            }
            else
            {
                PrefabUtility.ReplacePrefab(go, prefab);
            }

            Object.DestroyImmediate(go);
        }

        public static string HttpGet(string url)
        {
            Debug.Log("HttpGet:" + url);

            var result = "";
            var req = (HttpWebRequest) WebRequest.Create(url);
            var resp = (HttpWebResponse) req.GetResponse();
            var stream = resp.GetResponseStream();
            try
            {
                using (StreamReader reader = new StreamReader(stream))
                {
                    result = reader.ReadToEnd();
                }
            }
            finally
            {
                stream.Close();
            }

            return result;
        }

        public static string FormatHttpGetParam(string param)
        {
            /*
                +    URL 中+号表示空格                      %2B   
                空格 URL中的空格可以用+号或者编码           %20 
                /   分隔目录和子目录                        %2F     
                ?    分隔实际的URL和参数                    %3F     
                %    指定特殊字符                           %25     
                #    表示书签                               %23     
                &    URL 中指定的参数间的分隔符             %26     
                =    URL 中指定参数的值                     %3D
            */
            StringBuilder sb = new StringBuilder();
            foreach (char c in param)
            {
                if (c == '+')
                {
                    sb.Append("%2B");
                }
                else if (c == ' ')
                {
                    sb.Append("+");
                }
                else if (c == '?')
                {
                    sb.Append("%3F");
                }
                else if (c == '%')
                {
                    sb.Append("%25");
                }
                else if (c == '#')
                {
                    sb.Append("%23");
                }
                else if (c == '&')
                {
                    sb.Append("%26");
                }
                else if (c == '=')
                {
                    sb.Append("%3D");
                }
                else
                {
                    sb.Append(c);
                }
            }

            return sb.ToString();
        }
    }
}


// This implementation defines a very simple comparison
// between two FileInfo objects. It only compares the name
// of the files being compared and their length in bytes.
class FileCompare : IEqualityComparer<FileInfo>
{
    public FileCompare()
    {
    }

    public bool Equals(FileInfo f1, FileInfo f2)
    {
        return (f1.Name == f2.Name &&
                f1.Length == f2.Length);
    }

    // Return a hash that reflects the comparison criteria. According to the
    // rules for IEqualityComparer<T>, if Equals is true, then the hash codes must
    // also be equal. Because equality as defined here is a simple value equality, not
    // reference identity, it is possible that two or more objects will produce the same
    // hash code.
    public int GetHashCode(FileInfo fi)
    {
        string s = String.Format("{0}{1}", fi.Name, fi.Length);
        return s.GetHashCode();
    }
}