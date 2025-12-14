using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameClass
{
    /// <summary>
    /// 标记该类型在UIView目录中对应Prefab资源的名称,名称不区分大小写且不需要后缀名
    /// </summary>
    public class UIViewModelAttribute : Attribute
    {
        public string UIViewAssetName { get; private set; }
        public EnumUIType UIType { get; private set; }
        public bool IsDisnavigatePage { get; private set; }
        /// <summary>
        /// 标记该类型在UIView目录中对应Prefab资源的名称,名称不区分大小写且不需要后缀名
        /// <para>注意,标签的任何修改,都需要重新生成UI清单才生效</para>
        /// </summary>
        /// <param name="uiViewAssetName"></param>
        public UIViewModelAttribute(string uiViewAssetName, EnumUIType uiType, bool isDisnavigatePage = false)
        {
            UIViewAssetName = uiViewAssetName;
            UIType = uiType;
            IsDisnavigatePage = isDisnavigatePage;
        }
    }
}

