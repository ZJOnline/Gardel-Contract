using UnityEngine;
using System.Collections.Generic;


namespace GPCommon
{
    public class BuildConfig : ScriptableObject
    {
        [System.Serializable]
        public class DefineSymbol
        {
            public string Name;
            public string Desc;
            public string Group;

            public DefineSymbol CloneNewSymbol()
            {
                return new DefineSymbol()
                {
                    Name = Name,
                    Desc = Desc,
                };
            }
        }

        public const string CurConfigResPath = "BuildConfig";
        public static string CurConfigAssetPath => $"Assets/Resources/{CurConfigResPath}.asset";

        public static BuildConfig LoadCurrentBuildConfig()
        {
            var buildConfig = Resources.Load(CurConfigResPath) as BuildConfig;
            return buildConfig;
        }

        public string DefineStr => string.Join(";", DefineList.ToArray());
        public List<string> DefineList = new List<string>();
        public string BundleIdentifier;
        public string ProductName;
        public int BuildNumber; // 运行时查询
        public string BundleVersion; // 运行时查询
        public string PkgURL;   // 整包下载地址
        public string ChannelTag; // 渠道名称
        public string AdType = "0"; //广告类型
        public int BuildOptionInt;
        public bool IsLock;
        public string PackageName;
        public string AttachmentFolderName1;
        public string OriginFileName;
        public string VersionFlowConfig;
        public bool IsIL2CPP;
        public bool BuildAppBundle;
        public int AndroidTargetAPILevel;
        public int PlatformSource;
        public int LanguageType;

        public override string ToString()
        {
            return $"{PackageName} {VersionFlowConfig} ({DefineStr}) il2cpp:{IsIL2CPP} lan:{LanguageType}";
        }
    }
}