using GameClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETHotfix
{
    public static class ResourcesUtils
    {
        /// <summary>
        /// 加载模板里的预制。
        /// </summary>
        /// <param name="prefabName"></param>
        /// <param name="parent"></param>
        /// <returns></returns>
        public static GameObject LoadTemplatePrefab(string prefabName, Transform parent)
        {
            var abName = prefabName + ProjectStringConfig.SUFFIX_UITEMPLATE;
            GameDocument.Instance.ResourcesManager.LoadBundle(abName);
            var go = GameDocument.Instance.ResourcesManager.GetAsset(abName, prefabName) as GameObject;
            go = GameObject.Instantiate(go, parent);
            go.name = prefabName;
            return go;
        }
        public static void DestroyTemplatePrefab(string prefabName, GameObject gameObject)
        {
            var abName = prefabName + ProjectStringConfig.SUFFIX_UITEMPLATE;
            GameDocument.Instance.ResourcesManager.UnloadBundle(abName);
            GameObject.Destroy(gameObject);
        }
    }
}
