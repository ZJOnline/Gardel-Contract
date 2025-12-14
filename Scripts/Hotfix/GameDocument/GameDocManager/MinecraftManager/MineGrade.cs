using ETModel;
using Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETHotfix.GameManager
{
    /// <summary> 矿区开采等级功能 </summary>
    public class MineGrade
    {
        /// <summary> 矿区等级 </summary>
        public int Grade => GetMineGradeByExp(m_totalExp);
        /// <summary> 矿区最大等级 </summary>
        public int MaxGrade => m_configs.Count;
        /// <summary> 矿区当前等级经验值 </summary>
        public long ExpOneGrade
        {
            get
            {
                int grade = Grade;
                if (grade == MaxGrade) return 9999;

                return m_totalExp - m_currentConf.needexp;
            }
        }
        /// <summary> 矿区当前最大经验值 </summary>
        public long MaxExpOneGrade
        {
            get
            {
                int grade = Grade;
                if (grade == MaxGrade) return 9999;

                return m_configs[grade].needexp - m_currentConf.needexp;
            }
        }
        /// <summary> 当前矿区加成列表 </summary>
        private Dictionary<PlusTypeEnum, GradePlusInfo> m_plusInfo = new Dictionary<PlusTypeEnum, GradePlusInfo>();

        private long m_totalExp;
        private MineGradeConfig m_currentConf => m_configs[Grade - 1];
        private List<MineGradeConfig> m_configs = new List<MineGradeConfig>();

        public MineGrade()
        {
            foreach (MineGradeConfig config in GameDocument.Instance.ExcelLoader.GetExcelData<MineGradeConfig>())
                m_configs.Add(config);
        }

        public void SetMineGrade(long totalExp)
        {
            m_totalExp = totalExp;
            foreach (var info in GetPlusInfoByGrade(Grade))
            {
                m_plusInfo[info.PlusType] = info;
            }

            EventManager.Dispatch(HotfixEventId.OnMineGradeChanged);
        }

        /// <summary> 获取当前矿区等级指定类型的加成系数 </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public int GetPlusFactorByType(PlusTypeEnum type)
        {
            if (m_plusInfo.ContainsKey(type))
            {
                m_plusInfo.TryGetValue(type, out GradePlusInfo value);
                return value.PlusFactor;
            }
            return 0;
        }

        /// <summary> 根据总经验值计算当前所在等级 </summary>
        /// <param name="totalExp"></param>
        /// <returns></returns>
        int GetMineGradeByExp(long totalExp)
        {
            int res = 0;
            foreach (var conf in m_configs)
            {
                if (conf.needexp <= totalExp) res = conf.grade;
                else break;
            }
            return res;
        }

        /// <summary> 获取指定等级的加成信息 </summary>
        /// <param name="grade"></param>
        /// <returns></returns>
        public List<GradePlusInfo> GetPlusInfoByGrade(int grade)
        {
            List<GradePlusInfo> res = new List<GradePlusInfo>();
            var config = m_configs[grade - 1];
            res.Add(new GradePlusInfo { PlusType = PlusTypeEnum.Type1, PlusFactor = config.plusfactor_type1 });
            res.Add(new GradePlusInfo { PlusType = PlusTypeEnum.Type2, PlusFactor = config.plusfactor_type2 });
            res.Add(new GradePlusInfo { PlusType = PlusTypeEnum.Type3, PlusFactor = config.plusfactor_type3 });
            res.Add(new GradePlusInfo { PlusType = PlusTypeEnum.Type4, PlusFactor = config.dailylimitplusfactor });

            return res;
        }

        /// <summary> 矿区等级加成 </summary>
        public struct GradePlusInfo
        {
            /// <summary> 加成类型 </summary>
            public PlusTypeEnum PlusType;
            /// <summary> 加成百分比 </summary>
            public int PlusFactor;
        }

        public enum PlusTypeEnum
        {
            /// <summary> 魔晶矿加成 </summary>
            Type1,
            /// <summary> 铁钴矿加成 </summary>
            Type2,
            /// <summary> 绿石矿加成 </summary>
            Type3,
            /// <summary> 每日上限加成 </summary>
            Type4
        }
    }
}
