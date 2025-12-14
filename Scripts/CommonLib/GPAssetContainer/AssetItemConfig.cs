using System;
using System.Collections.Generic;
using UnityEngine;

namespace GPCommon
{
    public class AssetItemConfig : ScriptableObject
    {
        public List<AssetItem> Items = new List<AssetItem>();
    }

    [Serializable]
    public class AssetItem
    {
        public string ItemName;
        public string ItemFilePath => AssetPath.ToAbsolutePath();
        public string AssetPath;
        public string AssetBundleName;
        public string SpriteAtlasName;
        public string AssetTypeName;

        public override string ToString()
        {
            return AssetPath;
        }
    }
}