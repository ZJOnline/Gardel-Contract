using UnityEngine;
using UnityEditor;
using System.Collections;
using System.Collections.Generic;

namespace GPCommon
{
    public class FindReference : EditorWindow
    {
        static public FindReference instance;
        Vector2 mScroll = Vector2.zero;
        public Dictionary<string, List<string>> dict;

        void OnEnable()
        {
            instance = this;
        }

        void OnDisable()
        {
            instance = null;
        }

        void OnGUI()
        {
            if (dict == null)
            {
                return;
            }

            mScroll = GUILayout.BeginScrollView(mScroll);

            List<string> list = dict["prefab"];
            if (list != null && list.Count > 0)
            {
                if (DrawHeader("Prefab", "Prefab", false, false))
                {
                    foreach (string item in list)
                    {
                        GameObject go = AssetDatabase.LoadAssetAtPath(item, typeof(GameObject)) as GameObject;
                        EditorGUILayout.ObjectField("Prefab", go, typeof(GameObject), false);
                    }
                }

                list = null;
            }


            list = dict["cs"];
            if (list != null && list.Count > 0)
            {
                if (DrawHeader("Script", "Script", false, false))
                {
                    foreach (string item in list)
                    {
                        MonoScript go = AssetDatabase.LoadAssetAtPath(item, typeof(MonoScript)) as MonoScript;
                        EditorGUILayout.ObjectField("Script", go, typeof(MonoScript), false);
                    }
                }

                list = null;
            }

            GUILayout.EndScrollView();
            //NGUIEditorTools.DrawList("Objects", list.ToArray(), "");
        }

        static public bool DrawHeader (string text, string key, bool forceOn, bool minimalistic)
        {
            bool state = EditorPrefs.GetBool(key, true);

            if (!minimalistic) GUILayout.Space(3f);
            if (!forceOn && !state) GUI.backgroundColor = new Color(0.8f, 0.8f, 0.8f);
            GUILayout.BeginHorizontal();
            GUI.changed = false;

            if (minimalistic)
            {
                if (state) text = "\u25BC" + (char)0x200a + text;
                else text = "\u25BA" + (char)0x200a + text;

                GUILayout.BeginHorizontal();
                GUI.contentColor = EditorGUIUtility.isProSkin ? new Color(1f, 1f, 1f, 0.7f) : new Color(0f, 0f, 0f, 0.7f);
                if (!GUILayout.Toggle(true, text, "PreToolbar2", GUILayout.MinWidth(20f))) state = !state;
                GUI.contentColor = Color.white;
                GUILayout.EndHorizontal();
            }
            else
            {
                text = "<b><size=11>" + text + "</size></b>";
                if (state) text = "\u25BC " + text;
                else text = "\u25BA " + text;
                if (!GUILayout.Toggle(true, text, "dragtab", GUILayout.MinWidth(20f))) state = !state;
            }

            if (GUI.changed) EditorPrefs.SetBool(key, state);

            if (!minimalistic) GUILayout.Space(2f);
            GUILayout.EndHorizontal();
            GUI.backgroundColor = Color.white;
            if (!forceOn && !state) GUILayout.Space(3f);
            return state;
        }

        /// <summary>
        /// 根据脚本查找引用的对象
        /// </summary>
        [MenuItem("Assets/Wiker/Find Script Reference", false, 0)]
        static public void FindScriptReference()
        {
            //EditorWindow.GetWindow<UIAtlasMaker>(false, "Atlas Maker", true).Set();
            //Debug.Log("Selected Transform is on " + Selection.activeObject.name + ".");
            //foreach(string guid in Selection.assetGUIDs){

            //    Debug.Log("GUID " + guid);

            //}
            ShowProgress(0, 0, 0);
            string curPathName = AssetDatabase.GetAssetPath(Selection.activeObject.GetInstanceID());

            Dictionary<string, List<string>> dic = new Dictionary<string, List<string>>();
            List<string> prefabList = new List<string>();
            List<string> scriptList = new List<string>();
            List<string> levelList = new List<string>();

            string[] allGuids = AssetDatabase.FindAssets("t:Prefab t:Scene", new string[] {"Assets"});
            int i = 0;
            foreach (string guid in allGuids)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                string[] names = AssetDatabase.GetDependencies(new string[] {assetPath}); //依赖的东东
                foreach (string name in names)
                {
                    if (name.Equals(curPathName))
                    {
                        //Debug.Log("Refer:" + assetPath);
                        if (assetPath.EndsWith(".prefab"))
                        {
                            prefabList.Add(assetPath);
                            break;
                        }
                        else if (assetPath.EndsWith(".cs"))
                        {
                            scriptList.Add(assetPath);
                            break;
                        }
                    }
                }

                ShowProgress((float) i / (float) allGuids.Length, allGuids.Length, i);
                i++;
            }

            dic.Add("prefab", prefabList);
            dic.Add("cs", scriptList);
            EditorUtility.ClearProgressBar();
            EditorWindow.GetWindow<FindReference>(false, "Object Reference", true).Show();

            //foreach (KeyValuePair<string, BetterList<string>> d in allUIDic)
            //{
            //    foreach (string s in d.Value)
            //    {
            //        Debug.Log(d.Key + "=" + s);
            //    }
            //}

            if (FindReference.instance.dict != null) FindReference.instance.dict.Clear();
            FindReference.instance.dict = dic;

            //string[] path = new string[1];
            //path[0] = AssetDatabase.GetAssetPath(Selection.activeObject.GetInstanceID());
            //string[] names = AssetDatabase.GetDependencies(path);  //依赖的东东
            //foreach (string name in names)
            //{
            //    Debug.Log("Name:"+name);
            //}
        }

        public static void ShowProgress(float val, int total, int cur)
        {
            EditorUtility.DisplayProgressBar("Searching",
                string.Format("Finding ({0}/{1}), please wait...", cur, total), val);
        }

        /// <summary>
        /// 查找对象引用的类型
        /// </summary>
        [MenuItem("Assets/Wiker/Find Object Dependencies", false, 0)]
        public static void FindObjectDependencies()
        {
            ShowProgress(0, 0, 0);
            Dictionary<string, List<string>> dic = new Dictionary<string, List<string>>();
            List<string> prefabList = new List<string>();
            List<string> scriptList = new List<string>();
            string curPathName = AssetDatabase.GetAssetPath(Selection.activeObject.GetInstanceID());
            string[] names = AssetDatabase.GetDependencies(new string[] {curPathName}); //依赖的东东
            int i = 0;
            foreach (string name in names)
            {
                if (name.EndsWith(".prefab"))
                {
                    prefabList.Add(name);
                }
                else if (name.EndsWith(".cs"))
                {
                    scriptList.Add(name);
                }

                UnityEngine.Debug.Log("Dependence:" + name);
                ShowProgress((float) i / (float) names.Length, names.Length, i);
                i++;
            }

            dic.Add("prefab", prefabList);
            dic.Add("cs", scriptList);
            //deps.Sort(Compare);
            EditorWindow.GetWindow<FindReference>(false, "Object Dependencies", true).Show();
            if (FindReference.instance.dict != null) FindReference.instance.dict.Clear();
            FindReference.instance.dict = dic;
            EditorUtility.ClearProgressBar();
        }
    }
}