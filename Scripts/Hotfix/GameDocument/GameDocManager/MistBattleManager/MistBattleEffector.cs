using ETModel;
using GameClass;
using GPCommon;
using Spine.Unity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public class MistBattleEffector
    {
        private GameObjectPool m_buffEffectPool;
        private Dictionary<string, GameObject> m_EffectTemplate = new Dictionary<string, GameObject>();

        private GameObjectPool m_spineModelPool;
        private Dictionary<string, GameObject> m_SpineTemplate = new Dictionary<string, GameObject>();

        public void Dispose()
        {
            m_EffectTemplate.Clear();
            GameObject.Destroy(m_buffEffectPool);
            GameDocument.Instance.ResourcesManager.UnloadBundle(ProjectStringConfig.BUNDLE_NAME_MIST_EFFECT);

            foreach (var key in m_SpineTemplate.Keys)
            {
                var abName = GameDocument.Instance.MistBattleManager.GetMistSpineBundleName(key);
                GameDocument.Instance.ResourcesManager.UnloadBundle(abName);
            }
            m_SpineTemplate.Clear();
            GameObject.Destroy(m_spineModelPool);
        }

        public void Init(Transform poolParent)
        {
            m_buffEffectPool = GameObjectPool.CreateSetActivePool("BuffEffectPool", poolParent);
            GameDocument.Instance.ResourcesManager.LoadBundle(ProjectStringConfig.BUNDLE_NAME_MIST_EFFECT);

            m_spineModelPool = GameObjectPool.CreateSetActivePool("MistSpinePool", poolParent);
        }

        public void ReleaseSpine(GameObject spine)
        {
            m_spineModelPool.Release(spine);
        }

        public void ReleaseEffect(GameObject effectGo)
        {
            m_buffEffectPool.Release(effectGo);
        }

        public GameObject GetBuffEffect(int buffId)
        {
            var buffCfg = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistBuffConfig>()["id"][buffId];
            if (buffCfg != null && !string.IsNullOrWhiteSpace(buffCfg.effect))
            {
                return GetEffect(buffCfg.effect);
            }

            return null;
        }

        public GameObject GetBuffShowEffect(int buffId)
        {
            var buffCfg = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistBuffConfig>()["id"][buffId];
            if (buffCfg != null && !string.IsNullOrWhiteSpace(buffCfg.showeffect))
            {
                return GetEffect(buffCfg.showeffect);
            }

            return null;
        }

        public GameObject GetEffect(string effectPrefabName)
        {
            if (string.IsNullOrWhiteSpace(effectPrefabName)) return null;

            if (!m_EffectTemplate.TryGetValue(effectPrefabName, out GameObject effectGo))
            {
                effectGo = GameDocument.Instance.ResourcesManager.GetAsset(ProjectStringConfig.BUNDLE_NAME_MIST_EFFECT, effectPrefabName) as GameObject;
                m_EffectTemplate.Add(effectPrefabName, effectGo);
            }

            return effectGo != null ? m_buffEffectPool.Get(effectGo, null) : null;
        }

        public GameObject GetSpine(string spineName)
        {
            if (string.IsNullOrWhiteSpace(spineName)) return null;

            if (!m_SpineTemplate.TryGetValue(spineName, out GameObject spineGo))
            {
                var abName = GameDocument.Instance.MistBattleManager.GetMistSpineBundleName(spineName);
                GameDocument.Instance.ResourcesManager.LoadBundle(abName);
                spineGo = GameDocument.Instance.ResourcesManager.GetAsset(abName, spineName) as GameObject;
                m_SpineTemplate.Add(spineName, spineGo);
            }

            return spineGo != null ? m_spineModelPool.Get(spineGo, null) : null;
        }
    }
}
