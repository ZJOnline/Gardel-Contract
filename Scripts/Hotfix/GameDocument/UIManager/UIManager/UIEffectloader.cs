using ETModel;
using GameClass;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETHotfix
{
    public partial class UIEffectloader
    {
        ResourcesComponent m_rc;
        GameObjectPool effectPool;

        private List<GameObject> effectGoInPool = new List<GameObject>();
        private Dictionary<GameObject, string> effect_bundleName = new Dictionary<GameObject, string>();
        private Dictionary<string, int> bundleName_RefCount = new Dictionary<string, int>();

        public UIEffectloader(ResourcesComponent rc, Transform uiRoot)
        {
            m_rc = rc;
            effectPool = GameObjectPool.CreateSetActivePool("UIEffectPool", uiRoot);
        }

        /// <summary>
        /// 释放UIEffectObject资源,相关Bundle,清空内存池
        /// </summary>
        public void Reset()
        {
            foreach (var effectGo in effectGoInPool)
            {
                var bundleName = effect_bundleName[effectGo];
                if (bundleName_RefCount.TryGetValue(bundleName, out int refCount))
                {
                    bundleName_RefCount[bundleName] = refCount - 1;
                    if (bundleName_RefCount[bundleName] == 0)
                    {
                        bundleName_RefCount.Remove(bundleName);
                        m_rc.UnloadBundle(bundleName);
                    }
                }
                else
                {
                    Debug.LogWarning($"释放UIEffectObject资源, {bundleName}无引用计数");
                }
            }
            effectPool.ClearAll();
            effectGoInPool.Clear();
        }

        /// <summary>
        /// 释放一个UI特效资源实例
        /// </summary>
        /// <param name="uiEffectObj"></param>
        public void ReleaseUIEffect(GameObject effectGo)
        {
            if (effectGo == null) return;

            effectPool.Release(effectGo);
            if (!effectGoInPool.Contains(effectGo))
                effectGoInPool.Add(effectGo);
        }

        /// <summary>
        /// 获取一个UI特效资源实例
        /// </summary>
        /// <param name="effectName"></param>
        /// <returns></returns>
        public GameObject GetUIEffect(string effectName, Transform parent)
        {
            var bundleName = (effectName + ProjectStringConfig.SUFFIX_UIEFFECT).BundleNameToLower();
            if (!bundleName_RefCount.ContainsKey(bundleName))
            {
                bundleName_RefCount.Add(bundleName, 0);
                m_rc.LoadBundle(bundleName);
            }

            var effectGo = m_rc.GetAsset(bundleName, effectName) as GameObject;
            if (effectGo == null)
                return null;

            effectGo = effectPool.Get(effectGo, parent);

            effect_bundleName[effectGo] = bundleName;

            if (!effectGoInPool.Remove(effectGo))
            {
                bundleName_RefCount[bundleName] += 1;
            }
            return effectGo;
        }
    }
}
