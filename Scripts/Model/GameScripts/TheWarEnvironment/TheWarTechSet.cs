using ETModel;
using ETModel.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Skill;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETModel
{
    /// <summary>
    /// 远征科技
    /// </summary>
    public class ItemTechSet
    {
        private static readonly Array ITEMPOS_VALUES = Enum.GetValues(typeof(TheWarItemPos));
        /// <summary> 装备槽所属职业 </summary>
        public PetClass TechRaceType { get; private set; }
        /// <summary> 科技等级,同时代表了可装备道具的品质限定 </summary>
        public int Level { get; set; }
        /// <summary> 当前科技等级配置表 </summary>
        public TheWarTechConfig Config => m_configByLevel.ContainsKey(Level) ? m_configByLevel[Level] : default;
        /// <summary> 指示是否可升级 </summary>
        public bool EnableLevelUp => GetLevelUpState() == 0;
        /// <summary> 战力提升 </summary>
        public int FightPower
        {
            get
            {
                int res = 0;
                foreach (var buffId in Config.basebuffid)
                {
                    var buffConf = m_env.ExcelLoader.GetExcelData<Excel.BuffConfig>()["id"][buffId];
                    if (buffConf != null)
                    {
                        res += buffConf.fixability2;
                    }
                }
                foreach (var skill in GetSkill())
                {
                    if (skill.SkillLevel > 0)
                        res += skill.BuffCfg.fixability2;
                }
                var item = GetEquipItemByPos(TheWarItemPos.TwipBody); if (item != null) res += item.FightPower;
                item = GetEquipItemByPos(TheWarItemPos.TwipFoot); if (item != null) res += item.FightPower;
                item = GetEquipItemByPos(TheWarItemPos.TwipHand); if (item != null) res += item.FightPower;
                item = GetEquipItemByPos(TheWarItemPos.TwipHead); if (item != null) res += item.FightPower;

                return res;
            }
        }
        /// <summary> 装备槽位置信息 </summary>
        public Dictionary<TheWarItemPos, string> m_posItemInfo = new Dictionary<TheWarItemPos, string>();
        /// <summary> 等级 to 配置表缓存 </summary>
        private Dictionary<int, TheWarTechConfig> m_configByLevel = new Dictionary<int, TheWarTechConfig>();
        /// <summary> 虚拟部位装备对象 </summary>
        private Dictionary<TheWarItemPos, TheWarItem> m_virtualFixItem = new Dictionary<TheWarItemPos, TheWarItem>();
        public TheWarItemPool m_host;

        public TheWarEnvironment m_env;

        public TheWarTechConfig GetConfigByTechLevel(int techLevel)
        {
            m_configByLevel.TryGetValue(techLevel, out TheWarTechConfig value);
            return value;
        }

        /// <summary> 获取升级状态码(0:可升级 1:装备未穿齐 2:职位等级限制 3:科技等级已升满) </summary>
        /// <returns></returns>
        public int GetLevelUpState()
        {
            foreach (var item in m_posItemInfo)
            {
                if (item.Value == null) return 1;
            }
            if (Level >= m_env.PlayerJobTileManul.FinalTechLevelLimit)
                return 3;
            //已达到最大等级,无法升级
            if (Level >= m_env.PlayerJobTileManul.TechLevelLimit)
                return 2;


            return 0;
        }

        public ItemTechSet(PetClass techRaceType, TheWarItemPool host)
        {
            TechRaceType = techRaceType;
            m_host = host;
            m_env = host.m_env;

            foreach (TheWarTechConfig conf in m_env.ExcelLoader.GetExcelData<Excel.TheWarTechConfig>())
            {
                if (conf.race == (int)techRaceType)
                {
                    m_configByLevel.Add(conf.level, conf);
                }
            }

            foreach (TheWarItemPos enumValue in ITEMPOS_VALUES)
            {
                m_posItemInfo.Add(enumValue, null);
            }
        }

        public void InitData(TheWarTechData equip)
        {
            if (Level != equip.TechnicalLevel)
            {
                Level = equip.TechnicalLevel;
                UpdateFixVirtualItem();
            }
            for (int i = 0; i < equip.ItemPos.Count; i++)
            {
                m_posItemInfo[equip.ItemPos[i]] = equip.ItemIdx[i];
            }
        }

        public void UpdateFixVirtualItem()
        {
            m_virtualFixItem.Clear();
            foreach (TheWarItemConfig conf in m_env.ExcelLoader.GetExcelData<Excel.TheWarItemConfig>())
            {
                if (conf.prodefine == (int)TechRaceType && !m_virtualFixItem.ContainsKey((TheWarItemPos)conf.posdefine))
                {
                    if (conf.quality != Config.needquality) continue;

                    var virtualItem = new TheWarItem(conf.itemid, m_env);
                    m_virtualFixItem[(TheWarItemPos)conf.posdefine] = virtualItem;
                }
            }
        }

        /// <summary> 获取指定栏位可装备的道具 </summary>
        /// <para>如果该位置已有装备,则返回null</para>
        /// <para>如果从背包中找到满足条件的装备,则返回该装备对象</para>
        /// <para>如果从背包中未找到该装备对象,则返回一个符合条件的对象副本</para>
        /// <param name="specialPos"></param>
        public TheWarItem GetFixItem(TheWarItemPos specialPos)
        {
            if (GetEquipItemByPos(specialPos) != null) return null;

            foreach (TheWarItem item in m_host.GetAllItems())
            {
                if (item.IsEquiped) continue;
                if (item.PosDefine == specialPos && item.ProDefine == TechRaceType && item.Quality == Config.needquality)
                {
                    return item;
                }
            }

            m_virtualFixItem.TryGetValue(specialPos, out TheWarItem virtualItem);
            return virtualItem;
        }

        /// <summary> 装备指定道具 </summary>
        public void Equip(TheWarItem theWarItem)
        {
            m_posItemInfo[theWarItem.PosDefine] = theWarItem.Idx;
            EventManager.Dispatch(EventId.SelfPlayerEquipStateChanged);

            m_host.UpdateRedNoticeState_CanLevelUp();
        }

        public List<TheWarSkill> GetSkill()
        {
            List<TheWarSkill> res = new List<TheWarSkill>();
            if (Config == null) return res;
            foreach (var rawData in Config.skilllist)
            {
                res.Add(new TheWarSkill(rawData[0], rawData[1], this));
            }

            return res;
        }

        /// <summary> 查找指定位置的装备对象实例（未装备返回null） </summary>
        /// <param name="pos"></param>
        /// <returns></returns>
        public TheWarItem GetEquipItemByPos(TheWarItemPos pos)
        {
            m_posItemInfo.TryGetValue(pos, out string idx);

            if (idx == null) return null;

            return m_host.GetItemByIdx(idx);
        }

        public List<TheWarItem.BuffDescribtor> GetBaseBuff()
        {
            List<TheWarItem.BuffDescribtor> res = new List<TheWarItem.BuffDescribtor>();
            if (Config == null) return res;
            foreach (var buffId in Config.basebuffid)
            {
                var buffConf = m_env.ExcelLoader.GetExcelData<Excel.BuffConfig>()["id"][buffId];
                if (buffConf == null)
                {
                    UnityEngine.Debug.LogError($"科技等级[{Config.level}]没有找到基础Buff配置表id[{buffId}]");
                    return res;
                }
                foreach (var rawData in buffConf.addcmd)
                    res.Add(new TheWarItem.BuffDescribtor(buffConf.id, rawData));
            }

            return res;
        }
    }
}
