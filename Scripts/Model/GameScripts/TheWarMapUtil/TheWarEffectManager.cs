using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using WarTileTriggers;

namespace ETHotfix
{
    public class TheWarEffectManager
    {
        /// <summary> 特效对象池 </summary>
        private GameObjectPool m_effectPool;
        private TheWarMapController m_controller;

        public TheWarEffectManager(TheWarMapController controller)
        {
            m_effectPool = GameObjectPool.CreateSetActivePool("TheWarEffectPool");
            m_controller = controller;
        }

        /// <summary> 释放指定瓦片实例的所有特效资源 </summary>
        /// <param name="tileInstance"></param>
        public void ReleaseAllEffect(WarTile tileInstance)
        {
            if (tileInstance == null) return;

            foreach (var trigger in tileInstance.TriggerManager.Triggers)
            {
                foreach (var effectGo in trigger.RuntimeEffects)
                {
                    m_effectPool.Release(effectGo);
                }
                trigger.RuntimeEffects.Clear();
            }
        }

        /// <summary> 为指定瓦片分配一个特效资源 </summary>
        public GameObject GetEffect(GameObject effectSource)
        {
            var effectClone = m_effectPool.Get(effectSource, m_controller.transform);

            return effectClone;
        }

        /// <summary> 释放指定瓦片实例的一个特效资源 </summary>
        public void ReleaseEffect(GameObject effectInstance)
        {
            m_effectPool.Release(effectInstance);
        }

        public void Dispose()
        {
            if (m_effectPool != null && m_effectPool.gameObject != null)
            {
                m_effectPool.ClearAll();
                GameObject.Destroy(m_effectPool.gameObject);
            }
            m_effectPool = null;
        }
    }
}
