using Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ETHotfix;
using ETModel;
using UnityEngine;
using FightLogic_Hotfix.Scripts.Data;
using ETHotfix.Proto;
using NPOI.HPSF;

namespace ETHotfix.GameManager
{
    public class ArtifactMapObject : ArtifactObject
    {
        public ArtifactMapObject(ArtifactConfig conf, ArtifactManager manager) : base(conf, manager)
        {
            foreach (var pointId in conf.enhancepointid)
            {
                SetEnhanceLevel(pointId, manager.GetMaxEnhanceLvl(pointId));
            }
            //设置星级
            StarLevel = MaxStarLevel - 1;
        }
    }
    /// <summary> 神器 </summary>
    public class ArtifactObject
    {
        /// <summary> 神器ID </summary>
        public int Id => Conf.key;
        /// <summary> 神器关联技能信息 </summary>
        public PlayerSkill SkillInfo => new PlayerSkill(Conf.playerskillid, StarLevel == 0 ? StarLevel + 1 : StarLevel, Conf.starconfgid[StarLevel == 0 ? StarLevel + 1 : StarLevel]);

        public ArtifactManager Manager { get; }

        /// <summary> 神器配置表 </summary>
        public ArtifactConfig Conf { get; private set; }
        /// <summary> 指示神器是否已升到满星 </summary>
        public bool StarLimited => StarLevel + 1 == Conf.starconfgid.Count;
        /// <summary> 指示神器是否已强化到满级 </summary>
        public bool EnhanceLimited => GetEnhanceCost() == null;
        /// <summary> 神器升星材料,样本 </summary>
        public RewardView StarUpReward { get; private set; }
        /// <summary> 神器强化材料,样本 </summary>
        public RewardView EnhanceReawrd { get; private set; }

        private Dictionary<PetProperty, ArtifactProperty> m_starProperty = new Dictionary<PetProperty, ArtifactProperty>();

        /// <summary> 神器当前星级提供的累计属性 </summary>
        public Dictionary<PetProperty, ArtifactProperty> StarProperty
        {
            get
            {
                GetStarLevelPropertiesCumu(this, ref m_starProperty);
                return m_starProperty;
            }
        }

        /// <summary> 神器当前累计强化点数获得属性 </summary>
        public IDictionary<PetProperty, ArtifactProperty> EnhanceProperty
        {
            get
            {
                Dictionary<PetProperty, ArtifactProperty> res = new Dictionary<PetProperty, ArtifactProperty>();
                foreach (var ep in m_enhancePointList.Values)
                {
                    for (int i = 0; i <= ep.Level; i++)
                    {
                        var properties = ep.SetLevel(i).EnhanceProperties;
                        foreach (var property in properties)
                        {
                            res.TryGetValue((PetProperty)property.PropertyType, out ArtifactProperty value);
                            value = value.Add(property);
                            res[(PetProperty)property.PropertyType] = value;
                        }
                    }
                }

                return res;
            }
        }

        /// <summary> 神器当前累计天赋获得属性 </summary>
        public IDictionary<PetProperty, ArtifactProperty> TalentProperty
        {
            get
            {
                Dictionary<PetProperty, ArtifactProperty> res = new Dictionary<PetProperty, ArtifactProperty>();
                foreach (var talent in m_talentList)
                {
                    if (talent.IsActived)
                    {
                        foreach (var property in talent.Properties)
                        {
                            res.TryGetValue((PetProperty)property.PropertyType, out ArtifactProperty value);
                            value = value.Add(property);
                            res[(PetProperty)property.PropertyType] = value;
                        }
                    }
                }

                return res;
            }
        }
        /// <summary> 指示该神器是否已激活 </summary>
        public bool IsLocked => StarLevel == 0;

        private int m_starLevel;
        /// <summary> 指示该神器的升星等级 </summary>
        public int StarLevel
        {
            get => m_starLevel;
            set
            {
                if (m_starLevel == value) return;

                m_starLevel = value;
                EventManager.Dispatch(HotfixEventId.OnArtifactStarLevelChanged, this);
            }
        }
        /// <summary> 指示该神器的最大星级 </summary>
        public int MaxStarLevel => Conf.starconfgid.Count;
        /// <summary> 指示该神器的强化等级 </summary>
        public int EnhanceLevel
        {
            get
            {
                int minLevel = int.MaxValue;
                int limitedCount = 0;
                foreach (var ep in m_enhancePointList.Values)
                {
                    if (ep.LevelLimited)
                        limitedCount++;
                    minLevel = Mathf.Min(ep.Level, minLevel);
                }

                if (limitedCount == 6)
                    return minLevel;
                else
                    return minLevel + 1;
            }
        }
        private Dictionary<int, EnhancePoint> m_enhancePointList = new Dictionary<int, EnhancePoint>();
        private List<Talent> m_talentList = new List<Talent>();

        public ArtifactObject(ArtifactConfig conf, ArtifactManager manager)
        {
            Manager = manager;
            Conf = conf;
            //初始化强化点位
            foreach (var enhanceId in Conf.enhancepointid)
            {
                m_enhancePointList.Add(enhanceId, new EnhancePoint(enhanceId, this));
            }
            //初始化天赋
            foreach (var rawData in conf.talent)
            {
                m_talentList.Add(new Talent(rawData[0], rawData[1], this));
            }

            var starConfig = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.ArtifactStarConfig>()["key"][Conf.starconfgid[0]];
            StarUpReward = new RewardView(starConfig.upconsume);
            EnhanceReawrd = new RewardView(m_enhancePointList[Conf.enhancepointid[0]].Config.upconsume);
        }

        public void Reset()
        {
            foreach (var ep in m_enhancePointList.Values)
                ep.SetLevel(0);

            StarLevel = 0;
        }

        public void UpdateData(Artifact protoData)
        {
            foreach (var epData in protoData.EnhancePoint)
            {
                SetEnhanceLevel(epData.PointId, epData.PointLevel);
            }
            //设置星级
            StarLevel = protoData.PlayerSkill.SkillLv;

            EventManager.Dispatch(HotfixEventId.OnArtifactStarLevelChanged, this);

            GameDocument.Instance.RedNoticeManager.UpdateNodeState(RedTreeNodeName.ARTIFACTUPSTAR_LEAF, Id.ToString());
            GameDocument.Instance.RedNoticeManager.UpdateNodeState(RedTreeNodeName.ARTIFACTENHANCLE_LEAF, Id.ToString());
        }

        /// <summary> 设置强化点位等级 </summary>
        public void SetEnhanceLevel(int id, int level)
        {
            if (m_enhancePointList.TryGetValue(id, out EnhancePoint value))
            {
                m_enhancePointList[id] = value.SetLevel(level);
            }

        }

        /// <summary> 获得下一个可强化点位 </summary>
        public bool GetLastEnableLevelUpPoint(out EnhancePoint value)
        {
            value = default;
            var enlevel = EnhanceLevel;
            foreach (var ep in m_enhancePointList.Values)
            {
                if (enlevel > ep.Level)
                {
                    value = ep;
                    return true;
                }
            }

            return false;
        }

        /// <summary> 获得下一个可激活的天赋 </summary>
        public bool GetNextTalent(out Talent value, out int index)
        {
            value = default;
            index = 0;
            for (int i = 0; i < m_talentList.Count; i++)
            {
                index = i;
                if (!m_talentList[i].IsActived)
                {
                    value = m_talentList[i];
                    return true;
                }
            }
            return false;
        }

        public Talent GetTalentByIndex(int index)
        {
            for (int i = 0; i < m_talentList.Count; i++)
            {
                if (i == index)
                {
                    return m_talentList[i];
                }
            }
            return default;
        }



        /// <summary> 获取天赋列表 </summary>
        public List<Talent> GetAllTalents()
        {
            return m_talentList;
        }

        /// <summary> 向服务器发起升星请求 </summary>
        public async ETTask<bool> BeginStarLevel()
        {
            CS_ArtifactUp msg = new CS_ArtifactUp { ArtifactId = Id, Type = 1 };
            var response = await MessageSendHelper.CsArtifactup(msg);
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode);
                return false;
            }
            else
            {
                return true;
            }
        }

        /// <summary> 向服务器发起强化请求 </summary>
        public async ETTask<bool> BeginEnhance()
        {
            if (!GetLastEnableLevelUpPoint(out EnhancePoint ep)) return false;

            if (GameDocument.Instance.PlayerManager.PlayerLv < ep.Config.needplayerlv)
            {
                TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[3552], ep.Config.needplayerlv));
                return false;
            }

            CS_ArtifactUp msg = new CS_ArtifactUp { ArtifactId = Id, Type = 2 };
            var response = await MessageSendHelper.CsArtifactup(msg);
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode);
                return false;
            }
            else
            {
                return true;
            }
        }

        /// <summary> 向服务器发起一键强化请求 </summary>
        public async ETTask<bool> BeginOneKeyEnhance()
        {
            CS_ArtifactUp msg = new CS_ArtifactUp { ArtifactId = Id, Type = 2, LvUpMax = true };
            var response = await MessageSendHelper.CsArtifactup(msg);
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode);
                return false;
            }
            else
            {
                return true;
            }
        }

        /// <summary> 获取强化消耗(如果没有可强化点位,返回null) </summary>
        public RewardView GetEnhanceCost()
        {
            var rawData = GetEnhanceCostRawData();
            if (rawData == null) return null;

            return new RewardView(rawData);
        }

        /// <summary> 获取强化消耗(如果没有可强化点位,返回null) </summary>
        public List<int> GetEnhanceCostRawData()
        {
            foreach (var ep in m_enhancePointList.Values)
            {
                //获得第一个可升级强化点位
                if (EnhanceLevel > ep.Level)
                {
                    return ep.Config.upconsume;
                }
            }

            return null;
        }

        /// <summary> 获取一键强化消耗(如果没有可强化点位,返回null) </summary>
        public RewardView GetEnhanceCostOneKey()
        {
            RewardView cost = null;
            long costNum = 0;
            long totalNum = 0;
            var epList = m_enhancePointList.Values.ToList();
            int enhanceLevel = EnhanceLevel;
            int i = 0;
            for (i = 0; i < epList.Count; i++)
            {
                var ep = epList[i];
                //获得第一个可升级强化点位
                if (EnhanceLevel > ep.Level)
                {
                    if (GameDocument.Instance.PlayerManager.PlayerLv < ep.Config.needplayerlv)
                        return null;

                    cost = new RewardView(ep.Config.upconsume);
                    totalNum = ResUtil.GetCurResNumber(cost);
                    break;
                }
            }
            if (cost == null) return null;

            while (totalNum > costNum)
            {
                int index = i < epList.Count ? i : i % epList.Count;
                var ep = epList[index];

                var nextEp = ep.SetLevel(enhanceLevel - 1 + i / epList.Count);
                if (nextEp.LevelLimited) break;
                if (nextEp.Config == null) break;
                if (GameDocument.Instance.PlayerManager.PlayerLv < nextEp.Config.needplayerlv)
                {
                    break;
                }
                var stepCost = nextEp.Config.upconsume[2];
                if (costNum + stepCost > totalNum)
                    break;
                costNum += stepCost;
                i++;
            }

            cost.Num = costNum;
            return cost;
        }

        /// <summary> 获取强化点位数据 </summary>
        public IEnumerable<EnhancePoint> GetEnhancePointData()
        {
            return m_enhancePointList.Values;
        }

        /// <summary> 玩家技能 </summary>
        public struct PlayerSkill
        {
            public int SkillID;
            public int SkillLevel;
            public int StarConfId;
            public Playerskill SkillConf => GameDocument.Instance.ExcelLoader.GetExcelData<Excel.Playerskill>()["id"][SkillID];
            public ArtifactStarConfig StarConfig => GameDocument.Instance.ExcelLoader.GetExcelData<ArtifactStarConfig>()["key"][StarConfId];
            /// <summary> 技能描述_总览 </summary>
            public string SkillDetail_Total => GameDocument.Instance.StrLib[StarConfig.skill_desc_total];

            public PlayerSkill(int skillId, int skillLevel, int starConfId)
            {
                SkillID = skillId;
                SkillLevel = skillLevel;
                StarConfId = starConfId;
            }

            /// <summary> 获取指定星级技能描述 </summary>
            public string GetSkillDetail_Level(int starConfId)
            {
                var strId = GameDocument.Instance.ExcelLoader.GetExcelData<ArtifactStarConfig>()["key"][starConfId].skill_desc_lvl;
                return GameDocument.Instance.StrLib[strId];
            }
        }

        /// <summary> 获取指定星级神器提供的属性 </summary>
        /// <param name="starLv"></param>
        /// <returns></returns>
        public static void GetStarLevelProperties(ArtifactObject artifact, int starLv, ref Dictionary<PetProperty, ArtifactProperty> propertyDict)
        {
            propertyDict.Clear();
            var starConfId = artifact.Conf.starconfgid[starLv];
            var starConfig = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.ArtifactStarConfig>()["key"][starConfId];

            foreach (var rawData in starConfig.increaseproperty)
            {
                propertyDict.Add((PetProperty)rawData[0], new ArtifactProperty(rawData));
            }
        }

        /// <summary> 获取指定星级神器提供的累计星级属性 </summary>
        public static void GetStarLevelPropertiesCumu(ArtifactObject artifact, ref Dictionary<PetProperty, ArtifactProperty> propertyDict)
        {
            Dictionary<PetProperty, Vector2> test = new Dictionary<PetProperty, Vector2>();
            test.TryGetValue(PetProperty.Attack, out Vector2 value2);

            propertyDict.Clear();
            Dictionary<PetProperty, ArtifactProperty> temp = new Dictionary<PetProperty, ArtifactProperty>();
            for (int i = artifact.StarLevel; i > 0; i--)
            {
                GetStarLevelProperties(artifact, i, ref temp);
                foreach (var property in temp.Values)
                {
                    propertyDict.TryGetValue((PetProperty)property.PropertyType, out ArtifactProperty value);
                    propertyDict[(PetProperty)property.PropertyType] = value.Add(property);
                }
            }
        }

        /// <summary> 获取升星所需消耗 </summary>
        /// <param name="artifact"></param>
        /// <returns></returns>
        public static RewardView GetStarUpCost(ArtifactObject artifact)
        {
            var cost = GetStarUpCostRawData(artifact);
            if (cost == null) return null;
            return new RewardView(cost);
        }

        /// <summary> 获取升星所需消耗 </summary>
        /// <param name="artifact"></param>
        /// <returns></returns>
        public static List<int> GetStarUpCostRawData(ArtifactObject artifact)
        {
            if (!artifact.StarLimited)
            {
                var starConfId = artifact.Conf.starconfgid[artifact.StarLevel];
                var starConf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.ArtifactStarConfig>()["key"][starConfId];
                if (starConf.upconsume == null || starConf.upconsume.Count < 3)
                    return new List<int> { 1, 0, 0 };
                return starConf.upconsume;
            }

            return default;
        }

        public struct Talent
        {
            public int TargetLevel { get; private set; }
            public int Id { get; private set; }
            public ArtifactObject Host { get; private set; }
            public bool IsActived => Host.EnhanceLevel >= TargetLevel;
            public ArtifactEnhancePointConfig Conf =>
                GameDocument.Instance.ExcelLoader.GetExcelData<Excel.ArtifactEnhancePointConfig>()["key"][Id];
            public List<ArtifactProperty> Properties
            {
                get
                {
                    List<ArtifactProperty> res = new List<ArtifactProperty>();
                    foreach (var rawData in Conf.increaseproperty)
                    {
                        res.Add(new ArtifactProperty(rawData));
                    }
                    return res;
                }
            }

            public Talent(int targetLevel, int id, ArtifactObject host)
            {
                Host = host;
                Id = id;
                TargetLevel = targetLevel;
            }
        }

        public struct EnhancePoint
        {
            public int Level { get; private set; }
            public int Id { get; private set; }
            public ArtifactObject Host { get; private set; }
            public bool EnableLevelUp
            {
                get
                {
                    foreach (var ep in Host.GetEnhancePointData())
                    {
                        if (Host.EnhanceLevel > ep.Level)
                        {
                            return ep.Id == Id;
                        }
                    }

                    return false;
                }
            }
            public ArtifactEnhancePointConfig Config => Host.Manager.GetEnhanceConfig(Id, Level);
            public List<ArtifactProperty> EnhanceProperties
            {
                get
                {
                    if (Level == 0)
                        return new List<ArtifactProperty>();

                    List<ArtifactProperty> res = new List<ArtifactProperty>();
                    foreach (var rawData in Config.increaseproperty)
                    {
                        res.Add(new ArtifactProperty(rawData));
                    }

                    return res;
                }
            }

            public bool LevelLimited => GameDocument.Instance.ArtifactManager.GetEnhanceConfig(Id, Level + 1) == null;

            public EnhancePoint(int id, ArtifactObject host)
            {
                Id = id;
                Host = host;
                Level = 0;
            }

            public EnhancePoint SetLevel(int level)
            {
                var res = new EnhancePoint(Id, Host);
                res.Level = level;
                return res;
            }
        }
    }
}
