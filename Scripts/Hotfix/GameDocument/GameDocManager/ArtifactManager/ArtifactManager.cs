using ETHotfix.Proto;
using ETModel;
using Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public class ArtifactManager : GameDocManagerBase, IDelayInitManager
    {
        public const int ArtifactRarity = 7;
        public event Action OnArtifactDataInited;

        private Dictionary<int, ArtifactObject> m_artifactList = new Dictionary<int, ArtifactObject>();
        private Dictionary<UnityEngine.Vector2Int, Excel.ArtifactEnhancePointConfig> m_EnhanceConfig = new Dictionary<UnityEngine.Vector2Int, Excel.ArtifactEnhancePointConfig>();
        ExcelModelBase.MultiKeyDictionary<ArtifactConfig> ArtifactConfigs => GameDocument.Instance.ExcelLoader.GetExcelData<ArtifactConfig>();

        /// <summary> 所有神器提供的属性 </summary>
        public List<ArtifactProperty> AllArtifactPropertiesCache { get; private set; }

        /// <summary>
        /// 每个点位的最大强化等级
        /// </summary>
        private Dictionary<int, int> m_MaxEnhanceLvl = new Dictionary<int, int>();

        Dictionary<int, ArtifactObject> m_artifactMapDic = new Dictionary<int, ArtifactObject>();
        public List<ArtifactObject> ArtifactObjectMapList = new List<ArtifactObject>();
        protected override void OnInit()
        {
            var chhancePointCfgs = GameDoc.ExcelLoader.GetExcelData<Excel.ArtifactEnhancePointConfig>();
            foreach (Excel.ArtifactEnhancePointConfig conf in chhancePointCfgs)
            {
                if (conf.istalent) continue;
                UnityEngine.Vector2Int key = new UnityEngine.Vector2Int(conf.id, conf.level);
                m_EnhanceConfig.Add(key, conf);
                if (!m_MaxEnhanceLvl.ContainsKey(conf.id) || m_MaxEnhanceLvl[conf.id] < conf.level)
                {
                    m_MaxEnhanceLvl[conf.id] = conf.level;
                }
            }

            var artifactCfgs = GameDoc.ExcelLoader.GetExcelData<Excel.ArtifactConfig>();
            foreach (Excel.ArtifactConfig conf in artifactCfgs)
            {
                m_artifactList.Add(conf.key, new ArtifactObject(conf, this));
                ArtifactMapObject mapObj = new ArtifactMapObject(conf, this);
                m_artifactMapDic.Add(conf.key, mapObj);
                ArtifactObjectMapList.Add(mapObj);
            }
        }

        public void UpdateArtifactData(IList<Artifact> protoList)
        {
            foreach (var protoData in protoList)
            {
                if (m_artifactList.TryGetValue(protoData.ArtifactId, out ArtifactObject value))
                {
                    value.UpdateData(protoData);
                }
            }

            UpdateArtifactPropertiesCache();
            OnArtifactDataInited?.Invoke();
        }

        /// <summary> 更新所有神器提供的属性总和数据缓存 </summary>
        public void UpdateArtifactPropertiesCache()
        {
            AllArtifactPropertiesCache = GetAllProperties();
        }

        /// <summary> 获取所有神器提供的属性 </summary>
        /// <returns></returns>
        List<ArtifactProperty> GetAllProperties()
        {
            Dictionary<PetProperty, ArtifactProperty> propDict = null;
            GetStarProperties(ref propDict);
            GetEnhanceProperties(ref propDict);
            GetTalentProperties(ref propDict);

            return propDict.Values.ToList();
        }

        /// <summary> 获取拥有技能的神器是否已激活 </summary>
        /// <param name="skillId"></param>
        /// <returns></returns>
        public bool IsSkillActivited(int skillId)
        {
            foreach (var artifact in m_artifactList.Values)
            {
                if (!artifact.IsLocked && artifact.SkillInfo.SkillID == skillId)
                    return true;
            }

            return false;
        }

        /// <summary> 获取所有神器星级提供的属性 </summary>
        public void GetStarProperties(ref Dictionary<PetProperty, ArtifactProperty> propDict)
        {
            var allArtifact = GameDocument.Instance.ArtifactManager.GetAllArtifact();
            if (propDict == null) propDict = new Dictionary<PetProperty, ArtifactProperty>();
            foreach (var artifact in allArtifact)
            {
                foreach (var property in artifact.StarProperty.Values)
                {
                    if (!propDict.ContainsKey((PetProperty)property.PropertyType))
                        propDict.Add((PetProperty)property.PropertyType, property);
                    else
                        propDict[(PetProperty)property.PropertyType] = propDict[(PetProperty)property.PropertyType].Add(property);
                }
            }
        }

        /// <summary> 获取所有神器天赋提供的属性 </summary>
        public void GetTalentProperties(ref Dictionary<PetProperty, ArtifactProperty> propDict)
        {
            var allArtifact = GameDocument.Instance.ArtifactManager.GetAllArtifact();
            if (propDict == null) propDict = new Dictionary<PetProperty, ArtifactProperty>();

            foreach (var artifact in allArtifact)
            {
                foreach (var property in artifact.TalentProperty.Values)
                {
                    if (!propDict.ContainsKey((PetProperty)property.PropertyType))
                        propDict.Add((PetProperty)property.PropertyType, property);
                    else
                        propDict[(PetProperty)property.PropertyType] = propDict[(PetProperty)property.PropertyType].Add(property);
                }
            }
        }

        /// <summary> 获取所有神器强化提供的属性 </summary>
        public void GetEnhanceProperties(ref Dictionary<PetProperty, ArtifactProperty> propDict)
        {
            var allArtifact = GameDocument.Instance.ArtifactManager.GetAllArtifact();
            if (propDict == null) propDict = new Dictionary<PetProperty, ArtifactProperty>();

            foreach (var artifact in allArtifact)
            {
                foreach (var property in artifact.EnhanceProperty.Values)
                {
                    if (!propDict.ContainsKey((PetProperty)property.PropertyType))
                        propDict.Add((PetProperty)property.PropertyType, property);
                    else
                        propDict[(PetProperty)property.PropertyType] = propDict[(PetProperty)property.PropertyType].Add(property);
                }
            }
        }

        public List<ArtifactObject> GetAllArtifact()
        {
            return m_artifactList.Values.ToList();
        }

        public ArtifactObject GetArtifact(int artifactId)
        {
            return m_artifactList[artifactId];
        }

        /// <summary> 获取强化点位配置表 </summary>
        /// <param name="id"></param>
        /// <param name="level"></param>
        /// <returns></returns>
        public Excel.ArtifactEnhancePointConfig GetEnhanceConfig(int id, int level)
        {
            m_EnhanceConfig.TryGetValue(new UnityEngine.Vector2Int(id, level), out Excel.ArtifactEnhancePointConfig value);
            return value;
        }
        /// <summary>
        /// 获得已解锁的神器信息
        /// </summary>
        /// <returns></returns>
        public List<SimpleArtifact> GetUnlockArtifacts()
        {
            List<SimpleArtifact> list = new List<SimpleArtifact>();
            foreach (var it in m_artifactList)
            {
                if (!it.Value.IsLocked)
                {
                    list.Add(new SimpleArtifact() { ArtifactId = it.Key, EnhanceLv = it.Value.EnhanceLevel, StarLv = it.Value.StarLevel });
                }
            }
            return list;
        }
        public Excel.ArtifactConfig GetHotfix_ArtifactConfig(int id)
        {
            return ArtifactConfigs["key"][id];
        }
        public int GetMaxEnhanceLvl(int pointId)
        {
            if (m_MaxEnhanceLvl.ContainsKey(pointId))
            {
                return m_MaxEnhanceLvl[pointId];
            }
            return default;
        }
        public ArtifactObject GetArtifactMapObject(int id)
        {
            if (m_artifactMapDic.ContainsKey(id))
            {
                return m_artifactMapDic[id];
            }
            return default;
        }

        [MessageHandler(MessageId.SC_ArtifactUpdate)]
        void OnReceiveArtifactUpdate(SC_ArtifactUpdate msg)
        {
            if (m_artifactList.TryGetValue(msg.ArtifactUpdate.ArtifactId, out ArtifactObject artifact))
            {
                artifact.Reset();
                artifact.UpdateData(msg.ArtifactUpdate);
            }
        }

        public override void Reset()
        {
            foreach (var artifact in m_artifactList.Values)
            {
                artifact.Reset();
            }

            AllArtifactPropertiesCache?.Clear();
        }
    }
}
