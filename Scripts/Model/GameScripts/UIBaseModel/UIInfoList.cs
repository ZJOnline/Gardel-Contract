using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameClass
{
    /// <summary>
    /// UI资源名单的数据结构,供UIManager管理UI使用
    /// </summary>
    public class UIInfoList : ScriptableObject
    {
        public List<UIViewModelInfo> UIList = new List<UIViewModelInfo>();
        public List<UIControllerInfo> UIControllerList = new List<UIControllerInfo>();

        [NonSerialized]
        private Dictionary<string, UIViewModelInfo> m_UIListWithTypeNameKey;

        public UIViewModelInfo GetUIViewModelInfoByTypeName(string typeName)
        {
            if (m_UIListWithTypeNameKey == null)
            {
                m_UIListWithTypeNameKey = new Dictionary<string, UIViewModelInfo>();
                foreach (var vmInfo in UIList)
                {
                    if (string.IsNullOrEmpty(vmInfo.ViewModelClassName))
                        continue;
                    m_UIListWithTypeNameKey.Add(vmInfo.ViewModelClassName, vmInfo);
                }
            }

            m_UIListWithTypeNameKey.TryGetValue(typeName, out UIViewModelInfo info);
            return info;
        }

        [NonSerialized]
        private Dictionary<string, UIControllerInfo> m_UIControllerWithTypeNameKey;

        public UIControllerInfo GetUIControllerInfoByTypeName(string typeName)
        {
            if (m_UIControllerWithTypeNameKey == null)
            {
                m_UIControllerWithTypeNameKey = new Dictionary<string, UIControllerInfo>();
                foreach (var clInfo in UIControllerList)
                {
                    if (string.IsNullOrEmpty(clInfo.UIControllerClassName))
                        continue;
                    if (m_UIControllerWithTypeNameKey.ContainsKey(clInfo.UIControllerClassName))
                        continue;
                    m_UIControllerWithTypeNameKey.Add(clInfo.UIControllerClassName, clInfo);
                }
            }

            m_UIControllerWithTypeNameKey.TryGetValue(typeName, out UIControllerInfo info);
            return info;
        }

        [NonSerialized]
        private Dictionary<string, UIControllerInfo> m_UIControllerWithAssetNameKey;

        public UIControllerInfo GetUIControllerInfoByAssetNameKey(string assetName)
        {
            if (m_UIControllerWithAssetNameKey == null)
            {
                m_UIControllerWithAssetNameKey = new Dictionary<string, UIControllerInfo>();
                foreach (var clInfo in UIControllerList)
                {
                    if (string.IsNullOrEmpty(clInfo.UIControllerAssetName))
                        continue;
                    m_UIControllerWithAssetNameKey.Add(clInfo.UIControllerAssetName, clInfo);
                }
            }

            m_UIControllerWithAssetNameKey.TryGetValue(assetName, out UIControllerInfo info);
            return info;
        }
    }

    public enum EnumUIType
    {
        /// <summary> Page类型的UI互斥,同一时间只会存在一个 </summary>
        Page,
        /// <summary> 浮动于Page之上,可以同时存在多个 </summary>
        Window
    }

    [Serializable]
    public class UIViewModelInfo
    {
        /// <summary> UI的Prefab资源Bundle名称 </summary>
        public string ViewAssetBundleName;
        /// <summary> UI的Prefab资源名称 </summary>
        public string ViewAssetName;
        /// <summary> UI的View类型 </summary>
        public EnumUIType ViewType;
        /// <summary> UI对应的VM类名 </summary>
        public string ViewModelClassName;
        /// <summary> 是否是不可导航Page </summary>
        public bool IsDisNavigatePage;
    }

    [Serializable]
    public class UIControllerInfo
    {
        public string UIControllerAssetBundleName;
        public string UIControllerAssetName;
        public string UIControllerClassName;
    }
}
