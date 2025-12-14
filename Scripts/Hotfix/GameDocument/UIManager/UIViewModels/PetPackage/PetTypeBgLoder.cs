/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/11/19 14:41:10
* 文件名：PetTypeBgLoder
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    /// <summary>
    ///  按照宠物种族加载背景
    /// </summary>
    public class PetTypeBgLoder : UIControllerBase
    {
        /// <summary>
        /// 是否是展示属性面板的背景
        /// </summary>
        [UISerializable]
        public bool IsShowProperty = true;
        GameObject prefab;
        string m_prefabName;
        const string keyStr = "pettype";
        protected override void OnDispose()
        {
            base.OnDispose();
            if (prefab != null)
            {
                ResourcesUtils.DestroyTemplatePrefab(m_prefabName, prefab);
            }
        }
        public void SetPetType(int petType)
        {
            var config = GameDocument.Instance.ExcelLoader.GetExcelData<PetTypeCfg>()[keyStr][petType];
            string prefabName = default;
            if (IsShowProperty)
            {
                prefabName = config.propertybgprefab;
            }
            else
            {
                prefabName = config.viewbgprefab;
            }
            LoadTemplatePrefab(prefabName);
        }
        public void LoadTemplatePrefab(string prefabName)
        {
            if (prefab != null && prefabName != m_prefabName)
            {
                ResourcesUtils.DestroyTemplatePrefab(m_prefabName, prefab);
                prefab = null;
            }
            m_prefabName = prefabName;
            if (prefab == null)
                prefab = ResourcesUtils.LoadTemplatePrefab(prefabName, gameObject.transform);
        }
    }
}