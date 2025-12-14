using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GPCommon
{
    public class AssetItemTaskConfig : ScriptableObject
    {
        [System.Serializable]
        public class CreatorTask : AssetItemMaker.IAssetCodeTask
        {
            [SerializeField] public string AssetPath = "";
            [SerializeField] public string mSearchPattern = "*.prefab";
            [SerializeField] public bool mForceCheckAssetBundle = true;

            public string SrcAbsolutePath
            {
                get { return AssetPath.ToAbsolutePath(); }
                set { AssetPath = value.ToUnityAssetsPath(); }
            }

            public string ConfigName => Path.GetFileNameWithoutExtension(SrcAbsolutePath);
            public bool ForceCheckAssetBundle => mForceCheckAssetBundle;

            public string SearchPattern => mSearchPattern;

            public AssetItemMaker.ContainerType Type => IsUnderResourcesFolder
                ? AssetItemMaker.ContainerType.Resources
                : AssetItemMaker.ContainerType.BundledAsset;


            public string CodeClassName => $"AC_{ConfigName}";

            public string EditorCodeClassName => $"AC_{ConfigName}_Editor";

            private bool IsUnderResourcesFolder =>
                !string.IsNullOrEmpty(AssetPath) && AssetPath.Contains("/Resources/");

            public string GetLoadingPath(string itemFilePath)
            {
                return Type == AssetItemMaker.ContainerType.BundledAsset
                    ? itemFilePath.ToUnityAssetsPath()
                    : itemFilePath.ToUnityResPath();
            }
        }


        [System.Serializable]
        public class APIClassTask
        {
            public string NameSpace;
            public string OutputPath;
        }

        public List<CreatorTask> TaskList = new List<CreatorTask>();
        public List<APIClassTask> APIClassTaskList = new List<APIClassTask>()
        {
            new APIClassTask()
            {
                NameSpace = null,
                OutputPath = AssetContainer.ConfigFolderPath,
            }
        };
    }
}