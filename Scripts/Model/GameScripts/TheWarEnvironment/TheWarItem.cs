using ETModel.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Skill;
using System.Collections.Generic;

namespace ETModel
{
    /// <summary> 远征道具类 </summary>
    public class TheWarItem
    {
        private TheWarItemData m_itemRawData;
        public TheWarItemPool m_itemPool;
        private TheWarEnvironment m_env;
        private TheWarItemConfig m_conf;

        /// <summary> 唯一标识ID </summary>
        public string Idx => m_itemRawData == null ? string.Empty : m_itemRawData.Idx;
        /// <summary> 配置表ID </summary>
        public int CfgId => m_conf.itemid;
        /// <summary> 战力 </summary>
        public int FightPower { get; private set; }
        /// <summary> 装备职业限定 </summary>
        public PetClass ProDefine => (PetClass)m_conf.prodefine;
        /// <summary> 装备位置限定 </summary>
        public TheWarItemPos PosDefine => (TheWarItemPos)m_conf.posdefine;
        /// <summary> 装备品质 </summary>
        public int Quality => m_conf.quality;
        /// <summary> 装备名称 </summary>
        public int Name => m_conf.name;
        /// <summary> 装备描述 </summary>
        public int Describ => m_conf.describ;
        /// <summary> 表示该道具是否已装备 </summary>
        public bool IsEquiped => m_itemPool == null ? false : m_itemPool.GetTechDataByProType(ProDefine).GetEquipItemByPos(PosDefine) == this;
        /// <summary> 装备属性加成描述器 </summary>
        public List<BuffDescribtor> BuffDescribtorList { get; private set; }
        /// <summary> 标记是否是虚拟道具 </summary>
        public bool IsVirtualItem => m_itemRawData == null;
        /// <summary> 道具等级 </summary>
        public int Level => (Quality - 1) / 2 + 1;

        public TheWarItem(TheWarItemData itemRawData, TheWarItemPool itemPool)
            : this(itemRawData.ItemCfgId, itemPool.m_env)
        {
            m_itemRawData = itemRawData;
            m_itemPool = itemPool;
        }

        public TheWarItem(int cfgId, TheWarEnvironment env)
        {
            m_env = env;
            m_conf = m_env.ExcelLoader.GetExcelData<Excel.TheWarItemConfig>()["itemid"][cfgId];

            var buffConf = m_env.ExcelLoader.GetExcelData<Excel.BuffConfig>()["id"][m_conf.buffid];
            if (buffConf != null)
            {
                FightPower = buffConf.fixability2;

                foreach (var addData in buffConf.addcmd)
                {
                    if (BuffDescribtorList == null) BuffDescribtorList = new List<BuffDescribtor>();

                    if (addData[0] == 5) //只保存增加属性的buff
                        BuffDescribtorList.Add(new BuffDescribtor(buffConf.id, addData));
                }
            }
        }

        public class MergeTask
        {
            /// <summary> 请求合成的道具 </summary>
            public readonly int RequestMergeCfgId;
            /// <summary> 使用金币的消耗 </summary>
            public readonly int CostGold;
            /// <summary> 使用道具合成的消耗 </summary>
            public readonly List<MergeStuffData> CostItemList;
            /// <summary> 道具所需个数 </summary>
            public readonly int RequestCount;

            public MergeTask(int cfgId, int costGold, List<MergeStuffData> costItem, int requestCount)
            {
                CostGold = costGold;
                CostItemList = costItem;
                RequestCount = requestCount;
                RequestMergeCfgId = cfgId;
            }

            public bool UseGold;
        }

        public class BuffDescribtor
        {
            public int Att;
            public float Value;
            public bool IsPerValue;
            public int BuffId;
            public int PowerUp;

            public BuffDescribtor(int buffId, List<float> rawData) :
                this(buffId, (int)rawData[2], rawData[3], rawData[4] >= 1)
            {
            }

            public BuffDescribtor(int buffId, int att, float value, bool isPerValue)
            {
                Att = att;
                Value = value;
                IsPerValue = isPerValue;
                BuffId = buffId;
            }

            public BuffDescribtor Clone()
            {
                return new BuffDescribtor(BuffId, Att, Value, IsPerValue);
            }

            public static List<BuffDescribtor> MergeBuff(params IEnumerable<BuffDescribtor>[] subList)
            {
                List<BuffDescribtor> res = new List<BuffDescribtor>();

                if (subList == null) return res;

                foreach (var buffList in subList)
                {
                    if (buffList == null) continue;

                    foreach (var buff in buffList)
                    {
                        bool merged = false;
                        foreach (var mergeBuff in res)
                        {
                            if (mergeBuff.IsPerValue == buff.IsPerValue && mergeBuff.Att == buff.Att)
                            {
                                mergeBuff.Value += buff.Value;
                                merged = true;
                                break;
                            }
                        }
                        if (!merged)
                            res.Add(buff.Clone());
                    }
                }

                return res;
            }
        }

        public class MergeStuffData
        {
            public int CfgId;
            public int NeedCount;

        }

        public class MergeStuffForUI
        {
            public bool UseGold;
            public int CfgId;
            public int NeedCount;
        }
    }
}
