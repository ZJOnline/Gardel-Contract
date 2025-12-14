using ETModel;
using ETModel.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Skill;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETModel
{
    /// <summary>
    /// 远征背包
    /// </summary>
    public class TheWarItemPool
    {
        readonly static IEnumerable<PetClass> classEnumValus = Enum.GetValues(typeof(PetClass)).Cast<PetClass>();
        public readonly static List<string> classEnumName = classEnumValus.Where(e => e != PetClass.None).Select(e => e.ToString()).ToList();
        /// <summary> 玩家道具列表 </summary>
        private Dictionary<string, TheWarItem> m_itemDict = new Dictionary<string, TheWarItem>();
        /// <summary> 玩家道具装备槽信息 </summary>
        private Dictionary<PetClass, ItemTechSet> m_itemSlotDict = new Dictionary<PetClass, ItemTechSet>();
        public TheWarEnvironment m_env;

        public TheWarItemPool(TheWarEnvironment env)
        {
            m_env = env;
        }

        public void InitPool(IList<TheWarItemData> itemList, TheWarTechnicalData itemEquipInfo)
        {
            m_itemDict.Clear();

            foreach (var itemRawData in itemList)
            {
                var itemObj = new TheWarItem(itemRawData, this);
                m_itemDict.Add(itemObj.Idx, itemObj);
            }

            m_itemSlotDict.Clear();
            foreach (PetClass enumValue in classEnumValus)
            {
                m_itemSlotDict.Add(enumValue, new ItemTechSet(enumValue, this));
            }

            for (int i = 0; i < itemEquipInfo.ProfessionType.Count; i++)
            {
                var proType = (PetClass)itemEquipInfo.ProfessionType[i];
                var equip = itemEquipInfo.TechData[i];

                m_itemSlotDict[proType].InitData(equip);
            }

            UpdateRedNoticeState_CanLevelUp();
            UpdateRedNoticeState_CanMerge();
        }

        public void UpdateRedNoticeState_CanLevelUp()
        {
            TheWarEnvironment.UpdateRedNotice_Equip_CanLevelUp();
        }

        public void UpdateRedNoticeState_CanMerge()
        {
            TheWarEnvironment.UpdateRedNotice_Equip_CanMerge();
        }

        /// <summary> 添加新道具 </summary>
        public void AddNewItem(TheWarItem theWarItem)
        {
            m_itemDict.Add(theWarItem.Idx, theWarItem);
        }

        /// <summary> 移除道具 </summary>
        public void RemoveItem(string itemIdx)
        {
            if (string.IsNullOrEmpty(itemIdx)) return;
            m_itemDict.Remove(itemIdx);
        }

        /// <summary> 通过道具唯一标识检索道具 </summary>
        public TheWarItem GetItemByIdx(string itemIdx)
        {
            m_itemDict.TryGetValue(itemIdx, out TheWarItem value);
            return value;
        }

        /// <summary> 通过职业类型检索科技集对象 </summary>
        public ItemTechSet GetTechDataByProType(PetClass proType)
        {
            m_itemSlotDict.TryGetValue(proType, out ItemTechSet value);
            return value;
        }

        /// <summary> 返回背包中所有道具(包括已装备的道具) </summary>
        /// <returns></returns>
        public IEnumerable<TheWarItem> GetAllItems()
        {
            return m_itemDict.Values;
        }

        /// <summary> 返回背包中指定道具的数量(不包括已装备的道具) </summary>
        public int GetItemCountByCfgId(int cfgId)
        {
            int count = 0;
            foreach (var item in m_itemDict.Values)
            {
                if (item.CfgId == cfgId && !item.IsEquiped)
                    count++;
            }

            return count;
        }
    }
}
